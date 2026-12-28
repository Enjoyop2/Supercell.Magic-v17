namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100cb1b30 / 0x100cb1b9c.</summary>
    public sealed class WarSignupViaAllianceStreamEntryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11614;

        private bool m_value152;
        private LogicLong m_streamEntryId;

        public WarSignupViaAllianceStreamEntryMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_value152 = this.m_stream.ReadBoolean();
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteBoolean(this.m_value152);
            this.m_stream.WriteBoolean(this.m_streamEntryId != null);

            if (this.m_streamEntryId != null)
            {
                this.m_stream.WriteLong(this.m_streamEntryId);
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_value152 = false;
            this.m_streamEntryId = null;
        }

        public bool GetValue152() => this.m_value152;

        public void SetValue152(bool value) => this.m_value152 = value;

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;
    }
}
