namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class LogicProgressTrackEventUtil
    {
        private const int EVENT_VARIABLE = 126;
        private const int EVENT_FINISHED_VARIABLE = 130;
        public const int BOOSTED_TROOP_VARIABLE = 140;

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

        public static bool IsEventLootAttack(LogicLevel level)
        {
            return level.GetCapitalDistrict() == null && level.GetVillageType() == 0 && level.GetState() is 2 or 5 && level.GetMatchType() is 1 or 4 or 10 or 15;
        }

        public static void InitLootForAttack(LogicLevel level, int timestamp)
        {
            LogicCalendarEventProgressTrack calendarEvent =
                LogicProgressTrackEventUtil.IsEventLootAttack(level) ? LogicProgressTrackEventUtil.GetPlayerActiveEventTrack(level, timestamp) : null;

            if (calendarEvent == null)
            {
                return;
            }

            calendarEvent.InitLootCycle(level.GetGameMode().GetCurrentTime());

            int remainingCount = LogicProgressTrackEventUtil.ApplyLeagueBonus(level, calendarEvent,
                                                                              calendarEvent.GetTotalResourceAmount(level.GetGameMode().GetCurrentTime()));

            if (remainingCount >= 1)
            {
                LogicArrayList<LogicBuilding> buildings = level.GetSelectionManager().GetSelection(calendarEvent.GetSelectionConfig(), timestamp);

                for (int i = 0; i < buildings.Size(); i++)
                {
                    int count = remainingCount / (buildings.Size() - i);

                    buildings[i].SetEventResourceAmount(count);
                    buildings[i].SetRemainingEventResourceAmount(count);
                    remainingCount -= count;
                }
            }
        }

        private static int ApplyLeagueBonus(LogicLevel level, LogicCalendarEventProgressTrack calendarEvent, int count)
        {
            return count >= 1 && level.GetMatchType() is 10 or 15 ? count + (calendarEvent.GetBonusLootPctInLegendLeague() * count + 50) / 100 : count;
        }

        public static void StealLoot(LogicGameObject gameObject, int hp, int maxHp)
        {
            if (maxHp < 1 || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return;
            }

            LogicBuilding building = (LogicBuilding) gameObject;

            if (building.GetEventResourceAmount() >= 1 && building.GetRemainingEventResourceAmount() >= 1)
            {
                int remainingCount = LogicMath.Max((maxHp + building.GetEventResourceAmount() * hp - 1) / maxHp, 0);
                int stolenCount = building.GetRemainingEventResourceAmount() - remainingCount;

                if (stolenCount >= 1)
                {
                    LogicLevel level = building.GetLevel();
                    LogicResourceData resourceData = LogicDataTables.GetSourElixirData();

                    level.GetBattleLog().IncreaseStolenResourceCount(resourceData, stolenCount, 0);
                    building.GetListener().ResourcesCollected(resourceData, stolenCount, true);
                    level.GetVisitorAvatar().CommodityCountChangeHelper(0, resourceData, stolenCount);
                    building.SetRemainingEventResourceAmount(remainingCount);
                    level.SetStolenEventTokens(level.GetStolenEventTokens() + stolenCount);
                }
            }
        }

        public static void HandleLootForBattleEnd(LogicLevel level, int timestamp)
        {
            LogicCalendarEventProgressTrack calendarEvent =
                LogicProgressTrackEventUtil.IsEventLootAttack(level) ? LogicProgressTrackEventUtil.GetPlayerActiveEventTrack(level, timestamp) : null;

            if (calendarEvent == null)
            {
                return;
            }

            LogicResourceData resourceData = LogicDataTables.GetSourElixirData();
            LogicBattleLog battleLog = level.GetBattleLog();

            int stolenCount = battleLog.GetStolenResource(resourceData);
            int starCount = LogicProgressTrackEventUtil.ApplyLeagueBonus(level, calendarEvent,
                                                                         calendarEvent.GetLootForStars(battleLog.GetStars(), level.GetGameMode().GetCurrentTime()));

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
