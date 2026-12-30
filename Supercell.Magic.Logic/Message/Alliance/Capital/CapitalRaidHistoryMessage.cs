using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidHistoryMessage (0x100d2f44c / 0x100d2f54c).</summary>
	public sealed class CapitalRaidHistoryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 27367;

		private LogicArrayList<CapitalRaidSeasonSummaryEntry> m_seasonEntries;
		private LogicLong m_value144;

		public CapitalRaidHistoryMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public LogicArrayList<CapitalRaidSeasonSummaryEntry> GetSeasonEntries() => m_seasonEntries;

		public void SetSeasonEntries(LogicArrayList<CapitalRaidSeasonSummaryEntry> value) => m_seasonEntries = value;

		public LogicLong GetValue144() => m_value144;

		public void SetValue144(LogicLong value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			m_seasonEntries = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > 20)
					Debugger.Error("Too many items in array decode.");
				m_seasonEntries = new LogicArrayList<CapitalRaidSeasonSummaryEntry>();
				for (int i = 0; i < count; i++)
				{
					CapitalRaidSeasonSummaryEntry item = null;
					if (m_stream.ReadBoolean())
					{
						item = new CapitalRaidSeasonSummaryEntry();
						item.Decode(m_stream);
					}
					m_seasonEntries.Add(item);
				}
			}
			m_value144 = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_seasonEntries != null);
			if (m_seasonEntries != null)
			{
				m_stream.WriteVInt(m_seasonEntries.Size());
				for (int i = 0; i < m_seasonEntries.Size(); i++)
				{
					m_stream.WriteBoolean(m_seasonEntries[i] != null);
					m_seasonEntries[i]?.Encode(m_stream);
				}
			}
			m_stream.WriteBoolean(m_value144 != null);
			if (m_value144 != null)
				m_stream.WriteLong(m_value144);
		}
	}
}