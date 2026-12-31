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
        private readonly LogicArrayList<LogicDataSlot> m_totalResources = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_expendableUnits = new();
        private readonly LogicArrayList<LogicDataSlot> m_expendableSpells = new();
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

        private LogicUnitSlot m_firstSiegeMachine;

        private int m_emote;
        private int m_defenderEmote;
        private readonly LogicArrayList<int> m_attackerConsumables = new();
        private readonly LogicArrayList<int> m_defenderConsumables = new();
        private readonly LogicArrayList<LogicDataSlot> m_guardianUsed = new();
        private int m_defenderThVariantId;
        private readonly LogicArrayList<int> m_battleOptionsTriggerTypes = new();
        private readonly LogicArrayList<int> m_battleOptionsOptionCounts = new();
        private readonly LogicArrayList<int> m_battleOptionsSelectedIndices = new();
        private readonly LogicArrayList<int> m_battleOptionsAutoSelected = new();
        private readonly LogicArrayList<int> m_battleOptionsOptionIds = new();
        private readonly LogicArrayList<int> m_battleOptionsOptionAmounts = new();
        private int m_deployedUnitHousingSpace;
        private int m_battleTime;
        private int m_prepTime;
        private int m_tacticalViewTime;
        private int m_villageType;
        private int m_stage;
        private int m_battleModifier;
        private int m_boostedEventTroop;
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

        private int m_ffThreshold = -1;
        private int m_ffFirstUseSeconds = -1;
        private int m_ffUseCount;
        private int m_battleStartTime = -1;
        private readonly LogicArrayList<LogicData> m_eventBoostedObjects = new();
        private bool m_value495;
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

        public void SetEmote(int globalId)
        {
            this.m_emote = globalId;
        }

        public void SetDefenderEmote(int globalId)
        {
            this.m_defenderEmote = globalId;
        }

        public void SetBattleModifier(int globalId)
        {
            this.m_battleModifier = globalId;
        }

        public void BattleSpeedChanged(int elapsed)
        {
            if (this.m_ffFirstUseSeconds < 0)
                this.m_ffFirstUseSeconds = elapsed;
            ++this.m_ffUseCount;
        }

        public void SetFastForwardThreshold(int seconds)
        {
            this.m_ffThreshold = seconds;
        }

        public LogicUnitSlot GetFirstSiegeMachine()
        {
            return this.m_firstSiegeMachine;
        }

        public void SetMaxOutArmyUsed(bool used)
        {
            this.m_maxOutArmyUsed = used;
        }

        public void SetHeroPotionUsed(bool used)
        {
            this.m_heroPotionUsed = used;
        }

        internal void AddEventBoostedObject(LogicData data)
        {
            if (data != null && this.m_eventBoostedObjects.IndexOf(data) == -1)
                this.m_eventBoostedObjects.Add(data);
        }

        public void SetBoostedEventTroop(int globalId)
        {
            this.m_boostedEventTroop = globalId;
        }

        public void SetLegendaryMatch(bool legendaryMatch)
        {
            this.m_legendaryMatch = legendaryMatch;
        }

        public void SetValue495(bool value)
        {
            this.m_value495 = value;
        }

        public void SetAttackerBuilderHallLevel(int level)
        {
            this.m_attackerBuilderHallLevel = level;
        }

        public void SetDefenderBuilderHallLevel(int level)
        {
            this.m_defenderBuilderHallLevel = level;
        }

        public void SetDefenderHeroes(LogicArrayList<LogicDataSlot> heroes)
        {
            this.m_defenderHeroes.Clear();
            this.m_defenderHeroes.AddAll(heroes);
        }

        public void SetSeasonalArchetypes(LogicArrayList<int> archetypes)
        {
            this.m_seasonalArchetypes.Clear();
            this.m_seasonalArchetypes.AddAll(archetypes);
        }

        public void SetSeasonalModules(LogicArrayList<LogicDataSlot> modules)
        {
            this.m_seasonalModules.Clear();
            this.m_seasonalModules.AddAll(modules);
        }

        public void AddGuardianUsed(LogicGuardianData guardian, int upgLevel)
        {
            this.m_guardianUsed.Add(new LogicDataSlot(guardian, upgLevel));
        }

        public void SetDefenderThVariantId(int id)
        {
            this.m_defenderThVariantId = id;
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

        public int GetStolenResource(LogicResourceData data)
        {
            return LogicDataSlot.GetCount(this.m_stolenResources, data);
        }

        public int GetExtraStolenResource(LogicResourceData data)
        {
            return LogicDataSlot.GetCount(this.m_extraStolenResources, data);
        }

        public int GetTotalResources(LogicResourceData data)
        {
            return this.m_totalResources[data.GetInstanceID()].GetCount();
        }

        // One Dark Elixir counts as 100 Gold or Elixir.
        public int GetLostLootPercentage()
        {
            if (this.m_stolenResources.Size() == 0)
            {
                return 0;
            }

            LogicResourceData gold = LogicDataTables.GetGoldData();
            LogicResourceData elixir = LogicDataTables.GetElixirData();
            LogicResourceData darkElixir = LogicDataTables.GetDarkElixirData();

            long stolen = (long) this.GetStolenResource(gold) + this.GetStolenResource(elixir) + 100 * this.GetStolenResource(darkElixir);
            long total = (long) this.GetTotalResources(gold) + this.GetTotalResources(elixir) + 100 * this.GetTotalResources(darkElixir);

            return total >= 1 ? (int) (100 * stolen / total) : 0;
        }

        public int GetAvailableResourcesForHUD(LogicResourceData data)
        {
            return LogicMath.Max(this.GetTotalResources(data) - this.GetStolenResource(data), 0);
        }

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

        // Options that the player was offered. Returns their place in the log.
        public int AddBattleOptions(int triggerType, LogicArrayList<int> optionIds, LogicArrayList<int> optionAmounts)
        {
            this.m_battleOptionsTriggerTypes.Add(triggerType);
            this.m_battleOptionsOptionCounts.Add(optionIds.Size());
            this.m_battleOptionsSelectedIndices.Add(-1);
            this.m_battleOptionsAutoSelected.Add(0);
            this.m_battleOptionsOptionIds.AddAll(optionIds);
            this.m_battleOptionsOptionAmounts.AddAll(optionAmounts);
            return this.m_battleOptionsTriggerTypes.Size() - 1;
        }

        public void SetSelectedBattleOption(int index, int option, bool autoSelected)
        {
            if ((uint) index < this.m_battleOptionsSelectedIndices.Size())
            {
                this.m_battleOptionsSelectedIndices[index] = option;
                this.m_battleOptionsAutoSelected[index] = autoSelected ? 1 : 0;
            }
        }

        public void AddDeployedSquadMembers(LogicArrayList<LogicDataSlot> units)
        {
            for (int i = 0; i < this.m_castedUnitCount.Size(); i++)
            {
                LogicDataSlot slot = this.m_castedUnitCount[i];

                if (slot.GetData() is LogicCharacterData characterData && characterData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER &&
                    characterData.GetSquad()?.GetMembers() is LogicArrayList<LogicUnitSlot> members)
                {
                    for (int j = 0; j < members.Size(); j++)
                    {
                        int count = members[j].GetCount() * slot.GetCount();

                        if (members[j].GetData() != null && count >= 1)
                        {
                            LogicDataSlot.AddCount(units, members[j].GetData(), count);
                        }
                    }
                }
            }
        }

        public int GetDeployedSquadMemberCount(LogicData data)
        {
            LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();
            this.AddDeployedSquadMembers(units);

            return LogicDataSlot.GetCount(units, data);
        }

        public LogicArrayList<LogicDataSlot> GetAllStolenResources()
        {
            LogicArrayList<LogicDataSlot> resources = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < this.m_stolenResources.Size(); i++)
            {
                LogicDataSlot.AddCount(resources, this.m_stolenResources[i].GetData(), this.m_stolenResources[i].GetCount());
            }

            for (int i = 0; i < this.m_extraStolenResources.Size(); i++)
            {
                LogicDataSlot.AddCount(resources, this.m_extraStolenResources[i].GetData(), this.m_extraStolenResources[i].GetCount());
            }

            return resources;
        }

        public LogicArrayList<LogicDataSlot> GetExpendableUnits()
        {
            return this.m_expendableUnits;
        }

        public LogicArrayList<LogicDataSlot> GetExpendableSpells()
        {
            return this.m_expendableSpells;
        }

        public LogicArrayList<LogicUnitSlot> GetCastedAllianceUnits()
        {
            return this.m_castedAllianceUnitCount;
        }

        public LogicArrayList<LogicUnitSlot> GetCastedAllianceSpells()
        {
            return this.m_castedAllianceSpellCount;
        }

        public int GetCombatCost(LogicResourceData data)
        {
            return LogicDataSlot.GetCount(this.m_costCount, data);
        }

        public void ForceBattleStarted()
        {
            this.m_battleStarted = true;
        }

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

        public int GetBattleStartTime()
        {
            return this.m_battleStartTime;
        }

        public void SetBattleStartTime(int value)
        {
            this.m_battleStartTime = value;
        }

        public int GetDeployedUnitHousingSpace()
        {
            return this.m_deployedUnitHousingSpace;
        }

        public bool HasDeployedUnitsOrSpells()
        {
            return this.m_castedUnitCount.Size() > 0 || this.m_castedSpellCount.Size() > 0 || this.m_castedAllianceUnitCount.Size() > 0 ||
                   this.m_castedAllianceSpellCount.Size() > 0;
        }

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

            return this.GetDeployedSquadMemberCount(data) > 0;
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

        public bool HasDeployedAllianceUnitsOrSpells()
        {
            return this.m_castedAllianceUnitCount.Size() > 0 || this.m_castedAllianceSpellCount.Size() > 0;
        }

        public void SetAttackerConsumables(LogicArrayList<int> consumables)
        {
            this.m_attackerConsumables.Clear();
            this.m_attackerConsumables.AddAll(consumables);
        }

        public void SetAllianceCastleUsed()
        {
            this.m_allianceUsed = true;
        }

        public bool IsAllianceUsed()
        {
            return this.m_allianceUsed;
        }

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
                                dataSlot.SetCount(dataSlot.GetCount() + ((LogicBuilding) buildings[j]).GetCapitalGoldLoot());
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

                        LogicArrayList<LogicGameObject> heroFlags = level.GetGameObjectManagerAt(0).GetGameObjects(LogicGameObjectType.HERO_FLAG);
                        int layout = level.GetActiveLayout(0);

                        for (int j = 0; j < heroFlags.Size(); j++)
                        {
                            LogicHeroFlag heroFlag = (LogicHeroFlag) heroFlags[j];

                            if (heroFlag.GetLootResource(layout) == data)
                            {
                                dataSlot.SetCount(dataSlot.GetCount() + heroFlag.GetLootAmount(layout));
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
            int levelIdx = LogicDataSlot.GetDataIndex(this.m_unitLevelCount, data);
            int upgLevel = levelIdx >= 0 ? this.m_unitLevelCount[levelIdx].GetCount() : (this.m_level.GetVisitorAvatar()?.GetUnitUpgradeLevel(data) ?? 0);
            this.IncrementDeployedAttackerUnits(data, count, upgLevel);
        }

        public void IncrementDeployedAttackerUnits(LogicCombatItemData data, int count, int upgLevel)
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

            int housing = multiplier * LogicGamePlayUtil.GetHousingSpace(data, upgLevel) * count / 100;
            this.IncreaseDeployedHousingSpace(housing);
            this.m_deployedUnitHousingSpace += housing;

            if (LogicDataSlot.GetDataIndex(this.m_castedUnitCount, data) == -1 && this.m_firstSiegeMachine == null &&
                data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            {
                this.m_firstSiegeMachine = new LogicUnitSlot(data, -1, count);
            }

            LogicDataSlot.AddCount(this.m_castedUnitCount, data, count);
        }

        public void IncrementDeployedAttackerClanCastleUnits(LogicCharacterData data, int count, int upgLevel)
        {
            int housing = LogicDataTables.GetGlobals().GetAllianceUnitHousingCostMultiplier() * LogicGamePlayUtil.GetHousingSpace(data, upgLevel) * count / 100;
            this.IncreaseDeployedHousingSpace(housing);
            this.m_deployedUnitHousingSpace += housing;

            if (LogicUnitSlot.GetDataIndex(this.m_castedAllianceUnitCount, data, upgLevel) == -1 && this.m_firstSiegeMachine == null &&
                data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            {
                this.m_firstSiegeMachine = new LogicUnitSlot(data, upgLevel, count);
            }

            LogicUnitSlot.AddCount(this.m_castedAllianceUnitCount, data, upgLevel, count);
        }

        public void IncrementExpendableUnits(LogicCharacterData data, int count) => LogicDataSlot.AddCount(this.m_expendableUnits, data, count);
        public void IncrementExpendableSpells(LogicSpellData data, int count) => LogicDataSlot.AddCount(this.m_expendableSpells, data, count);

        public void IncrementCastedSpells(LogicSpellData data, int count)
        {
            this.IncrementCastedSpells(data, count, this.m_level.GetVisitorAvatar()?.GetUnitUpgradeLevel(data) ?? 0);
        }

        public void IncrementCastedSpells(LogicSpellData data, int count, int upgLevel)
        {
            this.IncreaseDeployedHousingSpace(LogicDataTables.GetGlobals().GetSpellHousingCostMultiplier() * LogicGamePlayUtil.GetHousingSpace(data, upgLevel) * count / 100);
            LogicDataSlot.AddCount(this.m_castedSpellCount, data, count);
        }

        public void IncrementCastedClanCastleSpells(LogicSpellData data, int count, int upgLevel)
        {
            this.IncreaseDeployedHousingSpace(LogicDataTables.GetGlobals().GetSpellHousingCostMultiplier() * LogicGamePlayUtil.GetHousingSpace(data, upgLevel) * count / 100);
            LogicUnitSlot.AddCount(this.m_castedAllianceSpellCount, data, upgLevel, count);
        }

        public void IncrementDeployedDefenderClanCastleUnits(LogicCharacterData data, int count, int upgLevel)
        {
            LogicUnitSlot.AddCount(this.m_deployedDefenderAllianceUnits, data, upgLevel, count);
        }

        public void SetDefenderClanCastleUnits(LogicArrayList<LogicUnitSlot> units)
        {
            this.m_defenderAllianceUnits.Clear();

            for (int i = 0; i < units.Size(); i++)
            {
                this.m_defenderAllianceUnits.Add(new LogicUnitSlot(units[i].GetData(), units[i].GetLevel(), units[i].GetCount()));
            }
        }

        public void IncrementDefenseBonus(int count)
        {
            this.m_totalDefenseBonus += count;
        }

        public void IncrementDefendingHeroKilled(LogicHeroData data, int upgLevel)
        {
            if (this.m_level != null && this.m_level.GetHomeOwnerAvatar() != null && this.m_level.GetHomeOwnerAvatar().IsClientAvatar() && this.m_level.GetState() == 2 &&
                this.m_level.IsHomePvpBattle())
            {
                this.m_level.GetActionsTracker().DefendingHeroKilledInPVP(data, upgLevel);
            }
        }

        public void AddSkin(LogicCharacterData characterData, LogicSkinData skinData)
        {
            this.m_skins.Add(new LogicDataSlot(characterData, skinData.GetGlobalID()));
        }

        public LogicSkinData GetSkin(LogicCharacterData characterData)
        {
            return (LogicSkinData) LogicDataTables.GetDataById(LogicDataSlot.GetCount(this.m_skins, characterData), LogicDataType.SKIN);
        }

        public void AddCharacterItem(LogicCharacterData characterData, LogicCharacterItemData itemData, int upgLevel)
        {
            this.m_characterItems.Add(new LogicDataSlot(characterData, itemData.GetGlobalID()));
            LogicDataSlot.AddCount(this.m_characterItems, itemData, upgLevel);
        }

        public LogicCharacterItemData GetCharacterItem(LogicCharacterData characterData, int index)
        {
            return (LogicCharacterItemData) LogicDataTables.GetDataById(LogicDataSlot.GetCount(this.m_characterItems, characterData, index), LogicDataType.CHARACTER_ITEM);
        }

        public int GetCharacterItemLevel(LogicCharacterItemData itemData)
        {
            return LogicDataSlot.GetCount(this.m_characterItems, itemData);
        }

        public void IncrementDestroyedBuildingCount(LogicBuilding building, int upgLevel)
        {
            LogicBuildingData data = building.GetBuildingData();

            if (data.IsTownHall() || data.IsTownHallVillage2() || data.IsOutpost())
            {
                this.m_townhallDestroyed = true;
                this.StarEarned();
                this.m_level.GetBattleOptionsManager().StarsChanged(this.GetStars());

                if (this.m_level.GetVisitorAvatar() != null && this.m_level.GetState() == 2 && this.m_level.GetMatchType() is 2 or 3 or 5 or 7)
                {
                    LogicAvatar attacker = this.m_level.GetVisitorAvatar();
                    attacker.SetVariableById(169, attacker.GetVariableById(169) + 1); // SeasonPassTaskDestroyTH
                }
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

        public int GetCombatItemLevel(LogicData data)
        {
            return LogicDataSlot.GetCount(this.m_unitLevelCount, data);
        }

        public int GetDeployedUnitCountByData(LogicCharacterData data)
        {
            return LogicDataSlot.GetCount(this.m_castedUnitCount, data);
        }

        public int GetDeployedUnitCount()
        {
            int count = 0;

            for (int i = 0; i < this.m_castedUnitCount.Size(); i++)
            {
                count += this.m_castedUnitCount[i].GetCount();
            }

            return count;
        }

        public bool IsUnitBoosted(LogicData data)
        {
            if (data is LogicCharacterData character && character.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER &&
                character.GetSquad() != null)
                return false;

            for (int i = this.m_eventBoostedObjects.Size() - 1; i >= 0; i--)
                if (this.m_eventBoostedObjects[i] == data)
                    return true;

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

            if (this.m_expendableUnits.Size() > 0)
                jsonObject.Put("expendable_units", LogicBattleLog.DataSlotArrayToJSONArray(this.m_expendableUnits));
            if (this.m_expendableSpells.Size() > 0)
                jsonObject.Put("expendable_spells", LogicBattleLog.DataSlotArrayToJSONArray(this.m_expendableSpells));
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

            if (this.m_emote != 0)
                jsonObject.Put("emote", new LogicJSONNumber(this.m_emote));
            if (this.m_defenderEmote != 0)
                jsonObject.Put("defender_emote", new LogicJSONNumber(this.m_defenderEmote));
            if (this.m_attackerConsumables.Size() > 0)
                jsonObject.Put("attacker_consumables", LogicJSONHelper.CreateJSONArray(this.m_attackerConsumables));
            if (this.m_defenderConsumables.Size() > 0)
                jsonObject.Put("defender_consumables", LogicJSONHelper.CreateJSONArray(this.m_defenderConsumables));
            if (this.m_guardianUsed.Size() > 0)
                jsonObject.Put("guardian_used", DataSlotArrayToJSONArray(this.m_guardianUsed));
            if (this.m_defenderThVariantId != 0)
                jsonObject.Put("defender_th_variant_id", new LogicJSONNumber(this.m_defenderThVariantId));
            if (this.m_battleOptionsTriggerTypes.Size() > 0)
                jsonObject.Put("battle_options_trigger_types", LogicJSONHelper.CreateJSONArray(this.m_battleOptionsTriggerTypes));
            if (this.m_battleOptionsOptionCounts.Size() > 0)
                jsonObject.Put("battle_options_option_counts", LogicJSONHelper.CreateJSONArray(this.m_battleOptionsOptionCounts));
            if (this.m_battleOptionsSelectedIndices.Size() > 0)
                jsonObject.Put("battle_options_selected_indices", LogicJSONHelper.CreateJSONArray(this.m_battleOptionsSelectedIndices));
            if (this.m_battleOptionsAutoSelected.Size() > 0)
                jsonObject.Put("battle_options_auto_selected", LogicJSONHelper.CreateJSONArray(this.m_battleOptionsAutoSelected));
            if (this.m_battleOptionsOptionIds.Size() > 0)
                jsonObject.Put("battle_options_option_ids", LogicJSONHelper.CreateJSONArray(this.m_battleOptionsOptionIds));
            if (this.m_battleOptionsOptionAmounts.Size() > 0)
                jsonObject.Put("battle_options_option_amounts", LogicJSONHelper.CreateJSONArray(this.m_battleOptionsOptionAmounts));

            if (this.m_eventBoostedObjects.Size() > 0)
            {
                LogicJSONArray objects = new LogicJSONArray();
                for (int i = 0; i < this.m_eventBoostedObjects.Size(); i++)
                    objects.Add(new LogicJSONString(this.m_eventBoostedObjects[i]?.GetGlobalID().ToString() ?? string.Empty));
                jsonObject.Put("eventBoostedObjects", objects);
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

            if (this.m_capitalAttackBonus != 0)
                statObject.Put("capitalAttackBonus", new LogicJSONNumber(this.m_capitalAttackBonus));
            if (this.m_maxOutArmyUsed)
                statObject.Put("maxOutArmyUsed", new LogicJSONBoolean(true));
            if (this.m_heroPotionUsed)
                statObject.Put("heroPotionUsed", new LogicJSONBoolean(true));
            if (this.m_boostedEventTroop != 0)
                statObject.Put("boostedEventTroop", new LogicJSONNumber(this.m_boostedEventTroop));
            if (this.m_ffThreshold >= 0)
                statObject.Put("ffThreshold", new LogicJSONNumber(this.m_ffThreshold));
            if (this.m_ffFirstUseSeconds >= 0)
                statObject.Put("ffFirstUseSeconds", new LogicJSONNumber(this.m_ffFirstUseSeconds));
            if (this.m_ffUseCount != 0)
                statObject.Put("ffUseCount", new LogicJSONNumber(this.m_ffUseCount));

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

            if (homeId != null)
            {
                LogicJSONArray homeIdArray = new LogicJSONArray(2);

                homeIdArray.Add(new LogicJSONNumber(homeId.GetHigherInt()));
                homeIdArray.Add(new LogicJSONNumber(homeId.GetLowerInt()));

                statObject.Put("homeID", homeIdArray);
            }

            if (allianceBadgeId != -2)
            {
                statObject.Put("allianceBadge", new LogicJSONNumber(allianceBadgeId));
            }

            if (allianceBadgeId2 != -2)
            {
                statObject.Put("allianceBadge2", new LogicJSONNumber(allianceBadgeId2));
            }

            if (allianceId != null && !allianceId.IsZero())
            {
                LogicJSONArray allianceIdArray = new LogicJSONArray(2);

                allianceIdArray.Add(new LogicJSONNumber(allianceId.GetHigherInt()));
                allianceIdArray.Add(new LogicJSONNumber(allianceId.GetLowerInt()));

                statObject.Put("allianceID", allianceIdArray);
            }

            if (!village2Match)
            {
                statObject.Put("deployedHousingSpace", new LogicJSONNumber(this.m_deployedHousingSpace));
                statObject.Put("deployedUnitHousingSpace", new LogicJSONNumber(this.m_deployedUnitHousingSpace));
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

        private void LoadLogicLongFromJSON(LogicJSONObject jsonObject, string key, ref LogicLong value)
        {
            LogicJSONArray jsonArray = jsonObject.GetJSONArray(key);

            if (jsonArray != null && jsonArray.Size() == 2)
            {
                value = new LogicLong(jsonArray.GetJSONNumber(0).GetIntValue(), jsonArray.GetJSONNumber(1).GetIntValue());
            }
        }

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

            this.AddJSONDataSlotsToArray(root.Get("expendable_units"), this.m_expendableUnits);
            this.AddJSONDataSlotsToArray(root.Get("expendable_spells"), this.m_expendableSpells);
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
            this.m_emote = LogicJSONHelper.GetInt(root, "emote", 0);
            this.m_defenderEmote = LogicJSONHelper.GetInt(root, "defender_emote", 0);
            this.AddJSONIntArrayToArray(root.Get("attacker_consumables"), this.m_attackerConsumables);
            this.AddJSONIntArrayToArray(root.Get("defender_consumables"), this.m_defenderConsumables);
            this.AddJSONDataSlotsToArray(root.Get("guardian_used"), this.m_guardianUsed);
            this.m_defenderThVariantId = LogicJSONHelper.GetInt(root, "defender_th_variant_id", 0);
            this.AddJSONIntArrayToArray(root.Get("battle_options_trigger_types"), this.m_battleOptionsTriggerTypes);
            this.AddJSONIntArrayToArray(root.Get("battle_options_option_counts"), this.m_battleOptionsOptionCounts);
            this.AddJSONIntArrayToArray(root.Get("battle_options_selected_indices"), this.m_battleOptionsSelectedIndices);
            this.AddJSONIntArrayToArray(root.Get("battle_options_auto_selected"), this.m_battleOptionsAutoSelected);
            this.AddJSONIntArrayToArray(root.Get("battle_options_option_ids"), this.m_battleOptionsOptionIds);
            this.AddJSONIntArrayToArray(root.Get("battle_options_option_amounts"), this.m_battleOptionsOptionAmounts);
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
            this.m_deployedUnitHousingSpace = LogicJSONHelper.GetInt(stats, "deployedUnitHousingSpace", this.m_deployedUnitHousingSpace);
            this.m_ffThreshold = LogicJSONHelper.GetInt(stats, "ffThreshold", this.m_ffThreshold);
            this.m_ffFirstUseSeconds = LogicJSONHelper.GetInt(stats, "ffFirstUseSeconds", this.m_ffFirstUseSeconds);
            this.m_ffUseCount = LogicJSONHelper.GetInt(stats, "ffUseCount", this.m_ffUseCount);

            this.m_eventBoostedObjects.Clear();
            LogicJSONArray objects = root.GetJSONArray("eventBoostedObjects");
            for (int i = 0; objects != null && i < objects.Size(); i++)
            {
                int.TryParse(objects.GetJSONString(i)?.GetStringValue(), out int globalId);
                this.m_eventBoostedObjects.Add(LogicDataTables.GetDataById(globalId));
            }

            this.m_firstSiegeMachine = null;

            for (int i = 0; i < this.m_castedUnitCount.Size() && this.m_firstSiegeMachine == null; i++)
            {
                LogicDataSlot slot = this.m_castedUnitCount[i];

                if (slot.GetCount() >= 1 && slot.GetData() is LogicCombatItemData data && data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                {
                    this.m_firstSiegeMachine = new LogicUnitSlot(slot.GetData(), slot.GetCount(), -1);
                }
            }

            for (int i = 0; i < this.m_castedAllianceUnitCount.Size() && this.m_firstSiegeMachine == null; i++)
            {
                LogicUnitSlot slot = this.m_castedAllianceUnitCount[i];

                if (slot.GetCount() >= 1 && slot.GetData() is LogicCombatItemData data && data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                {
                    this.m_firstSiegeMachine = new LogicUnitSlot(slot.GetData(), slot.GetLevel(), slot.GetCount());
                }
            }

            this.m_legendaryMatch = LogicJSONHelper.GetBool(stats, "legendaryMatch", this.m_legendaryMatch);
            this.m_battleModifier = LogicJSONHelper.GetInt(stats, "battleModifier", this.m_battleModifier);

            return stats;
        }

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

        public LogicBattleLog CloneForNextStage()
        {
            ByteStream stream = new ByteStream(256);
            this.Encode(stream);

            LogicBattleLog clone = new LogicBattleLog(this.m_level);
            clone.Decode(new ByteStream(stream.GetByteArray(), stream.GetLength()));

            return clone;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            void WriteResources(LogicArrayList<LogicDataSlot> resources)
            {
                encoder.WriteVInt(resources.Size());
                for (int i = 0; i < resources.Size(); i++)
                {
                    encoder.WriteBoolean(resources[i] != null);
                    resources[i]?.Encode(encoder);
                }
            }

            encoder.WriteVInt(this.m_villageType);
            encoder.WriteVInt(this.m_battleModifier);
            encoder.WriteBoolean(this.m_startTownHallDestroyed);
            encoder.WriteVInt(this.m_boostedEventTroop);
            WriteResources(this.m_stolenResources);
            WriteResources(this.m_totalResources);
            encoder.WriteVInt(this.m_eventBoostedObjects.Size());
            for (int i = 0; i < this.m_eventBoostedObjects.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_eventBoostedObjects[i]);

            encoder.WriteBoolean(this.m_attackerHomeId != null);
            this.m_attackerHomeId?.Encode(encoder);
            encoder.WriteBoolean(this.m_battleStarted);
            encoder.WriteVInt(this.m_originalDefenderScore);
            encoder.WriteStringReference(this.m_defenderName);
            encoder.WriteStringReference(this.m_attackerAllianceName);
            encoder.WriteBoolean(this.m_defenderHomeId != null);
            this.m_defenderHomeId?.Encode(encoder);
            encoder.WriteVInt(this.m_defenderBuilderHallLevel);
            encoder.WriteStringReference(this.m_defenderAllianceName);
            encoder.WriteBoolean(this.m_legendaryMatch);
            encoder.WriteVInt(this.m_attackerAllianceLevel);
            encoder.WriteBoolean(this.m_value495);
            encoder.WriteVInt(this.m_defenderAllianceBadgeId);
            encoder.WriteVInt(this.m_stage);
            encoder.WriteVInt(this.m_attackerBuilderHallLevel);
            encoder.WriteBoolean(this.m_heroPotionUsed);
            encoder.WriteBoolean(this.m_defenderAllianceId != null);
            this.m_defenderAllianceId?.Encode(encoder);
            WriteResources(this.m_extraStolenResources);
            encoder.WriteVInt(this.m_defenderAllianceLevel);
            encoder.WriteVInt(this.m_totalDefenseBonus);
            encoder.WriteBoolean(this.m_attackerAllianceId != null);
            this.m_attackerAllianceId?.Encode(encoder);
            encoder.WriteVInt(this.m_startStars);
            encoder.WriteVInt(this.m_attackerAllianceBadgeId);
            encoder.WriteVInt(this.m_originalAttackerScore);
            encoder.WriteBoolean(this.m_maxOutArmyUsed);
            encoder.WriteStringReference(this.m_attackerName);
            encoder.WriteVInt(this.m_startDestructionPercentage);
        }

        // A missing ID clears the previous value.
        public void Decode(ByteStream stream)
        {
            void ReadResources(LogicArrayList<LogicDataSlot> resources)
            {
                resources.Clear();
                for (int i = stream.ReadVInt(); i > 0; i--)
                {
                    LogicDataSlot slot = stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null;
                    slot?.Decode(stream);
                    resources.Add(slot);
                }
            }

            this.m_villageType = stream.ReadVInt();
            this.m_battleModifier = stream.ReadVInt();
            this.m_startTownHallDestroyed = stream.ReadBoolean();
            this.m_boostedEventTroop = stream.ReadVInt();
            ReadResources(this.m_stolenResources);
            ReadResources(this.m_totalResources);
            this.m_eventBoostedObjects.Clear();
            for (int i = stream.ReadVInt(); i > 0; i--)
                this.m_eventBoostedObjects.Add(ByteStreamHelper.ReadDataReference(stream));

            this.m_attackerHomeId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_battleStarted = stream.ReadBoolean();
            this.m_originalDefenderScore = stream.ReadVInt();
            this.m_defenderName = stream.ReadStringReference(1024);
            this.m_attackerAllianceName = stream.ReadStringReference(1024);
            this.m_defenderHomeId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_defenderBuilderHallLevel = stream.ReadVInt();
            this.m_defenderAllianceName = stream.ReadStringReference(1024);
            this.m_legendaryMatch = stream.ReadBoolean();
            this.m_attackerAllianceLevel = stream.ReadVInt();
            this.m_value495 = stream.ReadBoolean();
            this.m_defenderAllianceBadgeId = stream.ReadVInt();
            this.m_stage = stream.ReadVInt();
            this.m_attackerBuilderHallLevel = stream.ReadVInt();
            this.m_heroPotionUsed = stream.ReadBoolean();
            this.m_defenderAllianceId = stream.ReadBoolean() ? stream.ReadLong() : null;
            ReadResources(this.m_extraStolenResources);
            this.m_defenderAllianceLevel = stream.ReadVInt();
            this.m_totalDefenseBonus = stream.ReadVInt();
            this.m_attackerAllianceId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_startStars = stream.ReadVInt();
            this.m_attackerAllianceBadgeId = stream.ReadVInt();
            this.m_originalAttackerScore = stream.ReadVInt();
            this.m_maxOutArmyUsed = stream.ReadBoolean();
            this.m_attackerName = stream.ReadStringReference(1024);
            this.m_startDestructionPercentage = stream.ReadVInt();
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
