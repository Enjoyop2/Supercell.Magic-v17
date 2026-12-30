using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicForgeDiscountConf: what an event takes off the time and the cost of the forge.</summary>
	public class LogicForgeDiscountConf : LogicDiscountConf
	{
		private int m_minForgeTier;
		private int m_maxForgeTier;
		private int m_discountPercentageTime;
		private int m_discountPercentageCost;

		public void Load(LogicJSONObject jsonObject)
		{
			m_minForgeTier = LogicJSONHelper.GetInt(jsonObject, "minForgeTier", 0);
			m_maxForgeTier = LogicJSONHelper.GetInt(jsonObject, "maxForgeTier", 0);
			m_discountPercentageTime = LogicJSONHelper.GetInt(jsonObject, "discountPercentageTime", 0);
			m_discountPercentageCost = LogicJSONHelper.GetInt(jsonObject, "discountPercentageCost", 0);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("minForgeTier", new LogicJSONNumber(m_minForgeTier));
			jsonObject.Put("maxForgeTier", new LogicJSONNumber(m_maxForgeTier));
			jsonObject.Put("discountPercentageTime", new LogicJSONNumber(m_discountPercentageTime));
			jsonObject.Put("discountPercentageCost", new LogicJSONNumber(m_discountPercentageCost));

			return jsonObject;
		}

		public int GetMinForgeTier()
		{
			return m_minForgeTier;
		}

		public int GetMaxForgeTier()
		{
			return m_maxForgeTier;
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