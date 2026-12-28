namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    /// <summary>The Hero Hall: unlocked heroes, their upgrades and the attack line-up.</summary>
    public sealed class LogicHeroTavernComponent : LogicComponent
    {
        private readonly LogicArrayList<LogicTimer> m_timers;
        internal readonly LogicArrayList<LogicHeroData> m_heroes;
        private readonly LogicArrayList<int> m_targetLevels;
        private readonly LogicArrayList<LogicGameObject> m_workerTargets;
        private readonly LogicArrayList<LogicHeroData> m_attackingHeroes;
        private readonly LogicHeroTickDataHelper m_tickDataHelper;

        private int m_numHeroSlots;

        public LogicHeroTavernComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_timers = new LogicArrayList<LogicTimer>();
            this.m_heroes = new LogicArrayList<LogicHeroData>();
            this.m_targetLevels = new LogicArrayList<int>();
            this.m_workerTargets = new LogicArrayList<LogicGameObject>();
            this.m_attackingHeroes = new LogicArrayList<LogicHeroData>();
            this.m_tickDataHelper = new LogicHeroTickDataHelper();
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.HERO_TAVERN;
        }

        public override void Tick()
        {
            LogicBuilding building = (LogicBuilding) this.m_parent;

            LogicGamePlayUtil.TickHeroVariables(building, this.m_tickDataHelper);

            for (int i = 0; i < this.m_heroes.Size(); i++)
            {
                if (LogicGamePlayUtil.ApplyHeroVariables(building, this.m_timers[i], this.m_heroes[i], this.m_tickDataHelper))
                {
                    this.FinishUpgradingHero(this.m_heroes[i]);
                }
            }
        }

        public override void FastForwardTime(int time)
        {
            LogicBuilding building = (LogicBuilding) this.m_parent;
            LogicHeroFastForwardDataHelper dataHelper = LogicGamePlayUtil.CalcHeroFastForwardVariables(building, time);

            for (int i = 0; i < this.m_heroes.Size(); i++)
            {
                LogicGamePlayUtil.ApplyHeroFastForwardVariables(building, this.m_timers[i], this.m_heroes[i], dataHelper);
            }
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            int heroCount = LogicJSONHelper.GetInt(jsonObject, "numHeroes", 0);

            this.m_timers.Clear();
            this.m_heroes.Clear();
            this.m_targetLevels.Clear();
            this.m_workerTargets.Clear();
            this.m_attackingHeroes.Clear();

            for (int i = 0; i < heroCount; i++)
            {
                LogicHeroData hero = this.LoadHero(jsonObject.GetJSONObject("hero" + i), "hero_global_id");

                if (hero == null)
                {
                    continue;
                }

                this.m_heroes.Add(hero);
                this.m_timers.Add(null);
                this.m_workerTargets.Add(null);
                this.m_targetLevels.Add(LogicJSONHelper.GetInt(jsonObject.GetJSONObject("heroLevel" + i), "hero_level", 0));

                this.LoadHeroUpgrade(jsonObject.GetJSONObject("hero_upg" + i), this.m_heroes.Size() - 1);
            }

            this.m_numHeroSlots = LogicJSONHelper.GetInt(jsonObject, "m_numHeroSlots", 0);

            int attackingHeroCount = LogicJSONHelper.GetInt(jsonObject, "numAttackingHeroes", 0);

            for (int i = 0; i < attackingHeroCount; i++)
            {
                this.m_attackingHeroes.Add(this.LoadHero(jsonObject.GetJSONObject("attacking_hero" + i), "attacking_hero_global_id"));
            }
        }

        /// <summary>A snapshot only tells which heroes the player has. The line-up of a defender stays empty.</summary>
        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            int heroCount = LogicJSONHelper.GetInt(jsonObject, "numHeroes", 0);

            this.m_timers.Clear();
            this.m_heroes.Clear();
            this.m_targetLevels.Clear();
            this.m_workerTargets.Clear();
            this.m_attackingHeroes.Clear();

            for (int i = 0; i < heroCount; i++)
            {
                this.m_heroes.Add(this.LoadHero(jsonObject.GetJSONObject("hero" + i), "hero_global_id"));
                this.m_timers.Add(null);
                this.m_targetLevels.Add(0);
                this.m_workerTargets.Add(null);
            }
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            jsonObject.Put("numHeroes", new LogicJSONNumber(this.m_heroes.Size()));

            for (int i = 0; i < this.m_heroes.Size(); i++)
            {
                LogicHeroTavernComponent.SaveNumber(jsonObject, "hero" + i, "hero_global_id", this.m_heroes[i].GetGlobalID());
            }
        }

        private LogicHeroData LoadHero(LogicJSONObject jsonObject, string key)
        {
            LogicHeroData hero = (LogicHeroData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, key, 0), LogicDataType.HERO);

            return hero != null && hero.GetVillageType() == this.m_parent.GetVillageType() ? hero : null;
        }

        private void LoadHeroUpgrade(LogicJSONObject jsonObject, int index)
        {
            LogicJSONNumber timerObject = jsonObject?.GetJSONNumber("t");

            if (timerObject == null)
            {
                return;
            }

            LogicTimer timer = new LogicTimer();
            timer.StartTimer(timerObject.GetIntValue(), this.m_parent.GetLevel().GetLogicTime(), false, -1);
            timer.SetEndTimestamp(LogicJSONHelper.GetInt(jsonObject, "t_end", -1));
            timer.SetFastForward(LogicJSONHelper.GetInt(jsonObject, "t_ff", 0));
            this.m_timers[index] = timer;

            LogicGameObject workerTarget = this.GetOrCreateWorkerTargetForHero(index);
            // The client reads this without checking that it exists. 0 stands for a temporary builder.
            workerTarget.SetWorkerId(LogicJSONHelper.GetInt(jsonObject, "worker_id", 0));
            workerTarget.SetTempWorker(LogicJSONHelper.GetInt(jsonObject, "worker_id", -1) == 0);
            this.m_parent.GetLevel().GetWorkerManagerById(this.m_parent.GetVillageType()).AllocateWorker(workerTarget);
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            jsonObject.Put("numHeroes", new LogicJSONNumber(this.m_heroes.Size()));

            for (int i = 0; i < this.m_heroes.Size(); i++)
            {
                LogicHeroTavernComponent.SaveNumber(jsonObject, "hero" + i, "hero_global_id", this.m_heroes[i].GetGlobalID());

                LogicTimer timer = this.m_timers[i];

                if (timer != null)
                {
                    LogicJSONObject upgradeObject = new LogicJSONObject();
                    jsonObject.Put("hero_upg" + i, upgradeObject);
                    upgradeObject.Put("t", new LogicJSONNumber(timer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime())));

                    if (timer.GetEndTimestamp() != -1)
                    {
                        upgradeObject.Put("t_end", new LogicJSONNumber(timer.GetEndTimestamp()));
                    }

                    if (timer.GetFastForward() > 0)
                    {
                        upgradeObject.Put("t_ff", new LogicJSONNumber(timer.GetFastForward()));
                    }

                    upgradeObject.Put("worker_id", new LogicJSONNumber(this.m_workerTargets[i].GetWorkerId()));
                }

                LogicHeroTavernComponent.SaveNumber(jsonObject, "heroLevel" + i, "hero_level", this.m_targetLevels[i]);
            }

            jsonObject.Put("m_numHeroSlots", new LogicJSONNumber(this.m_numHeroSlots));
            jsonObject.Put("numAttackingHeroes", new LogicJSONNumber(this.m_attackingHeroes.Size()));

            for (int i = 0; i < this.m_attackingHeroes.Size(); i++)
            {
                LogicHeroTavernComponent.SaveNumber(jsonObject, "attacking_hero" + i, "attacking_hero_global_id", this.m_attackingHeroes[i]?.GetGlobalID() ?? 0);
            }
        }

        private static void SaveNumber(LogicJSONObject jsonObject, string objectKey, string key, int value)
        {
            LogicJSONObject child = new LogicJSONObject();
            child.Put(key, new LogicJSONNumber(value));
            jsonObject.Put(objectKey, child);
        }

        public override void LoadingFinished()
        {
            LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();
            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

            for (int i = 0; i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);

                if (hero.GetVillageType() == this.m_parent.GetVillageType())
                {
                    int index = this.m_heroes.IndexOf(hero);

                    LogicGamePlayUtil.LoadingFinishedForHero((LogicBuilding) this.m_parent, index != -1 ? this.m_timers[index] : null, hero,
                                                             hero.GetUpgradeTime(homeOwnerAvatar.GetUnitUpgradeLevel(hero), this.m_parent.GetLevel()), index != -1);
                }
            }

            homeOwnerAvatar.RefreshHeroLineUpFromTavern();
        }

        public int GetNumHeroSlots()
        {
            return this.m_numHeroSlots;
        }

        public bool IsMissingPlacedFlags()
        {
            LogicLevel level = this.m_parent.GetLevel();

            return level.GetHomeOwnerAvatar() != null &&
                   level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.HERO_FLAG).Size() < this.GetNumHeroSlots();
        }

        // LogicHeroTavernComponent::clearAttackingLineup (0x100b5efec)
        public void ClearAttackingLineup()
        {
            this.m_attackingHeroes.Clear();
            this.m_parent.GetLevel().GetHomeOwnerAvatar().RefreshHeroLineUpFromTavern();
        }

        public LogicArrayList<LogicHeroData> GetAttackingLineUp()
        {
            return this.m_attackingHeroes;
        }

        public LogicHeroData GetHeroFromAttackingLineUp(int index)
        {
            return index >= 0 && index < this.m_attackingHeroes.Size() ? this.m_attackingHeroes[index] : null;
        }

        public bool IsHeroUnlocked(LogicHeroData hero)
        {
            return this.m_heroes.IndexOf(hero) != -1;
        }

        public bool IsHeroUpgrading(LogicHeroData hero)
        {
            int index = this.m_heroes.IndexOf(hero);
            return index != -1 && this.m_timers[index] != null;
        }

        public LogicTimer GetTimerForHero(LogicHeroData hero)
        {
            int index = this.m_heroes.IndexOf(hero);
            return index != -1 ? this.m_timers[index] : null;
        }

        public int GetRemainingUpgradeSecondsForHero(LogicHeroData hero)
        {
            return this.IsHeroUpgrading(hero) ? this.m_timers[this.m_heroes.IndexOf(hero)].GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime()) : 0;
        }

        public LogicHeroData GetHeroFromWorkerTarget(LogicGameObject workerTarget)
        {
            int index = this.m_workerTargets.IndexOf(workerTarget);
            return index != -1 ? this.m_heroes[index] : null;
        }

        private LogicGameObject GetOrCreateWorkerTargetForHero(int index)
        {
            if (this.m_workerTargets[index] == null)
            {
                LogicGameObject workerTarget =
                    LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetHeroTavernUpgradeObject(), this.m_parent.GetLevel(), this.m_parent.GetVillageType());
                workerTarget.SetPosition(this.m_parent.GetPosition());
                this.m_workerTargets[index] = workerTarget;
            }

            return this.m_workerTargets[index];
        }

        /// <summary>The hall cannot be upgraded while a hero or an attack slot of its level waits to be unlocked.</summary>
        public bool HasPendingUnlocks()
        {
            LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();
            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

            for (int i = 0; i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);

                if (this.ShouldHeroBeUnlocked(hero) && homeOwnerAvatar.GetHeroState(hero) == 0)
                {
                    return true;
                }
            }

            return this.m_numHeroSlots != LogicDataTables.GetGlobals().GetHeroSlotCount(((LogicBuilding) this.m_parent).GetUpgradeLevel());
        }

        private bool ShouldHeroBeUnlocked(LogicHeroData hero)
        {
            return hero.GetVillageType() == this.m_parent.GetVillageType() &&
                   ((LogicBuilding) this.m_parent).GetUpgradeLevel() >= hero.GetRequiredHeroTavernLevel(0);
        }

        /// <summary>Unlocks the heroes and attack slots of the hall's level and fills the new slots.</summary>
        public void AttemptToUnlockNewHeroes()
        {
            LogicBuilding building = (LogicBuilding) this.m_parent;
            LogicAvatar homeOwnerAvatar = building.GetLevel().GetHomeOwnerAvatar();
            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);
            LogicArrayList<LogicHeroData> unlockedHeroes = new LogicArrayList<LogicHeroData>();
            int hallLevel = building.GetUpgradeLevel();

            for (int i = 0; i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);

                if (this.ShouldHeroBeUnlocked(hero) && this.m_heroes.IndexOf(hero) == -1)
                {
                    this.UnlockHero(hero);
                    unlockedHeroes.Add(hero);
                }
            }

            // A hero unlocked by a hall above the level it needs starts at a higher level.
            for (int i = 0; i < unlockedHeroes.Size(); i++)
            {
                LogicHeroData hero = unlockedHeroes[i];
                int maxLevel = hero.GetUpgradeLevelCount() - 1;

                if (hero.GetLevelGrantedByTavernLevel(maxLevel) < 1 || hero.GetLevelGrantedByTavernLevel(0) >= hallLevel)
                {
                    continue;
                }

                int level = 0;

                while (level < maxLevel && hero.GetLevelGrantedByTavernLevel(level) < hallLevel)
                {
                    level += 1;
                }

                int index = this.m_heroes.IndexOf(hero);

                this.m_targetLevels[index] = level;
                LogicGamePlayUtil.FinishHeroUpgrade(building, this.m_workerTargets[index], hero, level);
            }

            this.m_numHeroSlots = LogicDataTables.GetGlobals().GetHeroSlotCount(hallLevel);

            for (int i = this.m_attackingHeroes.Size(); i < this.m_numHeroSlots; i++)
            {
                LogicHeroData bestHero = null;

                for (int j = 0; j < this.m_heroes.Size(); j++)
                {
                    LogicHeroData hero = this.m_heroes[j];

                    if (!homeOwnerAvatar.IsHeroInLineup(hero) &&
                        (bestHero == null || bestHero.GetRequiredHeroTavernLevel(0) < hero.GetRequiredHeroTavernLevel(0)))
                    {
                        bestHero = hero;
                    }
                }

                if (bestHero != null)
                {
                    this.AddHeroToAttackingLineUp(bestHero, -1);

                    LogicArmyLoadout loadout = building.GetLevel().GetActiveArmyLoadout();

                    if (building.GetLevel().GetLiveGlobalManager().IsArmyLoadoutsEnabled() && loadout.GetSlotsCount(LogicArmySlotType.HERO) < this.m_numHeroSlots)
                    {
                        LogicArrayList<LogicData> items = new LogicArrayList<LogicData>();
                        homeOwnerAvatar.AddEquippedCharacterItems(bestHero, items);
                        loadout.TryAddSlot(new LogicHeroArmySlot(bestHero, homeOwnerAvatar.GetPet(bestHero, false), items, homeOwnerAvatar.GetHeroMode(bestHero)));
                    }
                }
            }

            building.GetLevel().FixNewHeroSlotsToPresetArmyLoadouts();
        }

        /// <summary>Gives a home from before the hero hall its heroes and fills the attack slots with the heroes unlocked first.</summary>
        public void FinalizeMigration()
        {
            // v17.360.13 LogicHeroTavernComponent::finalizeMigration (0x100B5E938)
            LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();
            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

            for (int i = 0; i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);

                if (homeOwnerAvatar.GetHeroState(hero) != 0 && hero.GetVillageType() == this.m_parent.GetVillageType() && !this.IsHeroUnlocked(hero))
                {
                    this.UnlockHero(hero);
                }
            }

            for (int i = 0; i < this.m_heroes.Size(); i++)
            {
                this.m_targetLevels[i] = homeOwnerAvatar.GetUnitUpgradeLevel(this.m_heroes[i]);
            }

            this.m_attackingHeroes.Clear();
            homeOwnerAvatar.RefreshHeroLineUpFromTavern();
            this.m_numHeroSlots = LogicDataTables.GetGlobals().GetHeroSlotCount(((LogicBuilding) this.m_parent).GetUpgradeLevel());

            for (int i = 0; i < this.m_numHeroSlots; i++)
            {
                LogicHeroData firstHero = null;

                for (int j = 0; j < this.m_heroes.Size(); j++)
                {
                    LogicHeroData hero = this.m_heroes[j];

                    if (!homeOwnerAvatar.IsHeroInLineup(hero) &&
                        (firstHero == null || firstHero.GetRequiredHeroTavernLevel(0) > hero.GetRequiredHeroTavernLevel(0)))
                    {
                        firstHero = hero;
                    }
                }

                if (firstHero != null)
                {
                    this.AddHeroToAttackingLineUp(firstHero, -1);
                }
            }
        }

        private void UnlockHero(LogicHeroData hero)
        {
            LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();

            this.m_heroes.Add(hero);
            this.m_timers.Add(null);
            this.m_targetLevels.Add(0);
            this.m_workerTargets.Add(null);
            this.GetOrCreateWorkerTargetForHero(this.m_heroes.Size() - 1);

            homeOwnerAvatar.SetHeroState(hero, 3);
            homeOwnerAvatar.GetChangeListener().CommodityCountChanged(2, hero, 3);
        }

        /// <param name="index">The place for the hero, or -1 for the next free one.</param>
        public void AddHeroToAttackingLineUp(LogicHeroData hero, int index)
        {
            // v17.360.13 LogicHeroTavernComponent::addHeroToAttackingLineUp (0x100B5F004)
            if (hero.GetVillageType() != 0)
            {
                Debugger.Warning("Trying to set offensive hero (" + hero.GetName() + ") from another village!");
                return;
            }

            if (this.m_numHeroSlots <= 0)
            {
                Debugger.Error("Trying to set offensive hero when no slots unlocked!");
                return;
            }

            if (index != -1 && (uint) index >= (uint) this.m_numHeroSlots)
            {
                Debugger.Warning("Trying to set offensive hero with an out of bound index of " + index);
                return;
            }

            if (this.m_attackingHeroes.IndexOf(hero) != -1)
            {
                Debugger.Warning("Trying to set offensive hero, but hero is already in lineup!");
                return;
            }

            if (index == -1 || this.m_attackingHeroes.Size() <= index)
            {
                if (this.m_attackingHeroes.Size() >= this.m_numHeroSlots)
                {
                    Debugger.Warning("Trying to set offensive hero at free space index, but there are no slots available!");
                    return;
                }

                this.m_attackingHeroes.Add(hero);
            }
            else
            {
                this.m_attackingHeroes[index] = hero;
            }

            LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();
            LogicArmyLoadout activeArmyLoadout = this.m_parent.GetLevel().GetActiveArmyLoadout();

            homeOwnerAvatar.RefreshHeroLineUpFromTavern();
            this.m_parent.GetLevel().GetGameListener().OnHeroSelectionChanged(hero, index);

            if (activeArmyLoadout.GetSlotsCount(LogicArmySlotType.HERO) < this.m_numHeroSlots)
            {
                LogicArrayList<LogicData> items = new LogicArrayList<LogicData>();

                for (int i = 0; i < hero.GetItemSlotCount(); i++)
                {
                    LogicCharacterItemData item = homeOwnerAvatar.GetEquippedCharacterItemInSlot(hero, i);

                    if (item != null)
                    {
                        items.Add(item);
                    }
                }

                activeArmyLoadout.TryAddSlot(new LogicHeroArmySlot(hero, homeOwnerAvatar.GetPet(hero, false), items, homeOwnerAvatar.GetHeroMode(hero)));
            }
        }

        /// <summary>Takes over the heroes of an army. An empty place stays empty.</summary>
        public void SetOffensiveHeroLineup(LogicArrayList<LogicHeroData> heroes)
        {
            // v17.360.13 LogicHeroTavernComponent::setOffensiveHeroLineup (0x100B60564)
            if (heroes.Size() == 0)
            {
                Debugger.Warning("Trying to set empty Hero Line up!");
                return;
            }

            if (this.m_numHeroSlots <= 0)
            {
                Debugger.Error("Trying to set offensive hero when no slots unlocked!");
                return;
            }

            if (heroes.Size() > this.m_numHeroSlots)
            {
                Debugger.Warning("Trying to set offensive hero with an out of bound index of " + heroes.Size());
                return;
            }

            this.m_attackingHeroes.Clear();

            for (int i = 0; i < heroes.Size(); i++)
            {
                if (heroes[i] != null && heroes[i].GetVillageType() != 0)
                {
                    Debugger.Warning("Trying to set offensive hero (" + heroes[i].GetName() + ") from another village!");
                    return;
                }

                this.m_attackingHeroes.Add(heroes[i]);
            }

            this.m_parent.GetLevel().GetHomeOwnerAvatar().RefreshHeroLineUpFromTavern();
        }

        public bool CanStartUpgradingHero(LogicHeroData hero)
        {
            if (this.m_heroes.IndexOf(hero) == -1 || this.IsHeroUpgrading(hero))
            {
                return false;
            }

            int upgradeLevel = this.m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(hero);

            return upgradeLevel != hero.GetUpgradeLevelCount() - 1 &&
                   upgradeLevel != hero.GetMaxUpgradeLevelForHeroTavernLevel(((LogicBuilding) this.m_parent).GetUpgradeLevel());
        }

        public void StartUpgradingHero(LogicHeroData hero)
        {
            if (this.CanStartUpgradingHero(hero))
            {
                int index = this.m_heroes.IndexOf(hero);
                int upgradeLevel = this.m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(hero);

                this.m_timers[index] = LogicGamePlayUtil.StartHeroUpgrade((LogicBuilding) this.m_parent, this.GetOrCreateWorkerTargetForHero(index), hero,
                                                                          hero.GetUpgradeTime(upgradeLevel, this.m_parent.GetLevel()));
                this.m_targetLevels[index] = upgradeLevel + 1;
            }
        }

        public void FinishUpgradingHero(LogicHeroData hero)
        {
            if (this.IsHeroUpgrading(hero))
            {
                int index = this.m_heroes.IndexOf(hero);

                this.m_timers[index] = null;
                LogicGamePlayUtil.FinishHeroUpgrade((LogicBuilding) this.m_parent, this.GetOrCreateWorkerTargetForHero(index), hero, this.m_targetLevels[index]);
            }
        }

        public void CancelHeroUpgrade(LogicHeroData hero)
        {
            if (this.IsHeroUpgrading(hero))
            {
                int index = this.m_heroes.IndexOf(hero);

                LogicGamePlayUtil.CancelHeroUpgrade((LogicBuilding) this.m_parent, this.m_workerTargets[index], hero);
                this.m_timers[index] = null;
            }
        }

        public bool SpeedUpHeroUpgrade(LogicHeroData hero, int costType)
        {
            if (!this.IsHeroUpgrading(hero) ||
                !LogicGamePlayUtil.SpeedUpHeroUpgrade((LogicBuilding) this.m_parent, hero, costType, this.GetRemainingUpgradeSecondsForHero(hero)))
            {
                return false;
            }

            this.FinishUpgradingHero(hero);
            return true;
        }

        public int GetTotalSecondsForNextHeroUpgrade(LogicHeroData hero)
        {
            // v17.360.13 LogicHeroTavernComponent::getTotalSecondsForNextHeroUpgrade (0x100B5E888)
            return hero != null ? hero.GetUpgradeTime(this.GetAvatarLevelForHero(hero), this.m_parent.GetLevel()) : 0;
        }

        public int GetAvatarLevelForHero(LogicHeroData hero)
        {
            return this.m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(hero);
        }
    }
}
