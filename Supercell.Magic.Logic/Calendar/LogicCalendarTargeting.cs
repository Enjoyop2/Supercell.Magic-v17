using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	public class LogicCalendarTargeting
	{
		private int i_minTownHallLevel;
		private int i_maxTownHallLevel;
		private int i_minGemsLevel;
		private int i_maxGemsLevel;

		public LogicCalendarTargeting(LogicJSONObject jsonObject)
		{
			Load(jsonObject);
		}

		public void Load(LogicJSONObject jsonObject)
		{
			Debugger.DoAssert(jsonObject != null, "Unable to load targeting");

			i_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 0);
			i_maxTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "maxTownHallLevel", 0x7FFFFFFF);
			i_minGemsLevel = LogicJSONHelper.GetInt(jsonObject, "minGemsPurchased", 0);
			i_maxGemsLevel = LogicJSONHelper.GetInt(jsonObject, "maxGemsPurchased", 0x7FFFFFFF);
		}

		public void Save(LogicJSONObject jsonObject)
		{
			Debugger.DoAssert(jsonObject != null, "Unable to save targeting");

			jsonObject.Put("minTownHallLevel", new LogicJSONNumber(i_minTownHallLevel));
			jsonObject.Put("maxTownHallLevel", new LogicJSONNumber(i_maxTownHallLevel));
			jsonObject.Put("minGemsPurchased", new LogicJSONNumber(i_minGemsLevel));
			jsonObject.Put("maxGemsPurchased", new LogicJSONNumber(i_maxGemsLevel));
		}

		public bool Test(LogicAvatar avatar)
		{
			if (avatar == null || !avatar.IsClientAvatar())
			{
				return true;
			}

			int townHallLevel = avatar.GetTownHallLevel();
			int purchasedDiamonds = ((LogicClientAvatar)avatar).GetCumulativePurchasedDiamonds();

			return townHallLevel + 1 >= i_minTownHallLevel && townHallLevel < i_maxTownHallLevel &&
				   purchasedDiamonds >= i_minGemsLevel && purchasedDiamonds <= i_maxGemsLevel;
		}
	}
}