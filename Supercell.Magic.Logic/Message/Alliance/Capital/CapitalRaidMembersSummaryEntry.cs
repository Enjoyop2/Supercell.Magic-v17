using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidMembersSummaryEntry (0x100d340d4 / 0x100d3417c).</summary>
	public sealed class CapitalRaidMembersSummaryEntry
	{
		private int m_value16;
		private int m_value12;
		private int m_value4;
		private int m_value0;
		private int m_value24;
		private int m_value8;
		private int m_value20;

		public int GetValue16() => m_value16;

		public void SetValue16(int value) => m_value16 = value;

		public int GetValue12() => m_value12;

		public void SetValue12(int value) => m_value12 = value;

		public int GetValue4() => m_value4;

		public void SetValue4(int value) => m_value4 = value;

		public int GetValue0() => m_value0;

		public void SetValue0(int value) => m_value0 = value;

		public int GetValue24() => m_value24;

		public void SetValue24(int value) => m_value24 = value;

		public int GetValue8() => m_value8;

		public void SetValue8(int value) => m_value8 = value;

		public int GetValue20() => m_value20;

		public void SetValue20(int value) => m_value20 = value;

		public void Decode(ByteStream stream)
		{
			m_value16 = stream.ReadVInt();
			m_value12 = stream.ReadVInt();
			m_value4 = stream.ReadVInt();
			m_value0 = stream.ReadVInt();
			m_value24 = stream.ReadVInt();
			m_value8 = stream.ReadVInt();
			m_value20 = stream.ReadVInt();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_value16);
			encoder.WriteVInt(m_value12);
			encoder.WriteVInt(m_value4);
			encoder.WriteVInt(m_value0);
			encoder.WriteVInt(m_value24);
			encoder.WriteVInt(m_value8);
			encoder.WriteVInt(m_value20);
		}
	}
}