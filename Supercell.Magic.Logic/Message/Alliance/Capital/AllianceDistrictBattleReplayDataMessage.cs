namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 AllianceDistrictBattleReplayDataMessage (0x100c1e5fc / 0x100c1e688).</summary>
    public sealed class AllianceDistrictBattleReplayDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22018;

        private int m_value144;
        private byte[] m_compressedReplayDataJSON;
        private CapitalLoadingContext m_capitalContext;
        private LogicLong m_entryId;
        private LogicLong m_value176;

        public AllianceDistrictBattleReplayDataMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public byte[] GetCompressedReplayDataJSON() => this.m_compressedReplayDataJSON;

        public void SetCompressedReplayDataJSON(byte[] value)
        {
            this.m_compressedReplayDataJSON = value;
            this.m_value144 = value?.Length ?? -1;
        }

        public CapitalLoadingContext GetCapitalContext() => this.m_capitalContext;

        public void SetCapitalContext(CapitalLoadingContext value) => this.m_capitalContext = value;

        public LogicLong GetEntryId() => this.m_entryId;

        public void SetEntryId(LogicLong value) => this.m_entryId = value;

        public LogicLong GetValue176() => this.m_value176;

        public void SetValue176(LogicLong value) => this.m_value176 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadBytesLength();
            this.m_compressedReplayDataJSON = this.m_stream.ReadBytes(this.m_value144, 900000);
            this.m_capitalContext = new CapitalLoadingContext();
            this.m_capitalContext.Decode(this.m_stream);
            this.m_entryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_value176 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBytes(this.m_compressedReplayDataJSON, this.m_value144);
            this.m_capitalContext.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_entryId != null);
            if (this.m_entryId != null)
                this.m_stream.WriteLong(this.m_entryId);
            this.m_stream.WriteBoolean(this.m_value176 != null);
            if (this.m_value176 != null)
                this.m_stream.WriteLong(this.m_value176);
        }
    }
}
