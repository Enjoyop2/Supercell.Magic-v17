using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidHeaderData (0x100d2e2cc / 0x100d2e3b4).</summary>
	public sealed class CapitalRaidHeaderData
	{
		private int m_value40;
		private long m_value16;
		private LogicLong m_value32;
		private LogicLong m_value0;
		private int m_value24;
		private LogicLong m_raidId;

		public int GetValue40() => m_value40;

		public void SetValue40(int value) => m_value40 = value;

		public long GetValue16() => m_value16;

		public void SetValue16(long value) => m_value16 = value;

		public LogicLong GetValue32() => m_value32;

		public void SetValue32(LogicLong value) => m_value32 = value;

		public LogicLong GetValue0() => m_value0;

		public void SetValue0(LogicLong value) => m_value0 = value;

		public int GetValue24() => m_value24;

		public void SetValue24(int value) => m_value24 = value;

		public LogicLong GetRaidId() => m_raidId;

		public void SetRaidId(LogicLong value) => m_raidId = value;

		public void Decode(ByteStream stream)
		{
			m_value40 = stream.ReadVInt();
			m_value16 = stream.ReadVLong();
			m_value32 = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_value0 = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_value24 = stream.ReadVInt();
			m_raidId = stream.ReadBoolean() ? stream.ReadLong() : null;
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_value40);
			encoder.WriteVLong(m_value16);
			encoder.WriteBoolean(m_value32 != null);
			if (m_value32 != null)
				encoder.WriteLong(m_value32);
			encoder.WriteBoolean(m_value0 != null);
			if (m_value0 != null)
				encoder.WriteLong(m_value0);
			encoder.WriteVInt(m_value24);
			encoder.WriteBoolean(m_raidId != null);
			if (m_raidId != null)
				encoder.WriteLong(m_raidId);
		}
	}
}