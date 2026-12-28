namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    public static class LogicCalendarEventFactory
    {
        public static LogicCalendarEvent CreateByType(int type)
        {
            switch (type)
            {
                case LogicCalendarEvent.EVENT_TYPE_BASE:
                    return new LogicCalendarEvent();
                case LogicCalendarEvent.EVENT_TYPE_OFFER:
                    return new LogicCalendarEventOffer();
                case LogicCalendarEvent.EVENT_TYPE_DUEL_LOOT_LIMIT:
                    return new LogicDuelLootLimitCalendarEvent();
                case LogicCalendarEventGemDonation.EVENT_TYPE:
                    return new LogicCalendarEventGemDonation();
                case LogicCalendarEventSkin.EVENT_TYPE:
                    return new LogicCalendarEventSkin();
                case LogicCalendarEventVillageBackground.EVENT_TYPE:
                    return new LogicCalendarEventVillageBackground();
                case LogicSuperTroopDiscountEvent.EVENT_TYPE:
                    return new LogicSuperTroopDiscountEvent();
                case LogicSuperTroopUnlockEvent.EVENT_TYPE:
                    return new LogicSuperTroopUnlockEvent();
                case LogicEnableSkinPurchaseEvent.EVENT_TYPE:
                    return new LogicEnableSkinPurchaseEvent();
                case LogicEnableVillageBackgroundPurchaseEvent.EVENT_TYPE:
                    return new LogicEnableVillageBackgroundPurchaseEvent();
                case LogicCalendarEventArmyCookbookRecipe.EVENT_TYPE:
                    return new LogicCalendarEventArmyCookbookRecipe();
                case LogicCalendarEventEnableArmyCookbookRecipe.EVENT_TYPE:
                    return new LogicCalendarEventEnableArmyCookbookRecipe();
                case LogicCalendarEventWarLeague.EVENT_TYPE:
                    return new LogicCalendarEventWarLeague();
                case LogicCalendarEventAllianceGames.EVENT_TYPE:
                    return new LogicCalendarEventAllianceGames();
                case LogicCalendarEventTraderOffer.EVENT_TYPE:
                    return new LogicCalendarEventTraderOffer();
                case LogicCalendarEventPrizeShop.EVENT_TYPE:
                    return new LogicCalendarEventPrizeShop();
                case LogicCalendarEventTemporaryWorker.EVENT_TYPE:
                    return new LogicCalendarEventTemporaryWorker();
                case LogicCalendarEventTemporaryResearcher.EVENT_TYPE:
                    return new LogicCalendarEventTemporaryResearcher();
                case LogicEsportsTournamentEvent.EVENT_TYPE:
                    return new LogicEsportsTournamentEvent();
                case LogicCalendarEvent.EVENT_TYPE_TASK:
                    return new LogicCalendarEventTask();
                case LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE:
                    return new LogicCalendarEventTaskNpcChallenge();
                case LogicCalendarEventBattlePassSeason.EVENT_TYPE:
                    return new LogicCalendarEventBattlePassSeason();
                case LogicCalendarEventStarterPass.EVENT_TYPE:
                    return new LogicCalendarEventStarterPass();
                case LogicCalendarEventCapitalRaid.EVENT_TYPE:
                    return new LogicCalendarEventCapitalRaid();
                case LogicCalendarEventReengagement.EVENT_TYPE:
                    return new LogicCalendarEventReengagement();
                case LogicCalendarEventDailyLogin.EVENT_TYPE:
                    return new LogicCalendarEventDailyLogin();
                case LogicCalendarEventReengagementHub.EVENT_TYPE:
                    return new LogicCalendarEventReengagementHub();
                case LogicCalendarEventEnableHeroes.EVENT_TYPE:
                    return new LogicCalendarEventEnableHeroes();
                case LogicCalendarEventHiddenTreasure.EVENT_TYPE:
                    return new LogicCalendarEventHiddenTreasure();
                case LogicCalendarEvent.EVENT_TYPE_GAME_OBJECT_DISCOUNT:
                    return new LogicCalendarEventGameObjectDiscount();
                case LogicCalendarEventSpecialBuilding.EVENT_TYPE:
                    return new LogicCalendarEventSpecialBuilding();
                case LogicCalendarEventSeasonalDefense.EVENT_TYPE:
                    return new LogicCalendarEventSeasonalDefense();
                case LogicCalendarEventHeroLoot.EVENT_TYPE:
                    return new LogicCalendarEventHeroLoot();
                case LogicCalendarEventProgressTrack.EVENT_TYPE:
                    return new LogicCalendarEventProgressTrack();
                case LogicCalendarEventStreak.EVENT_TYPE:
                    return new LogicCalendarEventStreak();
                case LogicAnniversaryEvent.EVENT_TYPE:
                    return new LogicAnniversaryEvent();
                case LogicCalendarEventGenericTest.EVENT_TYPE:
                    return new LogicCalendarEventGenericTest();
                case LogicChallengeCampaignEvent.EVENT_TYPE:
                    return new LogicChallengeCampaignEvent();
                case LogicCalendarEventResourceFest.EVENT_TYPE:
                    return new LogicCalendarEventResourceFest();
                case LogicCalendarEventClanProgress.EVENT_TYPE:
                    return new LogicCalendarEventClanProgress();
                case >= 5 and <= 55:
                    // Event types that are not reconstructed yet still count for the checksum of LogicCalendar.
                    return new LogicCalendarEvent();
                default:
                    Debugger.Warning("Unknown calendar event type!");
                    return null;
            }
        }

        public static LogicCalendarEvent LoadFromJSON(LogicJSONObject jsonObject, LogicCalendarErrorHandler errorHandler)
        {
            LogicCalendarEvent calendarEvent = LogicCalendarEventFactory.CreateByType(LogicJSONHelper.GetInt(jsonObject, "type", 0));
            if (calendarEvent == null)
                return null;

            if (errorHandler != null)
            {
                calendarEvent.SetErrorHandler(errorHandler);
            }

            calendarEvent.Init(jsonObject);
            return calendarEvent;
        }
    }
}