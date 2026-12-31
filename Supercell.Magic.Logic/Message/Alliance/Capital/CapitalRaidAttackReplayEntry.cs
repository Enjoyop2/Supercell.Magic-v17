namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class CapitalRaidAttackReplayEntry
    {
        private LogicLong m_raidId;
        private LogicLong m_replayId;
        private int m_contentVersion;
        private LogicLong m_streamId;
        private int m_majorVersion;
        private int m_minorVersion;

        public LogicLong GetRaidId() => this.m_raidId;

        public void SetRaidId(LogicLong value) => this.m_raidId = value;

        public LogicLong GetReplayId() => this.m_replayId;

        public void SetReplayId(LogicLong value) => this.m_replayId = value;

        public int GetContentVersion() => this.m_contentVersion;

        public void SetContentVersion(int value) => this.m_contentVersion = value;

        public LogicLong GetStreamId() => this.m_streamId;

        public void SetStreamId(LogicLong value) => this.m_streamId = value;

        public int GetMajorVersion() => this.m_majorVersion;

        public void SetMajorVersion(int value) => this.m_majorVersion = value;

        public int GetMinorVersion() => this.m_minorVersion;

        public void SetMinorVersion(int value) => this.m_minorVersion = value;

        public void Decode(ByteStream stream)
        {
            this.m_replayId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_majorVersion = stream.ReadVInt();
            this.m_contentVersion = stream.ReadVInt();
            this.m_minorVersion = stream.ReadVInt();
            this.m_streamId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_raidId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_replayId != null);
            if (this.m_replayId != null)
                encoder.WriteLong(this.m_replayId);
            encoder.WriteVInt(this.m_majorVersion);
            encoder.WriteVInt(this.m_contentVersion);
            encoder.WriteVInt(this.m_minorVersion);
            encoder.WriteBoolean(this.m_streamId != null);
            if (this.m_streamId != null)
                encoder.WriteLong(this.m_streamId);
            encoder.WriteBoolean(this.m_raidId != null);
            if (this.m_raidId != null)
                encoder.WriteLong(this.m_raidId);
        }
    }
}
