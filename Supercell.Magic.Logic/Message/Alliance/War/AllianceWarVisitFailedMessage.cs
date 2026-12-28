namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100cd3398 / 0x100cd33f0.</summary>
    public sealed class AllianceWarVisitFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21389;

        private int m_failureCode;
        private LogicLong m_value152;

        public AllianceWarVisitFailedMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_failureCode = this.m_stream.ReadInt();
            this.m_value152 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_failureCode);
            this.m_stream.WriteBoolean(this.m_value152 != null);

            if (this.m_value152 != null)
            {
                this.m_stream.WriteLong(this.m_value152);
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;

        public override void Destruct()
        {
            base.Destruct();

            this.m_failureCode = 0;
            this.m_value152 = null;
        }

        public int GetFailureCode() => this.m_failureCode;

        public void SetFailureCode(int value) => this.m_failureCode = value;

        public LogicLong GetValue152() => this.m_value152;

        public void SetValue152(LogicLong value) => this.m_value152 = value;
    }
}
