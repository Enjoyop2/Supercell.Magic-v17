using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidSeasonUpdateMessage (0x100d3d440 / 0x100d3d4c4).</summary>
	public sealed class CapitalRaidSeasonUpdateMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24766;

		private CapitalRaidSummaryEntry m_summaryEntry;
		private LogicLong m_seasonId;

		public CapitalRaidSeasonUpdateMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public CapitalRaidSummaryEntry GetSummaryEntry() => m_summaryEntry;

		public void SetSummaryEntry(CapitalRaidSummaryEntry value) => m_summaryEntry = value;

		public LogicLong GetSeasonId() => m_seasonId;

		public void SetSeasonId(LogicLong value) => m_seasonId = value;

		public override void Decode()
		{
			base.Decode();
			m_summaryEntry = m_stream.ReadBoolean() ? new CapitalRaidSummaryEntry() : null;
			m_summaryEntry?.Decode(m_stream);
			m_seasonId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_summaryEntry != null);
			m_summaryEntry?.Encode(m_stream);
			m_stream.WriteBoolean(m_seasonId != null);
			if (m_seasonId != null)
				m_stream.WriteLong(m_seasonId);
		}
	}
}