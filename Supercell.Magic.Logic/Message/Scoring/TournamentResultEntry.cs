namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class TournamentResultEntry
    {
        private LogicLong m_id;
        private string m_name;
        private int m_rank;
        private int m_score;

        public virtual void Decode(ByteStream stream)
        {
            this.m_id = stream.ReadLong();
            this.m_name = stream.ReadString(900000);
            this.m_rank = stream.ReadInt();
            this.m_score = stream.ReadInt();
        }

        public virtual void Encode(ByteStream stream)
        {
            stream.WriteLong(this.m_id);
            stream.WriteString(this.m_name);
            stream.WriteInt(this.m_rank);
            stream.WriteInt(this.m_score);
        }

        public virtual void Destruct()
        {
            this.m_id = null;
            this.m_name = null;
            this.m_rank = 0;
            this.m_score = 0;
        }

        public LogicLong GetId()
        {
            return this.m_id;
        }

        public void SetId(LogicLong value)
        {
            this.m_id = value;
        }

        public string GetName()
        {
            return this.m_name;
        }

        public void SetName(string value)
        {
            this.m_name = value;
        }

        public int GetRank()
        {
            return this.m_rank;
        }

        public void SetRank(int value)
        {
            this.m_rank = value;
        }

        public int GetScore()
        {
            return this.m_score;
        }

        public void SetScore(int value)
        {
            this.m_score = value;
        }
    }
}
