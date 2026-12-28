namespace Supercell.Magic.Logic.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicBattleLog
    {
        private LogicLevel m_level;
        private LogicLong m_attackerHomeId = new LogicLong();
        private LogicLong m_defenderHomeId = new LogicLong();
        private LogicLong m_attackerAllianceId = new LogicLong();
        private LogicLong m_defenderAllianceId = new LogicLong();

        private readonly LogicArrayList<LogicDataSlot> m_stolenResources = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_extraStolenResources = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_totalResources = new LogicArrayList<LogicDataSlot>(); // one slot per resource, null for the ones of a clan war
        private readonly LogicArrayList<LogicDataSlot> m_castedUnitCount = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_castedSpellCount = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_unitLevelCount = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicUnitSlot> m_castedAllianceUnitCount = new LogicArrayList<LogicUnitSlot>();
        private readonly LogicArrayList<LogicUnitSlot> m_castedAllianceSpellCount = new LogicArrayList<LogicUnitSlot>();
        private readonly LogicArrayList<LogicUnitSlot> m_deployedDefenderAllianceUnits = new LogicArrayList<LogicUnitSlot>();
        private readonly LogicArrayList<LogicUnitSlot> m_defenderAllianceUnits = new LogicArrayList<LogicUnitSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_costCount = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_skins = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_characterItems = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_defenderHeroes = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<int> m_seasonalArchetypes = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicDataSlot> m_seasonalModules = new LogicArrayList<LogicDataSlot>();

        private LogicUnitSlot m_value456; // the first siege machine of the attack

        private int m_battleTime;
        private int m_prepTime;
        private int m_tacticalViewTime;
        private int m_villageType;
        private int m_stage;
        private int m_battleModifier; // global ID, 0 without one
        private int m_boostedEventTroop; // global ID
        private int m_attackerBuilderHallLevel;
        private int m_defenderBuilderHallLevel;
        private int m_attackerStars;
        private int m_attackerScore;
        private int m_defenderScore;
        private int m_deployedHousingSpace;
        private int m_destructionPercentage;
        private int m_startDestructionPercentage;
        private int m_startStars;
        private int m_totalDefenseBonus;
        private int m_capitalAttackBonus;
        private int m_originalAttackerScore;
        private int m_originalDefenderScore;
        private int m_attackerAllianceBadgeId;
        private int m_defenderAllianceBadgeId;
        private int m_armyDeploymentPercentage;
        private int m_lootMultiplierByTownHallDiff;
        private int m_attackerAllianceLevel = -1;
        private int m_defenderAllianceLevel = -1;

        private string m_attackerAllianceName = string.Empty;
        private string m_defenderAllianceName = string.Empty;
        private string m_attackerName = string.Empty;
        private string m_defenderName = string.Empty;

        private bool m_battleStarted;
        private bool m_battleEnded;
        private bool m_townhallDestroyed;
        private bool m_startTownHallDestroyed;
        private bool m_allianceUsed;
        private bool m_maxOutArmyUsed;
        private bool m_heroPotionUsed;
        private bool m_legendaryMatch;

        public LogicBattleLog(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Destruct()
        {
            this.m_level = null;
            this.m_attackerAllianceName = null;
            this.m_defenderAllianceName = null;
            this.m_attackerName = null;
            this.m_defenderName = null;
            this.m_attackerHomeId = null;
            this.m_defenderHomeId = null;
            this.m_attackerAllianceId = null;
            this.m_defenderAllianceId = null;
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }

        public void SetVillageType(int value)
        {
            this.m_villageType = value;
        }

        public int GetStage()
        {
            return this.m_stage;
        }

        public void SetStage(int stage)
        {
            this.m_stage = stage;
        }

        public int GetBattleModifier()
        {
            return this.m_battleModifier;
        }

        public void SetBattleModifier(int globalId)
        {
            this.m_battleModifier = globalId;
        }

        /// <returns>the first siege machine of the attack, null without one</returns>
        public LogicUnitSlot GetValue456()
        {
            return this.m_value456;
        }

        public void SetMaxOutArmyUsed(bool used)
        {
            this.m_maxOutArmyUsed = used;
        }

        public void SetHeroPotionUsed(bool used)
        {
            this.m_heroPotionUsed = used;
        }

        public void SetBoostedEventTroop(int globalId)
        {
            this.m_boostedEventTroop = globalId;
        }

        /// <summary>An attack of the Legend League.</summary>
        public void SetLegendaryMatch(bool legendaryMatch)
        {
            this.m_legendaryMatch = legendaryMatch;
        }

        public void SetAttackerBuilderHallLevel(int level)
        {
            this.m_attackerBuilderHallLevel = level;
        }

        public void SetDefenderBuilderHallLevel(int level)
        {
            this.m_defenderBuilderHallLevel = level;
        }

        /// <summary>v17.360.13 LogicBattleLog::setDefenderHeroes (0x100781D2C)</summary>
        public void SetDefenderHeroes(LogicArrayList<LogicDataSlot> heroes)
        {
            this.m_defenderHeroes.Clear();
            this.m_defenderHeroes.AddAll(heroes);
        }

        /// <summary>v17.360.13 LogicBattleLog::setSeasonalArchetypes (0x100781F64)</summary>
        public void SetSeasonalArchetypes(LogicArrayList<int> archetypes)
        {
            this.m_seasonalArchetypes.Clear();
            this.m_seasonalArchetypes.AddAll(archetypes);
        }

        /// <summary>v17.360.13 LogicBattleLog::setSeasonalModules (0x100782118)</summary>
        public void SetSeasonalModules(LogicArrayList<LogicDataSlot> modules)
        {
            this.m_seasonalModules.Clear();
            this.m_seasonalModules.AddAll(modules);
        }

        public int GetStars()
        {
            return (this.m_destructionPercentage >= 50 ? 1 : 0) + (this.m_destructionPercentage == 100 ? 1 : 0) + (this.m_townhallDestroyed ? 1 : 0);
        }

        public bool GetTownHallDestroyed()
        {
            return this.m_townhallDestroyed;
        }

        public int GetCapitalAttackBonus()
        {
            return this.m_capitalAttackBonus;
        }

        public void SetCapitalAttackBonus(int count)
        {
            this.m_capitalAttackBonus = count;
        }

        public int GetStartStars()
        {
            return this.m_startStars;
        }

        public void SetStartStars(int stars)
        {
            this.m_startStars = stars;
        }

        public int GetStartDestructionPercentage()
        {
            return this.m_startDestructionPercentage;
        }

        public void SetStartDestructionPercentage(int percentage)
        {
            this.m_startDestructionPercentage = percentage;
        }

        public void SetStartTownHallDestroyed(bool destroyed)
        {
            this.m_startTownHallDestroyed = destroyed;
        }

        public void SetTownHallDestroyed(bool destroyed)
        {
            this.m_townhallDestroyed = destroyed;
        }

        /// <summary>v17.360.13 LogicBattleLog::getStolenResource (0x1007829E4)</summary>
        public int GetStolenResource(LogicResourceData data)
        {
            return LogicDataSlot.GetCount(this.m_stolenResources, data);
        }

        /// <summary>v17.360.13 LogicBattleLog::getExtraStolenResource (0x100782D7C)</summary>
        public int GetExtraStolenResource(LogicResourceData data)
        {
            return LogicDataSlot.GetCount(this.m_extraStolenResources, data);
        }

        /// <summary>v17.360.13 LogicBattleLog::getTotalResources (0x1007829EC)</summary>
        public int GetTotalResources(LogicResourceData data)
        {
            return this.m_totalResources[data.GetInstanceID()].GetCount();
        }

        /// <summary>What can still be stolen. v17.360.13 LogicBattleLog::getAvailableResourcesForHUD (0x100782990)</summary>
        public int GetAvailableResourcesForHUD(LogicResourceData data)
        {
            return LogicMath.Max(this.GetTotalResources(data) - this.GetStolenResource(data), 0);
        }

        /// <summary>v17.360.13 LogicBattleLog::increaseStolenResourceCount (0x100781020)</summary>
        public void IncreaseStolenResourceCount(LogicResourceData data, int count, int extraCount)
        {
            if (this.m_level != null)
            {
                this.m_level.GetActionsTracker().IncreaseLoot(data, count + extraCount);
            }

            LogicDataSlot.AddCount(this.m_extraStolenResources, data, extraCount);
            LogicDataSlot.AddCount(this.m_stolenResources, data, count);
        }

        public LogicArrayList<LogicDataSlot> GetCastedSpells()
        {
            return this.m_castedSpellCount;
        }

        public LogicArrayList<LogicDataSlot> GetCastedUnits()
        {
            return this.m_castedUnitCount;
        }

        public LogicArrayList<LogicUnitSlot> GetCastedAllianceUnits()
        {
            return this.m_castedAllianceUnitCount;
        }

        /// <summary>v17.360.13 LogicBattleLog::getCombatCost (0x100781014)</summary>
        public int GetCombatCost(LogicResourceData data)
        {
            return LogicDataSlot.GetCount(this.m_costCount, data);
        }

        /// <summary>v17.360.13 LogicBattleLog::forceBattleStarted (0x100782A3C)</summary>
        public void ForceBattleStarted()
        {
            this.m_battleStarted = true;
        }

        /// <summary>
        ///     A battle for fun, a duel or a raid counts from the first moment, any other from the first unit or spell. v17.360.13
        ///     LogicBattleLog::getBattleStarted (0x100782A48).
        /// </summary>
        public bool GetBattleStarted()
        {
            if (this.m_battleStarted)
            {
                return true;
            }

            switch (this.m_level.GetMatchType())
            {
                case 3:
                case 7:
                case 8:
                case 11:
                case 13:
                    return true;
                case 9:
                    if (LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar()) == null)
                    {
                        return true;
                    }

                    break;
            }

            return this.HasDeployedUnitsOrSpells();
        }

        /// <summary>v17.360.13 LogicBattleLog::hasDeployedUnitsOrSpells (0x100782350)</summary>
        public bool HasDeployedUnitsOrSpells()
        {
            return this.m_castedUnitCount.Size() > 0 || this.m_castedSpellCount.Size() > 0 || this.m_castedAllianceUnitCount.Size() > 0 ||
                   this.m_castedAllianceSpellCount.Size() > 0;
        }

        /// <summary>The attacker used this unit, their own one or one of the clan.</summary>
        public bool IsDeployed(LogicData data)
        {
            if (LogicDataSlot.GetCount(this.m_castedUnitCount, data) > 0)
            {
                return true;
            }

            for (int i = 0; i < this.m_castedAllianceUnitCount.Size(); i++)
            {
                if (this.m_castedAllianceUnitCount[i].GetData() == data && this.m_castedAllianceUnitCount[i].GetCount() > 0)
                {
                    return true;
                }
            }

            return false;
        }

        public bool GetBattleEnded()
        {
            return this.m_battleEnded;
        }

        public void SetBattleEnded(int battleTime)
        {
            this.m_battleTime = battleTime;
            this.m_battleEnded = true;
        }

        // Inlined reads at +288 and +292 in LogicLevel::combineStackedBattleLogs (0x100BAA7F0).
        internal int GetBattleTime() => this.m_battleTime;
        internal int GetPrepTime() => this.m_prepTime;

        public int GetTacticalViewTime()
        {
            return this.m_tacticalViewTime;
        }

        public void SetTacticalViewTime(int value)
        {
            this.m_tacticalViewTime = value;
        }

        public void SetPrepTime(int prepTime)
        {
            this.m_prepTime = prepTime;
        }

        public void SetAttackerHomeId(LogicLong homeId)
        {
            this.m_attackerHomeId = homeId;
        }

        public LogicLong GetDefenderHomeId()
        {
            return this.m_defenderHomeId;
        }

        public void SetDefenderHomeId(LogicLong homeId)
        {
            this.m_defenderHomeId = homeId;
        }

        public void SetAttackerAllianceId(LogicLong allianceId)
        {
            this.m_attackerAllianceId = allianceId;
        }

        public void SetDefenderAllianceId(LogicLong allianceId)
        {
            this.m_defenderAllianceId = allianceId;
        }

        public void SetAttackerAllianceBadge(int badgeId)
        {
            this.m_attackerAllianceBadgeId = badgeId;
        }

        public void SetDefenderAllianceBadge(int badgeId)
        {
            this.m_defenderAllianceBadgeId = badgeId;
        }

        public void SetAttackerAllianceLevel(int level)
        {
            this.m_attackerAllianceLevel = level;
        }

        public void SetDefenderAllianceLevel(int level)
        {
            this.m_defenderAllianceLevel = level;
        }

        public void SetAttackerAllianceName(string name)
        {
            this.m_attackerAllianceName = name;
        }

        public void SetDefenderAllianceName(string name)
        {
            this.m_defenderAllianceName = name;
        }

        /// <summary>v17.360.13 LogicBattleLog::setAttackerBonusStarsPreBattle (0x100782AF4)</summary>
        public void SetAttackerBonusStarsPreBattle(int stars)
        {
            this.m_attackerStars = stars;
        }

        public void SetAttackerScore(int count)
        {
            this.m_attackerScore = count;
        }

        public void SetDefenderScore(int count)
        {
            this.m_defenderScore = count;
        }

        public void SetOriginalAttackerScore(int count)
        {
            this.m_originalAttackerScore = count;
        }

        public void SetOriginalDefenderScore(int count)
        {
            this.m_originalDefenderScore = count;
        }

        public void SetAttackerName(string name)
        {
            this.m_attackerName = name;
        }

        public void SetDefenderName(string name)
        {
            this.m_defenderName = name;
        }

        /// <summary>v17.360.13 LogicBattleLog::setAllianceCastleUsed (0x100782D00)</summary>
        public void SetAllianceCastleUsed()
        {
            this.m_allianceUsed = true;
        }

        public bool IsAllianceUsed()
        {
            return this.m_allianceUsed;
        }

        /// <summary>v17.360.13 LogicBattleLog::calculateAvailableResources (0x10078239C)</summary>
        public void CalculateAvailableResources(LogicLevel level, int matchType)
        {
            this.m_totalResources.Clear();

            LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);

            for (int i = 0; i < resourceTable.GetItemCount(); i++)
            {
                LogicResourceData data = (LogicResourceData) resourceTable.GetItemAt(i);
                LogicResourceData warResourceReferenceData = data.GetWarResourceReferenceData();
                LogicDataSlot dataSlot;

                if (warResourceReferenceData != null)
                {
                    int index = -1;

                    for (int j = 0; j < this.m_totalResources.Size(); j++)
                    {
                        if (this.m_totalResources[j] != null && this.m_totalResources[j].GetData() == warResourceReferenceData)
                        {
                            index = j;
                            break;
                        }
                    }

                    Debugger.DoAssert(index != -1, "Didn't find the resource slot");
                    dataSlot = this.m_totalResources[index];
                    this.m_totalResources.Add(null);
                }
                else
                {
                    this.m_totalResources.Add(dataSlot = new LogicDataSlot(data, 0));
                }

                if (matchType == 12 || matchType == 13 || level.GetState() == 4 && level.GetGameMode().GetVisitType() == 11)
                {
                    if (data == LogicDataTables.GetCapitalResourceData())
                    {
                        LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManagerAt(level.GetVillageType()).GetGameObjects(LogicGameObjectType.BUILDING);

                        for (int j = 0; j < buildings.Size(); j++)
                        {
                            if (buildings[j].IsAlive())
                            {
                                dataSlot.SetCount(dataSlot.GetCount() + ((LogicBuilding) buildings[j]).GetValue404());
                            }
                        }
                    }
                }
                else if (matchType == 8 || matchType == 9)
                {
                    LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

                    if (homeOwnerAvatar != null)
                    {
                        LogicArrayList<LogicDataSlot> resourceCount = homeOwnerAvatar.GetResources();

                        for (int j = 0; j < resourceCount.Size(); j++)
                        {
                            if (resourceCount[j].GetData() == data)
                            {
                                dataSlot.SetCount(resourceCount[j].GetCount());
                            }
                        }
                    }
                }
                else
                {
                    LogicComponentManager componentManager = level.GetComponentManagerById(level.GetVillageType());

                    if (warResourceReferenceData == null)
                    {
                        LogicArrayList<LogicComponent> resourceProductionComponents = componentManager.GetComponents(LogicComponentType.RESOURCE_PRODUCTION);
                        LogicArrayList<LogicComponent> resourceStorageComponents = componentManager.GetComponents(LogicComponentType.RESOURCE_STORAGE);

                        for (int j = 0; j < resourceProductionComponents.Size(); j++)
                        {
                            LogicResourceProductionComponent resourceProductionComponent = (LogicResourceProductionComponent) resourceProductionComponents[j];
                            LogicGameObject gameObject = resourceProductionComponent.GetParent();

                            if (gameObject.IsAlive() &&
                                resourceProductionComponent.IsEnabled())
                            {
                                if (resourceProductionComponent.GetResourceData() == data)
                                {
                                    dataSlot.SetCount(dataSlot.GetCount() + resourceProductionComponent.GetStealableResourceCount());
                                }
                            }
                        }

                        for (int j = 0; j < resourceStorageComponents.Size(); j++)
                        {
                            LogicResourceStorageComponent resourceStorageComponent = (LogicResourceStorageComponent) resourceStorageComponents[j];
                            LogicGameObject gameObject = resourceStorageComponent.GetParent();

                            if (gameObject.IsAlive() &&
                                resourceStorageComponent.IsEnabled())
                            {
                                dataSlot.SetCount(dataSlot.GetCount() + resourceStorageComponent.GetStealableResourceCount(i));
                            }
                        }
                    }
                    else
                    {
                        LogicArrayList<LogicComponent> warResourceStorageComponents = componentManager.GetComponents(LogicComponentType.WAR_RESOURCE_STORAGE);

                        for (int j = 0; j < warResourceStorageComponents.Size(); j++)
                        {
                            LogicWarResourceStorageComponent resourceWarStorageComponent = (LogicWarResourceStorageComponent) warResourceStorageComponents[j];
                            LogicGameObject gameObject = resourceWarStorageComponent.GetParent();

                            if (gameObject.IsAlive() &&
                                resourceWarStorageComponent.IsEnabled())
                            {
                                dataSlot.SetCount(dataSlot.GetCount() + resourceWarStorageComponent.GetStealableResourceCount(i));
                            }
                        }
                    }
                }
            }
        }

        private void IncreaseDeployedHousingSpace(int housingSpace)
        {
            this.m_deployedHousingSpace += housingSpace;

            int maxHousingSpace = LogicDataTables.GetTownHallLevel(this.m_level.GetTownHallLevel(0)).GetMaxHousingSpace();

            if (maxHousingSpace > 0)
            {
                this.m_armyDeploymentPercentage = (10000 * this.m_deployedHousingSpace / maxHousingSpace + 50) / 100;
            }
        }

        public void IncrementDeployedAttackerUnits(LogicCombatItemData data, int count)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            int multiplier;

            switch (data.GetCombatItemType())
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_HERO:
                    multiplier = globals.GetHeroHousingCostMultiplier();
                    break;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_PET:
                    multiplier = globals.GetPetHousingCostMultiplier();
                    break;
                default:
                    multiplier = globals.GetUnitHousingCostMultiplier();
                    break;
            }

            this.IncreaseDeployedHousingSpace(multiplier * data.GetHousingSpace() * count / 100);

            if (LogicDataSlot.GetDataIndex(this.m_castedUnitCount, data) == -1 && this.m_value456 == null &&
                data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            {
                this.m_value456 = new LogicUnitSlot(data, -1, count);
            }

            LogicDataSlot.AddCount(this.m_castedUnitCount, data, count);
        }

        /// <summary>v17.360.13 LogicBattleLog::incrementDeployedAttackerClanCastleUnits (0x10078137C)</summary>
        public void IncrementDeployedAttackerClanCastleUnits(LogicCharacterData data, int count, int upgLevel)
        {
            this.IncreaseDeployedHousingSpace(LogicDataTables.GetGlobals().GetAllianceUnitHousingCostMultiplier() * data.GetHousingSpace() * count / 100);

            if (LogicUnitSlot.GetDataIndex(this.m_castedAllianceUnitCount, data, upgLevel) == -1 && this.m_value456 == null &&
                data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            {
                this.m_value456 = new LogicUnitSlot(data, upgLevel, count);
            }

            LogicUnitSlot.AddCount(this.m_castedAllianceUnitCount, data, upgLevel, count);
        }

        /// <summary>v17.360.13 LogicBattleLog::incrementCastedSpells (0x1007815D0)</summary>
        public void IncrementCastedSpells(LogicSpellData data, int count)
        {
            this.IncreaseDeployedHousingSpace(LogicDataTables.GetGlobals().GetSpellHousingCostMultiplier() * data.GetHousingSpace() * count / 100);
            LogicDataSlot.AddCount(this.m_castedSpellCount, data, count);
        }

        /// <summary>v17.360.13 LogicBattleLog::incrementCastedClanCastleSpells (0x100781684)</summary>
        public void IncrementCastedClanCastleSpells(LogicSpellData data, int count, int upgLevel)
        {
            this.IncreaseDeployedHousingSpace(LogicDataTables.GetGlobals().GetSpellHousingCostMultiplier() * data.GetHousingSpace() * count / 100);
            LogicUnitSlot.AddCount(this.m_castedAllianceSpellCount, data, upgLevel, count);
        }

        /// <summary>v17.360.13 LogicBattleLog::incrementDeployedDefenderClanCastleUnits (0x100781AD0)</summary>
        public void IncrementDeployedDefenderClanCastleUnits(LogicCharacterData data, int count, int upgLevel)
        {
            LogicUnitSlot.AddCount(this.m_deployedDefenderAllianceUnits, data, upgLevel, count);
        }

        /// <summary>Every unit in the clan castle of the defender. v17.360.13 LogicBattleLog::setDefenderClanCastleUnits (0x100781AF4)</summary>
        public void SetDefenderClanCastleUnits(LogicArrayList<LogicUnitSlot> units)
        {
            this.m_defenderAllianceUnits.Clear();

            for (int i = 0; i < units.Size(); i++)
            {
                this.m_defenderAllianceUnits.Add(new LogicUnitSlot(units[i].GetData(), units[i].GetLevel(), units[i].GetCount()));
            }
        }

        /// <summary>v17.360.13 LogicBattleLog::incrementDefenseBonus (0x100781AE4)</summary>
        public void IncrementDefenseBonus(int count)
        {
            this.m_totalDefenseBonus += count;
        }

        /// <summary>v17.360.13 LogicBattleLog::incrementDefendingHeroKilled (0x100781748)</summary>
        public void IncrementDefendingHeroKilled(LogicHeroData data, int upgLevel)
        {
            if (this.m_level != null && this.m_level.GetHomeOwnerAvatar() != null && this.m_level.GetHomeOwnerAvatar().IsClientAvatar() && this.m_level.GetState() == 2 &&
                this.m_level.IsHomePvpBattle())
            {
                this.m_level.GetActionsTracker().DefendingHeroKilledInPVP(data, upgLevel);
            }
        }

        /// <summary>v17.360.13 LogicBattleLog::addSkin (0x1007817D0)</summary>
        public void AddSkin(LogicCharacterData characterData, LogicSkinData skinData)
        {
            this.m_skins.Add(new LogicDataSlot(characterData, skinData.GetGlobalID()));
        }

        /// <summary>v17.360.13 LogicBattleLog::getSkin (0x10078191C)</summary>
        public LogicSkinData GetSkin(LogicCharacterData characterData)
        {
            return (LogicSkinData) LogicDataTables.GetDataById(LogicDataSlot.GetCount(this.m_skins, characterData), LogicDataType.SKIN);
        }

        /// <summary>The same list keeps which items a hero has and which level an item has. v17.360.13 LogicBattleLog::addCharacterItem (0x100781940)</summary>
        public void AddCharacterItem(LogicCharacterData characterData, LogicCharacterItemData itemData, int upgLevel)
        {
            this.m_characterItems.Add(new LogicDataSlot(characterData, itemData.GetGlobalID()));
            LogicDataSlot.AddCount(this.m_characterItems, itemData, upgLevel);
        }

        /// <summary>v17.360.13 LogicBattleLog::getCharacterItem (0x100781AA4)</summary>
        public LogicCharacterItemData GetCharacterItem(LogicCharacterData characterData, int index)
        {
            return (LogicCharacterItemData) LogicDataTables.GetDataById(LogicDataSlot.GetCount(this.m_characterItems, characterData, index), LogicDataType.CHARACTER_ITEM);
        }

        /// <summary>v17.360.13 LogicBattleLog::getCharacterItemLevel (0x100781AC4)</summary>
        public int GetCharacterItemLevel(LogicCharacterItemData itemData)
        {
            return LogicDataSlot.GetCount(this.m_characterItems, itemData);
        }

        /// <summary>v17.360.13 LogicBattleLog::incrementDestroyedBuildingCount (0x100782B20)</summary>
        public void IncrementDestroyedBuildingCount(LogicBuilding building, int upgLevel)
        {
            LogicBuildingData data = building.GetBuildingData();

            if (data.IsTownHall() || data.IsTownHallVillage2() || data.IsOutpost())
            {
                this.m_townhallDestroyed = true;
                this.StarEarned();
            }

            if (this.m_level == null || this.m_level.GetHomeOwnerAvatar() == null || !this.m_level.GetHomeOwnerAvatar().IsClientAvatar() || this.m_level.GetState() != 2 ||
                !this.m_level.IsHomePvpBattle() && !this.m_level.IsBuilderPvpBattle())
            {
                return;
            }

            this.m_level.GetActionsTracker().BuildingDestroyedInPvP(data, upgLevel);

            if (data.IsHeroBarrack() && building.GetHeroBaseComponent() != null)
            {
                LogicHeroData heroData = building.GetHeroBaseComponent().GetHeroData();
                LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

                if (homeOwnerAvatar.GetHeroState(heroData) == 3)
                {
                    this.m_level.GetActionsTracker().DefendingHeroKilledInPVP(heroData, homeOwnerAvatar.GetUnitUpgradeLevel(heroData));
                }
            }
        }

        /// <summary>v17.360.13 LogicBattleLog::starEarned (0x100782C50)</summary>
        public void StarEarned()
        {
            int remainingAttackSeconds = this.m_level.GetGameMode().GetRemainingAttackSeconds(false);

            if (this.m_level.GetState() == 5)
            {
                return;
            }

            if (this.m_level.IsHomePvpBattle())
            {
                this.m_level.GetActionsTracker().PvpHomeStarEarned(LogicDataTables.GetGlobals().GetAttackLength(0) - remainingAttackSeconds);
            }
            else if (this.m_level.IsBuilderPvpBattle())
            {
                this.m_level.GetActionsTracker().PvpBuilderStarEarned(LogicDataTables.GetGlobals().GetAttackLength(1) - remainingAttackSeconds);
            }
        }

        public void SetCombatItemLevel(LogicData data, int upgLevel)
        {
            LogicDataSlot.SetCount(this.m_unitLevelCount, data, upgLevel);
        }

        /// <summary>v17.360.13 LogicBattleLog::getCombatItemLevel (0x100782DBC)</summary>
        public int GetCombatItemLevel(LogicData data)
        {
            return LogicDataSlot.GetCount(this.m_unitLevelCount, data);
        }

        /// <summary>v17.360.13 LogicBattleLog::getDeployedUnitCountByData (0x100782DA8)</summary>
        public int GetDeployedUnitCountByData(LogicCharacterData data)
        {
            return LogicDataSlot.GetCount(this.m_castedUnitCount, data);
        }

        /// <summary>v17.360.13 LogicBattleLog::getDeployedUnitCount (0x100782DC8)</summary>
        public int GetDeployedUnitCount()
        {
            int count = 0;

            for (int i = 0; i < this.m_castedUnitCount.Size(); i++)
            {
                count += this.m_castedUnitCount[i].GetCount();
            }

            return count;
        }

        /// <summary>v17.360.13 LogicBattleLog::isUnitBoosted (0x100782E58)</summary>
        public bool IsUnitBoosted(LogicData data)
        {
            if (data != null)
            {
                if (data.GetDataType() == LogicDataType.HERO || data.GetDataType() == LogicDataType.PET)
                {
                    return this.m_heroPotionUsed;
                }

                if (data.GetGlobalID() == this.m_boostedEventTroop)
                {
                    return true;
                }
            }

            return this.m_maxOutArmyUsed;
        }

        public int GetDestructionPercentage()
        {
            return this.m_destructionPercentage;
        }

        public int GetDeployedHousingSpace()
        {
            return this.m_deployedHousingSpace;
        }

        public int GetArmyDeploymentPercentage()
        {
            return this.m_armyDeploymentPercentage;
        }

        public LogicArrayList<LogicDataSlot> GetStolenResources()
        {
            return this.m_stolenResources;
        }

        public void SetDestructionPercentage(int percentage)
        {
            if (this.m_destructionPercentage <= percentage)
            {
                this.m_destructionPercentage = percentage;
            }
            else
            {
                Debugger.Warning("LogicBattleLog: m_destructionPercentage decreases");
            }
        }

        public LogicJSONObject GenerateDefenderJSON()
        {
            return this.GenerateBattleLogJSON(this.m_attackerHomeId, this.m_attackerAllianceId, this.m_attackerAllianceBadgeId, this.m_attackerAllianceName,
                                              this.m_defenderAllianceBadgeId, this.m_attackerAllianceLevel, this.m_defenderAllianceLevel,
                                              this.m_defenderBuilderHallLevel, this.m_attackerBuilderHallLevel);
        }

        public LogicJSONObject GenerateAttackerJSON()
        {
            return this.GenerateBattleLogJSON(this.m_defenderHomeId, this.m_defenderAllianceId, this.m_defenderAllianceBadgeId, this.m_defenderAllianceName,
                                              this.m_attackerAllianceBadgeId, this.m_defenderAllianceLevel, this.m_attackerAllianceLevel,
                                              this.m_attackerBuilderHallLevel, this.m_defenderBuilderHallLevel);
        }

        public LogicJSONObject GenerateBattleLogJSON(LogicLong homeId, LogicLong allianceId, int allianceBadgeId, string allianceName, int allianceBadgeId2, int allianceExpLevel,
                                                     int allianceExpLevel2, int builderHallLevel, int builderHallLevel2)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("villageType", new LogicJSONNumber(this.m_villageType));
            jsonObject.Put("stage", new LogicJSONNumber(this.m_stage));

            bool village2Match = true;

            if ((this.m_level.GetMatchType() & 0xFFFFFFFE) != 8)
            {
                jsonObject.Put("loot", LogicBattleLog.DataSlotArrayToJSONArray(this.m_stolenResources));

                if (this.m_extraStolenResources.Size() > 0)
                {
                    jsonObject.Put("extraLoot", LogicBattleLog.DataSlotArrayToJSONArray(this.m_extraStolenResources));
                }

                jsonObject.Put("availableLoot", LogicBattleLog.DataSlotArrayToJSONArray(this.m_totalResources));

                village2Match = false;
            }

            jsonObject.Put("units", LogicBattleLog.DataSlotArrayToJSONArray(this.m_castedUnitCount));

            if (!village2Match)
            {
                if (this.m_castedAllianceUnitCount.Size() > 0)
                {
                    jsonObject.Put("cc_units", LogicBattleLog.UnitSlotArrayToJSONArray(this.m_castedAllianceUnitCount));
                }

                if (this.m_castedAllianceSpellCount.Size() > 0)
                {
                    jsonObject.Put("cc_spells", LogicBattleLog.UnitSlotArrayToJSONArray(this.m_castedAllianceSpellCount));
                }

                if (this.m_deployedDefenderAllianceUnits.Size() > 0)
                {
                    jsonObject.Put("cc_units_defender", LogicBattleLog.UnitSlotArrayToJSONArray(this.m_deployedDefenderAllianceUnits));
                }

                if (this.m_defenderAllianceUnits.Size() > 0)
                {
                    jsonObject.Put("cc_units_defender_all", LogicBattleLog.UnitSlotArrayToJSONArray(this.m_defenderAllianceUnits));
                }
            }

            if (this.m_costCount.Size() > 0)
            {
                jsonObject.Put("costs", LogicBattleLog.DataSlotArrayToJSONArray(this.m_costCount));
            }

            if (this.m_skins.Size() > 0)
            {
                jsonObject.Put("skins", LogicBattleLog.DataSlotArrayToJSONArray(this.m_skins));
            }

            if (this.m_characterItems.Size() > 0)
            {
                jsonObject.Put("items", LogicBattleLog.DataSlotArrayToJSONArray(this.m_characterItems));
            }

            if (this.m_defenderHeroes.Size() > 0)
            {
                jsonObject.Put("defender_heroes", LogicBattleLog.DataSlotArrayToJSONArray(this.m_defenderHeroes));
            }

            if (this.m_seasonalArchetypes.Size() > 0)
            {
                jsonObject.Put("seasonaldefense_archetypes", LogicJSONHelper.CreateJSONArray(this.m_seasonalArchetypes));
                jsonObject.Put("seasonaldefense_modules", LogicBattleLog.DataSlotArrayToJSONArray(this.m_seasonalModules));
            }

            if (!village2Match)
            {
                jsonObject.Put("spells", LogicBattleLog.DataSlotArrayToJSONArray(this.m_castedSpellCount));
            }

            jsonObject.Put("levels", LogicBattleLog.UnitLevelDataSlotArrayToJSONArray(this.m_unitLevelCount));

            LogicJSONObject statObject = new LogicJSONObject();

            statObject.Put("townhallDestroyed", new LogicJSONBoolean(this.m_townhallDestroyed));
            statObject.Put("battleEnded", new LogicJSONBoolean(this.m_battleEnded));

            if (!village2Match)
            {
                statObject.Put("allianceUsed", new LogicJSONBoolean(this.m_allianceUsed));
            }

            statObject.Put("destructionPercentage", new LogicJSONNumber(this.m_destructionPercentage));
            statObject.Put("battleTime", new LogicJSONNumber(this.m_battleTime));
            statObject.Put("prepTime", new LogicJSONNumber(this.m_prepTime));
            statObject.Put("tacticalViewTime", new LogicJSONNumber(this.m_tacticalViewTime));

            if (!village2Match)
            {
                statObject.Put("originalAttackerScore", new LogicJSONNumber(this.m_originalAttackerScore));
                statObject.Put("attackerScore", new LogicJSONNumber(this.m_attackerScore));
                statObject.Put("originalDefenderScore", new LogicJSONNumber(this.m_originalDefenderScore));
                statObject.Put("defenderScore", new LogicJSONNumber(this.m_defenderScore));
            }

            if (this.m_startDestructionPercentage != 0)
            {
                statObject.Put("startDestructionPercentage", new LogicJSONNumber(this.m_startDestructionPercentage));
                statObject.Put("startStars", new LogicJSONNumber(this.m_startStars));
                statObject.Put("startTownHallDestroyed", new LogicJSONBoolean(this.m_startTownHallDestroyed));
            }

            if (this.m_totalDefenseBonus != 0)
            {
                statObject.Put("totalDefenseBonus", new LogicJSONNumber(this.m_totalDefenseBonus));
            }

            if (this.m_legendaryMatch)
            {
                statObject.Put("legendaryMatch", new LogicJSONBoolean(true));
            }

            if (this.m_battleModifier != 0)
            {
                statObject.Put("battleModifier", new LogicJSONNumber(this.m_battleModifier));
            }

            statObject.Put("allianceName", new LogicJSONString(allianceName));

            if (!village2Match)
            {
                statObject.Put("attackerStars", new LogicJSONNumber(this.m_attackerStars));
            }

            if (this.m_level.GetMatchType() <= 7 || this.m_level.GetMatchType() == 10)
            {
                statObject.Put("attackerName", new LogicJSONString(this.m_attackerName));
                statObject.Put("defenderName", new LogicJSONString(this.m_defenderName));

                int lootMultiplierByTownHallDiff = 100;

                if (LogicDataTables.GetGlobals().UseTownHallLootPenaltyInWar())
                {
                    lootMultiplierByTownHallDiff = LogicDataTables.GetGlobals().GetLootMultiplierByTownHallDiff(this.m_level.GetVisitorAvatar().GetTownHallLevel(),
                                                                                                                this.m_level.GetHomeOwnerAvatar().GetTownHallLevel());
                }

                statObject.Put("lootMultiplierByTownHallDiff", new LogicJSONNumber(lootMultiplierByTownHallDiff));
            }

            LogicJSONArray homeIdArray = new LogicJSONArray(2);

            homeIdArray.Add(new LogicJSONNumber(homeId.GetHigherInt()));
            homeIdArray.Add(new LogicJSONNumber(homeId.GetLowerInt()));

            statObject.Put("homeID", homeIdArray);

            if (allianceBadgeId != -2)
            {
                statObject.Put("allianceBadge", new LogicJSONNumber(allianceBadgeId));
            }

            if (allianceBadgeId2 != -2)
            {
                statObject.Put("allianceBadge2", new LogicJSONNumber(allianceBadgeId2));
            }

            if (!allianceId.IsZero())
            {
                LogicJSONArray allianceIdArray = new LogicJSONArray(2);

                allianceIdArray.Add(new LogicJSONNumber(allianceId.GetHigherInt()));
                allianceIdArray.Add(new LogicJSONNumber(allianceId.GetLowerInt()));

                statObject.Put("allianceID", allianceIdArray);
            }

            if (!village2Match)
            {
                statObject.Put("deployedHousingSpace", new LogicJSONNumber(this.m_deployedHousingSpace));
                statObject.Put("armyDeploymentPercentage", new LogicJSONNumber(this.m_armyDeploymentPercentage));
            }

            if (allianceExpLevel > 0)
            {
                statObject.Put("allianceExp", new LogicJSONNumber(allianceExpLevel));
            }

            if (allianceExpLevel2 > 0)
            {
                statObject.Put("allianceExp2", new LogicJSONNumber(allianceExpLevel2));
            }

            statObject.Put("bbLevel", new LogicJSONNumber(builderHallLevel));
            statObject.Put("bbLevel2", new LogicJSONNumber(builderHallLevel2));

            jsonObject.Put("stats", statObject);

            return jsonObject;
        }

        /// <summary>v17.360.13 LogicBattleLog::loadFromDefenderJSON (0x10077F82C)</summary>
        public void LoadFromDefenderJSON(LogicJSONObject root)
        {
            LogicJSONObject stats = this.LoadBattleLogFromJSON(root);

            if (stats == null)
            {
                return;
            }

            this.m_attackerAllianceBadgeId = LogicJSONHelper.GetInt(stats, "allianceBadge", -2);
            this.m_attackerAllianceName = LogicJSONHelper.GetString(stats, "allianceName", string.Empty, false);
            this.LoadLogicLongFromJSON(stats, "homeID", ref this.m_attackerHomeId);
            this.LoadLogicLongFromJSON(stats, "allianceID", ref this.m_attackerAllianceId);

            if (this.m_originalAttackerScore < 0)
            {
                this.m_originalAttackerScore = LogicJSONHelper.GetInt(stats, "originalScore", -1);
                this.m_originalDefenderScore = 0;
            }

            this.m_defenderAllianceBadgeId = LogicJSONHelper.GetInt(stats, "allianceBadge2", -2);
            this.m_attackerAllianceLevel = LogicJSONHelper.GetInt(stats, "allianceExp", -1);
            this.m_defenderAllianceLevel = LogicJSONHelper.GetInt(stats, "allianceExp2", -1);
            this.m_defenderBuilderHallLevel = LogicMath.Max(LogicJSONHelper.GetInt(stats, "bbLevel", -1), 0);
            this.m_attackerBuilderHallLevel = LogicMath.Max(LogicJSONHelper.GetInt(stats, "bbLevel2", -1), 0);
        }

        /// <summary>v17.360.13 LogicBattleLog::loadFromAttackerJSON (0x1007805CC)</summary>
        public void LoadFromAttackerJSON(LogicJSONObject root)
        {
            LogicJSONObject stats = this.LoadBattleLogFromJSON(root);

            if (stats == null)
            {
                return;
            }

            this.m_defenderAllianceBadgeId = LogicJSONHelper.GetInt(stats, "allianceBadge", -2);
            this.m_defenderAllianceName = LogicJSONHelper.GetString(stats, "allianceName", string.Empty, false);
            this.LoadLogicLongFromJSON(stats, "homeID", ref this.m_defenderHomeId);
            this.LoadLogicLongFromJSON(stats, "allianceID", ref this.m_defenderAllianceId);

            if (this.m_originalDefenderScore < 0)
            {
                this.m_originalDefenderScore = LogicJSONHelper.GetInt(stats, "originalScore", -1);
                this.m_originalAttackerScore = 0;
            }

            this.m_attackerAllianceBadgeId = LogicJSONHelper.GetInt(stats, "allianceBadge2", -2);
            this.m_defenderAllianceLevel = LogicJSONHelper.GetInt(stats, "allianceExp", -1);
            this.m_attackerAllianceLevel = LogicJSONHelper.GetInt(stats, "allianceExp2", -1);
            this.m_attackerBuilderHallLevel = LogicMath.Max(LogicJSONHelper.GetInt(stats, "bbLevel", -1), 0);
            this.m_defenderBuilderHallLevel = LogicMath.Max(LogicJSONHelper.GetInt(stats, "bbLevel2", -1), 0);
        }

        /// <summary>v17.360.13 LogicBattleLog::loadLogicLongFromJSON (0x100780518)</summary>
        private void LoadLogicLongFromJSON(LogicJSONObject jsonObject, string key, ref LogicLong value)
        {
            LogicJSONArray jsonArray = jsonObject.GetJSONArray(key);

            if (jsonArray != null && jsonArray.Size() == 2)
            {
                value = new LogicLong(jsonArray.GetJSONNumber(0).GetIntValue(), jsonArray.GetJSONNumber(1).GetIntValue());
            }
        }

        /// <returns>The stats, null without them. v17.360.13 LogicBattleLog::loadBattleLogFromJSON (0x10077FB0C)</returns>
        public LogicJSONObject LoadBattleLogFromJSON(LogicJSONObject root)
        {
            this.m_villageType = LogicJSONHelper.GetInt(root, "villageType", this.m_villageType);
            this.m_stage = LogicJSONHelper.GetInt(root, "stage", 0);

            if (this.AddJSONDataSlotsToArray(root.Get("loot"), this.m_stolenResources))
            {
                this.AddJSONDataSlotsToArray(root.Get("extraLoot"), this.m_extraStolenResources);
            }
            else if (this.m_villageType != 1)
            {
                Debugger.Warning("LogicBattleLog has no loot.");
            }

            if (!this.AddJSONDataSlotsToArray(root.Get("availableLoot"), this.m_totalResources) && this.m_villageType != 1)
            {
                Debugger.Warning("LogicBattleLog has no available loot.");
            }

            if (!this.AddJSONDataSlotsToArray(root.Get("units"), this.m_castedUnitCount))
            {
                Debugger.Warning("LogicBattleLog has no units.");
            }

            this.AddJSONUnitSlotsToArray(root.Get("cc_units"), this.m_castedAllianceUnitCount);
            this.AddJSONUnitSlotsToArray(root.Get("cc_spells"), this.m_castedAllianceSpellCount);
            this.AddJSONUnitSlotsToArray(root.Get("cc_units_defender"), this.m_deployedDefenderAllianceUnits);
            this.AddJSONUnitSlotsToArray(root.Get("cc_units_defender_all"), this.m_defenderAllianceUnits);
            this.AddJSONDataSlotsToArray(root.Get("costs"), this.m_costCount);
            this.AddJSONDataSlotsToArray(root.Get("skins"), this.m_skins);
            this.AddJSONDataSlotsToArray(root.Get("defender_heroes"), this.m_defenderHeroes);
            this.AddJSONIntArrayToArray(root.Get("seasonaldefense_archetypes"), this.m_seasonalArchetypes);
            this.AddJSONDataSlotsToArray(root.Get("seasonaldefense_modules"), this.m_seasonalModules);
            this.AddJSONDataSlotsToArray(root.Get("items"), this.m_characterItems);

            if (!this.AddJSONDataSlotsToArray(root.Get("spells"), this.m_castedSpellCount) && this.m_villageType != 1)
            {
                Debugger.Warning("LogicBattleLog has no spells.");
            }

            if (!this.AddJSONUnitLevelDataSlotsToArray(root.Get("levels"), this.m_unitLevelCount))
            {
                Debugger.Warning("LogicBattleLog has no levels.");
            }

            if (!(root.Get("stats") is LogicJSONObject stats))
            {
                Debugger.Warning("LogicBattleLog has no stats.");
                return null;
            }

            this.m_townhallDestroyed = LogicJSONHelper.GetBool(stats, "townhallDestroyed", this.m_townhallDestroyed);
            this.m_battleEnded = LogicJSONHelper.GetBool(stats, "battleEnded", this.m_battleEnded);
            this.m_allianceUsed = LogicJSONHelper.GetBool(stats, "allianceUsed", this.m_allianceUsed);
            this.m_destructionPercentage = LogicJSONHelper.GetInt(stats, "destructionPercentage", this.m_destructionPercentage);
            this.m_startDestructionPercentage = LogicJSONHelper.GetInt(stats, "startDestructionPercentage", this.m_startDestructionPercentage);
            this.m_startStars = LogicJSONHelper.GetInt(stats, "startStars", this.m_startStars);
            this.m_startTownHallDestroyed = LogicJSONHelper.GetBool(stats, "startTownHallDestroyed", this.m_startTownHallDestroyed);
            this.m_battleTime = LogicJSONHelper.GetInt(stats, "battleTime", this.m_battleTime);
            this.m_prepTime = LogicJSONHelper.GetInt(stats, "prepTime", this.m_prepTime);
            this.m_tacticalViewTime = LogicJSONHelper.GetInt(stats, "tacticalViewTime", this.m_tacticalViewTime);
            this.m_attackerScore = LogicJSONHelper.GetInt(stats, "attackerScore", this.m_attackerScore);
            this.m_defenderScore = LogicJSONHelper.GetInt(stats, "defenderScore", this.m_defenderScore);
            this.m_originalAttackerScore = LogicJSONHelper.GetInt(stats, "originalAttackerScore", -1);
            this.m_originalDefenderScore = LogicJSONHelper.GetInt(stats, "originalDefenderScore", -1);
            this.m_attackerName = LogicJSONHelper.GetString(stats, "attackerName", string.Empty, false);
            this.m_defenderName = LogicJSONHelper.GetString(stats, "defenderName", string.Empty, false);
            this.m_lootMultiplierByTownHallDiff = LogicJSONHelper.GetInt(stats, "lootMultiplierByTownHallDiff", -1);
            this.m_deployedHousingSpace = LogicJSONHelper.GetInt(stats, "deployedHousingSpace", this.m_deployedHousingSpace);
            this.m_totalDefenseBonus = LogicJSONHelper.GetInt(stats, "totalDefenseBonus", this.m_totalDefenseBonus);
            this.m_capitalAttackBonus = LogicJSONHelper.GetInt(stats, "capitalAttackBonus", this.m_capitalAttackBonus);
            this.m_armyDeploymentPercentage = LogicJSONHelper.GetInt(stats, "armyDeploymentPercentage", this.m_armyDeploymentPercentage);
            this.m_attackerStars = LogicJSONHelper.GetInt(stats, "attackerStars", this.m_attackerStars);
            this.m_maxOutArmyUsed = LogicJSONHelper.GetBool(stats, "maxOutArmyUsed", this.m_maxOutArmyUsed);
            this.m_heroPotionUsed = LogicJSONHelper.GetBool(stats, "heroPotionUsed", this.m_heroPotionUsed);
            this.m_boostedEventTroop = LogicJSONHelper.GetInt(stats, "boostedEventTroop", this.m_boostedEventTroop);
            this.m_value456 = null;

            for (int i = 0; i < this.m_castedUnitCount.Size() && this.m_value456 == null; i++)
            {
                LogicDataSlot slot = this.m_castedUnitCount[i];

                if (slot.GetCount() >= 1 && slot.GetData() is LogicCombatItemData data && data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                {
                    this.m_value456 = new LogicUnitSlot(slot.GetData(), slot.GetCount(), -1);
                }
            }

            for (int i = 0; i < this.m_castedAllianceUnitCount.Size() && this.m_value456 == null; i++)
            {
                LogicUnitSlot slot = this.m_castedAllianceUnitCount[i];

                if (slot.GetCount() >= 1 && slot.GetData() is LogicCombatItemData data && data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                {
                    this.m_value456 = new LogicUnitSlot(slot.GetData(), slot.GetLevel(), slot.GetCount());
                }
            }

            this.m_legendaryMatch = LogicJSONHelper.GetBool(stats, "legendaryMatch", this.m_legendaryMatch);
            this.m_battleModifier = LogicJSONHelper.GetInt(stats, "battleModifier", this.m_battleModifier);

            return stats;
        }

        /// <returns>False when the node is no array. v17.360.13 LogicBattleLog::addJSONDataSlotsToArray (0x1007808AC)</returns>
        private bool AddJSONDataSlotsToArray(LogicJSONNode node, LogicArrayList<LogicDataSlot> slots)
        {
            if (!(node is LogicJSONArray jsonArray))
            {
                return false;
            }

            for (int i = 0; i < jsonArray.Size(); i++)
            {
                LogicJSONArray slot = jsonArray.GetJSONArray(i);

                if (slot != null && slot.Size() == 2)
                {
                    slots.Add(new LogicDataSlot(LogicDataTables.GetDataById(slot.GetJSONNumber(0).GetIntValue()), slot.GetJSONNumber(1).GetIntValue()));
                }
            }

            return true;
        }

        /// <summary>v17.360.13 LogicBattleLog::addJSONUnitSlotsToArray (0x100780A8C)</summary>
        private void AddJSONUnitSlotsToArray(LogicJSONNode node, LogicArrayList<LogicUnitSlot> slots)
        {
            if (!(node is LogicJSONArray jsonArray))
            {
                return;
            }

            for (int i = 0; i < jsonArray.Size(); i++)
            {
                LogicJSONArray slot = jsonArray.GetJSONArray(i);

                if (slot != null && slot.Size() == 3)
                {
                    LogicCombatItemData data = (LogicCombatItemData) LogicDataTables.GetDataById(slot.GetJSONNumber(0).GetIntValue());
                    slots.Add(new LogicUnitSlot(data, data.PersistedLevelToUnitLevel(slot.GetJSONNumber(1).GetIntValue()), slot.GetJSONNumber(2).GetIntValue()));
                }
            }
        }

        /// <summary>v17.360.13 LogicBattleLog::addJSONIntArrayToArray (0x100780C98)</summary>
        private void AddJSONIntArrayToArray(LogicJSONNode node, LogicArrayList<int> values)
        {
            if (!(node is LogicJSONArray jsonArray))
            {
                return;
            }

            for (int i = 0; i < jsonArray.Size(); i++)
            {
                LogicJSONNumber number = jsonArray.GetJSONNumber(i);

                if (number != null)
                {
                    values.Add(number.GetIntValue());
                }
            }
        }

        /// <returns>False when the node is no array. v17.360.13 LogicBattleLog::addJSONUnitLevelDataSlotsToArray (0x100780E28)</returns>
        private bool AddJSONUnitLevelDataSlotsToArray(LogicJSONNode node, LogicArrayList<LogicDataSlot> slots)
        {
            if (!(node is LogicJSONArray jsonArray))
            {
                return false;
            }

            for (int i = 0; i < jsonArray.Size(); i++)
            {
                LogicJSONArray slot = jsonArray.GetJSONArray(i);

                if (slot != null && slot.Size() == 2)
                {
                    LogicData data = LogicDataTables.GetDataById(slot.GetJSONNumber(0).GetIntValue());
                    int level = slot.GetJSONNumber(1).GetIntValue();

                    slots.Add(new LogicDataSlot(data, data is LogicCombatItemData combatItemData ? combatItemData.PersistedLevelToUnitLevel(level) : level));
                }
            }

            return true;
        }

        /// <summary>v17.360.13 LogicBattleLog::cloneForNextStage (0x100782EF8)</summary>
        public LogicBattleLog CloneForNextStage()
        {
            ByteStream stream = new ByteStream(256);
            this.Encode(stream);

            LogicBattleLog clone = new LogicBattleLog(this.m_level);
            clone.Decode(new ByteStream(stream.GetByteArray(), stream.GetLength()));

            return clone;
        }

        /// <summary>Only what the next stage has to know, not the units of this one. v17.360.13 LogicBattleLog::encode (0x100782F80)</summary>
        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteStringReference(this.m_defenderAllianceName);
            encoder.WriteBoolean(true);
            this.m_defenderHomeId.Encode(encoder);
            encoder.WriteStringReference(this.m_attackerAllianceName);
            encoder.WriteVInt(this.m_totalDefenseBonus);
            encoder.WriteVInt(this.m_originalAttackerScore);
            encoder.WriteVInt(this.m_defenderBuilderHallLevel);
            encoder.WriteVInt(this.m_totalResources.Size());

            for (int i = 0; i < this.m_totalResources.Size(); i++)
            {
                encoder.WriteBoolean(this.m_totalResources[i] != null);
                this.m_totalResources[i]?.Encode(encoder);
            }

            encoder.WriteBoolean(this.m_maxOutArmyUsed);
            encoder.WriteVInt(this.m_boostedEventTroop);
            encoder.WriteVInt(this.m_battleModifier);
            encoder.WriteBoolean(this.m_legendaryMatch);
            encoder.WriteBoolean(this.m_startTownHallDestroyed);
            encoder.WriteVInt(this.m_stage);
            encoder.WriteVInt(this.m_villageType);
            encoder.WriteBoolean(true);
            this.m_attackerAllianceId.Encode(encoder);
            encoder.WriteVInt(this.m_startStars);
            encoder.WriteVInt(this.m_stolenResources.Size());

            for (int i = 0; i < this.m_stolenResources.Size(); i++)
            {
                encoder.WriteBoolean(this.m_stolenResources[i] != null);
                this.m_stolenResources[i]?.Encode(encoder);
            }

            encoder.WriteVInt(this.m_extraStolenResources.Size());

            for (int i = 0; i < this.m_extraStolenResources.Size(); i++)
            {
                encoder.WriteBoolean(this.m_extraStolenResources[i] != null);
                this.m_extraStolenResources[i]?.Encode(encoder);
            }

            encoder.WriteVInt(this.m_defenderAllianceLevel);
            encoder.WriteBoolean(true);
            this.m_attackerHomeId.Encode(encoder);
            encoder.WriteStringReference(this.m_attackerName);
            encoder.WriteVInt(this.m_defenderAllianceBadgeId);
            encoder.WriteStringReference(this.m_defenderName);
            encoder.WriteBoolean(true);
            this.m_defenderAllianceId.Encode(encoder);
            encoder.WriteBoolean(this.m_battleStarted);
            encoder.WriteBoolean(this.m_heroPotionUsed);
            encoder.WriteVInt(this.m_attackerAllianceBadgeId);
            encoder.WriteVInt(this.m_attackerAllianceLevel);
            encoder.WriteVInt(this.m_startDestructionPercentage);
            encoder.WriteVInt(this.m_originalDefenderScore);
            encoder.WriteVInt(this.m_attackerBuilderHallLevel);
        }

        /// <summary>v17.360.13 LogicBattleLog::decode (0x100783380)</summary>
        public void Decode(ByteStream stream)
        {
            this.m_defenderAllianceName = stream.ReadStringReference(1024);

            if (stream.ReadBoolean())
            {
                this.m_defenderHomeId = new LogicLong();
                this.m_defenderHomeId.Decode(stream);
            }

            this.m_attackerAllianceName = stream.ReadStringReference(1024);
            this.m_totalDefenseBonus = stream.ReadVInt();
            this.m_originalAttackerScore = stream.ReadVInt();
            this.m_defenderBuilderHallLevel = stream.ReadVInt();
            this.m_totalResources.Clear();

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.m_totalResources.Add(stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null);
                this.m_totalResources[this.m_totalResources.Size() - 1]?.Decode(stream);
            }

            this.m_maxOutArmyUsed = stream.ReadBoolean();
            this.m_boostedEventTroop = stream.ReadVInt();
            this.m_battleModifier = stream.ReadVInt();
            this.m_legendaryMatch = stream.ReadBoolean();
            this.m_startTownHallDestroyed = stream.ReadBoolean();
            this.m_stage = stream.ReadVInt();
            this.m_villageType = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                this.m_attackerAllianceId = new LogicLong();
                this.m_attackerAllianceId.Decode(stream);
            }

            this.m_startStars = stream.ReadVInt();
            this.m_stolenResources.Clear();

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.m_stolenResources.Add(stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null);
                this.m_stolenResources[this.m_stolenResources.Size() - 1]?.Decode(stream);
            }

            this.m_extraStolenResources.Clear();

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.m_extraStolenResources.Add(stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null);
                this.m_extraStolenResources[this.m_extraStolenResources.Size() - 1]?.Decode(stream);
            }

            this.m_defenderAllianceLevel = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                this.m_attackerHomeId = new LogicLong();
                this.m_attackerHomeId.Decode(stream);
            }

            this.m_attackerName = stream.ReadStringReference(1024);
            this.m_defenderAllianceBadgeId = stream.ReadVInt();
            this.m_defenderName = stream.ReadStringReference(1024);

            if (stream.ReadBoolean())
            {
                this.m_defenderAllianceId = new LogicLong();
                this.m_defenderAllianceId.Decode(stream);
            }

            this.m_battleStarted = stream.ReadBoolean();
            this.m_heroPotionUsed = stream.ReadBoolean();
            this.m_attackerAllianceBadgeId = stream.ReadVInt();
            this.m_attackerAllianceLevel = stream.ReadVInt();
            this.m_startDestructionPercentage = stream.ReadVInt();
            this.m_originalDefenderScore = stream.ReadVInt();
            this.m_attackerBuilderHallLevel = stream.ReadVInt();
        }

        public static LogicJSONArray DataSlotArrayToJSONArray(LogicArrayList<LogicDataSlot> dataSlotArray)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(dataSlotArray.Size());

            for (int i = 0; i < dataSlotArray.Size(); i++)
            {
                LogicDataSlot dataSlot = dataSlotArray[i];

                if (dataSlot == null)
                {
                    continue;
                }

                LogicJSONArray objectArray = new LogicJSONArray();

                objectArray.Add(new LogicJSONNumber(dataSlot.GetData().GetGlobalID()));
                objectArray.Add(new LogicJSONNumber(dataSlot.GetCount()));

                jsonArray.Add(objectArray);
            }

            return jsonArray;
        }

        /// <summary>The level of a super troop is stored like the level that the player sees.</summary>
        private static LogicJSONArray UnitLevelDataSlotArrayToJSONArray(LogicArrayList<LogicDataSlot> slots)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(slots.Size());

            for (int i = 0; i < slots.Size(); i++)
            {
                LogicJSONArray slot = new LogicJSONArray(2);

                slot.Add(new LogicJSONNumber(slots[i].GetData().GetGlobalID()));
                slot.Add(new LogicJSONNumber(slots[i].GetData() is LogicCombatItemData data ? data.UnitLevelToPersistedLevel(slots[i].GetCount()) : slots[i].GetCount()));

                jsonArray.Add(slot);
            }

            return jsonArray;
        }

        public static LogicJSONArray UnitSlotArrayToJSONArray(LogicArrayList<LogicUnitSlot> dataSlotArray)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(dataSlotArray.Size());

            for (int i = 0; i < dataSlotArray.Size(); i++)
            {
                LogicUnitSlot unitSlot = dataSlotArray[i];
                LogicJSONArray objectArray = new LogicJSONArray();

                objectArray.Add(new LogicJSONNumber(unitSlot.GetData().GetGlobalID()));
                objectArray.Add(new LogicJSONNumber(((LogicCombatItemData) unitSlot.GetData()).UnitLevelToPersistedLevel(unitSlot.GetLevel())));
                objectArray.Add(new LogicJSONNumber(unitSlot.GetCount()));

                jsonArray.Add(objectArray);
            }

            return jsonArray;
        }
    }
}
