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

    public static class LogicClanProgressEventUtil
    {
        public static LogicCalendarEventClanProgress GetPlayerActiveContributionEvent(LogicLevel level, LogicClientAvatar avatar, int timestamp)
        {
            if (level == null || avatar == null)
            {
                return null;
            }

            LogicCalendarEventClanProgress calendarEvent =
                (LogicCalendarEventClanProgress) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventClanProgress.EVENT_TYPE);

            return calendarEvent != null && calendarEvent.IsActiveForPlayer(timestamp, avatar.GetTownHallLevel()) &&
                   calendarEvent.GetContributionStartTime() <= timestamp && calendarEvent.GetContributionEndTime() > timestamp
                ? calendarEvent
                : null;
        }

        public static void ClaimRewardSuccess(LogicLevel level, int eventId, LogicDataSlot reward, int tierIndex)
        {
            if (level.GetState() != 1 || level.GetCapitalDistrict() != null || level.GetPlayerAvatar()?.GetAllianceId() == null || reward == null)
            {
                return;
            }

            LogicClientAvatar avatar = level.GetPlayerAvatar();

            avatar.GetChangeListener()?.ClanProgressEventRewardDelivered(avatar.GetAllianceId(), eventId, tierIndex, reward, reward.GetCount());
            level.GetGameListener()?.ClanProgressEventRewardReceived(tierIndex, reward.GetData(), reward.GetCount(), 0);
        }

        public static void ClaimRewardFailed(LogicLevel level, int eventId, int tierIndex)
        {
            level.GetGameListener()?.ClanProgressEventRewardClaimFailed(tierIndex);
        }

        public static LogicCalendarEventClanProgress GetPlayerActiveEvent(LogicLevel level, LogicClientAvatar avatar, int timestamp)
        {
            if (level == null || avatar == null)
            {
                return null;
            }

            LogicCalendarEventClanProgress calendarEvent =
                (LogicCalendarEventClanProgress) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventClanProgress.EVENT_TYPE);

            return calendarEvent != null && calendarEvent.IsActiveForPlayer(timestamp, avatar.GetTownHallLevel()) ? calendarEvent : null;
        }

        public static bool CanContributeToEvent(LogicClientAvatar avatar, LogicCalendarEventClanProgress calendarEvent)
        {
            if (avatar == null || !avatar.IsInAlliance())
            {
                return false;
            }

            return avatar.GetLockedEventId() != calendarEvent.GetId() || !calendarEvent.HasClanLocking() || avatar.GetLockedAllianceId() == null ||
                   LogicLong.Equals(avatar.GetLockedAllianceId(), avatar.GetAllianceId());
        }

        public static bool CanClaimEventRewards(LogicClientAvatar avatar, int eventId)
        {
            return avatar != null && avatar.IsInAlliance() && avatar.GetLockedEventId() == eventId && avatar.GetLockedAllianceId() != null &&
                   LogicLong.Equals(avatar.GetLockedAllianceId(), avatar.GetAllianceId());
        }

        public static void ResourcesCollected(LogicLevel level, LogicClientAvatar avatar, LogicResourceData data, int count, int sourceType, LogicGameObject gameObject)
        {
            bool battle = sourceType >= 2 && sourceType <= 7;

            if (level == null || !battle && level.GetState() != 1 || avatar == null || !avatar.IsInAlliance())
            {
                return;
            }

            int timestamp = level.GetGameMode().GetCurrentTime();

            if (level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventClanProgress.EVENT_TYPE) is LogicCalendarEventClanProgress calendarEvent &&
                calendarEvent.IsActiveForPlayer(timestamp, avatar.GetTownHallLevel()) && calendarEvent.GetContributionStartTime() <= timestamp &&
                calendarEvent.GetContributionEndTime() > timestamp && count >= 1 && calendarEvent.GetSourceResource() == data &&
                !calendarEvent.IsExcludedSource(level, sourceType))
            {
                if (battle)
                {
                    timestamp = level.GetGameMode().GetStartTime();
                }

                int boost = calendarEvent.GetBoostStartTime() <= timestamp && calendarEvent.GetBoostEndTime() >= timestamp
                    ? calendarEvent.GetBoostPercentage() * count / 100
                    : 0;
                int bonus = LogicClanProgressEventUtil.IsSpecialCase(calendarEvent, level.GetBattleLog())
                    ? calendarEvent.GetBonusPercentageFromSpecialCases() * count / 100
                    : 0;

                count += boost + bonus;

                avatar.CommodityCountChangeHelper(0, LogicDataTables.GetClanEventResourceData(), count);

                if (gameObject != null)
                {
                    gameObject.GetListener().ResourcesCollected(LogicDataTables.GetClanEventResourceData(), count, false);
                }
            }
        }

        private static bool IsSpecialCase(LogicCalendarEventClanProgress calendarEvent, LogicBattleLog battleLog)
        {
            if (battleLog == null)
            {
                return false;
            }

            int starCount = calendarEvent.GetBonusProgressFromStarCount();

            if (starCount > 0 && 3 * battleLog.GetStage() + battleLog.GetStars() >= starCount)
            {
                return true;
            }

            LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < battleLog.GetCastedUnits().Size(); i++)
            {
                units.Add(battleLog.GetCastedUnits()[i].Clone());
            }

            battleLog.AddDeployedSquadMembers(units);

            for (int i = 0; i < units.Size(); i++)
            {
                if (calendarEvent.IsBonusProgressUnit(units[i].GetData()))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
