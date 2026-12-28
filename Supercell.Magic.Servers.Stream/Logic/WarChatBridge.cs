namespace Supercell.Magic.Servers.Stream.Logic
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public static class WarChatBridge
    {
        private static bool Leader(AllianceMemberEntry member) =>
            member.GetRole() is LogicAvatarAllianceRole.LEADER or LogicAvatarAllianceRole.CO_LEADER;

        private static void Send(AllianceWarActionMessage request, WarInvitationAction operation)
        {
            ServerMessageManager.SendMessage(new WarInvitationMessage
            {
                AccountId = request.AccountId, Request = request, Operation = operation
            }, ServerManager.GetWarSocket());
        }

        private static void Failed(Alliance clan, long avatarId)
        {
            var failure = new AllianceWarDataFailedMessage();
            failure.SetReason(1);
            clan.GetCurrentOnlineMemberSession(avatarId)?.SendPiranhaMessage(failure, 1);
        }

        public static void Receive(AllianceWarActionMessage action)
        {
            if (!AllianceManager.TryGet(action.AccountId, out Alliance clan) || !clan.Members.TryGetValue(action.MemberId, out var author))
                return;

            switch (action.Action)
            {
                case LogicCommandType.CREATE_WAR_SIGNUP_ENTRY:
                    if (!Leader(author) || !WarChat.CreateSignup(clan, author, action.Text))
                    {
                        var failed = new CreateWarSignupStreamEntryFailedMessage();
                        failed.SetValue144(clan.Id);
                        failed.SetValue152(1);
                        clan.GetCurrentOnlineMemberSession(action.MemberId)?.SendPiranhaMessage(failed, 1);
                    }
                    break;
                case LogicCommandType.REMOVE_CURRENT_WAR_SIGNUP_ENTRY:
                    if (Leader(author))
                        WarChat.RemoveSignup(clan);
                    break;
                case LogicCommandType.SEND_ARRANGED_WAR_REQUEST when Leader(author):
                    if (!AllianceManager.TryGet(action.TargetId, out Alliance target) || target == clan || !target.Header.GetAllowWarChallenges())
                    {
                        Failed(clan, action.MemberId);
                        break;
                    }
                    action.EntryId = WarChat.PendingInvitation(clan, target);
                    Send(action, WarInvitationAction.Prepare);
                    break;
                case LogicCommandType.ACCEPT_ARRANGED_WAR when Leader(author):
                    if (LogicLong.Equals(WarChat.Invitation(clan, action.EntryId)?.GetAllianceId(), action.TargetId))
                        Send(action, WarInvitationAction.Accept);
                    else
                        Failed(clan, action.MemberId);
                    break;
            }
        }

        internal static void Evict(long targetId, long senderId, long entryId)
        {
            Send(new AllianceWarActionMessage { AccountId = targetId, TargetId = senderId, EntryId = entryId }, WarInvitationAction.Evict);
        }

        public static PiranhaMessage Handle(Alliance clan, long avatarId, PiranhaMessage message)
        {
            if (clan == null || !clan.Members.TryGetValue(avatarId, out AllianceMemberEntry member))
                return null;

            switch (message)
            {
                case WarSignupViaAllianceStreamEntryMessage signup:
                    return Signup(clan, member, signup.GetStreamEntryId(), signup.GetValue152());
                case RemoveWarSignupSelectionInAllianceStreamEntryMessage remove:
                    return Signup(clan, member, remove.GetStreamEntryId(), null);
                case AskForAllianceDataForFriendlyWarMessage preview:
                    if (!Respond(clan, avatarId, preview.GetStreamEntryId(), WarInvitationAction.Preview))
                        return PreviewFailed(0);
                    break;
                case DeclineArrangedWarMessage decline when Leader(member):
                    Respond(clan, avatarId, decline.GetStreamId(), WarInvitationAction.Decline);
                    break;
            }
            return null;
        }

        private static bool Respond(Alliance clan, long avatarId, LogicLong entryId, WarInvitationAction operation)
        {
            var invitation = WarChat.Invitation(clan, entryId);
            if (invitation == null)
                return false;

            Send(new AllianceWarActionMessage
            {
                AccountId = clan.Id, MemberId = avatarId, TargetId = invitation.GetAllianceId(), EntryId = entryId
            }, operation);
            return true;
        }

        private static AllianceDataFailedForFriendlyWarMessage PreviewFailed(long sender)
        {
            var failed = new AllianceDataFailedForFriendlyWarMessage();
            failed.SetAllianceId(sender);
            failed.SetReason(1);
            return failed;
        }

        public static void Receive(WarInvitationMessage message)
        {
            if (message.SenderType != ServerCore.WAR || !AllianceManager.TryGet(message.AccountId, out Alliance clan))
                return;

            AllianceWarActionMessage action = message.Request;
            if (!AllianceManager.TryGet(action.TargetId, out Alliance other))
                return;

            switch (message.Operation)
            {
                case WarInvitationAction.Publish:
                    if (!clan.Members.TryGetValue(action.MemberId, out var author) || !Leader(author) ||
                        WarChat.PendingInvitation(clan, other) != action.EntryId)
                        return;

                    // War found no matching row. Retire only the stale request it inspected.
                    if (action.EntryId != 0)
                        WarChat.Resolve(clan, other, action.EntryId, string.Empty, false);

                    LogicGlobals globals = LogicDataTables.GetGlobals();
                    action.EntryId = WarChat.Invite(clan, other, author, action.Text, message.TeamSize,
                        globals.GetArrangedWarPreparationDurationsMinutes()[action.Preparation],
                        globals.GetArrangedWarDurationsMinutes()[action.Duration], action.Attacks, action.ModifierId);
                    if (action.EntryId != 0)
                        Send(action, WarInvitationAction.Register);
                    else
                        Failed(clan, action.MemberId);
                    break;
                case WarInvitationAction.Accepted:
                case WarInvitationAction.Declined:
                    WarChat.Resolve(other, clan, action.EntryId, action.Text, message.Operation == WarInvitationAction.Accepted);
                    break;
                case WarInvitationAction.RegistrationFailed:
                    WarChat.Resolve(clan, other, action.EntryId, string.Empty, false);
                    Failed(clan, action.MemberId);
                    break;
                case WarInvitationAction.Failed:
                    Failed(clan, action.MemberId);
                    break;
                case WarInvitationAction.PreviewResult:
                    var session = clan.GetCurrentOnlineMemberSession(action.MemberId);
                    if (session == null || !clan.Members.ContainsKey(action.MemberId))
                        return;
                    if (message.Preview == null || !LogicLong.Equals(WarChat.Invitation(clan, action.EntryId)?.GetAllianceId(), other.Id))
                    {
                        session.SendPiranhaMessage(PreviewFailed(other.Id), 1);
                        return;
                    }
                    var preview = new AllianceDataForFriendlyWarMessage();
                    preview.SetAllianceWarEntry(message.Preview);
                    session.SendPiranhaMessage(preview, 1);
                    break;
            }
        }

        private static PiranhaMessage Signup(Alliance clan, AllianceMemberEntry member, LogicLong id, bool? choice)
        {
            if (id == null)
                return null;

            if (!WarChat.Respond(clan, member, id, choice))
            {
                var failed = new WarSignupViaAllianceStreamEntryFailedMessage();
                failed.SetValue144(id);
                failed.SetValue152(1);
                return failed;
            }

            if (choice.HasValue)
            {
                var added = new WarSignupViaAllianceStreamEntrySuccessMessage();
                added.SetValue144(id);
                added.SetValue152(member.GetAvatarId());
                added.SetValue160(choice.Value);
                return added;
            }

            var removed = new RemoveWarSignupSelectionInAllianceStreamEntrySuccessMessage();
            removed.SetValue144(id);
            removed.SetValue152(member.GetAvatarId());
            return removed;
        }
    }
}
