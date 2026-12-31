namespace Supercell.Magic.Logic.Worker
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Calendar;

    public class LogicWorkerManager
    {
        private LogicLevel m_level;
        private LogicArrayList<LogicGameObject> m_workers;
        private LogicArrayList<LogicGameObject> m_workerTargets;
        private LogicArrayList<LogicGameObject> m_temporaryWorkerTargets;
        private int m_freeTemporaryWorkers;

        private bool m_loadingFinished;

        private LogicGameObject m_gearUpTarget;
        private bool m_masterBuilderAssignedToGearUp;

        public LogicWorkerManager(LogicLevel level)
        {
            this.m_level = level;
            this.m_workers = new LogicArrayList<LogicGameObject>();
            this.m_temporaryWorkerTargets = new LogicArrayList<LogicGameObject>();
            this.m_workerTargets = new LogicArrayList<LogicGameObject>();
        }

        public void Destruct()
        {
            if (this.m_workers != null)
            {
                this.m_workers.Destruct();
                this.m_workers = null;
            }

            if (this.m_workerTargets != null)
            {
                this.m_workerTargets.Destruct();
                this.m_workerTargets = null;
            }

            this.m_level = null;
        }

        public int GetFreeWorkers(int workerType = -1)
        {
            int count = 0;

            for (int i = 0; i < this.m_workers.Size(); i++)
            {
                if (this.m_workerTargets[i] == null && (workerType == -1 || GetWorkerType(this.m_workers[i]) == workerType))
                {
                    count += 1;
                }
            }

            return count;
        }

        public LogicGameObject GetWorkerTarget(LogicGameObject worker)
        {
            int index = this.m_workers.IndexOf(worker);
            return index != -1 ? this.m_workerTargets[index] : null;
        }

        public bool IsWorkerFreeByType(int workerType)
        {
            for (int i = 0; i < this.m_workers.Size(); i++)
            {
                if (this.m_workerTargets[i] == null && (workerType == -1 || LogicWorkerManager.GetWorkerType(this.m_workers[i]) == workerType))
                {
                    return true;
                }
            }

            return false;
        }

        private static int GetWorkerType(LogicGameObject worker)
        {
            return ((LogicBuilding) worker).GetBuildingData().GetWorkerType();
        }

        public int GetTotalWorkers()
        {
            return this.m_workers.Size();
        }

        public int GetWorkersByType(int workerType)
        {
            if (workerType == -1)
            {
                return this.m_workers.Size();
            }

            int count = 0;

            for (int i = 0; i < this.m_workers.Size(); i++)
            {
                if (LogicWorkerManager.GetWorkerType(this.m_workers[i]) == workerType)
                {
                    count += 1;
                }
            }

            return count;
        }

        public LogicArrayList<LogicGameObject> GetWorkerTargets()
        {
            return this.m_workerTargets;
        }

        public void LoadingFinished()
        {
            if (this.m_loadingFinished)
            {
                return;
            }

            LogicArrayList<LogicGameObject> loadedTargets = this.m_workerTargets;

            this.m_loadingFinished = true;
            this.m_workerTargets = new LogicArrayList<LogicGameObject>();

            for (int i = 0; i < this.m_workers.Size(); i++)
            {
                this.m_workerTargets.Add(null);
            }

            if (this.m_gearUpTarget != null)
            {
                LogicGameObject gearUpTarget = this.m_gearUpTarget;

                this.m_gearUpTarget = null;
                this.AllocateWorker(gearUpTarget, true);
            }

            for (int i = 0; i < loadedTargets.Size(); i++)
            {
                if (loadedTargets[i] != null)
                {
                    this.AllocateWorker(loadedTargets[i]);
                }
            }
        }

        public void AllocateWorker(LogicGameObject gameObject, bool gearUp = false)
        {
            if (gameObject.IsTempWorker())
            {
                gameObject.SetWorkerId(0);

                if (this.m_temporaryWorkerTargets.IndexOf(gameObject) == -1)
                {
                    this.m_temporaryWorkerTargets.Add(gameObject);
                }

                return;
            }

            int targetIndex = this.m_workerTargets.IndexOf(gameObject);

            if (targetIndex != -1 || this.m_gearUpTarget == gameObject)
            {
                Debugger.Warning("LogicWorkerManager::allocateWorker called twice for same target!");

                if (targetIndex != -1)
                {
                    gameObject.SetWorkerId(targetIndex < this.m_workers.Size() ? this.m_workers[targetIndex].GetGlobalID() : 0);
                }

                return;
            }

            int index = -1;

            for (int i = 0; i < this.m_workerTargets.Size(); i++)
            {
                if (this.m_workerTargets[i] == null && (index == -1 || i < this.m_workers.Size() && this.m_workers[i].GetGlobalID() == gameObject.GetWorkerId()))
                {
                    index = i;
                }
            }

            if (!this.m_loadingFinished)
            {
                if (gearUp && this.m_gearUpTarget == null)
                {
                    this.m_gearUpTarget = gameObject;
                }
                else if (index != -1)
                {
                    this.m_workerTargets[index] = gameObject;
                }
                else
                {
                    this.m_workerTargets.Add(gameObject);
                }

                return;
            }

            if (index == -1)
            {
                gameObject.SetWorkerId(0);

                if (this.m_temporaryWorkerTargets.IndexOf(gameObject) != -1)
                {
                    Debugger.Warning("LogicWorkerManager::allocateWorker called twice for same target!");
                }
                else if (this.m_freeTemporaryWorkers < 1)
                {
                    Debugger.Warning("no free workers available!");
                }
                else
                {
                    this.m_freeTemporaryWorkers -= 1;
                    this.m_temporaryWorkerTargets.Add(gameObject);
                    gameObject.SetTempWorker(true);
                }

                return;
            }

            if (gearUp)
            {
                int lastIndex = this.m_workers.Size() - 1;

                if (LogicWorkerManager.GetWorkerType(this.m_workers[lastIndex]) != 2)
                {
                    Debugger.Warning("Master builder is not in this village!");
                }
                else if (this.m_workerTargets[lastIndex] != null)
                {
                    Debugger.Warning("Master builder is already busy!");
                }
                else
                {
                    this.m_masterBuilderAssignedToGearUp = true;
                    index = lastIndex;
                }
            }

            this.m_workerTargets[index] = gameObject;
            gameObject.SetWorkerId(this.m_workers[index].GetGlobalID());
        }

        public void DeallocateWorker(LogicGameObject gameObject)
        {
            if (gameObject.IsTempWorker())
            {
                gameObject.SetTempWorker(false);

                int temporaryIndex = this.m_temporaryWorkerTargets.IndexOf(gameObject);

                if (temporaryIndex != -1)
                {
                    this.m_temporaryWorkerTargets.Remove(temporaryIndex);
                }
            }
            gameObject.SetWorkerId(0);

            int index = this.m_workerTargets.IndexOf(gameObject);

            if (index == -1)
            {
                this.RemoveTemporaryWorker();
                return;
            }

            this.m_workerTargets[index] = null;

            int lastIndex = this.m_workers.Size() - 1;

            if (lastIndex < 0 || LogicWorkerManager.GetWorkerType(this.m_workers[lastIndex]) != 2)
            {
                return;
            }

            if (index == lastIndex)
            {
                this.m_masterBuilderAssignedToGearUp = false;
            }
            else if (this.m_workerTargets[lastIndex] != null && !this.m_masterBuilderAssignedToGearUp && index < lastIndex)
            {
                this.m_workerTargets[index] = this.m_workerTargets[lastIndex];
                this.m_workerTargets[lastIndex] = null;
                this.m_workerTargets[index].SetWorkerId(this.m_workers[index].GetGlobalID());
            }
        }

        public void RemoveGameObjectReference(LogicGameObject gameObject)
        {
            int index = this.m_workerTargets.IndexOf(gameObject);

            if (index != -1)
            {
                this.m_workerTargets[index] = null;
                return;
            }

            index = this.m_temporaryWorkerTargets.IndexOf(gameObject);

            if (index != -1)
            {
                this.m_temporaryWorkerTargets.Remove(index);
            }
        }

        public bool AddWorker(LogicGameObject worker)
        {
            if (this.m_workers.IndexOf(worker) != -1)
            {
                return false;
            }

            this.m_workers.Add(worker);

            while (this.m_workerTargets.Size() < this.m_workers.Size())
            {
                this.m_workerTargets.Add(null);
            }

            int lastIndex = this.m_workers.Size() - 1;

            // Keep the master builder last.
            if (lastIndex > 0 && LogicWorkerManager.GetWorkerType(this.m_workers[lastIndex - 1]) == 2)
            {
                LogicGameObject masterBuilderTarget = this.m_workerTargets[lastIndex - 1];

                this.m_workers[lastIndex] = this.m_workers[lastIndex - 1];
                this.m_workers[lastIndex - 1] = worker;
                this.m_workerTargets[lastIndex - 1] = this.m_workerTargets[lastIndex];
                this.m_workerTargets[lastIndex] = masterBuilderTarget;
            }

            return true;
        }

        public void RemoveWorker(LogicGameObject worker)
        {
            int index = this.m_workers.IndexOf(worker);

            if (index != -1)
            {
                this.m_workers.Remove(index);
                this.m_workerTargets.Remove(index);
            }
        }

        public int GetBoostTimeRemaining()
        {
            if (this.m_workers.Size() < 1 || this.m_workers[0].GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return 0;
            }

            return ((LogicBuilding) this.m_workers[0]).GetRemainingBoostTime();
        }

        public LogicGameObject GetShortestTaskGO()
        {
            LogicGameObject gameObject = null;

            for (int i = 0, minRemaining = -1, tmpRemaining = 0; i < this.m_workerTargets.Size(); i++, tmpRemaining = 0)
            {
                LogicGameObject tmp = this.m_workerTargets[i];

                if (tmp == null)
                {
                    continue;
                }

                switch (tmp.GetGameObjectType())
                {
                    case LogicGameObjectType.BUILDING:
                        LogicBuilding building = (LogicBuilding) tmp;

                        if (building.IsConstructing())
                        {
                            tmpRemaining = building.GetRemainingConstructionTime();
                        }
                        else
                        {
                            LogicHeroBaseComponent heroBaseComponent = building.GetHeroBaseComponent();
                            LogicWeaponComponent weaponComponent = building.GetWeaponComponent();

                            if (heroBaseComponent != null)
                            {
                                if (heroBaseComponent.IsUpgrading())
                                {
                                    tmpRemaining = heroBaseComponent.GetRemainingUpgradeSeconds();
                                }
                                else
                                {
                                    Debugger.Warning("LogicWorkerManager - Worker allocated to altar/herobase without hero upgrading");
                                }
                            }
                            else if (weaponComponent != null && weaponComponent.IsUpgrading())
                            {
                                tmpRemaining = weaponComponent.GetRemainingUpgradeTime();
                            }
                            else
                            {
                                Debugger.Warning("LogicWorkerManager - Worker allocated to building with remaining construction time 0");
                            }
                        }

                        break;
                    case LogicGameObjectType.TRAP:
                        LogicTrap trap = (LogicTrap) tmp;

                        if (trap.IsConstructing())
                        {
                            tmpRemaining = trap.GetRemainingConstructionTime();
                        }
                        else
                        {
                            Debugger.Warning("LogicWorkerManager - Worker allocated to trap with remaining construction time 0");
                        }

                        break;
                    case LogicGameObjectType.VILLAGE_OBJECT:
                        LogicVillageObject villageObject = (LogicVillageObject) tmp;

                        if (villageObject.IsConstructing())
                        {
                            tmpRemaining = villageObject.GetRemainingConstructionTime();
                        }
                        else if (villageObject.GetVillageObjectData().IsForge())
                        {
                            tmpRemaining = this.m_level.GetForge().GetCraftTimeRemaining(villageObject);
                        }
                        else if (villageObject.GetVillageObjectData().IsHeroTavern())
                        {
                            LogicHeroTavernComponent heroTavernComponent = this.GetHeroTavernComponent();

                            if (heroTavernComponent != null)
                            {
                                tmpRemaining = heroTavernComponent.GetRemainingUpgradeSecondsForHero(heroTavernComponent.GetHeroFromWorkerTarget(villageObject));
                            }
                        }
                        else if (villageObject.GetVillageObjectData().IsSeasonalDefenseUpgradeObject())
                        {
                            tmpRemaining = this.GetSeasonalDefenseComponent()?.GetLogicModule(villageObject)?.GetRemainingUpgradeSeconds() ?? 0;
                        }
                        else if (villageObject.GetVillageObjectData().IsGuardianUpgradeObject())
                        {
                            LogicGuardianManager guardianManager = this.m_level.GetGuardianManager();
                            tmpRemaining = guardianManager.GetRemainingUpgradeSeconds(guardianManager.GetGuardianFromWorkerTarget(villageObject));
                        }
                        else
                        {
                            Debugger.Warning("LogicWorkerManager - Worker allocated to building with remaining construction time 0 (vilobj)");
                        }

                        break;
                }

                if (gameObject == null || minRemaining > tmpRemaining)
                {
                    gameObject = tmp;
                    minRemaining = tmpRemaining;
                }
            }

            return gameObject;
        }

        private LogicSeasonalDefenseComponent GetSeasonalDefenseComponent()
        {
            return this.m_level.GetGameObjectManager().GetSeasonalDefenseBuilding()?.GetSeasonalDefenseComponent();
        }

        private LogicHeroTavernComponent GetHeroTavernComponent()
        {
            return this.m_level.GetGameObjectManager().GetHeroTavern()?.GetHeroTavernComponent();
        }

        public bool FinishTaskOfOneWorker()
        {
            LogicGameObject gameObject = this.GetShortestTaskGO();

            if (gameObject != null)
            {
                switch (gameObject.GetGameObjectType())
                {
                    case LogicGameObjectType.BUILDING:
                        LogicBuilding building = (LogicBuilding) gameObject;

                        if (building.IsConstructing())
                        {
                            return building.SpeedUpConstruction(0);
                        }

                        if (building.GetHeroBaseComponent() != null)
                        {
                            return building.GetHeroBaseComponent().SpeedUpUpgrade(0);
                        }

                        LogicWeaponComponent weaponComponent = building.GetWeaponComponent();

                        if (weaponComponent != null && weaponComponent.IsUpgrading())
                        {
                            return weaponComponent.SpeedUpUpgrading(0);
                        }

                        break;
                    case LogicGameObjectType.TRAP:
                        LogicTrap trap = (LogicTrap) gameObject;

                        if (trap.IsConstructing())
                        {
                            return trap.SpeedUpConstruction(0);
                        }

                        break;
                    case LogicGameObjectType.VILLAGE_OBJECT:
                        LogicVillageObject villageObject = (LogicVillageObject) gameObject;

                        if (villageObject.IsConstructing())
                        {
                            return villageObject.SpeedUpCostruction();
                        }

                        if (villageObject.GetVillageObjectData().IsForge())
                        {
                            LogicForge forge = this.m_level.GetForge();

                            return forge.SpeedUpForge(forge.GetSlot(villageObject), 0);
                        }

                        if (villageObject.GetVillageObjectData().IsHeroTavern())
                        {
                            LogicHeroTavernComponent heroTavernComponent = this.GetHeroTavernComponent();

                            return heroTavernComponent != null &&
                                   heroTavernComponent.SpeedUpHeroUpgrade(heroTavernComponent.GetHeroFromWorkerTarget(villageObject), 0);
                        }

                        if (villageObject.GetVillageObjectData().IsSeasonalDefenseUpgradeObject())
                        {
                            LogicSeasonalDefenseComponent seasonalDefenseComponent = this.GetSeasonalDefenseComponent();
                            LogicSeasonalDefenseModule module = seasonalDefenseComponent?.GetLogicModule(villageObject);

                            return module != null && seasonalDefenseComponent.SpeedUpUpgrading(module.GetData(), 0);
                        }

                        if (villageObject.GetVillageObjectData().IsGuardianUpgradeObject())
                        {
                            LogicGuardianManager guardianManager = this.m_level.GetGuardianManager();

                            return guardianManager.SpeedUpUpgrade(guardianManager.GetGuardianFromWorkerTarget(villageObject), 0);
                        }

                        break;
                }
            }

            return false;
        }

        public void Clear()
        {
            this.m_temporaryWorkerTargets.Clear();
            this.m_freeTemporaryWorkers = 0;

            for (int i = 0; i < this.m_workerTargets.Size(); i++)
            {
                this.m_workerTargets[i] = null;
            }
        }

        public LogicArrayList<LogicGameObject> GetTemporaryWorkerTargets()
        {
            return this.m_temporaryWorkerTargets;
        }

        public int GetTemporaryWorkers()
        {
            return this.m_temporaryWorkerTargets.Size();
        }

        public int GetTemporaryWorkersUnlocked()
        {
            if (this != this.m_level.GetWorkerManagerById(0))
            {
                return 0;
            }

            LogicCalendarEventTemporaryWorker calendarEvent =
                (LogicCalendarEventTemporaryWorker) this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTemporaryWorker.EVENT_TYPE);

            if (calendarEvent == null || this.m_level.GetTownHallLevel(0) < calendarEvent.GetRequiredTownHallLevel() - 1)
            {
                return 0;
            }

            int workerCount = 0;

            for (int i = 0; i < this.m_workers.Size(); i++)
            {
                if (LogicWorkerManager.GetWorkerType(this.m_workers[i]) == 1)
                {
                    workerCount += 1;
                }
            }

            return workerCount < calendarEvent.GetRequiredWorkerCount() ? 0 : calendarEvent.GetTemporaryWorkerCount();
        }

        public bool HasFreeTemporaryWorker()
        {
            return this.m_freeTemporaryWorkers > 0;
        }

        public bool AddTemporaryWorker()
        {
            if (this.GetTemporaryWorkersUnlocked() <= this.m_freeTemporaryWorkers)
            {
                return false;
            }

            this.m_freeTemporaryWorkers += 1;
            return true;
        }

        public bool RemoveTemporaryWorker()
        {
            if (this.m_freeTemporaryWorkers < 1)
            {
                return false;
            }

            this.m_freeTemporaryWorkers -= 1;
            return true;
        }
    }
}