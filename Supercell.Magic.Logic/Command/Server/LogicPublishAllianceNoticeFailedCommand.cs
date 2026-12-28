namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The server did not publish the notice of the clan and gives the gold back.</summary>
    public sealed class LogicPublishAllianceNoticeFailedCommand : LogicServerCommand
    {
        private int m_errorCode;
        private int m_goldCount;

        public int GetErrorCode() => this.m_errorCode;
        public void SetErrorCode(int value) => this.m_errorCode = value;

        public int GetGoldCount() => this.m_goldCount;
        public void SetGoldCount(int value) => this.m_goldCount = value;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_errorCode = stream.ReadVInt();
            this.m_goldCount = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_errorCode);
            encoder.WriteVInt(this.m_goldCount);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PUBLISH_ALLIANCE_NOTICE_FAILED;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicPublishAllianceNoticeFailedCommand::execute (0x10099CAA8)
            level.GetPlayerAvatar()?.CommodityCountChangeHelper(0, LogicDataTables.GetGoldData(), this.m_goldCount);
            level.GetGameListener().PublishAllianceNoticeFailed(this.m_errorCode);
            return 0;
        }
    }
}
