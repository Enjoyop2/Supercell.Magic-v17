using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class TournamentResultEntry
	{
		private int
			i_rank,
			i_score;

		private string s_name;

		private LogicLong m_id;

		public virtual void Decode(ByteStream stream)
		{
			m_id = stream.ReadLong();
			s_name = stream.ReadString(900000);
			i_rank = stream.ReadInt();
			i_score = stream.ReadInt();
		}

		public virtual void Encode(ByteStream stream)
		{
			stream.WriteLong(m_id);
			stream.WriteString(s_name);
			stream.WriteInt(i_rank);
			stream.WriteInt(i_score);
		}

		public virtual void Destruct()
		{
			m_id = null;
			s_name = null;
			i_rank = 0;
			i_score = 0;
		}

		public LogicLong GetId() =>
			m_id;

		public void SetId(LogicLong value)
		{
			m_id = value;
		}

		public string GetName() =>
			s_name;

		public void SetName(string value)
		{
			s_name = value;
		}

		public int GetRank() =>
			i_rank;

		public void SetRank(int value)
		{
			i_rank = value;
		}

		public int GetScore() =>
			i_score;

		public void SetScore(int value)
		{
			i_score = value;
		}
	}
}