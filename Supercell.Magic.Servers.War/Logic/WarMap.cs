namespace Supercell.Magic.Servers.War.Logic
{
    using System;
    using System.Linq;
    using Supercell.Magic.Logic;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Message.Alliance.War.Event;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.War;
    using Supercell.Magic.Titan.Util;

    public static class WarMap
    {
        public static AllianceWarDataMessage Data(WarDocument war, long clanId, int now)
        {
            WarTeam own = war.Teams.FirstOrDefault(t => t.ClanId == clanId);
            if (own == null)
                return null;

            AllianceWarDataMessage message = new AllianceWarDataMessage();
            message.SetAllianceWarHeaderData(Header(war, clanId));
            message.SetStateChangeTime(war.Phase == WarPhase.Preparation ? war.BattleTime : war.EndTime);
            message.SetAmountOfAttacks(war.AttacksPerMember);
            message.SetOwnAllianceWarEntry(Team(war, own, clanId, now));
            WarTeam opponent = war.Teams.FirstOrDefault(t => t.ClanId != clanId);
            if (opponent != null)
                message.SetOpponentAllianceWarEntry(Team(war, opponent, clanId, now));

            LogicArrayList<WarStreamEntry> reports = new LogicArrayList<WarStreamEntry>();
            foreach (WarAttack attack in war.Attacks.Where(a => a.Finished))
                reports.Add(Report(war, attack));

            message.SetWarStreamEntries(reports);
            message.SetBattleModifierData(LogicDataTables.GetDataById(war.ModifierId, LogicDataType.BATTLE_MODIFIER));
            return message;
        }

        public static AllianceWarHeaderData Header(WarDocument war, long clanId)
        {
            AllianceWarHeaderData header = new AllianceWarHeaderData();
            header.SetAllianceWarStateId(war.Id);
            header.SetAllianceWarId(war.Id);
            header.SetAllianceWarState((int)war.Phase);
            header.SetAllianceWarType(war.LeagueId != 0 ? 2 : war.Friendly ? 1 : 0);
            WarTeam opponent = war.Teams.FirstOrDefault(t => t.ClanId != clanId);
            if (opponent != null)
                header.SetEnemyAllianceId(opponent.ClanId);
            return header;
        }

        internal static AllianceWarHeaderEntry TeamHeader(WarTeam team)
        {
            var header = new AllianceWarHeaderEntry();
            header.SetAllianceId(team.ClanId);
            header.SetAllianceName(team.Name ?? string.Empty);
            header.SetAllianceBadgeInfo(team.Badge);
            header.SetAllianceExpLevel(team.Level);
            return header;
        }

        public static AllianceWarEntry Team(WarDocument war, WarTeam team, long viewerClanId, int now)
        {
            var members = new LogicArrayList<AllianceWarMemberEntry>(team.Members.Count);
            foreach (WarParticipant member in team.Members)
                members.Add(Member(war, member, viewerClanId, now));

            LogicGlobals globals = LogicDataTables.GetGlobals();
            AllianceWarEntry entry = new AllianceWarEntry();
            entry.SetAllianceWarHeaderEntry(TeamHeader(team));
            entry.SetAllianceWarMemberList(members);
            entry.SetAllianceExpAvailable(!war.Friendly && globals.GetWarExpAvailable());
            entry.SetValue1(team.Locked && team.EditingUntil > now);
            entry.SetAllianceAttackWinExpMultiplier(globals.GetAllianceWarAttackWinExpMultiplier());
            entry.SetAllianceExpBonusStarsSmall(globals.GetAllianceWarStarsBonusExp()[0]);
            entry.SetAllianceExpBonusStarsLarge(globals.GetAllianceWarStarsBonusExp()[1]);
            entry.SetAllianceExpBonusWarWin(globals.GetAllianceWarWinBonusExp());
            entry.SetAllianceExpBonusPercentSmall(globals.GetAllianceWarStarsBonusPercent()[0]);
            entry.SetAllianceExpBonusPercentLarge(globals.GetAllianceWarStarsBonusPercent()[1]);

            // WarMapEndWarSubscreen (0x100163fb0) reads resource and ore multipliers for win/draw/loss.
            int multiplier = war.Friendly ? 0 : 1;
            entry.SetValue28(war.Multipliers?[0] ?? multiplier);
            entry.SetValue32(war.Multipliers?[1] ?? multiplier);
            entry.SetValue36(war.Multipliers?[2] ?? multiplier);
            entry.SetValue40(war.Multipliers?[3] ?? multiplier);
            entry.SetValue44(war.Multipliers?[4] ?? multiplier);
            entry.SetValue48(war.Multipliers?[5] ?? multiplier);
            return entry;
        }

        public static AllianceWarMemberEntry Member(WarDocument war, WarParticipant member, long viewerClanId, int now)
        {
            bool own = member.ClanId == viewerClanId;
            bool markedByViewer = !own && war.Teams.Any(t => t.ClanId == viewerClanId);
            WarTeam team = war.Teams.First(t => t.ClanId == member.ClanId);

            WarAttack best = war.BestAttack(member.AvatarId);
            WarAttack live = war.Attacks.FirstOrDefault(a => a.DefenderId == member.AvatarId && !a.Finished);

            AllianceWarMemberEntry entry = new AllianceWarMemberEntry();
            entry.SetAllianceId(member.ClanId);
            entry.SetAvatarId(member.AvatarId);
            entry.SetHomeId(member.AvatarId);
            entry.SetName(member.Name ?? string.Empty);
            entry.SetStars(best?.Stars ?? 0);
            entry.SetDestructionPercentage(best?.Destruction ?? 0);
            entry.SetDuration(best?.Duration ?? 0);
            entry.SetNumberOfAttacks(war.Attacks.Count(a => a.AttackerId == member.AvatarId));
            entry.SetNumberOfDefences(war.Attacks.Count(a => a.DefenderId == member.AvatarId && a.Finished));

            if (!war.Friendly)
            {
                if (own)
                {
                    WarReward awarded = Awarded(war, member.AvatarId);
                    entry.SetAwardedGold(awarded.Gold);
                    entry.SetAwardedElixir(awarded.Elixir);
                    entry.SetAwardedDarkElixir(awarded.DarkElixir);
                    entry.SetValue144(awarded.CommonOre);
                    entry.SetValue148(awarded.RareOre);
                    entry.SetValue152(awarded.EpicOre);
                }

                WarReward prize = WarReward.Prize(member.TownHallLevel);
                entry.SetLootGold(prize.Gold);
                entry.SetLootElixir(prize.Elixir);
                entry.SetLootDarkElixir(prize.DarkElixir);
                entry.SetValue168(prize.CommonOre);
                entry.SetValue172(prize.RareOre);
                entry.SetValue176(prize.EpicOre);
                entry.SetClanExpReward(LogicDataTables.GetTownHallLevel(member.TownHallLevel).GetWarPrizeAllianceExpCap());
            }

            entry.SetAttackStrength(member.Strength);
            entry.SetDefenseStrength(member.Strength);
            entry.SetState(1); // Participating (AllianceScreen::setAllianceData, 0x100086a00)
            entry.SetTownHallLevel(member.TownHallLevel);
            entry.SetMapPosition(team.Members.IndexOf(member));
            entry.SetUnderAttack(live != null);
            if (live != null)
            {
                WarParticipant attacker = war.Member(live.AttackerId);
                entry.SetAttackerName(attacker.Name ?? string.Empty);
                entry.SetAttackerMapPosition(war.Teams.First(t => t.ClanId == attacker.ClanId).Members.IndexOf(attacker));
                entry.SetUnderAttackStars(live.Stars);
                entry.SetValue216(live.Destruction);
                entry.SetUnderAttackDurationSeconds(live.RevealTime == 0 ? -1 : Math.Max(0, now - live.RevealTime));
            }

            entry.SetWarId(war.Id);
            if (!string.IsNullOrEmpty(member.Snapshot))
                entry.SetSnapshotId(member.AvatarId);
            if (best != null)
                entry.SetBestAttackWarStreamId(best.LiveReplayId);

            entry.SetCastleLevel(member.CastleLevel);
            entry.SetCastleTotalCapacity(member.CastleCapacity);
            if (markedByViewer)
            {
                foreach (long caller in member.Calls)
                    entry.AddCalledForAvatar(caller);

                if (member.EditorId != 0)
                {
                    entry.SetLastNotesEditorAvatar(member.EditorId);
                    entry.SetNotes(member.Notes ?? string.Empty);
                }
            }

            if (own)
                foreach (WarDonation donation in member.Donations)
                    entry.AddDonation(donation.DonorId, (LogicCharacterData)LogicDataTables.GetDataById(donation.UnitId), donation.Level);

            return entry;
        }

        // The client applies win/draw/loss and clan multipliers itself (0x10017380c, 0x100163fb0).
        // The final, adjusted reward delivered to the player must not be used for the map.
        private static WarReward Awarded(WarDocument war, long avatarId)
        {
            WarReward awarded = new WarReward();
            foreach (WarAttack attack in war.Attacks.Where(a => a.AttackerId == avatarId && a.Finished && a.Stars > 0))
            {
                WarReward prize = WarReward.Prize(war.Member(attack.DefenderId).TownHallLevel);
                awarded.Gold += prize.Gold;
                awarded.Elixir += prize.Elixir;
                awarded.DarkElixir += prize.DarkElixir;
                awarded.CommonOre += prize.CommonOre;
                awarded.RareOre += prize.RareOre;
                awarded.EpicOre += prize.EpicOre;
            }
            return awarded;
        }

        public static BattleReportWarStreamEntry Report(WarDocument war, WarAttack attack)
        {
            WarParticipant attacker = war.Member(attack.AttackerId);
            WarParticipant defender = war.Member(attack.DefenderId);

            BattleReportWarStreamEntry report = new BattleReportWarStreamEntry();
            report.SetId(attack.LiveReplayId);
            report.SetTimeUntilWarEndSeconds(Math.Max(0, war.EndTime - attack.StartTime - attack.Duration));
            report.SetAttackerAllianceId(attacker.ClanId);
            report.SetAttackerAvatarId(attacker.AvatarId);
            report.SetDefenderAllianceId(defender.ClanId);
            report.SetDefenderAvatarId(defender.AvatarId);
            report.SetValue56(attacker.Name ?? string.Empty);
            report.SetDefenderName(defender.Name ?? string.Empty);
            report.SetStars(attack.Stars);
            report.SetNewStars(attack.NewStars);
            report.SetDestructionPercentage(attack.Destruction);
            report.SetDuration(attack.Duration);
            report.SetMajorVersion(LogicVersion.MAJOR_VERSION);
            report.SetMinorVersion(LogicVersion.MINOR_VERSION);
            report.SetContentVersion(ResourceManager.GetContentVersion());
            if (attack.ReplayId != 0)
                report.SetReplayId(attack.ReplayId);

            return report;
        }

        public static AllianceWarResultEntry Result(WarDocument war, long clanId, int now)
        {
            WarTeam own = war.Teams.First(t => t.ClanId == clanId);
            WarTeam opponent = war.Teams.First(t => t.ClanId != clanId);
            var offense = war.Score(own.ClanId);
            var defense = war.Score(opponent.ClanId);

            AllianceWarResultEntry result = new AllianceWarResultEntry();
            result.SetAllianceId(own.ClanId);
            result.SetAllianceName(own.Name ?? string.Empty);
            result.SetAllianceBadgeData(own.Badge);
            result.SetAllianceExpLevel(own.Level);
            result.SetWarType(war.LeagueId != 0 ? 2 : war.Friendly ? 1 : 0);
            result.SetAllianceEnemyId(opponent.ClanId);
            result.SetOpponentAllianceName(opponent.Name ?? string.Empty);
            result.SetOpponentAllianceBadgeData(opponent.Badge);
            result.SetOpponentAllianceExpLevel(opponent.Level);

            // AllianceScreen::setAllianceWarHistory divides the totals by team size.
            result.SetStarsAcquiredInTotal(offense.Stars);
            result.SetDefenceStarsAcquiredInTotal(defense.Stars);
            result.SetDestructionPointsAcquiredInTotal(offense.Destruction);
            result.SetDefenceDestructionPointsAcquiredInTotal(defense.Destruction);
            result.SetAllianceExpEarned(own.Experience);
            result.SetWarId(war.Id);
            result.SetTeamSize(own.Members.Count);
            result.SetResult(own.Result);
            result.SetAgeInSeconds(Math.Max(0, now - war.EndTime));
            result.SetValue80(0L); // Mandatory even for regular wars (0x100ccee10).
            return result;
        }
    }
}
