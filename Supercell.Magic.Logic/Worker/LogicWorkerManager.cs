using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Worker
{
	public class LogicWorkerManager
	{
		private LogicLevel m_level;
		private LogicArrayList<LogicGameObject> m_workers;
		private LogicArrayList<LogicGameObject> m_workerTargets;
		private LogicArrayList<LogicGameObject> m_temporaryWorkerTargets;
		private int m_freeTemporaryWorkers;

		private bool m_loadingFinished;

		// The building that waits for the master builder while the home loads.
		private LogicGameObject m_value56;
		// Whether the master builder is gearing up a building.
		private bool m_value77;

		public LogicWorkerManager(LogicLevel level)
		{
			m_level = level;
			m_workers = new LogicArrayList<LogicGameObject>();
			m_temporaryWorkerTargets = new LogicArrayList<LogicGameObject>();
			m_workerTargets = new LogicArrayList<LogicGameObject>();
		}

		public void Destruct()
		{
			if (m_workers != null)
			{
				m_workers.Destruct();
				m_workers = null;
			}

			if (m_workerTargets != null)
			{
				m_workerTargets.Destruct();
				m_workerTargets = null;
			}

			m_level = null;
		}

		public int GetFreeWorkers()
		{
			int count = 0;

			for (int i = 0; i < m_workerTargets.Size(); i++)
			{
				if (m_workerTargets[i] == null)
				{
					count += 1;
				}
			}

			return count;
		}

		/// <summary>What the builder of this building works on.</summary>
		public LogicGameObject GetWorkerTarget(LogicGameObject worker)
		{
			int index = m_workers.IndexOf(worker);
			return index != -1 ? m_workerTargets[index] : null;
		}

		public bool IsWorkerFreeByType(int workerType)
		{
			for (int i = 0; i < m_workers.Size(); i++)
			{
				if (m_workerTargets[i] == null && (workerType == -1 || LogicWorkerManager.GetWorkerType(m_workers[i]) == workerType))
				{
					return true;
				}
			}

			return false;
		}

		private static int GetWorkerType(LogicGameObject worker)
		{
			return ((LogicBuilding)worker).GetBuildingData().GetWorkerType();
		}

		public int GetTotalWorkers()
		{
			return m_workers.Size();
		}

		/// <summary>v17.360.13 LogicWorkerManager::getWorkersByType (0x100E7FBF0)</summary>
		public int GetWorkersByType(int workerType)
		{
			if (workerType == -1)
			{
				return m_workers.Size();
			}

			int count = 0;

			for (int i = 0; i < m_workers.Size(); i++)
			{
				if (LogicWorkerManager.GetWorkerType(m_workers[i]) == workerType)
				{
					count += 1;
				}
			}

			return count;
		}

		/// <summary>What each worker works at, null for a free worker.</summary>
		public LogicArrayList<LogicGameObject> GetWorkerTargets()
		{
			return m_workerTargets;
		}

		/// <summary>
		///     Gives every loaded construction the builder it was saved with. Until then the worker buildings may still be missing.
		/// </summary>
		public void LoadingFinished()
		{
			if (m_loadingFinished)
			{
				return;
			}

			LogicArrayList<LogicGameObject> loadedTargets = m_workerTargets;

			m_loadingFinished = true;
			m_workerTargets = new LogicArrayList<LogicGameObject>();

			for (int i = 0; i < m_workers.Size(); i++)
			{
				m_workerTargets.Add(null);
			}

			if (m_value56 != null)
			{
				LogicGameObject gearUpTarget = m_value56;

				m_value56 = null;
				AllocateWorker(gearUpTarget, true);
			}

			for (int i = 0; i < loadedTargets.Size(); i++)
			{
				// An object that lost its place while loading leaves an empty entry.
				if (loadedTargets[i] != null)
				{
					AllocateWorker(loadedTargets[i]);
				}
			}
		}

		/// <summary>Gearing up is the work of the master builder, if they are free.</summary>
		public void AllocateWorker(LogicGameObject gameObject, bool gearUp = false)
		{
			if (gameObject.IsTempWorker())
			{
				gameObject.SetWorkerId(0);

				if (m_temporaryWorkerTargets.IndexOf(gameObject) == -1)
				{
					m_temporaryWorkerTargets.Add(gameObject);
				}

				return;
			}

			int targetIndex = m_workerTargets.IndexOf(gameObject);

			if (targetIndex != -1 || m_value56 == gameObject)
			{
				Debugger.Warning("LogicWorkerManager::allocateWorker called twice for same target!");

				if (targetIndex != -1)
				{
					gameObject.SetWorkerId(targetIndex < m_workers.Size() ? m_workers[targetIndex].GetGlobalID() : 0);
				}

				return;
			}

			int index = -1;

			for (int i = 0; i < m_workerTargets.Size(); i++)
			{
				if (m_workerTargets[i] == null && (index == -1 || i < m_workers.Size() && m_workers[i].GetGlobalID() == gameObject.GetWorkerId()))
				{
					index = i;
				}
			}

			if (!m_loadingFinished)
			{
				if (gearUp && m_value56 == null)
				{
					m_value56 = gameObject;
				}
				else if (index != -1)
				{
					m_workerTargets[index] = gameObject;
				}
				else
				{
					m_workerTargets.Add(gameObject);
				}

				return;
			}

			if (index == -1)
			{
				gameObject.SetWorkerId(0);

				if (m_temporaryWorkerTargets.IndexOf(gameObject) != -1)
				{
					Debugger.Warning("LogicWorkerManager::allocateWorker called twice for same target!");
				}
				else if (m_freeTemporaryWorkers <= m_temporaryWorkerTargets.Size())
				{
					Debugger.Warning("no free workers available!");
				}
				else
				{
					m_freeTemporaryWorkers -= 1;
					m_temporaryWorkerTargets.Add(gameObject);
					gameObject.SetTempWorker(true);
				}

				return;
			}

			if (gearUp)
			{
				int lastIndex = m_workers.Size() - 1;

				if (LogicWorkerManager.GetWorkerType(m_workers[lastIndex]) != 2)
				{
					Debugger.Warning("Master builder is not in this village!");
				}
				else if (m_workerTargets[lastIndex] != null)
				{
					Debugger.Warning("Master builder is already busy!");
				}
				else
				{
					m_value77 = true;
					index = lastIndex;
				}
			}

			m_workerTargets[index] = gameObject;
			gameObject.SetWorkerId(m_workers[index].GetGlobalID());
		}

		public void DeallocateWorker(LogicGameObject gameObject)
		{
			if (gameObject.IsTempWorker())
			{
				gameObject.SetTempWorker(false);

				int temporaryIndex = m_temporaryWorkerTargets.IndexOf(gameObject);

				if (temporaryIndex != -1)
				{
					m_temporaryWorkerTargets.Remove(temporaryIndex);
				}
			}
			gameObject.SetWorkerId(0);

			int index = m_workerTargets.IndexOf(gameObject);

			if (index == -1)
			{
				RemoveTemporaryWorker();
				return;
			}

			m_workerTargets[index] = null;

			int lastIndex = m_workers.Size() - 1;

			if (lastIndex < 0 || LogicWorkerManager.GetWorkerType(m_workers[lastIndex]) != 2)
			{
				return;
			}

			if (index == lastIndex)
			{
				m_value77 = false;
			}
			else if (m_workerTargets[lastIndex] != null && !m_value77 && index < lastIndex)
			{
				// The other builder takes over, so that the master builder can gear up.
				m_workerTargets[index] = m_workerTargets[lastIndex];
				m_workerTargets[lastIndex] = null;
				m_workerTargets[index].SetWorkerId(m_workers[index].GetGlobalID());
			}
		}

		public void RemoveGameObjectReference(LogicGameObject gameObject)
		{
			// v17.360.13 LogicWorkerManager::removeGameObjectReferences (0x100E802E0)
			int index = m_workerTargets.IndexOf(gameObject);

			if (index != -1)
			{
				m_workerTargets[index] = null;
			}
		}

		public bool AddWorker(LogicGameObject worker)
		{
			if (m_workers.IndexOf(worker) != -1)
			{
				return false;
			}

			m_workers.Add(worker);

			while (m_workerTargets.Size() < m_workers.Size())
			{
				m_workerTargets.Add(null);
			}

			int lastIndex = m_workers.Size() - 1;

			// The master builder stays the last one.
			if (lastIndex > 0 && LogicWorkerManager.GetWorkerType(m_workers[lastIndex - 1]) == 2)
			{
				LogicGameObject masterBuilderTarget = m_workerTargets[lastIndex - 1];

				m_workers[lastIndex] = m_workers[lastIndex - 1];
				m_workers[lastIndex - 1] = worker;
				m_workerTargets[lastIndex - 1] = m_workerTargets[lastIndex];
				m_workerTargets[lastIndex] = masterBuilderTarget;
			}

			return true;
		}

		public void RemoveWorker(LogicGameObject worker)
		{
			int index = m_workers.IndexOf(worker);

			if (index != -1)
			{
				m_workers.Remove(index);
				m_workerTargets.Remove(index);
			}
		}

		/// <summary>The builder boost runs in the first worker building.</summary>
		public int GetBoostTimeRemaining()
		{
			if (m_workers.Size() < 1 || m_workers[0].GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return 0;
			}

			return ((LogicBuilding)m_workers[0]).GetRemainingBoostTime();
		}

		public LogicGameObject GetShortestTaskGO()
		{
			LogicGameObject gameObject = null;

			for (int i = 0, minRemaining = -1, tmpRemaining = 0; i < m_workerTargets.Size(); i++, tmpRemaining = 0)
			{
				LogicGameObject tmp = m_workerTargets[i];

				if (tmp == null)
				{
					continue;
				}

				switch (tmp.GetGameObjectType())
				{
					case LogicGameObjectType.BUILDING:
						LogicBuilding building = (LogicBuilding)tmp;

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
						LogicTrap trap = (LogicTrap)tmp;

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
						LogicVillageObject villageObject = (LogicVillageObject)tmp;

						if (villageObject.IsConstructing())
						{
							tmpRemaining = villageObject.GetRemainingConstructionTime();
						}
						else if (villageObject.GetVillageObjectData().IsForge())
						{
							tmpRemaining = m_level.GetForge().GetCraftTimeRemaining(villageObject);
						}
						else if (villageObject.GetVillageObjectData().IsHeroTavern())
						{
							LogicHeroTavernComponent heroTavernComponent = GetHeroTavernComponent();

							if (heroTavernComponent != null)
							{
								tmpRemaining = heroTavernComponent.GetRemainingUpgradeSecondsForHero(heroTavernComponent.GetHeroFromWorkerTarget(villageObject));
							}
						}
						else if (villageObject.GetVillageObjectData().IsSeasonalDefenseUpgradeObject())
						{
							tmpRemaining = GetSeasonalDefenseComponent()?.GetLogicModule(villageObject)?.GetRemainingUpgradeSeconds() ?? 0;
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
			return m_level.GetGameObjectManager().GetSeasonalDefenseBuilding()?.GetSeasonalDefenseComponent();
		}

		private LogicHeroTavernComponent GetHeroTavernComponent()
		{
			return m_level.GetGameObjectManager().GetHeroTavern()?.GetHeroTavernComponent();
		}

		public bool FinishTaskOfOneWorker()
		{
			LogicGameObject gameObject = GetShortestTaskGO();

			if (gameObject != null)
			{
				switch (gameObject.GetGameObjectType())
				{
					case LogicGameObjectType.BUILDING:
						LogicBuilding building = (LogicBuilding)gameObject;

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
						LogicTrap trap = (LogicTrap)gameObject;

						if (trap.IsConstructing())
						{
							return trap.SpeedUpConstruction(0);
						}

						break;
					case LogicGameObjectType.VILLAGE_OBJECT:
						LogicVillageObject villageObject = (LogicVillageObject)gameObject;

						if (villageObject.IsConstructing())
						{
							return villageObject.SpeedUpCostruction();
						}

						if (villageObject.GetVillageObjectData().IsForge())
						{
							LogicForge forge = m_level.GetForge();

							return forge.SpeedUpForge(forge.GetSlot(villageObject), 0);
						}

						if (villageObject.GetVillageObjectData().IsHeroTavern())
						{
							LogicHeroTavernComponent heroTavernComponent = GetHeroTavernComponent();

							return heroTavernComponent != null &&
								   heroTavernComponent.SpeedUpHeroUpgrade(heroTavernComponent.GetHeroFromWorkerTarget(villageObject), 0);
						}

						if (villageObject.GetVillageObjectData().IsSeasonalDefenseUpgradeObject())
						{
							LogicSeasonalDefenseComponent seasonalDefenseComponent = GetSeasonalDefenseComponent();
							LogicSeasonalDefenseModule module = seasonalDefenseComponent?.GetLogicModule(villageObject);

							return module != null && seasonalDefenseComponent.SpeedUpUpgrading(module.GetData(), 0);
						}

						break;
				}
			}

			return false;
		}

		/// <summary>How many buildings a goblin builder works at.</summary>
		public int GetTemporaryWorkers()
		{
			return m_temporaryWorkerTargets.Size();
		}

		/// <summary>How many goblin builders the player can have in the home village.</summary>
		public int GetTemporaryWorkersUnlocked()
		{
			// v17.360.13 LogicWorkerManager::getTemporaryWorkersUnlocked (0x100E7FDC0)
			if (this != m_level.GetWorkerManagerById(0))
			{
				return 0;
			}

			LogicCalendarEventTemporaryWorker calendarEvent =
				(LogicCalendarEventTemporaryWorker)m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTemporaryWorker.EVENT_TYPE);

			if (calendarEvent == null || m_level.GetTownHallLevel(0) < calendarEvent.GetRequiredTownHallLevel() - 1)
			{
				return 0;
			}

			int workerCount = 0;

			for (int i = 0; i < m_workers.Size(); i++)
			{
				if (LogicWorkerManager.GetWorkerType(m_workers[i]) == 1)
				{
					workerCount += 1;
				}
			}

			return workerCount < calendarEvent.GetRequiredWorkerCount() ? 0 : calendarEvent.GetTemporaryWorkerCount();
		}

		public bool HasFreeTemporaryWorker()
		{
			return m_freeTemporaryWorkers > 0;
		}

		public bool AddTemporaryWorker()
		{
			if (GetTemporaryWorkersUnlocked() <= m_freeTemporaryWorkers)
			{
				return false;
			}

			m_freeTemporaryWorkers += 1;
			return true;
		}

		public bool RemoveTemporaryWorker()
		{
			if (m_freeTemporaryWorkers < 1)
			{
				return false;
			}

			m_freeTemporaryWorkers -= 1;
			return true;
		}
	}
}