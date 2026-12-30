using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Scoring
{
	/// <summary>Game.i64 encode at 0x100dd442c.</summary>
	public sealed class AskForWarLeagueRankingListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12866;

		private LogicLong m_allianceId;

		public AskForWarLeagueRankingListMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			if (m_stream.ReadBoolean())
			{
				m_allianceId = m_stream.ReadLong();
			}
			else
			{
				m_allianceId = null;
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_allianceId != null);
			if (m_allianceId != null)
			{
				m_stream.WriteLong(m_allianceId);
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 49;

		public override void Destruct()
		{
			base.Destruct();
			m_allianceId = null;
		}

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;
	}
}