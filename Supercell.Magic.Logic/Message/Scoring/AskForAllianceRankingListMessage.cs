using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AskForAllianceRankingListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12865;

		private LogicLong m_allianceId;
		private bool b_localRankings;
		private int i_villageType;

		public AskForAllianceRankingListMessage() : this(0)
		{
			// AskForAllianceRankingListMessage.
		}

		public AskForAllianceRankingListMessage(short messageVersion) : base(messageVersion)
		{
			// AskForAllianceRankingListMessage.
		}

		public override void Decode()
		{
			base.Decode();

			if (m_stream.ReadBoolean())
			{
				m_allianceId = m_stream.ReadLong();
			}

			b_localRankings = m_stream.ReadBoolean();
			i_villageType = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			if (m_allianceId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteLong(m_allianceId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			m_stream.WriteBoolean(b_localRankings);
			m_stream.WriteInt(i_villageType);
		}

		public override short GetMessageType()
		{
			return AskForAllianceRankingListMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 28;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			b_localRankings = false;
			i_villageType = 0;
		}

		public LogicLong RemoveAllianceId()
		{
			LogicLong tmp = m_allianceId;
			m_allianceId = null;
			return tmp;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public bool GetLocalRankings()
		{
			return b_localRankings;
		}

		public void SetLocalRankings(bool value)
		{
			b_localRankings = value;
		}

		public int GetVillageType()
		{
			return i_villageType;
		}

		public void SetVillageType(int value)
		{
			i_villageType = value;
		}
	}
}