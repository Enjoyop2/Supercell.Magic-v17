namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 CapitalRaidAttackReplayEntry (0x100d4594c / 0x100d45a28).</summary>
    public sealed class CapitalRaidAttackReplayEntry
    {
        private LogicLong m_raidId;
        private LogicLong m_replayId;
        private int m_value40;
        private LogicLong m_streamId;
        private int m_value32;
        private int m_value36;

        public LogicLong GetRaidId() => this.m_raidId;

        public void SetRaidId(LogicLong value) => this.m_raidId = value;

        public LogicLong GetReplayId() => this.m_replayId;

        public void SetReplayId(LogicLong value) => this.m_replayId = value;

        public int GetValue40() => this.m_value40;

        public void SetValue40(int value) => this.m_value40 = value;

        public LogicLong GetStreamId() => this.m_streamId;

        public void SetStreamId(LogicLong value) => this.m_streamId = value;

        public int GetValue32() => this.m_value32;

        public void SetValue32(int value) => this.m_value32 = value;

        public int GetValue36() => this.m_value36;

        public void SetValue36(int value) => this.m_value36 = value;

        public void Decode(ByteStream stream)
        {
            this.m_raidId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_replayId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value40 = stream.ReadVInt();
            this.m_streamId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value32 = stream.ReadVInt();
            this.m_value36 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_raidId != null);
            if (this.m_raidId != null)
                encoder.WriteLong(this.m_raidId);
            encoder.WriteBoolean(this.m_replayId != null);
            if (this.m_replayId != null)
                encoder.WriteLong(this.m_replayId);
            encoder.WriteVInt(this.m_value40);
            encoder.WriteBoolean(this.m_streamId != null);
            if (this.m_streamId != null)
                encoder.WriteLong(this.m_streamId);
            encoder.WriteVInt(this.m_value32);
            encoder.WriteVInt(this.m_value36);
        }
    }
}
