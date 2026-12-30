using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicGameObjectResourceTypeDiscountConf: what an event takes off everything that costs one resource.</summary>
	public class LogicGameObjectResourceTypeDiscountConf : LogicDiscountConf
	{
		private int
			i_discountPercentageTime,
			i_discountPercentageCost;

		private LogicData m_resourceData;

		public void Load(LogicJSONObject jsonObject)
		{
			i_discountPercentageTime = LogicJSONHelper.GetInt(jsonObject, "discountPercentageTime", 0);
			i_discountPercentageCost = LogicJSONHelper.GetInt(jsonObject, "discountPercentageCost", 0);
			m_resourceData = LogicJSONHelper.GetLogicData(jsonObject, "resource");
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("discountPercentageTime", new LogicJSONNumber(i_discountPercentageTime));
			jsonObject.Put("discountPercentageCost", new LogicJSONNumber(i_discountPercentageCost));
			LogicJSONHelper.SetLogicData(jsonObject, "resource", m_resourceData);

			return jsonObject;
		}

		public LogicData GetResourceData() =>
			m_resourceData;

		public override int GetDiscountPercentageTime() =>
			i_discountPercentageTime;

		public override int GetDiscountPercentageCost() =>
			i_discountPercentageCost;
	}
}