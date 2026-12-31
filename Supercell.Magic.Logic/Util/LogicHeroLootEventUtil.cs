namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Util;

    public static class LogicHeroLootEventUtil
    {
        public static void InitHeroLootForAttack(LogicLevel level, int timestamp)
        {
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!LogicProgressTrackEventUtil.IsEventLootAttack(level) || level.IsNpcVillage() || homeOwnerAvatar == null || playerAvatar == null)
            {
                return;
            }

            LogicCalendarEventHeroLoot calendarEvent =
                (LogicCalendarEventHeroLoot) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventHeroLoot.EVENT_TYPE);

            if (calendarEvent == null || !calendarEvent.IsActiveForPlayer(timestamp, playerAvatar.GetTownHallLevel()) ||
                calendarEvent.GetLootableResource() == null || calendarEvent.GetLootScale() < 1 || !LogicHeroFlag.IsEnabled(level))
            {
                return;
            }

            LogicArrayList<LogicGameObject> flags = level.GetGameObjectManagerAt(0).GetGameObjects(LogicGameObjectType.HERO_FLAG);
            int layout = level.GetActiveLayout(0);

            for (int i = 0; i < flags.Size(); i++)
            {
                LogicHeroFlag flag = (LogicHeroFlag) flags[i];
                LogicHeroData hero = flag.GetDefendingHero(layout, false);

                if (hero != null)
                {
                    int heroLevel = homeOwnerAvatar.GetUnitUpgradeLevel(hero) + LogicDataTables.GetHeroByName("Barbarian King", null).GetUpgradeLevelCount() -
                                 hero.GetUpgradeLevelCount() + 1;

                    flag.SetLoot((LogicResourceData) calendarEvent.GetLootableResource(), calendarEvent.GetLootScale() * heroLevel, calendarEvent.IsLootOnKill(), layout);
                }
            }
        }
    }
}
