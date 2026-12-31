namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LegendLeagueBattleLogEntry
    {
        private int m_attackType;
        private long m_replayId;
        private int m_value36;
        private int m_value28;
        private LogicLong m_opponentId;
        private string m_value40 = string.Empty;
        private int m_startTime;
        private int m_score;
        private int m_value32;

        public int GetAttackType() => this.m_attackType;

        public void SetAttackType(int value) => this.m_attackType = value;

        public long GetReplayId() => this.m_replayId;

        public void SetReplayId(long value) => this.m_replayId = value;

        public int GetValue36() => this.m_value36;

        public void SetValue36(int value) => this.m_value36 = value;

        public int GetValue28() => this.m_value28;

        public void SetValue28(int value) => this.m_value28 = value;

        public LogicLong GetOpponentId() => this.m_opponentId;

        public void SetOpponentId(LogicLong value) => this.m_opponentId = value;

        public string GetValue40() => this.m_value40;

        public void SetValue40(string value) => this.m_value40 = value;

        public int GetStartTime() => this.m_startTime;

        public void SetStartTime(int value) => this.m_startTime = value;

        public int GetScore() => this.m_score;

        public void SetScore(int value) => this.m_score = value;

        public int GetValue32() => this.m_value32;

        public void SetValue32(int value) => this.m_value32 = value;

        public void Decode(ByteStream stream)
        {
            this.m_attackType = stream.ReadVInt();
            this.m_replayId = stream.ReadVLong();
            this.m_value36 = stream.ReadVInt();
            this.m_value28 = stream.ReadVInt();
            this.m_opponentId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value40 = stream.ReadStringReference(900000);
            this.m_startTime = stream.ReadVInt();
            this.m_score = stream.ReadVInt();
            this.m_value32 = stream.ReadVInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_attackType);
            stream.WriteVLong(this.m_replayId);
            stream.WriteVInt(this.m_value36);
            stream.WriteVInt(this.m_value28);
            stream.WriteBoolean(this.m_opponentId != null);
            if (this.m_opponentId != null)
                stream.WriteLong(this.m_opponentId);
            stream.WriteStringReference(this.m_value40);
            stream.WriteVInt(this.m_startTime);
            stream.WriteVInt(this.m_score);
            stream.WriteVInt(this.m_value32);
        }
    }
}
