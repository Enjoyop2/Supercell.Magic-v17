using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidSeasonSummaryEntry (0x100d3bf18 / 0x100d3c0a8).</summary>
	public sealed class CapitalRaidSeasonSummaryEntry
	{
		private int m_value16;
		private CapitalRaidMembersSummaryEntry m_value24;
		private int m_value44;
		private LogicArrayList<CapitalRaidSummaryEntry> m_value32;
		private int m_value40;
		private CapitalRaidAllianceEntry m_value8;
		private LogicLong m_value0;
		private int m_value20;

		public int GetValue16() => m_value16;

		public void SetValue16(int value) => m_value16 = value;

		public CapitalRaidMembersSummaryEntry GetValue24() => m_value24;

		public void SetValue24(CapitalRaidMembersSummaryEntry value) => m_value24 = value;

		public int GetValue44() => m_value44;

		public void SetValue44(int value) => m_value44 = value;

		public LogicArrayList<CapitalRaidSummaryEntry> GetValue32() => m_value32;

		public void SetValue32(LogicArrayList<CapitalRaidSummaryEntry> value) => m_value32 = value;

		public int GetValue40() => m_value40;

		public void SetValue40(int value) => m_value40 = value;

		public CapitalRaidAllianceEntry GetValue8() => m_value8;

		public void SetValue8(CapitalRaidAllianceEntry value) => m_value8 = value;

		public LogicLong GetValue0() => m_value0;

		public void SetValue0(LogicLong value) => m_value0 = value;

		public int GetValue20() => m_value20;

		public void SetValue20(int value) => m_value20 = value;

		public void Decode(ByteStream stream)
		{
			m_value16 = stream.ReadVInt();
			m_value24 = stream.ReadBoolean() ? new CapitalRaidMembersSummaryEntry() : null;
			m_value24?.Decode(stream);
			m_value44 = stream.ReadVInt();
			m_value32 = null;
			if (stream.ReadBoolean())
			{
				int count = stream.ReadVInt();
				if (count > 100)
					Debugger.Error("Too many items in array decode.");
				m_value32 = new LogicArrayList<CapitalRaidSummaryEntry>();
				for (int i = 0; i < count; i++)
				{
					CapitalRaidSummaryEntry item = null;
					if (stream.ReadBoolean())
					{
						item = new CapitalRaidSummaryEntry();
						item.Decode(stream);
					}
					m_value32.Add(item);
				}
			}
			m_value40 = stream.ReadVInt();
			m_value8 = stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
			m_value8?.Decode(stream);
			m_value0 = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_value20 = stream.ReadVInt();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_value16);
			encoder.WriteBoolean(m_value24 != null);
			m_value24?.Encode(encoder);
			encoder.WriteVInt(m_value44);
			encoder.WriteBoolean(m_value32 != null);
			if (m_value32 != null)
			{
				encoder.WriteVInt(m_value32.Size());
				for (int i = 0; i < m_value32.Size(); i++)
				{
					encoder.WriteBoolean(m_value32[i] != null);
					m_value32[i]?.Encode(encoder);
				}
			}
			encoder.WriteVInt(m_value40);
			encoder.WriteBoolean(m_value8 != null);
			m_value8?.Encode(encoder);
			encoder.WriteBoolean(m_value0 != null);
			if (m_value0 != null)
				encoder.WriteLong(m_value0);
			encoder.WriteVInt(m_value20);
		}
	}
}