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

    /// <summary>
    ///     v17.360.13 LogicSeasonalDefenseComponent: the archetypes that the platform has in this season, and the one that each
    ///     layout uses.
    /// </summary>
    public class LogicSeasonalDefenseComponent : LogicComponent
    {
        private readonly LogicSpecialAbilityData[] m_currentArchetype;
        private readonly LogicSpecialAbilityData[] m_currentArchetypeDraft;
        internal readonly LogicArrayList<LogicSeasonalDefenseArchetype> m_archetypes;

        private LogicSeasonalDefenseData m_seasonalDefenseData;

        public LogicSeasonalDefenseComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_currentArchetype = new LogicSpecialAbilityData[LogicLevel.LAYOUT_COUNT];
            this.m_currentArchetypeDraft = new LogicSpecialAbilityData[LogicLevel.LAYOUT_COUNT];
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

        /// <summary>Gives the platform the defenses of a new season, all at the first level.</summary>
        public void StartSeason(LogicSeasonalDefenseData data)
        {
            this.ClearData();
            this.SetSeasonalDefenseForSeason(data);
        }

        private void ClearData()
        {
            // v17.360.13 LogicSeasonalDefenseComponent::clearData (0x100B73030)
            this.m_parent.GetSpecialAbilityComponent()?.ClearSpecialAbilities();

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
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

        /// <summary>Takes the defenses of the season away. A started upgrade is paid back in full.</summary>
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

        /// <summary>The upgrades of the modules of this season that a platform with a total level still has.</summary>
        public static int GetRemainingUpgradeCountForAllArchetypes(int totalLevel, LogicLevel level)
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
                        count += modules[j].GetLevelCount() - 1;
                    }
                }
            }

            return count - totalLevel;
        }

        public LogicSpecialAbilityData GetCurrentArchetype(int layoutId, bool draftMode)
        {
            return draftMode ? this.m_currentArchetypeDraft[layoutId] : this.m_currentArchetype[layoutId];
        }

        /// <summary>Gives a layout another defense. The platform shows it at once, even when the layout is not in use.</summary>
        public void SetArchetype(LogicSpecialAbilityData archetype, int layoutId, bool draftMode)
        {
            // v17.360.13 LogicSeasonalDefenseComponent::setArchetype (0x100B73EBC)
            (draftMode ? this.m_currentArchetypeDraft : this.m_currentArchetype)[layoutId] = archetype;
            this.RefreshState(layoutId, draftMode);
        }

        /// <summary>Makes the platform the defense that it is in a layout.</summary>
        public void RefreshState(int layoutId, bool draftMode)
        {
            // v17.360.13 LogicSeasonalDefenseComponent::refreshState (0x100B74314)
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

        /// <summary>The platform is as strong as the defense with the most module levels.</summary>
        public int GetStrengthWeight()
        {
            // v17.360.13 LogicSeasonalDefenseComponent::getStrengthWeight (0x100B74F3C)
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

        /// <summary>The module whose builder stands at the given object.</summary>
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

        // v17.360.13 LogicSeasonalDefenseComponent::debugSetModuleLevel (0x100B73768).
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

        /// <summary>Only one module of each defense can be upgraded at a time.</summary>
        public bool CanStartUpgradingModule(LogicSeasonalDefenseModuleData data)
        {
            // v17.360.13 LogicSeasonalDefenseComponent::canStartUpgradingModule (0x100B73418)
            LogicSeasonalDefenseArchetype archetype = this.GetLogicArchetype(data);
            return archetype != null && !archetype.GetLogicModule(data).IsAtMaxLevel() && !archetype.IsUpgrading();
        }

        public void StartUpgrading(LogicSeasonalDefenseModuleData data)
        {
            if (this.CanStartUpgradingModule(data))
            {
                this.GetLogicModule(data).StartUpgrading();
                this.m_parent.GetLevel().GetActionsTracker().StartedUpgrade(data);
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

            int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(module.GetRemainingUpgradeSeconds(), 0, this.m_parent.GetVillageType());

            if (costType == 1)
            {
                int boosterCost = LogicMath.Max(speedUpCost / LogicDataTables.GetGlobals().GetBoosterDiamondDivider(), 1);
                LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(this.m_parent.GetData(), playerAvatar, boosterCost);

                if (boosterData == null)
                {
                    return false;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, -boosterCost);
            }
            else
            {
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

            // 0x100B75DE0 registers all abilities before applying any module's level.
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
            bool villageOfDefense = level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("UseLayoutIndexWithVillageType");
            int layoutId = villageOfDefense ? level.GetLayoutIndex(this.m_parent.GetVillageType()) : level.GetLayoutIndex();

            if (this.m_seasonalDefenseData != null && this.m_currentArchetype[layoutId] != null)
            {
                this.GetLogicArchetype(this.m_currentArchetype[layoutId])?.SetActive(true);
            }
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            this.SaveArchetypes(jsonObject, false);

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                bool locked = this.m_parent.GetLevel().IsLayoutLocked(i);

                jsonObject.Put("m_currentArchetype_" + i, LogicSeasonalDefenseComponent.SaveData(locked ? null : this.m_currentArchetype[i]));
                jsonObject.Put("m_currentArchetypeDraft_" + i, LogicSeasonalDefenseComponent.SaveData(locked ? null : this.m_currentArchetypeDraft[i]));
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
            // LogicSeasonalDefenseComponent::loadSnapShot (0x100B75D40).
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
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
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

        /// <returns>-1 for a module of another season</returns>
        public int GetModuleNextLevel(LogicSeasonalDefenseModuleData data)
        {
            // v17.360.13 LogicSeasonalDefenseComponent::getModuleNextLevel (0x100B74590)
            return this.GetLogicModule(data)?.GetNextLevel() ?? -1;
        }
    }
}
