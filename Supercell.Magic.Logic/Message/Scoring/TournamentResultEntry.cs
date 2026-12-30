using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class TournamentResultEntry
	{
		private LogicLong m_id;
		private string m_name;
		private int m_rank;
		private int m_score;

		public virtual void Decode(ByteStream stream)
		{
			m_id = stream.ReadLong();
			m_name = stream.ReadString(900000);
			m_rank = stream.ReadInt();
			m_score = stream.ReadInt();
		}

		public virtual void Encode(ByteStream stream)
		{
			stream.WriteLong(m_id);
			stream.WriteString(m_name);
			stream.WriteInt(m_rank);
			stream.WriteInt(m_score);
		}

		public virtual void Destruct()
		{
			m_id = null;
			m_name = null;
			m_rank = 0;
			m_score = 0;
		}

		public LogicLong GetId()
		{
			return m_id;
		}

		public void SetId(LogicLong value)
		{
			m_id = value;
		}

		public string GetName()
		{
			return m_name;
		}

		public void SetName(string value)
		{
			m_name = value;
		}

		public int GetRank()
		{
			return m_rank;
		}

		public void SetRank(int value)
		{
			m_rank = value;
		}

		public int GetScore()
		{
			return m_score;
		}

		public void SetScore(int value)
		{
			m_score = value;
		}
	}
}