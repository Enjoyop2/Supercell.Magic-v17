namespace Supercell.Magic.Servers.Stream.Session.Message
{
    using System.Runtime.CompilerServices;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Stream.Logic;
    using Supercell.Magic.Titan.Math;

    internal sealed class FriendlyChallenges
    {
        private readonly AllianceSession m_session;
        private LogicLong m_scoutedEntryId;

        internal FriendlyChallenges(AllianceSession session)
        {
            this.m_session = session;
        }

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_entryId")]
        private static extern ref LogicLong EntryId(AcceptChallengeMessage message);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_challengeId")]
        private static extern ref LogicLong EntryId(UseChallengeCodeMessage message);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_challengeEntryId")]
        private static extern ref LogicLong EntryId(StartFriendlyScoutMessage message);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_challengeEntryId")]
        private static extern ref LogicLong EntryId(StartFriendlySpectateMessage message);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_avatarId")]
        private static extern ref LogicLong AvatarId(AllianceStartMemberLiveSpectateMessage message);

        private ChallengeStreamEntry Find(LogicLong id) => this.FindEntry(id) as ChallengeStreamEntry;

        private StreamEntry FindEntry(LogicLong id)
        {
            Alliance clan = this.m_session.Alliance;
            return id != null && clan != null && clan.Members.ContainsKey(this.m_session.AccountId) && clan.StreamEntryList.IndexOf(id) >= 0
                ? StreamManager.GetAllianceStream(id)
                : null;
        }

        internal void Scout(StartFriendlyScoutMessage message)
        {
            var entry = this.Find(EntryId(message));
            if (entry == null || entry.GetClosed())
            {
                this.m_session.SendPiranhaMessage(new StartFriendlyScoutFailedMessage(), 1);
                return;
            }

            this.m_scoutedEntryId = entry.GetId();
            this.m_session.SendMessage(new GameFriendlyScoutMessage
            {
                AccountId = entry.GetSenderAvatarId(),
                StreamId = entry.GetId(),
                HomeJSON = entry.GetSnapshotHomeJSON(),
                MapId = entry.IsWarLayout() ? 1 : 0,
                BattleModifier = entry.GetBattleModifierData()
            }, 9);
        }

        internal void Accept(AcceptChallengeMessage message) => this.Accept(EntryId(message));

        internal void Accept(UseChallengeCodeMessage message) => this.Accept(EntryId(message));

        internal void AcceptCode(LogicLong clan, LogicLong entry)
        {
            if (clan != null && LogicLong.Equals(this.m_session.Alliance?.Id, clan))
                this.Accept(entry);
            else
                this.m_session.SendPiranhaMessage(new RespondToChallengeErrorMessage(), 1);
        }

        private void Accept(LogicLong id)
        {
            var entry = this.FindEntry(id);
            var builderBase = entry as BuilderBaseChallengeStreamEntry;
            var challenge = entry as ChallengeStreamEntry;
            if ((builderBase == null && challenge == null) || this.m_session.GetSocket(9) is not { } game ||
                !ChallengeReservations.TryReserve(this.m_session.Alliance, entry, this.m_session.AccountId, game.ServerId, out var replayId))
            {
                if (challenge == null)
                {
                    var failure = new Village2AttackAvatarFailedMessage();
                    failure.SetFailureCode(1);
                    this.m_session.SendPiranhaMessage(failure, 1);
                }
                if (builderBase == null)
                    this.m_session.SendPiranhaMessage(new RespondToChallengeErrorMessage(), 1);
                return;
            }

            // The posted layout determines the challenge type.
            var start = new ChangeGameStateMessage
            {
                StateType = builderBase != null ? GameStateType.BUILDER_BASE_ATTACK : GameStateType.CHALLENGE_ATTACK,
                ChallengeAllianceId = this.m_session.Alliance.Id,
                ChallengeStreamId = id,
                ChallengeLiveReplayId = replayId,
                ChallengeHomeId = entry.GetHomeId(),
                ChallengeHomeJSON = challenge != null ? challenge.GetSnapshotHomeJSON() : StreamManager.GetChallengeSnapshot(id)
            };
            if (challenge != null)
            {
                start.ChallengeMapId = challenge.IsWarLayout() ? 1 : 0;
                start.ChallengeModifier = (LogicBattleModifierData)challenge.GetBattleModifierData();
            }
            this.m_session.SendMessage(start, 9);
            this.m_session.Alliance.UpdateStreamEntry(entry);
        }

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_streamEntryId")]
        private static extern ref LogicLong EntryId(BuilderBaseBattleStartSpectateMessage message);

        internal void Watch(BuilderBaseBattleStartSpectateMessage message)
        {
            this.Watch(this.FindEntry(EntryId(message)) is BuilderBaseChallengeStreamEntry entry && entry.GetClosed()
                ? ChallengeReservations.Attempt(entry) : null);
        }

        internal void Watch(StartFriendlySpectateMessage message)
        {
            this.Watch(this.Find(EntryId(message) ?? this.m_scoutedEntryId)?.GetLiveReplayId());
        }

        internal void Watch(StartFriendlyChallengeSpectateMessage message)
        {
            var entry = this.Find(message.GetChallengeId());
            this.Watch(entry != null && (message.GetHomeId() == null || LogicLong.Equals(entry.GetHomeId(), message.GetHomeId()))
                ? entry.GetLiveReplayId() : null);
        }

        internal void Watch(AllianceStartMemberLiveSpectateMessage message)
        {
            LogicLong member = AvatarId(message);
            Alliance clan = this.m_session.Alliance;
            if (clan == null || !clan.Members.ContainsKey(member) || !clan.Members.ContainsKey(this.m_session.AccountId))
            {
                this.Watch((LogicLong)null);
                return;
            }

            ServerRequestManager.Create(new AvatarRequestMessage { AccountId = member }, ServerManager.GetDocumentSocket(9, member),
                onComplete: args =>
                {
                    if (this.m_session.IsDestructed())
                        return;
                    this.Watch(args.ErrorCode == ServerRequestError.Success && args.ResponseMessage is AvatarResponseMessage { Success: true } result &&
                               clan.Members.ContainsKey(member) && clan.Members.ContainsKey(this.m_session.AccountId) &&
                               LogicLong.Equals(result.LogicClientAvatar.GetAllianceId(), clan.Id) ? result.LiveReplayId : null);
                });
        }

        private void Watch(LogicLong liveReplayId)
        {
            if (liveReplayId != null)
            {
                this.m_session.SendMessage(new GameSpectateLiveReplayMessage { LiveReplayId = liveReplayId }, 9);
                return;
            }

            var failed = new LiveReplayFailedMessage();
            failed.SetReason(LiveReplayFailedMessage.Reason.NO_DATA_FOUND);
            this.m_session.SendPiranhaMessage(failed, 1);
        }
    }
}
