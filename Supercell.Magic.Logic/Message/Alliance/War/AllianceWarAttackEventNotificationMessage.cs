namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceWarAttackEventNotificationMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21000;

        private LogicLong m_value144;
        private long m_value152;
        private int m_value160;

        public AllianceWarAttackEventNotificationMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_value144 = this.m_stream.ReadLong();
            this.m_value152 = this.m_stream.ReadLongLong();
            this.m_value160 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_value144);
            this.m_stream.WriteLongLong(this.m_value152);
            this.m_stream.WriteInt(this.m_value160);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_value144 = null;
            this.m_value152 = 0;
            this.m_value160 = 0;
        }

        public LogicLong GetValue144() => this.m_value144;

        public void SetValue144(LogicLong value) => this.m_value144 = value;

        public long GetValue152() => this.m_value152;

        public void SetValue152(long value) => this.m_value152 = value;

        public int GetValue160() => this.m_value160;

        public void SetValue160(int value) => this.m_value160 = value;
    }
}
