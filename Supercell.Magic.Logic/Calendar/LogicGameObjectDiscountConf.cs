using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicGameObjectDiscountConf: what an event takes off the upgrades of one object.</summary>
	public class LogicGameObjectDiscountConf : LogicDiscountConf
	{
		private LogicData m_data;
		private int m_minUpgradeLevel;
		private int m_maxUpgradeLevel;
		private int m_discountPercentageTime;
		private int m_discountPercentageCost;

		public void Load(LogicJSONObject jsonObject)
		{
			m_minUpgradeLevel = LogicJSONHelper.GetInt(jsonObject, "minUpgradeLevel", 0);
			m_maxUpgradeLevel = LogicJSONHelper.GetInt(jsonObject, "maxUpgradeLevel", 0);
			m_discountPercentageTime = LogicJSONHelper.GetInt(jsonObject, "discountPercentageTime", 0);
			m_discountPercentageCost = LogicJSONHelper.GetInt(jsonObject, "discountPercentageCost", 0);
			m_data = LogicJSONHelper.GetLogicData(jsonObject, "type");
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("minUpgradeLevel", new LogicJSONNumber(m_minUpgradeLevel));
			jsonObject.Put("maxUpgradeLevel", new LogicJSONNumber(m_maxUpgradeLevel));
			jsonObject.Put("discountPercentageTime", new LogicJSONNumber(m_discountPercentageTime));
			jsonObject.Put("discountPercentageCost", new LogicJSONNumber(m_discountPercentageCost));
			LogicJSONHelper.SetLogicData(jsonObject, "type", m_data);

			return jsonObject;
		}

		public LogicData GetData()
		{
			return m_data;
		}

		public int GetMinUpgradeLevel()
		{
			return m_minUpgradeLevel;
		}

		public int GetMaxUpgradeLevel()
		{
			return m_maxUpgradeLevel;
		}

		public override int GetDiscountPercentageTime()
		{
			return m_discountPercentageTime;
		}

		public override int GetDiscountPercentageCost()
		{
			return m_discountPercentageCost;
		}
	}
}