namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarEventStarterPass : LogicCalendarEventBattlePassSeason
    {
        public new const int EVENT_TYPE = 45;

        protected override void LoadSeason(LogicJSONObject jsonObject)
        {
            LogicBattlePassSeason season = this.GetSeason();

            season.SetSeasonType(LogicBattlePassSeason.TYPE_STARTER_PASS);
            this.LoadTasks(jsonObject.GetJSONArray("th"));
            this.LoadRewardTiers(jsonObject.GetJSONArray("rewardTiers"));
            season.SetMinimumTownHall(LogicJSONHelper.GetInt(jsonObject, "minTH", 0));
            season.SetMaximumTownHall(LogicJSONHelper.GetInt(jsonObject, "maxTH", 0));
            season.SetResourceScalingEnabled(LogicJSONHelper.GetBool(jsonObject, "resourceScalingEnabled"));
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
