namespace Supercell.Magic.Servers.Stream.Util
{
    using System.Runtime.CompilerServices;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Titan.Math;

    /// <summary>The Builder Base battle that a member shows to the clan.</summary>
    internal static class SharedBuilderBaseReplay
    {
        // The report has no native getters for these.
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_replayShardId")]
        private static extern ref int ReplayShardId(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_replayId")]
        private static extern ref LogicLong ReplayId(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_value128")]
        private static extern ref string BattleLog(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_value112")]
        private static extern ref int MajorVersion(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_value116")]
        private static extern ref int MinorVersion(BuilderBaseBattleReportStreamEntry report);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_value120")]
        private static extern ref int ContentVersion(BuilderBaseBattleReportStreamEntry report);

        internal static BuilderBaseReplayStreamEntry Create(BuilderBaseBattleReportStreamEntry report, AllianceMemberEntry member, string message)
        {
            var entry = new BuilderBaseReplayStreamEntry();
            AllianceStreamEntryUtil.SetSenderInfo(entry, member);
            entry.SetValue112(report.GetStreamEntryType() == AvatarStreamEntryType.BUILDER_BASE_ATTACKER_BATTLE_REPORT);
            entry.SetValue120(report.GetSenderName());
            entry.SetValue136(message ?? string.Empty);
            entry.SetValue152(BattleLog(report));
            entry.SetVersion(MajorVersion(report), MinorVersion(report), ContentVersion(report));
            entry.SetReplayShardId(ReplayShardId(report));
            entry.SetReplayId(ReplayId(report));
            return entry;
        }
    }
}
