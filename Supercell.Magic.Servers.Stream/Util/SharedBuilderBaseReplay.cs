namespace Supercell.Magic.Servers.Stream.Util
{
    using System.Runtime.CompilerServices;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Titan.Math;

    internal static class SharedBuilderBaseReplay
    {
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_replayShardId")]
        private static extern ref int ReplayShardId(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_replayId")]
        private static extern ref LogicLong ReplayId(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_battleLogJSON")]
        private static extern ref string BattleLog(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_majorVersion")]
        private static extern ref int MajorVersion(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_minorVersion")]
        private static extern ref int MinorVersion(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_contentVersion")]
        private static extern ref int ContentVersion(BuilderBaseBattleReportStreamEntry report);

        internal static BuilderBaseReplayStreamEntry Create(BuilderBaseBattleReportStreamEntry report, AllianceMemberEntry member, string message)
        {
            var entry = new BuilderBaseReplayStreamEntry();
            AllianceStreamEntryUtil.SetSenderInfo(entry, member);
            entry.SetAttacker(report.GetStreamEntryType() == AvatarStreamEntryType.BUILDER_BASE_ATTACKER_BATTLE_REPORT);
            entry.SetReplaySenderName(report.GetSenderName());
            entry.SetMessage(message ?? string.Empty);
            entry.SetBattleLogJSON(BattleLog(report));
            entry.SetVersion(MajorVersion(report), MinorVersion(report), ContentVersion(report));
            entry.SetReplayShardId(ReplayShardId(report));
            entry.SetReplayId(ReplayId(report));
            return entry;
        }
    }
}
