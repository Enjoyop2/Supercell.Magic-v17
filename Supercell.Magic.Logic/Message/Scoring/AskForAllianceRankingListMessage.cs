using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AskForAllianceRankingListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12865;

		private LogicLong m_allianceId;
		private bool m_localRankings;
		private int m_villageType;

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

			m_localRankings = m_stream.ReadBoolean();
			m_villageType = m_stream.ReadInt();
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

			m_stream.WriteBoolean(m_localRankings);
			m_stream.WriteInt(m_villageType);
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
			m_localRankings = false;
			m_villageType = 0;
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
			return m_localRankings;
		}

		public void SetLocalRankings(bool value)
		{
			m_localRankings = value;
		}

		public int GetVillageType()
		{
			return m_villageType;
		}

		public void SetVillageType(int value)
		{
			m_villageType = value;
		}
	}
}