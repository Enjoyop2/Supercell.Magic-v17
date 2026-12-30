using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidDistrictSummaryEntry (0x100d2b328 / 0x100d2b3b4).</summary>
	public sealed class CapitalRaidDistrictSummaryEntry
	{
		private int i_value16;
		private int i_value12;
		private int i_value24;
		private int i_value8;
		private LogicCapitalDistrictData m_value0;
		private int i_value20;

		public int GetValue16() => i_value16;

		public void SetValue16(int value) => i_value16 = value;

		public int GetValue12() => i_value12;

		public void SetValue12(int value) => i_value12 = value;

		public int GetValue24() => i_value24;

		public void SetValue24(int value) => i_value24 = value;

		public int GetValue8() => i_value8;

		public void SetValue8(int value) => i_value8 = value;

		public LogicCapitalDistrictData GetValue0() => m_value0;

		public void SetValue0(LogicCapitalDistrictData value) => m_value0 = value;

		public int GetValue20() => i_value20;

		public void SetValue20(int value) => i_value20 = value;

		public void Decode(ByteStream stream)
		{
			i_value16 = stream.ReadVInt();
			i_value12 = stream.ReadVInt();
			i_value24 = stream.ReadVInt();
			i_value8 = stream.ReadVInt();
			m_value0 = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
			i_value20 = stream.ReadVInt();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_value16);
			encoder.WriteVInt(i_value12);
			encoder.WriteVInt(i_value24);
			encoder.WriteVInt(i_value8);
			ByteStreamHelper.WriteDataReference(encoder, m_value0);
			encoder.WriteVInt(i_value20);
		}
	}
}