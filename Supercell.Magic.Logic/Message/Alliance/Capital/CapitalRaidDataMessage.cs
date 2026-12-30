using Supercell.Magic.Logic.Data;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidDataMessage (0x100d28a54 / 0x100d28c3c).</summary>
	public sealed class CapitalRaidDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20838;

		private CapitalRaidAllianceEntry m_value152;
		private LogicArrayList<CapitalRaidDistrictEntry> m_capitalRaidDistrictEntries;
		private LogicArrayList<CapitalRaidStreamEntry> m_capitalRaidStreamEntries;
		private CapitalRaidAllianceEntry m_value160;
		private CapitalRaidHeaderData m_capitalRaidHeaderData;

		public CapitalRaidDataMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public CapitalRaidAllianceEntry GetValue152() => m_value152;

		public void SetValue152(CapitalRaidAllianceEntry value) => m_value152 = value;

		public LogicArrayList<CapitalRaidDistrictEntry> GetCapitalRaidDistrictEntries() => m_capitalRaidDistrictEntries;

		public void SetCapitalRaidDistrictEntries(LogicArrayList<CapitalRaidDistrictEntry> value) => m_capitalRaidDistrictEntries = value;

		public LogicArrayList<CapitalRaidStreamEntry> GetCapitalRaidStreamEntries() => m_capitalRaidStreamEntries;

		public void SetCapitalRaidStreamEntries(LogicArrayList<CapitalRaidStreamEntry> value) => m_capitalRaidStreamEntries = value;

		public CapitalRaidAllianceEntry GetValue160() => m_value160;

		public void SetValue160(CapitalRaidAllianceEntry value) => m_value160 = value;

		public CapitalRaidHeaderData GetCapitalRaidHeaderData() => m_capitalRaidHeaderData;

		public void SetCapitalRaidHeaderData(CapitalRaidHeaderData value) => m_capitalRaidHeaderData = value;

		public override void Decode()
		{
			base.Decode();
			m_value152 = m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
			m_value152?.Decode(m_stream);
			m_capitalRaidDistrictEntries = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT).GetItemCount())
					Debugger.Error("Too many items in array decode.");
				m_capitalRaidDistrictEntries = new LogicArrayList<CapitalRaidDistrictEntry>();
				for (int i = 0; i < count; i++)
				{
					CapitalRaidDistrictEntry item = null;
					if (m_stream.ReadBoolean())
					{
						item = new CapitalRaidDistrictEntry();
						item.Decode(m_stream);
					}
					m_capitalRaidDistrictEntries.Add(item);
				}
			}
			m_capitalRaidStreamEntries = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > 1024)
					Debugger.Error("Too many items in array decode.");
				m_capitalRaidStreamEntries = new LogicArrayList<CapitalRaidStreamEntry>();
				for (int i = 0; i < count; i++)
				{
					CapitalRaidStreamEntry item = null;
					if (m_stream.ReadBoolean())
					{
						item = new CapitalRaidStreamEntry();
						item.Decode(m_stream);
					}
					m_capitalRaidStreamEntries.Add(item);
				}
			}
			m_value160 = m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
			m_value160?.Decode(m_stream);
			m_capitalRaidHeaderData = m_stream.ReadBoolean() ? new CapitalRaidHeaderData() : null;
			m_capitalRaidHeaderData?.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_value152 != null);
			m_value152?.Encode(m_stream);
			m_stream.WriteBoolean(m_capitalRaidDistrictEntries != null);
			if (m_capitalRaidDistrictEntries != null)
			{
				m_stream.WriteVInt(m_capitalRaidDistrictEntries.Size());
				for (int i = 0; i < m_capitalRaidDistrictEntries.Size(); i++)
				{
					m_stream.WriteBoolean(m_capitalRaidDistrictEntries[i] != null);
					m_capitalRaidDistrictEntries[i]?.Encode(m_stream);
				}
			}
			m_stream.WriteBoolean(m_capitalRaidStreamEntries != null);
			if (m_capitalRaidStreamEntries != null)
			{
				m_stream.WriteVInt(m_capitalRaidStreamEntries.Size());
				for (int i = 0; i < m_capitalRaidStreamEntries.Size(); i++)
				{
					m_stream.WriteBoolean(m_capitalRaidStreamEntries[i] != null);
					m_capitalRaidStreamEntries[i]?.Encode(m_stream);
				}
			}
			m_stream.WriteBoolean(m_value160 != null);
			m_value160?.Encode(m_stream);
			m_stream.WriteBoolean(m_capitalRaidHeaderData != null);
			m_capitalRaidHeaderData?.Encode(m_stream);
		}
	}
}