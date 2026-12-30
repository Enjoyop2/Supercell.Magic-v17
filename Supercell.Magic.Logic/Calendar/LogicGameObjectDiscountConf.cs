using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicGameObjectDiscountConf: what an event takes off the upgrades of one object.</summary>
	public class LogicGameObjectDiscountConf : LogicDiscountConf
	{
		private int
			i_minUpgradeLevel,
			i_maxUpgradeLevel,
			i_discountPercentageTime,
			i_discountPercentageCost;

		private LogicData m_data;

		public void Load(LogicJSONObject jsonObject)
		{
			i_minUpgradeLevel = LogicJSONHelper.GetInt(jsonObject, "minUpgradeLevel", 0);
			i_maxUpgradeLevel = LogicJSONHelper.GetInt(jsonObject, "maxUpgradeLevel", 0);
			i_discountPercentageTime = LogicJSONHelper.GetInt(jsonObject, "discountPercentageTime", 0);
			i_discountPercentageCost = LogicJSONHelper.GetInt(jsonObject, "discountPercentageCost", 0);
			m_data = LogicJSONHelper.GetLogicData(jsonObject, "type");
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("minUpgradeLevel", new LogicJSONNumber(i_minUpgradeLevel));
			jsonObject.Put("maxUpgradeLevel", new LogicJSONNumber(i_maxUpgradeLevel));
			jsonObject.Put("discountPercentageTime", new LogicJSONNumber(i_discountPercentageTime));
			jsonObject.Put("discountPercentageCost", new LogicJSONNumber(i_discountPercentageCost));
			LogicJSONHelper.SetLogicData(jsonObject, "type", m_data);

			return jsonObject;
		}

		public LogicData GetData() =>
			m_data;

		public int GetMinUpgradeLevel() =>
			i_minUpgradeLevel;

		public int GetMaxUpgradeLevel() =>
			i_maxUpgradeLevel;

		public override int GetDiscountPercentageTime() =>
			i_discountPercentageTime;

		public override int GetDiscountPercentageCost() =>
			i_discountPercentageCost;
	}
}