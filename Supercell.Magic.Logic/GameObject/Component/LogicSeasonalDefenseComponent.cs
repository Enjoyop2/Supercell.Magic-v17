namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicSeasonalDefenseComponent : LogicComponent
    {
        internal const int DEFENSE_LAYOUT_COUNT = 14;
        private readonly LogicSpecialAbilityData[] m_currentArchetype;
        private readonly LogicSpecialAbilityData[] m_currentArchetypeDraft;
        internal readonly LogicArrayList<LogicSeasonalDefenseArchetype> m_archetypes;

        private LogicSeasonalDefenseData m_seasonalDefenseData;

        public LogicSeasonalDefenseComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_currentArchetype = new LogicSpecialAbilityData[DEFENSE_LAYOUT_COUNT];
            this.m_currentArchetypeDraft = new LogicSpecialAbilityData[DEFENSE_LAYOUT_COUNT];
            this.m_archetypes = new LogicArrayList<LogicSeasonalDefenseArchetype>();

            LogicSeasonalDefenseData seasonData = gameObject.GetLevel().GetSeasonalDefenseManager().GetSeasonalDefenseData();

            if (seasonData != null)
            {
                this.SetSeasonalDefenseForSeason(seasonData);
            }
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.SEASONAL_DEFENSE;
        }

        public override void Destruct()
        {
            this.ClearData();
            base.Destruct();
        }

        private void SetSeasonalDefenseForSeason(LogicSeasonalDefenseData data)
        {
            this.m_seasonalDefenseData = data;

            for (int i = 0; i < data.GetArchetypes().Size(); i++)
            {
                this.m_archetypes.Add(new LogicSeasonalDefenseArchetype(this.m_parent, data.GetArchetypes()[i]));
            }
        }

        public void StartSeason(LogicSeasonalDefenseData data)
        {
            this.ClearData();
            this.SetSeasonalDefenseForSeason(data);
        }

        private void ClearData()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null)
            {
                specialAbilityComponent.DeactivateAbilities();
                specialAbilityComponent.ClearSpecialAbilities();
            }

            for (int i = 0; i < DEFENSE_LAYOUT_COUNT; i++)
            {
                this.m_currentArchetype[i] = null;
                this.m_currentArchetypeDraft[i] = null;
            }

            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                this.m_archetypes[i].Destruct();
            }

            this.m_archetypes.Clear();
        }

        public void EndSeason()
        {
            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                LogicArrayList<LogicSeasonalDefenseModule> modules = this.m_archetypes[i].GetModules();

                for (int j = 0; j < modules.Size(); j++)
                {
                    if (modules[j].IsUpgrading())
                    {
                        this.CancelUpgrading(modules[j].GetData(), 100);
                    }
                }
            }

            this.ClearData();
        }

        public int GetTotalLevelForAllArchetypes()
        {
            int level = 0;

            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                level += this.m_archetypes[i].GetModulesTotalLevel();
            }

            return level;
        }

        public bool IsAnyArchetypeUpgrading()
        {
            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                if (this.m_archetypes[i].IsUpgrading())
                {
                    return true;
                }
            }

            return false;
        }

        public static int GetRemainingUpgradeCountForAllArchetypes(int totalLevel, LogicLevel level, int townHallLevel)
        {
            LogicSeasonalDefenseManager seasonalDefenseManager = level.GetSeasonalDefenseManager();
            int count = 0;

            if (seasonalDefenseManager.GetEventId() != 0)
            {
                LogicArrayList<LogicSeasonalDefenseArchetypeData> archetypes = seasonalDefenseManager.GetSeasonalDefenseData().GetArchetypes();

                for (int i = 0; i < archetypes.Size(); i++)
                {
                    LogicArrayList<LogicSeasonalDefenseModuleData> modules = archetypes[i].GetModules();

                    for (int j = 0; j < modules.Size(); j++)
                    {
                        count += LogicMath.Max(modules[j].GetMaxUpgradeLevelForTownHallLevel(townHallLevel), 0);
                    }
                }
            }

            return count - totalLevel;
        }

        public LogicSpecialAbilityData GetCurrentArchetype(int layoutId, bool draftMode)
        {
            return draftMode ? this.m_currentArchetypeDraft[layoutId] : this.m_currentArchetype[layoutId];
        }

        public void SetArchetype(LogicSpecialAbilityData archetype, int layoutId, bool draftMode)
        {
            (draftMode ? this.m_currentArchetypeDraft : this.m_currentArchetype)[layoutId] = archetype;
            this.RefreshState(layoutId, draftMode);
        }

        public void RefreshState(int layoutId, bool draftMode)
        {
            if (this.m_seasonalDefenseData != null)
            {
                for (int i = 0; i < this.m_archetypes.Size(); i++)
                {
                    this.m_archetypes[i].SetActive(false);
                }

                this.GetLogicArchetype(this.GetCurrentArchetype(layoutId, draftMode))?.SetActive(true);
            }
        }

        public LogicSeasonalDefenseArchetype GetLogicArchetype(LogicSpecialAbilityData archetype)
        {
            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                if (this.m_archetypes[i].GetSpecialAbility() == archetype)
                {
                    return this.m_archetypes[i];
                }
            }

            return null;
        }

        public LogicSeasonalDefenseArchetype GetLogicArchetype(LogicSeasonalDefenseModuleData data)
        {
            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                if (this.m_archetypes[i].GetLogicModule(data) != null)
                {
                    return this.m_archetypes[i];
                }
            }

            return null;
        }

        public bool IsArchetypeUpgrading(LogicSpecialAbilityData archetype)
        {
            LogicSeasonalDefenseArchetype logicArchetype = this.GetLogicArchetype(archetype);
            return logicArchetype != null && logicArchetype.IsUpgrading();
        }

        public LogicSeasonalDefenseModuleData GetUpgradingModuleForArchetype(LogicSpecialAbilityData archetype)
        {
            return this.GetLogicArchetype(archetype).GetUpgradingModule().GetData();
        }

        public int GetStrengthWeight()
        {
            int totalLevel = 0;

            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                totalLevel = LogicMath.Max(totalLevel, this.m_archetypes[i].GetModulesTotalLevel());
            }

            return LogicDataTables.GetGlobals().GetSeasonalDefenseStrengthWeight(totalLevel);
        }

        public LogicSeasonalDefenseModule GetLogicModule(LogicSeasonalDefenseModuleData data)
        {
            return this.GetLogicArchetype(data)?.GetLogicModule(data);
        }

        public LogicSeasonalDefenseModule GetLogicModule(LogicGameObject workerTarget)
        {
            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                LogicArrayList<LogicSeasonalDefenseModule> modules = this.m_archetypes[i].GetModules();

                for (int j = 0; j < modules.Size(); j++)
                {
                    if (modules[j].GetWorkerTarget() == workerTarget)
                    {
                        return modules[j];
                    }
                }
            }

            return null;
        }

        internal void DebugSetModuleLevel(LogicSeasonalDefenseModuleData data, int level)
        {
            this.GetLogicModule(data).DebugSetLevel(level);
            this.GetLogicArchetype(data).RefreshAbilityLevel();
            this.m_parent.GetListener()?.RefreshState();
        }

        public bool IsModuleUpgrading(LogicSeasonalDefenseModuleData data)
        {
            LogicSeasonalDefenseModule module = this.GetLogicModule(data);
            return module != null && module.IsUpgrading();
        }

        public bool CanStartUpgradingModule(LogicSeasonalDefenseModuleData data)
        {
            LogicSeasonalDefenseArchetype archetype = this.GetLogicArchetype(data);
            LogicSeasonalDefenseModule module = archetype?.GetLogicModule(data);

            return module != null && !module.IsAtMaxLevel() && this.m_parent.GetLevel().GetTownHallLevel(0) >= data.GetRequiredTownHallLevel(module.GetNextLevel()) &&
                   !archetype.IsUpgrading();
        }

        public void StartUpgrading(LogicSeasonalDefenseModuleData data)
        {
            if (this.CanStartUpgradingModule(data))
            {
                this.GetLogicModule(data).StartUpgrading();
            }
        }

        public void FinishUpgrading(LogicSeasonalDefenseModuleData data, bool ignoreState)
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicSeasonalDefenseModule module = this.GetLogicModule(data);

            if (module == null || this.m_seasonalDefenseData == null)
            {
                return;
            }

            this.GetLogicArchetype(data).FinishUpgrading(data);
            level.GetSeasonalDefenseManager().UpgradeComplete();
            level.UpgradeCompleted(data, module.GetLevel(), false);

            if (level.IsInHomeState())
            {
                level.GetActionsTracker().RefreshStatus();
            }

            this.m_parent.XpGainHelper(LogicGamePlayUtil.TimeToExp(module.GetTotalSecondsForUpgrade(module.GetLevel())), level.GetHomeOwnerAvatar(), ignoreState);
        }

        public void CancelUpgrading(LogicSeasonalDefenseModuleData data, int refundPercentage)
        {
            LogicSeasonalDefenseModule module = this.GetLogicModule(data);

            this.m_parent.GetLevel().GetHomeOwnerAvatar().CommodityCountChangeHelper(
                0, data.GetBuildResource(), data.GetBuildCost(module.GetNextLevel()) * refundPercentage / 100);
            module.CancelUpgrading();
        }

        public bool SpeedUpUpgrading(LogicSeasonalDefenseModuleData data, int costType)
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicSeasonalDefenseModule module = this.GetLogicModule(data);

            if (!module.IsUpgrading())
            {
                return false;
            }

            if (costType == 1)
            {
                LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(this.m_parent.GetData(), playerAvatar, 1);

                if (boosterData == null)
                {
                    return false;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, -1);
            }
            else
            {
                int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(module.GetRemainingUpgradeSeconds(), 0, this.m_parent.GetVillageType(), level);

                if (!playerAvatar.HasEnoughDiamonds(speedUpCost, true, level))
                {
                    return false;
                }

                playerAvatar.UseDiamonds(speedUpCost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(0, data.GetGlobalID(), module.GetNextLevel() + 1, speedUpCost, this.m_parent.GetVillageType());
            }

            this.FinishUpgrading(data, true);

            return true;
        }

        public override void Tick()
        {
            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                this.m_archetypes[i].Tick();
            }
        }

        public override void FastForwardTime(int time)
        {
            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                this.m_archetypes[i].FastForward(time);
            }
        }

        public override void LoadingFinished()
        {
            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                this.m_archetypes[i].LoadingFinished();
            }

            // Register all abilities before applying levels.
            for (int i = 0; i < this.m_archetypes.Size(); i++)
            {
                LogicSeasonalDefenseArchetype archetype = this.m_archetypes[i];
                archetype.RefreshAbilityLevel();

                for (int j = 0; j < archetype.GetModules().Size(); j++)
                {
                    archetype.GetModules()[j].RefreshAbilityLevel();
                }
            }

            this.m_parent.GetListener()?.RefreshState();
            LogicLevel level = this.m_parent.GetLevel();
            int layoutId = level.GetLayoutIndex(this.m_parent.GetVillageType());

            if (this.m_seasonalDefenseData != null && this.m_currentArchetype[layoutId] != null)
            {
                this.GetLogicArchetype(this.m_currentArchetype[layoutId])?.SetActive(true);
            }
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            this.SaveArchetypes(jsonObject, false);

            for (int i = 0; i < DEFENSE_LAYOUT_COUNT; i++)
            {
                jsonObject.Put("m_currentArchetype_" + i, SaveData(this.m_parent.GetLevel().IsLayoutLocked(i) ? null : this.m_currentArchetype[i]));
            }

            for (int i = 0; i < DEFENSE_LAYOUT_COUNT; i++)
            {
                jsonObject.Put("m_currentArchetypeDraft_" + i, SaveData(this.m_parent.GetLevel().IsLayoutLocked(i) ? null : this.m_currentArchetypeDraft[i]));
            }
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            this.SaveArchetypes(jsonObject, true);
            jsonObject.Put("m_currentArchetype_0", LogicSeasonalDefenseComponent.SaveData(this.m_currentArchetype[layoutId]));
        }

        private void SaveArchetypes(LogicJSONObject jsonObject, bool snapshot)
        {
            if (this.m_archetypes.Size() > 0)
            {
                LogicJSONArray archetypeArray = new LogicJSONArray(this.m_archetypes.Size());

                for (int i = 0; i < this.m_archetypes.Size(); i++)
                {
                    archetypeArray.Add(this.m_archetypes[i].Save(snapshot));
                }

                jsonObject.Put("m_archetypes", archetypeArray);
            }

            jsonObject.Put("m_pSeasonalDefenseData", LogicSeasonalDefenseComponent.SaveData(this.m_seasonalDefenseData));
        }

        private static LogicJSONNode SaveData(LogicData data)
        {
            return data != null ? (LogicJSONNode) new LogicJSONNumber(data.GetGlobalID()) : new LogicJSONNull();
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            this.LoadArchetypes(jsonObject, false);
            this.LoadCurrentArchetype(jsonObject);
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            this.LoadArchetypes(jsonObject, true);
            this.LoadCurrentArchetype(jsonObject);
        }

        private void LoadArchetypes(LogicJSONObject jsonObject, bool snapshot)
        {
            this.ClearData();

            LogicJSONNode seasonNode = jsonObject.Get("m_pSeasonalDefenseData");

            if (seasonNode != null)
            {
                this.m_seasonalDefenseData = (LogicSeasonalDefenseData) LogicSeasonalDefenseComponent.LoadData(seasonNode, LogicDataType.SEASONAL_DEFENSE);
            }

            LogicJSONArray archetypeArray = jsonObject.GetJSONArray("m_archetypes");

            for (int i = 0; archetypeArray != null && i < archetypeArray.Size(); i++)
            {
                LogicJSONObject archetypeObject = archetypeArray.Get(i) as LogicJSONObject;

                if (archetypeObject == null)
                {
                    continue;
                }

                LogicSeasonalDefenseArchetype archetype = new LogicSeasonalDefenseArchetype(this.m_parent);

                if (snapshot)
                {
                    archetype.LoadFromSnapshot(archetypeObject);
                }
                else
                {
                    archetype.Load(archetypeObject);
                }

                if (archetype.GetData() != null)
                {
                    this.m_archetypes.Add(archetype);
                }
                else
                {
                    archetype.Destruct();
                }
            }
        }

        private void LoadCurrentArchetype(LogicJSONObject jsonObject)
        {
            for (int i = 0; i < DEFENSE_LAYOUT_COUNT; i++)
            {
                this.m_currentArchetype[i] =
                    (LogicSpecialAbilityData) LogicSeasonalDefenseComponent.LoadData(jsonObject.Get("m_currentArchetype_" + i), LogicDataType.SPECIAL_ABILITY);
                this.m_currentArchetypeDraft[i] =
                    (LogicSpecialAbilityData) LogicSeasonalDefenseComponent.LoadData(jsonObject.Get("m_currentArchetypeDraft_" + i), LogicDataType.SPECIAL_ABILITY);
            }
        }

        private static LogicData LoadData(LogicJSONNode node, LogicDataType dataType)
        {
            return LogicDataTables.GetDataById((node as LogicJSONNumber)?.GetIntValue() ?? 0, dataType);
        }

        public int GetModuleNextLevel(LogicSeasonalDefenseModuleData data)
        {
            return this.GetLogicModule(data)?.GetNextLevel() ?? -1;
        }
    }
}
