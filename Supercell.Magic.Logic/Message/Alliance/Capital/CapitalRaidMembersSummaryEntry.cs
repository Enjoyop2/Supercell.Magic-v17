using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidMembersSummaryEntry (0x100d340d4 / 0x100d3417c).</summary>
	public sealed class CapitalRaidMembersSummaryEntry
	{
		private int i_value16;
		private int i_value12;
		private int i_value4;
		private int i_value0;
		private int i_value24;
		private int i_value8;
		private int i_value20;

		public int GetValue16() => i_value16;

		public void SetValue16(int value) => i_value16 = value;

		public int GetValue12() => i_value12;

		public void SetValue12(int value) => i_value12 = value;

		public int GetValue4() => i_value4;

		public void SetValue4(int value) => i_value4 = value;

		public int GetValue0() => i_value0;

		public void SetValue0(int value) => i_value0 = value;

		public int GetValue24() => i_value24;

		public void SetValue24(int value) => i_value24 = value;

		public int GetValue8() => i_value8;

		public void SetValue8(int value) => i_value8 = value;

		public int GetValue20() => i_value20;

		public void SetValue20(int value) => i_value20 = value;

		public void Decode(ByteStream stream)
		{
			i_value16 = stream.ReadVInt();
			i_value12 = stream.ReadVInt();
			i_value4 = stream.ReadVInt();
			i_value0 = stream.ReadVInt();
			i_value24 = stream.ReadVInt();
			i_value8 = stream.ReadVInt();
			i_value20 = stream.ReadVInt();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_value16);
			encoder.WriteVInt(i_value12);
			encoder.WriteVInt(i_value4);
			encoder.WriteVInt(i_value0);
			encoder.WriteVInt(i_value24);
			encoder.WriteVInt(i_value8);
			encoder.WriteVInt(i_value20);
		}
	}
}