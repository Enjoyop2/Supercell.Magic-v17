namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class AllianceCollectionLeaderboardEntry
    {
        private string m_name;
        private int m_value24;
        private int m_value40;
        private int m_value44;
        private LogicLong m_avatarId;
        private int m_value32;
        private int m_value28;
        private int m_value36;

        public void Decode(ByteStream stream)
        {
            this.m_name = stream.ReadString(2048);
            this.m_value24 = stream.ReadVInt();
            this.m_value40 = stream.ReadVInt();
            this.m_value44 = stream.ReadVInt();
            this.m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value32 = stream.ReadVInt();
            this.m_value28 = stream.ReadVInt();
            this.m_value36 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteString(this.m_name);
            encoder.WriteVInt(this.m_value24);
            encoder.WriteVInt(this.m_value40);
            encoder.WriteVInt(this.m_value44);
            encoder.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                encoder.WriteLong(this.m_avatarId);
            encoder.WriteVInt(this.m_value32);
            encoder.WriteVInt(this.m_value28);
            encoder.WriteVInt(this.m_value36);
        }

        public string GetName() => this.m_name;
        public void SetName(string value) => this.m_name = value;
        public int GetValue24() => this.m_value24;
        public void SetValue24(int value) => this.m_value24 = value;
        public int GetValue40() => this.m_value40;
        public void SetValue40(int value) => this.m_value40 = value;
        public int GetValue44() => this.m_value44;
        public void SetValue44(int value) => this.m_value44 = value;
        public LogicLong GetAvatarId() => this.m_avatarId;
        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;
        public int GetValue32() => this.m_value32;
        public void SetValue32(int value) => this.m_value32 = value;
        public int GetValue28() => this.m_value28;
        public void SetValue28(int value) => this.m_value28 = value;
        public int GetValue36() => this.m_value36;
        public void SetValue36(int value) => this.m_value36 = value;
    }
}
