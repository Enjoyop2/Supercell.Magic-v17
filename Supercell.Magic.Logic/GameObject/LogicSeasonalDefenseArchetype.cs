namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicSeasonalDefenseArchetype: one defense of the platform, made of modules.</summary>
    public class LogicSeasonalDefenseArchetype
    {
        private readonly LogicGameObject m_parent;
        private LogicSeasonalDefenseArchetypeData m_archetypeData;
        private readonly LogicArrayList<LogicSeasonalDefenseModule> m_modules;

        public LogicSeasonalDefenseArchetype(LogicGameObject parent)
        {
            this.m_parent = parent;
            this.m_modules = new LogicArrayList<LogicSeasonalDefenseModule>();
        }

        public LogicSeasonalDefenseArchetype(LogicGameObject parent, LogicSeasonalDefenseArchetypeData data) : this(parent)
        {
            this.m_archetypeData = data;

            for (int i = 0; i < data.GetModules().Size(); i++)
            {
                this.m_modules.Add(new LogicSeasonalDefenseModule(parent, data.GetModules()[i], 0));
            }

            parent.GetSpecialAbilityComponent()?.AddSpecialAbility(data.GetSpecialAbility(), 0);
        }

        public void Destruct()
        {
            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                this.m_modules[i].Destruct();
            }

            this.m_modules.Clear();

            if (this.m_archetypeData != null)
            {
                this.m_parent.GetSpecialAbilityComponent()?.RemoveSpecialAbility(this.GetSpecialAbility());
            }
        }

        public LogicSeasonalDefenseArchetypeData GetData()
        {
            return this.m_archetypeData;
        }

        public LogicSpecialAbilityData GetSpecialAbility()
        {
            return this.m_archetypeData.GetSpecialAbility();
        }

        public LogicArrayList<LogicSeasonalDefenseModule> GetModules()
        {
            return this.m_modules;
        }

        public LogicSeasonalDefenseModule GetLogicModule(LogicSeasonalDefenseModuleData data)
        {
            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                if (this.m_modules[i].GetData() == data)
                {
                    return this.m_modules[i];
                }
            }

            return null;
        }

        public LogicSeasonalDefenseModule GetUpgradingModule()
        {
            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                if (this.m_modules[i].IsUpgrading())
                {
                    return this.m_modules[i];
                }
            }

            return null;
        }

        public bool IsUpgrading()
        {
            return this.GetUpgradingModule() != null;
        }

        /// <summary>Switches the abilities of the archetype and of its modules on or off.</summary>
        public void SetActive(bool active)
        {
            // v17.360.13 LogicSeasonalDefenseArchetype::setActive (0x100B21688)
            this.m_parent.GetSpecialAbilityComponent()?.GetSpecialAbility(this.GetSpecialAbility())?.SetActivatedFromGameSystem(active);

            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                this.m_modules[i].SetActive(active);
            }
        }

        public void RefreshAbilityLevel()
        {
            LogicSpecialAbility ability = this.m_parent.GetSpecialAbilityComponent()?.GetSpecialAbility(this.GetSpecialAbility());

            if (ability != null)
            {
                ability.SetLevel(this.GetLevel());
                bool active = ability.IsActive();
                ability.SetActivatedFromGameSystem(false);
                ability.SetActivatedFromGameSystem(active);
            }
        }

        public void FinishUpgrading(LogicSeasonalDefenseModuleData data)
        {
            this.GetLogicModule(data).FinishUpgrading();
            this.RefreshAbilityLevel();
        }

        public int GetModulesTotalLevel()
        {
            int totalLevel = 0;

            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                totalLevel += this.m_modules[i].GetLevel();
            }

            return totalLevel;
        }

        public int GetLevel()
        {
            LogicArrayList<int> thresholds = this.m_archetypeData.GetTotalModuleLevelThresholds();
            int totalLevel = this.GetModulesTotalLevel();
            int level = 0;

            for (int i = 0; i < thresholds.Size(); i++)
            {
                if (totalLevel >= thresholds[i])
                {
                    level = i + 1;
                }
            }

            return level;
        }

        public void Tick()
        {
            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                this.m_modules[i].Tick();
            }
        }

        public void FastForward(int secs)
        {
            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                this.m_modules[i].FastForward(secs);
            }
        }

        public void LoadingFinished()
        {
            this.m_parent.GetSpecialAbilityComponent()?.AddSpecialAbility(this.GetSpecialAbility(), 0);

            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                this.m_modules[i].LoadingFinished();
            }
        }

        public LogicJSONObject Save(bool snapshot)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            LogicJSONArray moduleArray = new LogicJSONArray(this.m_modules.Size());

            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                moduleArray.Add(snapshot ? this.m_modules[i].SaveToSnapshot() : this.m_modules[i].Save());
            }

            jsonObject.Put("m_pArchetypeData", new LogicJSONNumber(this.m_archetypeData.GetGlobalID()));

            if (this.m_modules.Size() > 0)
            {
                jsonObject.Put("m_modules", moduleArray);
            }

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.LoadArchetypeData(jsonObject);
            this.LoadModules(jsonObject, false);
        }

        public void LoadFromSnapshot(LogicJSONObject jsonObject)
        {
            this.LoadArchetypeData(jsonObject);
            this.LoadModules(jsonObject, true);
        }

        private void LoadArchetypeData(LogicJSONObject jsonObject)
        {
            // load and loadSnapShot (0x100B220D4, 0x100B22524) detach the archetype before its modules.
            if (this.m_archetypeData != null)
            {
                this.m_parent.GetSpecialAbilityComponent()?.RemoveSpecialAbility(this.GetSpecialAbility());
            }

            for (int i = 0; i < this.m_modules.Size(); i++)
            {
                this.m_modules[i].Destruct();
            }

            this.m_modules.Clear();
            this.m_archetypeData = (LogicSeasonalDefenseArchetypeData) LogicJSONHelper.GetDataFromObject(
                jsonObject, "m_pArchetypeData", LogicDataType.SEASONAL_DEFENSE_ARCHETYPE, null);
        }

        private void LoadModules(LogicJSONObject jsonObject, bool snapshot)
        {
            LogicJSONArray moduleArray = jsonObject.GetJSONArray("m_modules");

            for (int i = 0; moduleArray != null && i < moduleArray.Size(); i++)
            {
                LogicJSONObject moduleObject = moduleArray.Get(i) as LogicJSONObject;
                LogicJSONObject slotObject = moduleObject?.GetJSONObject("slot");

                if (LogicJSONHelper.GetDataFromObject(slotObject, "id", LogicDataType.SEASONAL_DEFENSE_MODULE, null) is LogicSeasonalDefenseModuleData)
                {
                    LogicSeasonalDefenseModule module = new LogicSeasonalDefenseModule(this.m_parent);

                    if (snapshot)
                    {
                        module.LoadFromSnapshot(moduleObject);
                    }
                    else
                    {
                        module.Load(moduleObject);
                    }

                    this.m_modules.Add(module);
                }
            }
        }
    }
}
