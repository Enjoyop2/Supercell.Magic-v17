using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicForgeDiscountConf: what an event takes off the time and the cost of the forge.</summary>
	public class LogicForgeDiscountConf : LogicDiscountConf
	{
		private int i_minForgeTier;
		private int i_maxForgeTier;
		private int i_discountPercentageTime;
		private int i_discountPercentageCost;

		public void Load(LogicJSONObject jsonObject)
		{
			i_minForgeTier = LogicJSONHelper.GetInt(jsonObject, "minForgeTier", 0);
			i_maxForgeTier = LogicJSONHelper.GetInt(jsonObject, "maxForgeTier", 0);
			i_discountPercentageTime = LogicJSONHelper.GetInt(jsonObject, "discountPercentageTime", 0);
			i_discountPercentageCost = LogicJSONHelper.GetInt(jsonObject, "discountPercentageCost", 0);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("minForgeTier", new LogicJSONNumber(i_minForgeTier));
			jsonObject.Put("maxForgeTier", new LogicJSONNumber(i_maxForgeTier));
			jsonObject.Put("discountPercentageTime", new LogicJSONNumber(i_discountPercentageTime));
			jsonObject.Put("discountPercentageCost", new LogicJSONNumber(i_discountPercentageCost));

			return jsonObject;
		}

		public int GetMinForgeTier()
		{
			return i_minForgeTier;
		}

		public int GetMaxForgeTier()
		{
			return i_maxForgeTier;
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