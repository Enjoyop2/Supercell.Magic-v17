using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceCapitalHouseInfo
	{
		private LogicArrayList<AllianceDistrictCapitalHouseData> m_value0;

		public AllianceCapitalHouseInfo()
		{
			m_value0 = new LogicArrayList<AllianceDistrictCapitalHouseData>();
		}

		public void Decode(ByteStream stream)
		{
			int count = stream.ReadVInt();

			if (count > 60)
			{
				Debugger.Error("Too many instances of capital house data requested");
			}

			for (int i = 0; i < count; i++)
			{
				AllianceDistrictCapitalHouseData houseData = null;

				if (stream.ReadBoolean())
				{
					houseData = new AllianceDistrictCapitalHouseData();
					houseData.Decode(stream);
				}

				m_value0.Add(houseData);
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_value0.Size());

			for (int i = 0; i < m_value0.Size(); i++)
			{
				encoder.WriteBoolean(m_value0[i] != null);

				if (m_value0[i] != null)
				{
					m_value0[i].Encode(encoder);
				}
			}
		}

		public void Destruct()
		{
			m_value0 = new LogicArrayList<AllianceDistrictCapitalHouseData>();
		}

		public LogicArrayList<AllianceDistrictCapitalHouseData> GetValue0()
		{
			return m_value0;
		}

		public bool UpdateCapitalHouseInfo(AllianceDistrictCapitalHouseData houseData)
		{
			for (int i = 0; i < m_value0.Size(); i++)
			{
				if (LogicLong.Equals(m_value0[i].GetValue32(), houseData.GetValue32()))
				{
					m_value0[i] = houseData.Clone();
					return true;
				}
			}

			m_value0.Add(houseData.Clone());
			return true;
		}

		public bool RemoveCapitalHouseData(LogicLong id)
		{
			for (int i = 0; i < m_value0.Size(); i++)
			{
				if (LogicLong.Equals(m_value0[i].GetValue32(), id))
				{
					m_value0.Remove(i);
					return true;
				}
			}

			return false;
		}
	}
}