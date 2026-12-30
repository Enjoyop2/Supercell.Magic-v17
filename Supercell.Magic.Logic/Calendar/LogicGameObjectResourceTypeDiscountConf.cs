using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicGameObjectResourceTypeDiscountConf: what an event takes off everything that costs one resource.</summary>
	public class LogicGameObjectResourceTypeDiscountConf : LogicDiscountConf
	{
		private LogicData m_resourceData;
		private int i_discountPercentageTime;
		private int i_discountPercentageCost;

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

		public LogicData GetResourceData()
		{
			return m_resourceData;
		}

		public override int GetDiscountPercentageTime()
		{
			return i_discountPercentageTime;
		}

		public override int GetDiscountPercentageCost()
		{
			return i_discountPercentageCost;
		}
	}
}