namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidRequestLiveReplayMessage (0x100d350d8 / 0x100d35100).</summary>
    public sealed class CapitalRaidRequestLiveReplayMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17713;

        private LogicCapitalDistrictData m_value144;

        public CapitalRaidRequestLiveReplayMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 63;

        public LogicCapitalDistrictData GetValue144() => this.m_value144;

        public void SetValue144(LogicCapitalDistrictData value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value144);
        }
    }
}
