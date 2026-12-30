using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidStreamEntry (0x100d46bb4 / 0x100d46dac).</summary>
	public sealed class CapitalRaidStreamEntry
	{
		private LogicLong m_value24;
		private string m_value40 = string.Empty;
		private int i_value72;
		private int i_value76;
		private int i_value80;
		private int i_value84;
		private LogicLong m_value104;
		private int i_value112;
		private int i_value100;
		private LogicLong m_value32;
		private LogicLong m_value16;
		private int i_value96;
		private LogicLong m_value8;
		private LogicCapitalDistrictData m_value64;
		private int i_value92;
		private LogicLong m_value56;
		private int i_value88;

		public LogicLong GetValue24() => m_value24;

		public void SetValue24(LogicLong value) => m_value24 = value;

		public string GetValue40() => m_value40;

		public void SetValue40(string value) => m_value40 = value;

		public int GetValue72() => i_value72;

		public void SetValue72(int value) => i_value72 = value;

		public int GetValue76() => i_value76;

		public void SetValue76(int value) => i_value76 = value;

		public int GetValue80() => i_value80;

		public void SetValue80(int value) => i_value80 = value;

		public int GetValue84() => i_value84;

		public void SetValue84(int value) => i_value84 = value;

		public LogicLong GetValue104() => m_value104;

		public void SetValue104(LogicLong value) => m_value104 = value;

		public int GetValue112() => i_value112;

		public void SetValue112(int value) => i_value112 = value;

		public int GetValue100() => i_value100;

		public void SetValue100(int value) => i_value100 = value;

		public LogicLong GetValue32() => m_value32;

		public void SetValue32(LogicLong value) => m_value32 = value;

		public LogicLong GetValue16() => m_value16;

		public void SetValue16(LogicLong value) => m_value16 = value;

		public int GetValue96() => i_value96;

		public void SetValue96(int value) => i_value96 = value;

		public LogicLong GetValue8() => m_value8;

		public void SetValue8(LogicLong value) => m_value8 = value;

		public LogicCapitalDistrictData GetValue64() => m_value64;

		public void SetValue64(LogicCapitalDistrictData value) => m_value64 = value;

		public int GetValue92() => i_value92;

		public void SetValue92(int value) => i_value92 = value;

		public LogicLong GetValue56() => m_value56;

		public void SetValue56(LogicLong value) => m_value56 = value;

		public int GetValue88() => i_value88;

		public void SetValue88(int value) => i_value88 = value;

		public void Decode(ByteStream stream)
		{
			m_value24 = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_value40 = stream.ReadStringReference(900000);
			i_value72 = stream.ReadVInt();
			i_value76 = stream.ReadVInt();
			i_value80 = stream.ReadVInt();
			i_value84 = stream.ReadVInt();
			m_value104 = stream.ReadBoolean() ? stream.ReadLong() : null;
			i_value112 = stream.ReadVInt();
			i_value100 = stream.ReadVInt();
			m_value32 = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_value16 = stream.ReadBoolean() ? stream.ReadLong() : null;
			i_value96 = stream.ReadVInt();
			m_value8 = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_value64 = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
			i_value92 = stream.ReadVInt();
			m_value56 = stream.ReadBoolean() ? stream.ReadLong() : null;
			i_value88 = stream.ReadVInt();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteBoolean(m_value24 != null);
			if (m_value24 != null)
				encoder.WriteLong(m_value24);
			encoder.WriteStringReference(m_value40);
			encoder.WriteVInt(i_value72);
			encoder.WriteVInt(i_value76);
			encoder.WriteVInt(i_value80);
			encoder.WriteVInt(i_value84);
			encoder.WriteBoolean(m_value104 != null);
			if (m_value104 != null)
				encoder.WriteLong(m_value104);
			encoder.WriteVInt(i_value112);
			encoder.WriteVInt(i_value100);
			encoder.WriteBoolean(m_value32 != null);
			if (m_value32 != null)
				encoder.WriteLong(m_value32);
			encoder.WriteBoolean(m_value16 != null);
			if (m_value16 != null)
				encoder.WriteLong(m_value16);
			encoder.WriteVInt(i_value96);
			encoder.WriteBoolean(m_value8 != null);
			if (m_value8 != null)
				encoder.WriteLong(m_value8);
			ByteStreamHelper.WriteDataReference(encoder, m_value64);
			encoder.WriteVInt(i_value92);
			encoder.WriteBoolean(m_value56 != null);
			if (m_value56 != null)
				encoder.WriteLong(m_value56);
			encoder.WriteVInt(i_value88);
		}
	}
}