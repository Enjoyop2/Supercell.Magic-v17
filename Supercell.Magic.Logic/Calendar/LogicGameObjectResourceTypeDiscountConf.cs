using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicGameObjectResourceTypeDiscountConf: what an event takes off everything that costs one resource.</summary>
	public class LogicGameObjectResourceTypeDiscountConf : LogicDiscountConf
	{
		private LogicData m_resourceData;
		private int m_discountPercentageTime;
		private int m_discountPercentageCost;

		public void Load(LogicJSONObject jsonObject)
		{
			m_discountPercentageTime = LogicJSONHelper.GetInt(jsonObject, "discountPercentageTime", 0);
			m_discountPercentageCost = LogicJSONHelper.GetInt(jsonObject, "discountPercentageCost", 0);
			m_resourceData = LogicJSONHelper.GetLogicData(jsonObject, "resource");
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("discountPercentageTime", new LogicJSONNumber(m_discountPercentageTime));
			jsonObject.Put("discountPercentageCost", new LogicJSONNumber(m_discountPercentageCost));
			LogicJSONHelper.SetLogicData(jsonObject, "resource", m_resourceData);

			return jsonObject;
		}

		public LogicData GetResourceData()
		{
			return m_resourceData;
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