using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventStarterPass: a pass without end whose tasks open with the town hall level.</summary>
	public class LogicCalendarEventStarterPass : LogicCalendarEventBattlePassSeason
	{
		public new const int EVENT_TYPE = 45;

		protected override void LoadSeason(LogicJSONObject jsonObject)
		{
			LogicBattlePassSeason season = GetSeason();

			season.Type = LogicBattlePassSeason.TYPE_STARTER_PASS;
			LoadTasks(jsonObject.GetJSONArray("th"));
			LoadRewardTiers(jsonObject.GetJSONArray("rewardTiers"));
			season.MinimumTownHall = LogicJSONHelper.GetInt(jsonObject, "minTH", 0);
			season.MaximumTownHall = LogicJSONHelper.GetInt(jsonObject, "maxTH", 0);
			season.SeasonFlag200 = LogicJSONHelper.GetBool(jsonObject, "resourceScalingEnabled");
		}

		protected override void SaveSeason(LogicJSONObject jsonObject)
		{
			SaveTasks(jsonObject, "th");
			SaveRewardTiers(jsonObject);
			SaveLimits(jsonObject);
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventStarterPass.EVENT_TYPE;
		}
	}
}