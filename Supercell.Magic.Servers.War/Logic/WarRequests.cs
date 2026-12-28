namespace Supercell.Magic.Servers.War.Logic
{
    using System;
    using System.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public static class WarRequests
    {
        public static PiranhaMessage Handle(WarStore wars, AllianceDocument clan, long avatarId, PiranhaMessage message, int now)
        {
            if (message is AskForAllianceWarHistoryMessage history)
                return History(wars, avatarId, history.GetAllianceId(), now);

            if (clan == null || !clan.Members.TryGetValue(avatarId, out AllianceMemberEntry member))
                return null;

            bool leader = member.GetRole() is LogicAvatarAllianceRole.LEADER or LogicAvatarAllianceRole.CO_LEADER;
            switch (message)
            {
                case WarLeagueSelectActiveWarMessage select:
                    var selected = wars.SelectWar(clan.Id, avatarId, select.GetTargetWarId());
                    return selected == null ? null : WarMap.Data(selected, clan.Id, now);
                case AskForAllianceWarDataMessage data:
                    return Map(wars, clan, avatarId, data, now);
                case AllianceWarLockWarParticipantsMessage:
                case AllianceWarSetWarParticipantsMessage:
                    return Participants(wars, clan, avatarId, leader, message, now);
                case AllianceWarRemoveDonationMessage own:
                    if (wars.Preparation(clan.Id) is WarDocument war)
                        wars.RemoveDonation(war.Id, clan.Id, avatarId, own.GetAllianceWarUnitCharacterData(), own.GetAllianceWarUnitLevel(), now);
                    break;
                case AllianceWarRemoveOthersDonationMessage other when leader && other.GetTargetPlayerId() != null:
                    if (wars.Preparation(clan.Id) is WarDocument current)
                        wars.RemoveDonation(current.Id, clan.Id, other.GetTargetPlayerId(), other.GetAllianceWarUnitCharacterData(), other.GetAllianceWarUnitLevel(), now);
                    break;
                case DonateAllianceWarUnitMessage donation when donation.GetAvatarId() != null:
                    long target = donation.GetAvatarId();
                    if (target != avatarId && donation.GetAllianceWarUnitCharacterData() != null &&
                        wars.Preparation(clan.Id) is WarDocument active && active.InPreparation(now) && active.Member(target)?.ClanId == (long)clan.Id)
                        WarCoordinator.RequestDonation(clan, avatarId, target, donation.GetAllianceWarUnitCharacterData(), donation.GetQuickDonate());
                    break;
            }
            return null;
        }

        private static AllianceWarHistoryMessage History(WarStore wars, long avatarId, LogicLong target, int now)
        {
            // The proxy authenticates the account, and the target clan owns the membership list.
            // A player reading a public log need not have any Stream session.
            bool own = false;
            var entries = new LogicArrayList<AllianceWarResultEntry>();
            if (target != null && ServerWar.GetClan(target) is AllianceDocument clan)
            {
                own = clan.Members.ContainsKey(avatarId);
                if (own || clan.Header.GetPublishWarLog())
                {
                    foreach (WarDocument war in wars.History(target))
                        entries.Add(WarMap.Result(war, target, now));
                }
            }

            var history = new AllianceWarHistoryMessage();
            history.SetOwnAlliance(own);
            history.SetAllianceId(target ?? new LogicLong());
            history.SetAllianceWarHistoryList(entries);
            return history;
        }

        private static PiranhaMessage Map(WarStore wars, AllianceDocument clan, long avatarId, AskForAllianceWarDataMessage request, int now)
        {
            LogicLong target = request.GetAllianceId();
            var failure = new AllianceWarDataFailedMessage();
            failure.SetReason(1);
            // AllianceScreen (0x10008f56c) exposes a public log but gates the map on membership.
            // AllianceWarManager::showWarDetails (0x10014dc64) sends the player's own clan ID.
            if (!LogicLong.Equals(clan.Id, target) || request.GetWarId() == null)
                return failure;

            long requested = request.GetWarId();
            WarDocument war = wars.View(target, avatarId);
            if (requested != 0 && war?.Id != requested)
                war = wars.SelectWar(target, avatarId, requested) ?? wars.History(target).Find(w => w.Id == requested);

            if (war == null)
            {
                failure.SetReason(0);
                return failure;
            }

            return WarMap.Data(war, target, now);
        }

        private static AllianceWarParticipantsResultsMessage Participants(WarStore wars, AllianceDocument clan, long avatarId, bool leader,
                                                                         PiranhaMessage message, int now)
        {
            // AllianceWarManager::receiveMessage (0x10014d210) distinguishes editor contention (3)
            // from general rejection and reads the selected avatar IDs only on success (0).
            var result = new AllianceWarParticipantsResultsMessage();
            result.SetResult(1);
            if (!leader || (wars.Preparation(clan.Id) ?? wars.Find(clan.Id)) is not WarDocument war)
                return result;

            WarTeam team = war.Teams.First(t => t.ClanId == (long)clan.Id);
            if (team.EditingUntil > now && team.EditorId != avatarId)
            {
                result.SetResult(3);
                return result;
            }

            if (message is AllianceWarSetWarParticipantsMessage change)
            {
                LogicArrayList<LogicLong> selected = change.GetParticipantList();
                if (team.EditorId != avatarId || team.EditingUntil <= now || selected?.Size() != team.Members.Count)
                    return result;

                long[] ids = new long[selected.Size()];
                for (int i = 0; i < ids.Length; i++)
                    ids[i] = selected[i];

                team = WarRoster.Create(clan, ids, Array.Empty<long>(), war.Friendly);
                if (team == null || !wars.SetParticipants(war.Id, team, now, avatarId))
                    return result;
            }
            else if (!wars.Lock(war.Id, clan.Id, now, avatarId))
                return result;

            result.SetResult(0);
            foreach (WarParticipant participant in team.Members)
                result.GetValue152().Add(participant.AvatarId);

            return result;
        }
    }
}
