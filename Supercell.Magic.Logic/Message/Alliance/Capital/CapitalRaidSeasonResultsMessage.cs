using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidSeasonResultsMessage (0x100d3a62c / 0x100d3a7fc).</summary>
	public sealed class CapitalRaidSeasonResultsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 27660;

		private int i_value172;
		private CapitalRaidAllianceEntry m_value144;
		private int i_value176;
		private int i_value180;
		private LogicArrayList<CapitalRaidSummaryEntry> m_capitalRaidSummaryEntries;
		private int i_value168;
		private LogicArrayList<CapitalRaidMemberEntry> m_capitalRaidMembersList;

		public CapitalRaidSeasonResultsMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 9;

		public int GetValue172() => i_value172;

		public void SetValue172(int value) => i_value172 = value;

		public CapitalRaidAllianceEntry GetValue144() => m_value144;

		public void SetValue144(CapitalRaidAllianceEntry value) => m_value144 = value;

		public int GetValue176() => i_value176;

		public void SetValue176(int value) => i_value176 = value;

		public int GetValue180() => i_value180;

		public void SetValue180(int value) => i_value180 = value;

		public LogicArrayList<CapitalRaidSummaryEntry> GetCapitalRaidSummaryEntries() => m_capitalRaidSummaryEntries;

		public void SetCapitalRaidSummaryEntries(LogicArrayList<CapitalRaidSummaryEntry> value) => m_capitalRaidSummaryEntries = value;

		public int GetValue168() => i_value168;

		public void SetValue168(int value) => i_value168 = value;

		public LogicArrayList<CapitalRaidMemberEntry> GetCapitalRaidMembersList() => m_capitalRaidMembersList;

		public void SetCapitalRaidMembersList(LogicArrayList<CapitalRaidMemberEntry> value) => m_capitalRaidMembersList = value;

		public override void Decode()
		{
			base.Decode();
			i_value172 = m_stream.ReadVInt();
			m_value144 = m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
			m_value144?.Decode(m_stream);
			i_value176 = m_stream.ReadVInt();
			i_value180 = m_stream.ReadVInt();
			m_capitalRaidSummaryEntries = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > 100)
					Debugger.Error("Too many items in array decode.");
				m_capitalRaidSummaryEntries = new LogicArrayList<CapitalRaidSummaryEntry>();
				for (int i = 0; i < count; i++)
				{
					CapitalRaidSummaryEntry item = null;
					if (m_stream.ReadBoolean())
					{
						item = new CapitalRaidSummaryEntry();
						item.Decode(m_stream);
					}
					m_capitalRaidSummaryEntries.Add(item);
				}
			}
			i_value168 = m_stream.ReadVInt();
			m_capitalRaidMembersList = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > 50)
					Debugger.Error("Too many items in array decode.");
				m_capitalRaidMembersList = new LogicArrayList<CapitalRaidMemberEntry>();
				for (int i = 0; i < count; i++)
				{
					CapitalRaidMemberEntry item = null;
					if (m_stream.ReadBoolean())
					{
						item = new CapitalRaidMemberEntry();
						item.Decode(m_stream);
					}
					m_capitalRaidMembersList.Add(item);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_value172);
			m_stream.WriteBoolean(m_value144 != null);
			m_value144?.Encode(m_stream);
			m_stream.WriteVInt(i_value176);
			m_stream.WriteVInt(i_value180);
			m_stream.WriteBoolean(m_capitalRaidSummaryEntries != null);
			if (m_capitalRaidSummaryEntries != null)
			{
				m_stream.WriteVInt(m_capitalRaidSummaryEntries.Size());
				for (int i = 0; i < m_capitalRaidSummaryEntries.Size(); i++)
				{
					m_stream.WriteBoolean(m_capitalRaidSummaryEntries[i] != null);
					m_capitalRaidSummaryEntries[i]?.Encode(m_stream);
				}
			}
			m_stream.WriteVInt(i_value168);
			m_stream.WriteBoolean(m_capitalRaidMembersList != null);
			if (m_capitalRaidMembersList != null)
			{
				m_stream.WriteVInt(m_capitalRaidMembersList.Size());
				for (int i = 0; i < m_capitalRaidMembersList.Size(); i++)
				{
					m_stream.WriteBoolean(m_capitalRaidMembersList[i] != null);
					m_capitalRaidMembersList[i]?.Encode(m_stream);
				}
			}
		}
	}
}