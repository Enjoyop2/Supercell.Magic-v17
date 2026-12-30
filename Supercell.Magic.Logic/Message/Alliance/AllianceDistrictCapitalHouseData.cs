using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceDistrictCapitalHouseData
	{
		private LogicLong m_value32;
		private string s_value24;
		private LogicArrayList<LogicData> m_value8;

		public AllianceDistrictCapitalHouseData()
		{
			m_value8 = new LogicArrayList<LogicData>();
		}

		public void SetValue24(string value) => s_value24 = value;

		public void SetValue32(LogicLong value) => m_value32 = value;

		public void Decode(ByteStream stream)
		{
			m_value32 = stream.ReadLong();
			s_value24 = stream.ReadString(900000);

			int count = stream.ReadVInt();

			if (count > 16)
			{
				Debugger.Error("Too many items in array decode.");
			}

			m_value8.Clear();

			for (int i = 0; i < count; i++)
			{
				m_value8.Add(ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING_PART));
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_value32);
			encoder.WriteString(s_value24);

			encoder.WriteVInt(m_value8.Size());

			for (int i = 0; i < m_value8.Size(); i++)
			{
				ByteStreamHelper.WriteDataReference(encoder, m_value8[i]);
			}
		}

		public void Destruct()
		{
			m_value32 = null;
			s_value24 = null;
			m_value8 = new LogicArrayList<LogicData>();
		}

		/// <summary>The name of the owner.</summary>
		public string GetValue24()
		{
			return s_value24;
		}

		public LogicLong GetValue32()
		{
			return m_value32;
		}

		public AllianceDistrictCapitalHouseData Clone()
		{
			ByteStream stream = new ByteStream(0);
			Encode(stream);
			stream.ResetOffset();

			AllianceDistrictCapitalHouseData clone = new AllianceDistrictCapitalHouseData();
			clone.Decode(stream);

			return clone;
		}

		public LogicArrayList<LogicData> GetValue8()
		{
			return m_value8;
		}
	}
}