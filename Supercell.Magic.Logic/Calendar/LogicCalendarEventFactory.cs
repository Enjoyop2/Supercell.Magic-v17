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
                case LogicCalendarEventGameEvent.EVENT_TYPE:
                    return new LogicCalendarEventGameEvent();
                case LogicCalendarEventBattleOptions.EVENT_TYPE:
                    return new LogicCalendarEventBattleOptions();
                case LogicCalendarEventHeroProgression.EVENT_TYPE:
                    return new LogicCalendarEventHeroProgression();
                case LogicCalendarEventCollectionOffer.EVENT_TYPE:
                    return new LogicCalendarEventCollectionOffer();
                case LogicCalendarEventCollectionSeason.EVENT_TYPE:
                    return new LogicCalendarEventCollectionSeason();
                case LogicCalendarEventCrafting.EVENT_TYPE:
                    return new LogicCalendarEventCrafting();
                case LogicCalendarEventSeasonPassCatchUp.EVENT_TYPE:
                    return new LogicCalendarEventSeasonPassCatchUp();
                case LogicCalendarEventSeasonPass.EVENT_TYPE:
                    return new LogicCalendarEventSeasonPass();
                case LogicCalendarEventChainOffer.EVENT_TYPE:
                    return new LogicCalendarEventChainOffer();
                case LogicCalendarEventBattleFastForward.EVENT_TYPE:
                    return new LogicCalendarEventBattleFastForward();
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
                case 6:
                    return new LogicCalendarEventConfiguration(type, "logoAlign", "jingleFile");
                case 10 or 27:
                    return new LogicCalendarEventConfiguration(type, "titleTID", "bodyTextTID", "buttonTID", "buttonActionLink", "showTimer");
                case LogicCalendarEventSpecialObstacle.EVENT_TYPE:
                    return new LogicCalendarEventSpecialObstacle();
                case 25:
                    return new LogicCalendarEventConfiguration(type, "key");
                case 31:
                    return new LogicCalendarEventConfiguration(type, "billingPackage", "order", "diamondCountOverride", "additionalValue");
                case 35:
                    return new LogicCalendarEventConfiguration(type, "gameEvent");
                case 41:
                    return new LogicCalendarEventConfiguration(type, "buttonActionLink", "buttonExportName", "placementHudInstanceName");
                case 44:
                    return new LogicCalendarEventConfiguration(type, "TOSId", "TOSCustomTextNewPlayer", "TOSCustomTextOldPlayer",
                        "TOSCustomTitleNewPlayer", "TOSCustomTitleOldPlayer");
                case 57:
                    return new LogicCalendarEventConfiguration(type, "specialAbilityConfig");
                case 58:
                    return new LogicCalendarEventConfiguration(type, "exportName", "minTownHall", "idleAnimationStart", "idleAnimationEnd",
                        "notifyAnimationStart", "notifyAnimationEnd", "villageObjectSlot", "positionSlot", "buildingSelectedSound", "lastNotifyTime");
                case 60 or 61:
                    return new LogicCalendarEventConfiguration(type, "config");
                case LogicCalendarEventBoostedObjects.EVENT_TYPE:
                    return new LogicCalendarEventBoostedObjects();
                case 62:
                    return new LogicCalendarEventConfiguration(type, "weatherEffect", "overrideObstacles");
                case 65:
                    return new LogicCalendarEventConfiguration(type, "cooldownHours", "maxPromptCount", "minTownHallLevel", "triggerConfigs");
                case 66:
                    return new LogicCalendarEventConfiguration(type, "defaultGroups", "enableDarkening", "extraWidth");
                case LogicCalendarEventEconomyValueOverride.EVENT_TYPE:
                    return new LogicCalendarEventEconomyValueOverride();
                case 71:
                    return new LogicCalendarEventConfiguration(type, "Priority", "NotificationOverrides");
                case 73:
                    return new LogicCalendarEventConfiguration(type, "useArrowsForBtns", "useArrowsForGos", "useHudOverlay");
                case 77:
                    return new LogicCalendarEventConfiguration(type, "activeInBuilderBase", "activeInHomeVillage", "cloneCount",
                        "deployDelayMaxMs", "deployDelayMinMs", "speedPercentMax", "speedPercentMin", "use3DSkin");
                case LogicCalendarEventStoreGroupOverride.EVENT_TYPE:
                    return new LogicCalendarEventStoreGroupOverride();
                case LogicCalendarEventTutorialOverride.EVENT_TYPE:
                    return new LogicCalendarEventTutorialOverride();
                case LogicCalendarEventAudioOverride.EVENT_TYPE:
                    return new LogicCalendarEventAudioOverride();
                case 14 or 23 or 78:
                    return new LogicCalendarEventConfiguration(type);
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