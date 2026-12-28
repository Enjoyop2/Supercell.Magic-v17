namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicProgressTrackEventUtil: the resource of the event that battles bring.</summary>
    public static class LogicProgressTrackEventUtil
    {
        private const int EVENT_VARIABLE = 126;
        private const int EVENT_FINISHED_VARIABLE = 130;
        public const int BOOSTED_TROOP_VARIABLE = 140;

        /// <returns>The event of the player at home or in an attack. Null once its track has ended.</returns>
        public static LogicCalendarEventProgressTrack GetPlayerActiveEventTrack(LogicLevel level, int timestamp)
        {
            if (level.IsNpcVillage())
            {
                return null;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null || playerAvatar == level.GetHomeOwnerAvatar())
            {
                return level.GetProgressTrackEventManager().IsEventTrackActive() ? level.GetProgressTrackEventManager().GetActiveEvent() : null;
            }

            if (playerAvatar.GetVariableById(LogicProgressTrackEventUtil.EVENT_FINISHED_VARIABLE) != 0)
            {
                return null;
            }

            return level.GetCalendar().GetCalendarEventById(playerAvatar.GetVariableById(LogicProgressTrackEventUtil.EVENT_VARIABLE)) is LogicCalendarEventProgressTrack calendarEvent &&
                   calendarEvent.IsActiveForPlayer(timestamp, playerAvatar.GetTownHallLevel()) && calendarEvent.GetProgressTrackEndTime() >= timestamp
                ? calendarEvent
                : null;
        }

        /// <summary>The attacker gets the event resource of a building with the hitpoints that the building loses.</summary>
        public static void StealLoot(LogicGameObject gameObject, int hp, int maxHp)
        {
            if (maxHp < 1 || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return;
            }

            LogicBuilding building = (LogicBuilding) gameObject;

            if (building.GetValue512() >= 1 && building.GetValue516() >= 1)
            {
                int remainingCount = LogicMath.Max((maxHp + building.GetValue512() * hp - 1) / maxHp, 0);
                int stolenCount = building.GetValue516() - remainingCount;

                if (stolenCount >= 1)
                {
                    LogicLevel level = building.GetLevel();
                    LogicResourceData resourceData = LogicDataTables.GetSourElixirData();

                    level.GetBattleLog().IncreaseStolenResourceCount(resourceData, stolenCount, 0);
                    building.GetListener().ResourcesCollected(resourceData, stolenCount, true);
                    level.GetVisitorAvatar().CommodityCountChangeHelper(0, resourceData, stolenCount);
                    building.SetValue516(remainingCount);
                    level.SetValue1392(level.GetValue1392() + stolenCount);
                }
            }
        }

        /// <summary>After a real attack on a home: the stars bring some of the resource, and the troop of the event adds a part of everything that was won.</summary>
        public static void HandleLootForBattleEnd(LogicLevel level, int timestamp)
        {
            LogicCalendarEventProgressTrack calendarEvent = LogicProgressTrackEventUtil.GetPlayerActiveEventTrack(level, timestamp);

            if (calendarEvent == null)
            {
                return;
            }

            LogicResourceData resourceData = LogicDataTables.GetSourElixirData();
            LogicBattleLog battleLog = level.GetBattleLog();

            int stolenCount = battleLog.GetStolenResource(resourceData);
            int starCount = calendarEvent.GetLootForStars(battleLog.GetStars(), level.GetGameMode().GetCurrentTime());

            if (level.GetMatchType() == 10)
            {
                starCount += (calendarEvent.GetBonusLootPctInLegendLeague() * starCount + 50) / 100;
            }

            if (starCount >= 1)
            {
                battleLog.IncreaseStolenResourceCount(resourceData, starCount, 0);
                level.GetVisitorAvatar().CommodityCountChangeHelper(0, resourceData, starCount);
            }

            if (calendarEvent.GetLootBonusTroop() != null && battleLog.IsDeployed(calendarEvent.GetLootBonusTroop()))
            {
                int bonusCount = (calendarEvent.GetLootBonusTroopPercentage() * (starCount + stolenCount) + 50) / 100;

                if (bonusCount >= 1)
                {
                    battleLog.IncreaseStolenResourceCount(resourceData, bonusCount, 0);
                    level.GetVisitorAvatar().CommodityCountChangeHelper(0, resourceData, bonusCount);
                }
            }
        }
    }
}
