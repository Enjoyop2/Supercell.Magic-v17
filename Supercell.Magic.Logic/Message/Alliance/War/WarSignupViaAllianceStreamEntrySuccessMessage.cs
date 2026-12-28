namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100cb2b4c / 0x100cb2be4.</summary>
    public sealed class WarSignupViaAllianceStreamEntrySuccessMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22408;

        private LogicLong m_value152;
        private bool m_value160;
        private LogicLong m_value144;

        public WarSignupViaAllianceStreamEntrySuccessMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_value152 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_value160 = this.m_stream.ReadBoolean();
            this.m_value144 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteBoolean(this.m_value152 != null);

            if (this.m_value152 != null)
            {
                this.m_stream.WriteLong(this.m_value152);
            }

            this.m_stream.WriteBoolean(this.m_value160);
            this.m_stream.WriteBoolean(this.m_value144 != null);

            if (this.m_value144 != null)
            {
                this.m_stream.WriteLong(this.m_value144);
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_value152 = null;
            this.m_value160 = false;
            this.m_value144 = null;
        }

        public LogicLong GetValue152() => this.m_value152;

        public void SetValue152(LogicLong value) => this.m_value152 = value;

        public bool GetValue160() => this.m_value160;

        public void SetValue160(bool value) => this.m_value160 = value;

        public LogicLong GetValue144() => this.m_value144;

        public void SetValue144(LogicLong value) => this.m_value144 = value;
    }
}
