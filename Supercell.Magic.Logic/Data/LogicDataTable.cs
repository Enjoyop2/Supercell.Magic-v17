namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class LogicDataTable
    {
        private LogicDataType m_tableIndex;
        private string m_tableName;
        private bool m_loaded;
        private bool m_loaded2;

        protected CSVTable m_table;
        protected LogicArrayList<LogicData> m_items;

        public LogicDataTable(CSVTable table, LogicDataType index)
        {
            this.m_tableIndex = index;
            this.m_table = table;
            this.m_items = new LogicArrayList<LogicData>();

            this.LoadTable();
        }

        public void Destruct()
        {
            this.m_items.Destruct();
            this.m_tableName = null;
            this.m_tableIndex = 0;
        }

        public void LoadTable()
        {
            for (int i = 0, j = this.m_table.GetRowCount(); i < j; i++)
            {
                this.AddItem(this.m_table.GetRowAt(i));
            }
        }

        public void SetTable(CSVTable table)
        {
            this.m_table = table;

            for (int i = 0; i < table.GetRowCount(); i++)
            {
                CSVRow row = table.GetRowAt(i);
                int column = row.GetColumnIndexByName(LogicData.GlobalIdColumn);
                int slot = column >= 0 ? GlobalID.GetInstanceID(row.GetIntegerValueAt(column, 0)) : i;
                this.m_items[slot].SetCSVRow(row);
            }
        }

        public void AddItem(CSVRow row)
        {
            LogicData item = this.CreateItem(row);
            int slot = item.GetInstanceID();
            if (GlobalID.GetClassID(item.GetGlobalID()) != (int) this.m_tableIndex + 1)
                Debugger.Error($"Invalid GlobalID {item.GetGlobalID()} for {this.m_table.GetFileName()}");

            while (this.m_items.Size() <= slot)
                this.m_items.Add(null);

            if (this.m_items[slot] != null)
                Debugger.Error($"Duplicate GlobalID {item.GetGlobalID()} in {this.m_table.GetFileName()}");

            this.m_items[slot] = item;
        }

        public LogicData CreateItem(CSVRow row)
        {
            LogicData data = null;

            switch (this.m_tableIndex)
            {
                case LogicDataType.BUILDING:
                {
                    data = new LogicBuildingData(row, this);
                    break;
                }

                case LogicDataType.LOCALE:
                {
                    data = new LogicLocaleData(row, this);
                    break;
                }

                case LogicDataType.RESOURCE:
                {
                    data = new LogicResourceData(row, this);
                    break;
                }

                case LogicDataType.CHARACTER:
                {
                    data = new LogicCharacterData(row, this);
                    break;
                }

                case LogicDataType.ANIMATION:
                {
                    data = new LogicAnimationData(row, this);
                    break;
                }

                case LogicDataType.PROJECTILE:
                {
                    data = new LogicProjectileData(row, this);
                    break;
                }

                case LogicDataType.BUILDING_CLASS:
                {
                    data = new LogicBuildingClassData(row, this);
                    break;
                }

                case LogicDataType.OBSTACLE:
                {
                    data = new LogicObstacleData(row, this);
                    break;
                }

                case LogicDataType.EFFECT:
                {
                    data = new LogicEffectData(row, this);
                    break;
                }

                case LogicDataType.PARTICLE_EMITTER:
                {
                    data = new LogicParticleEmitterData(row, this);
                    break;
                }

                case LogicDataType.EXPERIENCE_LEVEL:
                {
                    data = new LogicExperienceLevelData(row, this);
                    break;
                }

                case LogicDataType.TRAP:
                {
                    data = new LogicTrapData(row, this);
                    break;
                }

                case LogicDataType.ALLIANCE_BADGE:
                {
                    data = new LogicAllianceBadgeData(row, this);
                    break;
                }

                case LogicDataType.GLOBAL:
                case LogicDataType.CLIENT_GLOBAL:
                {
                    data = new LogicGlobalData(row, this);
                    break;
                }

                case LogicDataType.TOWNHALL_LEVEL:
                {
                    data = new LogicTownhallLevelData(row, this);
                    break;
                }

                case LogicDataType.ALLIANCE_PORTAL:
                {
                    data = new LogicAlliancePortalData(row, this);
                    break;
                }

                case LogicDataType.NPC:
                {
                    data = new LogicNpcData(row, this);
                    break;
                }

                case LogicDataType.DECO:
                {
                    data = new LogicDecoData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_RUIN:
                {
                    data = new LogicCompoundBuildingData(row, this);
                    break;
                }

                case LogicDataType.BUILDING_PART:
                {
                    data = new LogicBuildingPartData(row, this);
                    break;
                }

                case LogicDataType.BUILDING_PART_LAYOUT:
                {
                    data = new LogicBuildingPartLayoutData(row, this);
                    break;
                }

                case LogicDataType.SPECIAL_ABILITY:
                {
                    data = new LogicSpecialAbilityData(row, this);
                    break;
                }

                case LogicDataType.SEASONAL_DEFENSE:
                {
                    data = new LogicSeasonalDefenseData(row, this);
                    break;
                }

                case LogicDataType.SEASONAL_DEFENSE_MODULE:
                {
                    data = new LogicSeasonalDefenseModuleData(row, this);
                    break;
                }

                case LogicDataType.SEASONAL_DEFENSE_ARCHETYPE:
                {
                    data = new LogicSeasonalDefenseArchetypeData(row, this);
                    break;
                }

                case LogicDataType.MINI_LEVEL:
                {
                    data = new LogicMiniLevelData(row, this);
                    break;
                }

                case LogicDataType.WEAPON:
                {
                    data = new LogicWeaponData(row, this);
                    break;
                }

                case LogicDataType.HERO_FLAG:
                {
                    data = new LogicHeroFlagData(row, this);
                    break;
                }

                case LogicDataType.RESOURCE_PACK:
                {
                    data = new LogicResourcePackData(row, this);
                    break;
                }

                case LogicDataType.SHIELD:
                {
                    data = new LogicShieldData(row, this);
                    break;
                }

                case LogicDataType.MISSION:
                {
                    data = new LogicMissionData(row, this);
                    break;
                }

                case LogicDataType.BILLING_PACKAGE:
                {
                    data = new LogicBillingPackageData(row, this);
                    break;
                }

                case LogicDataType.ACHIEVEMENT:
                {
                    data = new LogicAchievementData(row, this);
                    break;
                }

                case LogicDataType.SPELL:
                {
                    data = new LogicSpellData(row, this);
                    break;
                }

                case LogicDataType.HINT:
                {
                    data = new LogicHintData(row, this);
                    break;
                }

                case LogicDataType.HERO:
                {
                    data = new LogicHeroData(row, this);
                    break;
                }

                case LogicDataType.LEAGUE:
                {
                    data = new LogicLeagueData(row, this);
                    break;
                }

                case LogicDataType.STARTER_PASS:
                {
                    data = new LogicBattlePassSeasonData(row, this);
                    break;
                }

                case LogicDataType.WAR_LEAGUE:
                {
                    data = new LogicWarLeagueData(row, this);
                    break;
                }

                case LogicDataType.WAR:
                {
                    data = new LogicWarData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_BUILDING:
                {
                    data = new LogicCapitalBuildingData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_DECO:
                {
                    data = new LogicCapitalDecoData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_OBSTACLE:
                {
                    data = new LogicCapitalObstacleData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_TRAP:
                {
                    data = new LogicCapitalTrapData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_VILLAGE_OBJECT:
                {
                    data = new LogicCapitalVillageObjectData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_DISTRICT:
                {
                    data = new LogicCapitalDistrictData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_CHARACTER:
                {
                    data = new LogicCapitalCharacterData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_SPELL:
                {
                    data = new LogicCapitalSpellData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_PROJECTILE:
                {
                    data = new LogicCapitalProjectileData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_SQUAD:
                {
                    data = new LogicCapitalSquadData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_MISSION:
                {
                    data = new LogicCapitalMissionData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_LEAGUE:
                {
                    data = new LogicCapitalLeagueData(row, this);
                    break;
                }

                case LogicDataType.CAPITAL_REPUTATION:
                {
                    data = new LogicCapitalReputationData(row, this);
                    break;
                }

                case LogicDataType.REGION:
                {
                    data = new LogicRegionData(row, this);
                    break;
                }

                case LogicDataType.PRICE_POINT:
                {
                    data = new LogicPricePointData(row, this);
                    break;
                }

                case LogicDataType.ALLIANCE_BADGE_LAYER:
                {
                    data = new LogicAllianceBadgeLayerData(row, this);
                    break;
                }

                case LogicDataType.ALLIANCE_LEVEL:
                {
                    data = new LogicAllianceLevelData(row, this);
                    break;
                }

                case LogicDataType.HELPSHIFT:
                {
                    data = new LogicHelpshiftData(row, this);
                    break;
                }

                case LogicDataType.CREDIT:
                {
                    data = new LogicCreditData(row, this);
                    break;
                }

                case LogicDataType.SKIN:
                {
                    data = new LogicSkinData(row, this);
                    break;
                }

                case LogicDataType.VILLAGE_BACKGROUND:
                {
                    data = new LogicVillageBackgroundData(row, this);
                    break;
                }

                case LogicDataType.FORGE:
                {
                    data = new LogicForgeData(row, this);
                    break;
                }

                case LogicDataType.VILLAGER_APPRENTICE:
                {
                    data = new LogicVillagerApprenticeData(row, this);
                    break;
                }

                case LogicDataType.SUPER_LICENCE:
                {
                    data = new LogicSuperLicenceData(row, this);
                    break;
                }

                case LogicDataType.VARIABLE:
                {
                    data = new LogicVariableData(row, this);
                    break;
                }

                case LogicDataType.GEM_BUNDLE:
                {
                    data = new LogicGemBundleData(row, this);
                    break;
                }

                case LogicDataType.VILLAGE_OBJECT:
                {
                    data = new LogicVillageObjectData(row, this);
                    break;
                }

                case LogicDataType.CALENDAR_EVENT_FUNCTION:
                {
                    data = new LogicCalendarEventFunctionData(row, this);
                    break;
                }

                case LogicDataType.BOOMBOX:
                {
                    data = new LogicBoomboxData(row, this);
                    break;
                }

                case LogicDataType.EVENT_ENTRY:
                {
                    data = new LogicEventEntryData(row, this);
                    break;
                }

                case LogicDataType.DEEPLINK:
                {
                    data = new LogicDeeplinkData(row, this);
                    break;
                }

                case LogicDataType.LEAGUE_VILLAGE2:
                {
                    data = new LogicLeagueVillage2Data(row, this);
                    break;
                }

                case LogicDataType.BOOSTER:
                {
                    data = new LogicBoosterData(row, this);
                    break;
                }

                case LogicDataType.TASK:
                case LogicDataType.UPGRADE_TASK:
                case LogicDataType.PASS_TASK:
                case LogicDataType.STARTER_PASS_TASK:
                case LogicDataType.REENGAGEMENT_PASS_TASK:
                {
                    data = new LogicTaskData(row, this);
                    break;
                }

                case LogicDataType.BB_TROPHIES:
                {
                    data = new LogicBuilderBaseTrophiesData(row, this);
                    break;
                }

                case LogicDataType.BB_STAGE:
                {
                    data = new LogicBBStageData(row, this);
                    break;
                }

                case LogicDataType.COOKBOOK_ARMY:
                {
                    data = new LogicCookbookArmyData(row, this);
                    break;
                }

                case LogicDataType.PET:
                {
                    data = new LogicPetData(row, this);
                    break;
                }

                case LogicDataType.CHARACTER_ITEM:
                {
                    data = new LogicCharacterItemData(row, this);
                    break;
                }

                case LogicDataType.RANDOM_REWARD_BOX:
                {
                    data = new LogicRandomRewardBoxData(row, this);
                    break;
                }

                case LogicDataType.RANDOM_REWARD:
                {
                    data = new LogicRandomRewardData(row, this);
                    break;
                }

                case LogicDataType.RANDOM_REWARD_POOL:
                {
                    data = new LogicRandomRewardPoolData(row, this);
                    break;
                }

                case LogicDataType.BATTLE_MODIFIER:
                {
                    data = new LogicBattleModifierData(row, this);
                    break;
                }

                case LogicDataType.CONSUMABLE:
                {
                    data = new LogicConsumableData(row, this);
                    break;
                }

                case LogicDataType.BB_UNIT_SLOT:
                    return new LogicBBUnitSlotData(row, this);
                case LogicDataType.OFFER_SETTINGS:
                    return new LogicOfferSettingsData(row, this);
                case LogicDataType.CHAT_RULES:
                    return new LogicChatRulesData(row, this);
                case LogicDataType.DEPLOY_STEP:
                    return new LogicDeployStepData(row, this);
                case LogicDataType.CLAN_TAG:
                    return new LogicClanTagData(row, this);
                case LogicDataType.PLAYER_TAG:
                    return new LogicPlayerTagData(row, this);
                case LogicDataType.PARTICLE_3D_EFFECT:
                    return new LogicParticle3DEffectData(row, this);
                case LogicDataType.SKIN_PROJECTILE_VIS:
                    return new LogicProjectileVisData(row, this);
                case LogicDataType.DATA_3D:
                    return new LogicObject3DData(row, this);
                case LogicDataType.ASSET:
                    return new LogicAssetData(row, this);
                case LogicDataType.DATA_3D_ENVIRONMENT:
                    return new LogicEnvironment3DData(row, this);
                case LogicDataType.CHAT_LOCALE:
                    return new LogicChatLocaleData(row, this);
                case LogicDataType.PREVIEW_SCENARIO:
                    return new LogicPreviewScenarioData(row, this);
                case LogicDataType.CHIEFS_JOURNEY_FEATURE:
                    return new LogicChiefsJourneyFeatureData(row, this);
                case LogicDataType.LEAGUE_TIER:
                    return new LogicLeagueTierData(row, this);
                case LogicDataType.LEAGUE_TIER_MIGRATION:
                    return new LogicLeagueTierMigrationData(row, this);
                case LogicDataType.GUARDIAN:
                    return new LogicGuardianData(row, this);
                case LogicDataType.UPGRADE_DATA:
                    return new LogicUpgradeData(row, this);
                case LogicDataType.SCENERY_CLICKABLE:
                    return new LogicSceneryClickableData(row, this);
                case LogicDataType.ANIMATION_TRANSITION:
                    return new LogicAnimationTransitionData(row, this);
                case LogicDataType.SCENERY_CLICKABLE_LOCATION:
                    return new LogicSceneryClickableLocationData(row, this);
                case LogicDataType.SKIN_CAMERA:
                    return new LogicSkinCameraData(row, this);
                case LogicDataType.COLLECTION_ITEM:
                    return new LogicCollectionItemData(row, this);
                case LogicDataType.COLLECTION_ITEM_SEASON:
                    return new LogicCollectionItemSeasonData(row, this);
                case LogicDataType.EVENT_THEME:
                    return new LogicEventThemeData(row, this);
                case LogicDataType.HUD_INFO:
                    return new LogicHudInfoData(row, this);
                case LogicDataType.ANIMATION_EXPRESSION:
                    return new LogicAnimationExpressionData(row, this);
                case LogicDataType.BUILDING_VARIANT:
                    return new LogicBuildingVariantData(row, this);
                case LogicDataType.SQUAD:
                    return new LogicSquadData(row, this);
                case LogicDataType.BUILDER_MENU:
                    return new LogicBuilderMenuData(row, this);
                case LogicDataType.BUTTON_TAG:
                    return new LogicButtonTagData(row, this);
                case LogicDataType.STAR_BONUS:
                    return new LogicStarBonusData(row, this);
                case LogicDataType.EXPENDABLE_COMBAT_ITEM:
                    return new LogicExpendableCombatItemData(row, this);
                case LogicDataType.LEGEND_PRESTIGE_REWARD:
                    return new LogicLegendPrestigeRewardData(row, this);
                case LogicDataType.EMOTE:
                    return new LogicEmoteData(row, this);
                case LogicDataType.COLLECTION_RARITY:
                    return new LogicCollectionRarityData(row, this);

                default:
                {
                    if ((int) this.m_tableIndex >= 0 && (int) this.m_tableIndex < LogicDataTables.TABLE_COUNT)
                    {
                        data = new LogicData(row, this);
                    }
                    else
                    {
                        Debugger.Error("Invalid data table id: " + this.m_tableIndex);
                    }
                    break;
                }
            }

            return data;
        }

        public virtual void CreateReferences()
        {
            if (LogicDataTables.CanReloadTable(this) || !this.m_loaded)
            {
                for (int i = 0; i < this.m_items.Size(); i++)
                {
                    this.m_items[i]?.CreateReferences();
                }

                this.m_loaded = true;
            }
        }

        public virtual void CreateReferences2()
        {
            if (LogicDataTables.CanReloadTable(this) || !this.m_loaded2)
            {
                for (int i = 0; i < this.m_items.Size(); i++)
                {
                    this.m_items[i]?.CreateReferences2();
                }

                this.m_loaded2 = true;
            }
        }

        public LogicData GetItemAt(int index)
        {
            return this.m_items[index];
        }

        public LogicData GetDataByName(string name, LogicData caller)
        {
            if (!string.IsNullOrEmpty(name))
            {
                for (int i = 0; i < this.m_items.Size(); i++)
                {
                    LogicData data = this.m_items[i];

                    if (data != null && data.GetName().Equals(name))
                    {
                        return data;
                    }
                }

                if (caller != null)
                {
                    Debugger.Warning(string.Format("CSV row ({0}) has an invalid reference ({1})", caller.GetName(), name));
                }
            }

            return null;
        }

        public LogicData GetItemById(int globalId)
        {
            int instanceId = GlobalID.GetInstanceID(globalId);

            if (instanceId < 0 || instanceId >= this.m_items.Size())
            {
                Debugger.Warning("LogicDataTable::getItemById() - Instance id out of bounds! " + (instanceId + 1) + "/" + this.m_items.Size());
                return null;
            }

            return this.m_items[instanceId];
        }

        public int GetItemCount()
        {
            return this.m_items.Size();
        }

        public LogicDataType GetTableIndex()
        {
            return this.m_tableIndex;
        }

        public string GetTableName()
        {
            return this.m_tableName;
        }

        public void SetName(string name)
        {
            this.m_tableName = name;
        }
    }
}