using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidAllianceEntry (0x100d21df8 / 0x100d21e7c).</summary>
	public sealed class CapitalRaidAllianceEntry
	{
		private int i_value24;
		private LogicLong m_value0;
		private int i_value28;
		private string m_value8 = string.Empty;

		public int GetValue24() => i_value24;

		public void SetValue24(int value) => i_value24 = value;

		public LogicLong GetValue0() => m_value0;

		public void SetValue0(LogicLong value) => m_value0 = value;

		public int GetValue28() => i_value28;

		public void SetValue28(int value) => i_value28 = value;

		public string GetValue8() => m_value8;

		public void SetValue8(string value) => m_value8 = value;

		public void Decode(ByteStream stream)
		{
			i_value24 = stream.ReadVInt();
			m_value0 = stream.ReadBoolean() ? stream.ReadLong() : null;
			i_value28 = stream.ReadVInt();
			m_value8 = stream.ReadStringReference(900000);
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_value24);
			encoder.WriteBoolean(m_value0 != null);
			if (m_value0 != null)
				encoder.WriteLong(m_value0);
			encoder.WriteVInt(i_value28);
			encoder.WriteStringReference(m_value8);
		}
	}
}