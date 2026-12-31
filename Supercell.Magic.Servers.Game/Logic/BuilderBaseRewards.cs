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
            return LogicGamePlayUtil.GetBuilderBaseTrophyGain(builderHallLevel, stars, destruction);
        }

        public static int TrophyLoss(int defenderTrophies, int gain)
        {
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

        public static LogicBuilderBaseAttackLootDeliveryEntry AttackLoot(int previousTrophies, int stars)
        {
            ByteStream stream = new ByteStream(24);
            stream.WriteVInt(6);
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
            BuilderBaseBattleReportStreamEntry entry = new BuilderBaseBattleReportStreamEntry(defense
                ? AvatarStreamEntryType.BUILDER_BASE_DEFENDER_BATTLE_REPORT
                : AvatarStreamEntryType.BUILDER_BASE_ATTACKER_BATTLE_REPORT);

            entry.SetSenderAvatarId(opponent.GetId());
            entry.SetSenderName(opponent.GetName());
            entry.SetSenderLevel(opponent.GetExpLevel());
            entry.SetSenderLeagueType(opponent.GetLeagueTier());
            entry.SetMajorVersion(LogicVersion.MAJOR_VERSION);
            entry.SetMinorVersion(LogicVersion.MINOR_VERSION);
            entry.SetContentVersion(ResourceManager.GetContentVersion());
            entry.SetBattleLogJSON(battleLog);
            entry.SetValue56(opponent.GetCurrentHomeId());
            entry.SetValue64(opponent.GetAllianceId());
            entry.SetValue72(opponent.GetAllianceName() ?? string.Empty);
            entry.SetValue80(opponent.GetAllianceBadgeInfo());
            entry.SetValue84(opponent.GetBuilderBaseTrophies());
            entry.SetValue88(reward);
            entry.SetValue92(trophyDelta);
            return entry;
        }
    }
}
