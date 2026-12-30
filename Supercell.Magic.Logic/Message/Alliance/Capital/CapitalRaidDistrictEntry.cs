using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidDistrictEntry (0x100d2a308 / 0x100d2a3a8).</summary>
	public sealed class CapitalRaidDistrictEntry
	{
		private int m_value8;
		private int m_value16;
		private int m_value20;
		private string m_value32 = string.Empty;
		private LogicCapitalDistrictData m_value0;
		private int m_value12;
		private int m_value24;

		public int GetValue8() => m_value8;

		public void SetValue8(int value) => m_value8 = value;

		public int GetValue16() => m_value16;

		public void SetValue16(int value) => m_value16 = value;

		public int GetValue20() => m_value20;

		public void SetValue20(int value) => m_value20 = value;

		public string GetValue32() => m_value32;

		public void SetValue32(string value) => m_value32 = value;

		public LogicCapitalDistrictData GetValue0() => m_value0;

		public void SetValue0(LogicCapitalDistrictData value) => m_value0 = value;

		public int GetValue12() => m_value12;

		public void SetValue12(int value) => m_value12 = value;

		public int GetValue24() => m_value24;

		public void SetValue24(int value) => m_value24 = value;

		public void Decode(ByteStream stream)
		{
			m_value8 = stream.ReadVInt();
			m_value16 = stream.ReadVInt();
			m_value20 = stream.ReadVInt();
			m_value32 = stream.ReadStringReference(900000);
			m_value0 = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
			m_value12 = stream.ReadVInt();
			m_value24 = stream.ReadVInt();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_value8);
			encoder.WriteVInt(m_value16);
			encoder.WriteVInt(m_value20);
			encoder.WriteStringReference(m_value32);
			ByteStreamHelper.WriteDataReference(encoder, m_value0);
			encoder.WriteVInt(m_value12);
			encoder.WriteVInt(m_value24);
		}
	}
}