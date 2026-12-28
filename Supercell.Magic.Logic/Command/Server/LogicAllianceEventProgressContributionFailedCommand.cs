namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The server did not take a contribution to the event of the clan and gives it back.</summary>
    public sealed class LogicAllianceEventProgressContributionFailedCommand : LogicServerCommand
    {
        private long m_contribution;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_contribution = stream.ReadVLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVLong(this.m_contribution);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_EVENT_PROGRESS_CONTRIBUTION_FAILED;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicAllianceEventProgressContributionFailedCommand::execute (0x100976D34)
            if (level == null)
            {
                return -1;
            }

            if (level.GetState() != 1)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -3;
            }

            if (LogicClanProgressEventUtil.GetPlayerActiveContributionEvent(level, playerAvatar, level.GetGameMode().GetCurrentTime()) == null)
            {
                return -5;
            }

            LogicResourceData clanEventResourceData = LogicDataTables.GetClanEventResourceData();

            if (clanEventResourceData == null)
            {
                return -4;
            }

            playerAvatar.CommodityCountChangeHelper(0, clanEventResourceData, (int) this.m_contribution);
            level.GetGameListener()?.ClanProgressEventContributionFailed();
            return 0;
        }
    }
}
