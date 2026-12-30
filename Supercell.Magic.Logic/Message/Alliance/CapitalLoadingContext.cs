using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class CapitalLoadingContext
	{
		private AllianceCapitalInfo m_capitalInfo;
		private AllianceCapitalHouseInfo m_capitalHouseInfo;
		private LogicCapitalDistrictData m_value0;

		public void SetCapitalHouseInfo(AllianceCapitalHouseInfo value) => m_capitalHouseInfo = value;

		public void Decode(ByteStream stream)
		{
			if (stream.ReadBoolean())
			{
				m_capitalInfo = new AllianceCapitalInfo();
				m_capitalInfo.Decode(stream);
			}

			if (stream.ReadBoolean())
			{
				m_capitalHouseInfo = new AllianceCapitalHouseInfo();
				m_capitalHouseInfo.Decode(stream);
			}

			m_value0 = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
		}

		public void Encode(ChecksumEncoder encoder)
		{
			if (m_capitalInfo != null)
			{
				encoder.WriteBoolean(true);
				m_capitalInfo.Encode(encoder);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_capitalHouseInfo != null)
			{
				encoder.WriteBoolean(true);
				m_capitalHouseInfo.Encode(encoder);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			ByteStreamHelper.WriteDataReference(encoder, m_value0);
		}

		public void Destruct()
		{
			m_capitalInfo = null;
			m_capitalHouseInfo = null;
			m_value0 = null;
		}

		public AllianceCapitalInfo RemoveCapitalInfo()
		{
			AllianceCapitalInfo tmp = m_capitalInfo;
			m_capitalInfo = null;
			return tmp;
		}

		public void SetCapitalInfo(AllianceCapitalInfo value)
		{
			m_capitalInfo = value;
		}

		public AllianceCapitalHouseInfo RemoveCapitalHouseInfo()
		{
			AllianceCapitalHouseInfo tmp = m_capitalHouseInfo;
			m_capitalHouseInfo = null;
			return tmp;
		}

		public CapitalLoadingContext()
		{
			// CapitalLoadingContext.
		}

		public CapitalLoadingContext(LogicCapitalDistrictData districtData, AllianceCapitalInfo capitalInfo)
		{
			m_value0 = districtData;
			m_capitalInfo = capitalInfo.Clone();
		}

		public CapitalLoadingContext Clone()
		{
			return new CapitalLoadingContext
			{
				m_value0 = m_value0,
				m_capitalInfo = m_capitalInfo?.Clone()
			};
		}

		public AllianceCapitalInfo GetCapitalInfo()
		{
			return m_capitalInfo;
		}

		/// <summary>The district that the level shows.</summary>
		public LogicCapitalDistrictData GetValue0()
		{
			return m_value0;
		}
	}
}