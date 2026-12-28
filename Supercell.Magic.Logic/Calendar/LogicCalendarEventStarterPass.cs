namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicCalendarEventStarterPass: a pass without end whose tasks open with the town hall level.</summary>
    public class LogicCalendarEventStarterPass : LogicCalendarEventBattlePassSeason
    {
        public new const int EVENT_TYPE = 45;

        protected override void LoadSeason(LogicJSONObject jsonObject)
        {
            LogicBattlePassSeason season = this.GetSeason();

            season.Type = LogicBattlePassSeason.TYPE_STARTER_PASS;
            this.LoadTasks(jsonObject.GetJSONArray("th"));
            this.LoadRewardTiers(jsonObject.GetJSONArray("rewardTiers"));
            season.MinimumTownHall = LogicJSONHelper.GetInt(jsonObject, "minTH", 0);
            season.MaximumTownHall = LogicJSONHelper.GetInt(jsonObject, "maxTH", 0);
            season.SeasonFlag200 = LogicJSONHelper.GetBool(jsonObject, "resourceScalingEnabled");
        }

        protected override void SaveSeason(LogicJSONObject jsonObject)
        {
            this.SaveTasks(jsonObject, "th");
            this.SaveRewardTiers(jsonObject);
            this.SaveLimits(jsonObject);
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventStarterPass.EVENT_TYPE;
        }
    }
}
