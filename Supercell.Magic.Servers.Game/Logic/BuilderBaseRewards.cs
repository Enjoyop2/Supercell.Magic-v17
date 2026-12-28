namespace Supercell.Magic.Servers.Game.Logic
{
    using Supercell.Magic.Logic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public static class BuilderBaseRewards
    {
        public static int TrophyGain(int builderHallLevel, int stars, int destruction)
        {
            // BattleEndScreen::initializeVillage2 (0x10036D9D8) uses the attacker's Builder Hall.
            return LogicGamePlayUtil.GetBuilderBaseTrophyGain(builderHallLevel, stars, destruction);
        }

        public static int TrophyLoss(int defenderTrophies, int gain)
        {
            // Game owns the loss calculation. Apply the defender's pre-battle league percentage.
            int multiplier = LogicGamePlayUtil.GetLeagueVillage2(defenderTrophies).GetTrophyLoseMultiplier();
            return LogicMath.Min(defenderTrophies, gain * multiplier / 100);
        }

        public static int AttackGold(int attackerTrophies, int stars)
        {
            return LogicGamePlayUtil.GetBuilderBaseAttackRewardGold(attackerTrophies, stars);
        }

        public static int DefenseElixir(int defenderTrophies, int stars)
        {
            return LogicGamePlayUtil.GetLeagueVillage2(defenderTrophies).GetDefenceElixirReward(stars);
        }

        // The native commands only expose their payload through Decode. GameAvatar assigns the id when queued.
        public static LogicBuilderBaseScoreChangedCommand Score(int newScore)
        {
            ByteStream stream = new ByteStream(16);
            new LogicServerCommand().Encode(stream);
            stream.WriteInt(newScore);
            stream.ResetOffset();
            LogicBuilderBaseScoreChangedCommand command = new LogicBuilderBaseScoreChangedCommand();
            command.Decode(stream);
            return command;
        }

        public static LogicBuilderBaseDefenseLootAwardedCommand DefenseLoot(LogicLong rewardId, int elixir)
        {
            ByteStream stream = new ByteStream(24);
            new LogicServerCommand().Encode(stream);
            stream.WriteVInt(elixir);
            stream.WriteLong(rewardId);
            stream.ResetOffset();
            LogicBuilderBaseDefenseLootAwardedCommand command = new LogicBuilderBaseDefenseLootAwardedCommand();
            command.Decode(stream);
            return command;
        }

        /// <summary>Deliver directly in the attacker's loaded home, where the resource caps and star bonus are available.</summary>
        public static LogicBuilderBaseAttackLootDeliveryEntry AttackLoot(int previousTrophies, int stars)
        {
            ByteStream stream = new ByteStream(24);
            stream.WriteVInt(6); // Source of delivery type 8 (0x100774450).
            stream.WriteLongLong(0);
            stream.WriteBoolean(false);
            stream.WriteVInt(stars);
            stream.WriteVInt(previousTrophies);
            stream.ResetOffset();
            LogicBuilderBaseAttackLootDeliveryEntry entry = new LogicBuilderBaseAttackLootDeliveryEntry();
            entry.Decode(stream);
            return entry;
        }

        public static BuilderBaseBattleReportStreamEntry Report(bool defense, LogicClientAvatar opponent, int trophyDelta, int reward, string battleLog)
        {
            ByteStream stream = new ByteStream(256);
            stream.WriteLong(new LogicLong()); // Stream assigns the entry id.
            stream.WriteBoolean(true);
            stream.WriteLong(opponent.GetId());
            stream.WriteString(opponent.GetName());
            stream.WriteInt(opponent.GetExpLevel());
            stream.WriteInt(opponent.GetLeagueType());
            stream.WriteInt(0);
            stream.WriteBoolean(false);
            stream.WriteBoolean(true);

            // BuilderBaseBattleReportStreamEntry::encode (0x100D13514). The client reads the
            // opponent, trophy delta and currency in 0x10031C2CC, and the finished log in 0x10031BC24.
            stream.WriteVInt(-1);
            stream.WriteString(null);
            stream.WriteVInt(1); // Ended.
            stream.WriteBoolean(opponent.GetAllianceId() != null);
            if (opponent.GetAllianceId() != null)
                stream.WriteLong(opponent.GetAllianceId());

            stream.WriteVInt(ResourceManager.GetContentVersion());
            stream.WriteString(opponent.GetAllianceName() ?? string.Empty);
            stream.WriteVInt(trophyDelta);
            stream.WriteBoolean(opponent.GetCurrentHomeId() != null);
            if (opponent.GetCurrentHomeId() != null)
                stream.WriteLong(opponent.GetCurrentHomeId());

            stream.WriteString(battleLog);
            stream.WriteVInt(opponent.GetAllianceBadgeInfo());
            stream.WriteVInt(LogicVersion.MINOR_VERSION);
            stream.WriteVInt(reward);
            stream.WriteVInt(LogicVersion.MAJOR_VERSION);
            stream.WriteBoolean(false); // No replay id.
            stream.WriteVInt(opponent.GetBuilderBaseTrophies());
            stream.ResetOffset();

            BuilderBaseBattleReportStreamEntry entry = new BuilderBaseBattleReportStreamEntry(defense
                ? AvatarStreamEntryType.BUILDER_BASE_DEFENDER_BATTLE_REPORT
                : AvatarStreamEntryType.BUILDER_BASE_ATTACKER_BATTLE_REPORT);
            entry.Decode(stream);
            return entry;
        }
    }
}
