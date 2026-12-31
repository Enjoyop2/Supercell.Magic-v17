namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceWarVisitFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21389;

        private int m_failureCode;
        private LogicLong m_defenderId;

        public AllianceWarVisitFailedMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_failureCode = this.m_stream.ReadInt();
            if (this.m_stream.ReadBoolean())
                this.m_defenderId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_failureCode);
            this.m_stream.WriteBoolean(this.m_defenderId != null);

            if (this.m_defenderId != null)
            {
                this.m_stream.WriteLong(this.m_defenderId);
            }
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;

        public override void Destruct()
        {
            base.Destruct();

            this.m_failureCode = 0;
            this.m_defenderId = null;
        }

        public int GetFailureCode() => this.m_failureCode;

        public void SetFailureCode(int value) => this.m_failureCode = value;

        public LogicLong GetDefenderId() => this.m_defenderId;

        public void SetDefenderId(LogicLong value) => this.m_defenderId = value;
    }
}
