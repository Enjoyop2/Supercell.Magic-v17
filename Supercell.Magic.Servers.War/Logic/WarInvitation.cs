namespace Supercell.Magic.Servers.War.Logic
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Core.War;
    using Supercell.Magic.Titan.Math;

    public static class WarInvitation
    {
        private static void Reply(AllianceWarActionMessage request, WarInvitationAction operation, int size = 0, AllianceWarEntry preview = null)
        {
            ServerMessageManager.SendMessage(new WarInvitationMessage
            {
                AccountId = request.AccountId, Request = request, Operation = operation, TeamSize = size, Preview = preview
            }, 11);
        }

        public static void Cancel(WarDocument search, string responderName)
        {
            Reply(new AllianceWarActionMessage
            {
                AccountId = search.InvitedClan, TargetId = search.Teams[0].ClanId, EntryId = search.RequestId, Text = responderName
            }, WarInvitationAction.Declined);
        }

        // Recheck Stream's durable incoming entry at the point of use. A stale client can
        // still hold an ID after eviction, and the sender's copy expires independently.
        private static ArrangedWarRequestEntry Pending(AllianceDocument recipient, long sender, long id)
        {
            if (recipient == null || id == 0 || recipient.StreamEntryList.IndexOf(id) < 0)
                return null;

            var result = new DocumentDatabase("magic-streams", "stream").Get(id).GetAwaiter().GetResult();
            if (!result.Success)
                return null;

            var document = ServerDocument.Load<StreamDocument>(result.Value);
            if (!LogicLong.Equals(document.OwnerId, recipient.Id) || document.Entry is not ArrangedWarRequestEntry entry ||
                entry.IsRemoved() || entry.GetState() != 1 || !LogicLong.Equals(entry.GetAllianceId(), sender))
                return null;

            return entry;
        }

        public static void Receive(WarInvitationMessage message)
        {
            if (message.SenderType != 11)
                return;

            var action = message.Request;
            var store = ServerWar.Wars;
            if (message.Operation == WarInvitationAction.Evict)
            {
                store.Decline(action.AccountId, action.TargetId, action.EntryId);
                return;
            }

            var clan = ServerWar.GetClan(action.AccountId);
            if (clan == null || !clan.Members.TryGetValue(action.MemberId, out var author))
                return;

            int now = TimeUtil.GetTimestamp();
            if (message.Operation == WarInvitationAction.Preview)
            {
                var search = store.Find(action.TargetId);
                AllianceWarEntry preview = null;
                if (search is { Friendly: true, Phase: WarPhase.Searching } && search.InvitedClan == (long)clan.Id &&
                    search.RequestId == action.EntryId && Pending(clan, action.TargetId, action.EntryId) != null)
                    preview = WarMap.Team(search, search.Teams[0], clan.Id, now);
                Reply(action, WarInvitationAction.PreviewResult, preview: preview);
                return;
            }

            if (author.GetRole() is not (LogicAvatarAllianceRole.LEADER or LogicAvatarAllianceRole.CO_LEADER))
            {
                if (message.Operation == WarInvitationAction.Register)
                    Reply(action, WarInvitationAction.RegistrationFailed);
                return;
            }

            switch (message.Operation)
            {
                case WarInvitationAction.Prepare:
                case WarInvitationAction.Register:
                    Offer(clan, action, message.Operation == WarInvitationAction.Register);
                    return;
                case WarInvitationAction.Decline:
                    if (Pending(clan, action.TargetId, action.EntryId) != null &&
                        store.Decline(clan.Id, action.TargetId, action.EntryId))
                    {
                        action.Text = author.GetName();
                        Reply(action, WarInvitationAction.Declined);
                    }
                    return;
                case WarInvitationAction.Accept:
                    var team = clan.Header.GetWarNotAllowedTimer() <= 0
                        ? WarRoster.Create(clan, action.Included, action.Excluded, true) : null;
                    if (team == null || store.Find(action.TargetId)?.ModifierId != action.ModifierId ||
                        Pending(clan, action.TargetId, action.EntryId) == null ||
                        store.Accept(team, action.TargetId, action.EntryId, now) == null)
                    {
                        Reply(action, WarInvitationAction.Failed);
                        return;
                    }

                    action.Text = author.GetName();
                    Reply(action, WarInvitationAction.Accepted);
                    return;
            }
        }

        private static void Offer(AllianceDocument sender, AllianceWarActionMessage action, bool registering)
        {
            var target = ServerWar.GetClan(action.TargetId);
            var store = ServerWar.Wars;
            var globals = LogicDataTables.GetGlobals();
            var prep = globals.GetArrangedWarPreparationDurationsMinutes();
            var battle = globals.GetArrangedWarDurationsMinutes();
            var failed = registering ? WarInvitationAction.RegistrationFailed : WarInvitationAction.Failed;
            if (target == null || LogicLong.Equals(sender.Id, target.Id) || !target.Header.GetAllowWarChallenges() ||
                !globals.GetUseArrangedWars() || sender.Header.GetWarNotAllowedTimer() > 0 ||
                (uint)action.Preparation >= prep.Count || (uint)action.Duration >= battle.Count ||
                action.Attacks is < 1 or > 2 || store.Find(target.Id) is { Phase: not WarPhase.Ended })
            {
                Reply(action, failed);
                return;
            }

            if (store.Find(sender.Id) is { Phase: not WarPhase.Ended } current)
            {
                // A repeated registration for the live invitation must not retire it.
                if (registering && current.Friendly && current.InvitedClan == (long)target.Id && current.RequestId == action.EntryId)
                    return;
                if (registering || !current.Friendly || current.Phase != WarPhase.Searching ||
                    current.InvitedClan != (long)target.Id || Pending(target, sender.Id, current.RequestId) != null ||
                    !store.Decline(target.Id, sender.Id, current.RequestId))
                {
                    Reply(action, failed);
                    return;
                }
            }

            var team = WarRoster.Create(sender, action.Included, action.Excluded, true);
            if (team == null)
            {
                Reply(action, failed);
                return;
            }
            if (!registering)
            {
                Reply(action, WarInvitationAction.Publish, team.Members.Count);
                return;
            }

            var entry = Pending(target, sender.Id, action.EntryId);
            if (entry == null || entry.GetCwSize() != team.Members.Count || entry.GetNumberOfAttacks() != action.Attacks ||
                entry.GetPrepDuration() != prep[action.Preparation] * 60 || entry.GetWarDuration() != battle[action.Duration] * 60 ||
                store.Challenge(team, target.Id, action.EntryId, action.Preparation, action.Duration, action.Attacks, action.ModifierId) == null)
                Reply(action, failed);
        }
    }
}
