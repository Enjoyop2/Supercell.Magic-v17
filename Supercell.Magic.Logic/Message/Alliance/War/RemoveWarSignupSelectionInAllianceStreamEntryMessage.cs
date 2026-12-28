namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100ca3068 / 0x100ca30c0.</summary>
    public sealed class RemoveWarSignupSelectionInAllianceStreamEntryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17635;

        private LogicLong m_streamEntryId;

        public RemoveWarSignupSelectionInAllianceStreamEntryMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();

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

            this.m_streamEntryId = null;
        }

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;
    }
}
