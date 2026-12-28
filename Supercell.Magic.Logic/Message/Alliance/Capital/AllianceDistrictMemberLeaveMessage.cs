namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 AllianceDistrictMemberLeaveMessage (0x100d56404 / 0x100d56434).</summary>
    public sealed class AllianceDistrictMemberLeaveMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20390;

        private LogicLong m_value144;

        public AllianceDistrictMemberLeaveMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

        public LogicLong GetValue144() => this.m_value144;

        public void SetValue144(LogicLong value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_value144);
        }
    }
}
