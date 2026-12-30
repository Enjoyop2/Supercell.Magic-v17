using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidSeasonDataMessage (0x100d3913c / 0x100d3923c).</summary>
	public sealed class CapitalRaidSeasonDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24174;

		private LogicArrayList<CapitalRaidSummaryEntry> m_summaryEntries;
		private LogicLong m_seasonId;

		public CapitalRaidSeasonDataMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public LogicArrayList<CapitalRaidSummaryEntry> GetSummaryEntries() => m_summaryEntries;

		public void SetSummaryEntries(LogicArrayList<CapitalRaidSummaryEntry> value) => m_summaryEntries = value;

		public LogicLong GetSeasonId() => m_seasonId;

		public void SetSeasonId(LogicLong value) => m_seasonId = value;

		public override void Decode()
		{
			base.Decode();
			m_summaryEntries = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > 100)
					Debugger.Error("Too many items in array decode.");
				m_summaryEntries = new LogicArrayList<CapitalRaidSummaryEntry>();
				for (int i = 0; i < count; i++)
				{
					CapitalRaidSummaryEntry item = null;
					if (m_stream.ReadBoolean())
					{
						item = new CapitalRaidSummaryEntry();
						item.Decode(m_stream);
					}
					m_summaryEntries.Add(item);
				}
			}
			m_seasonId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_summaryEntries != null);
			if (m_summaryEntries != null)
			{
				m_stream.WriteVInt(m_summaryEntries.Size());
				for (int i = 0; i < m_summaryEntries.Size(); i++)
				{
					m_stream.WriteBoolean(m_summaryEntries[i] != null);
					m_summaryEntries[i]?.Encode(m_stream);
				}
			}
			m_stream.WriteBoolean(m_seasonId != null);
			if (m_seasonId != null)
				m_stream.WriteLong(m_seasonId);
		}
	}
}