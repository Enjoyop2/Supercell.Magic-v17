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

namespace Supercell.Magic.Logic.GameObject.Component
{
	/// <summary>The Hero Hall: unlocked heroes, their upgrades and the attack line-up.</summary>
	public sealed class LogicHeroTavernComponent : LogicComponent
	{
		private readonly LogicArrayList<LogicTimer> m_timers;
		internal readonly LogicArrayList<LogicHeroData> m_heroes;
		private readonly LogicArrayList<int> m_targetLevels;
		private readonly LogicArrayList<LogicGameObject> m_workerTargets;
		private readonly LogicArrayList<LogicHeroData> m_attackingHeroes;
		private readonly LogicHeroTickDataHelper m_tickDataHelper;

		private int i_numHeroSlots;

		public LogicHeroTavernComponent(LogicGameObject gameObject) : base(gameObject)
		{
			m_timers = new LogicArrayList<LogicTimer>();
			m_heroes = new LogicArrayList<LogicHeroData>();
			m_targetLevels = new LogicArrayList<int>();
			m_workerTargets = new LogicArrayList<LogicGameObject>();
			m_attackingHeroes = new LogicArrayList<LogicHeroData>();
			m_tickDataHelper = new LogicHeroTickDataHelper();
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.HERO_TAVERN;
		}

		public override void Tick()
		{
			LogicBuilding building = (LogicBuilding)m_parent;

			LogicGamePlayUtil.TickHeroVariables(building, m_tickDataHelper);

			for (int i = 0; i < m_heroes.Size(); i++)
			{
				if (LogicGamePlayUtil.ApplyHeroVariables(building, m_timers[i], m_heroes[i], m_tickDataHelper))
				{
					FinishUpgradingHero(m_heroes[i]);
				}
			}
		}

		public override void FastForwardTime(int time)
		{
			LogicBuilding building = (LogicBuilding)m_parent;
			LogicHeroFastForwardDataHelper dataHelper = LogicGamePlayUtil.CalcHeroFastForwardVariables(building, time);

			for (int i = 0; i < m_heroes.Size(); i++)
			{
				LogicGamePlayUtil.ApplyHeroFastForwardVariables(building, m_timers[i], m_heroes[i], dataHelper);
			}
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			int heroCount = LogicJSONHelper.GetInt(jsonObject, "numHeroes", 0);

			m_timers.Clear();
			m_heroes.Clear();
			m_targetLevels.Clear();
			m_workerTargets.Clear();
			m_attackingHeroes.Clear();

			for (int i = 0; i < heroCount; i++)
			{
				LogicHeroData hero = LoadHero(jsonObject.GetJSONObject("hero" + i), "hero_global_id");

				if (hero == null)
				{
					continue;
				}

				m_heroes.Add(hero);
				m_timers.Add(null);
				m_workerTargets.Add(null);
				m_targetLevels.Add(LogicJSONHelper.GetInt(jsonObject.GetJSONObject("heroLevel" + i), "hero_level", 0));

				LoadHeroUpgrade(jsonObject.GetJSONObject("hero_upg" + i), m_heroes.Size() - 1);
			}

			i_numHeroSlots = LogicJSONHelper.GetInt(jsonObject, "m_numHeroSlots", 0);

			int attackingHeroCount = LogicJSONHelper.GetInt(jsonObject, "numAttackingHeroes", 0);

			for (int i = 0; i < attackingHeroCount; i++)
			{
				m_attackingHeroes.Add(LoadHero(jsonObject.GetJSONObject("attacking_hero" + i), "attacking_hero_global_id"));
			}
		}

		/// <summary>A snapshot only tells which heroes the player has. The line-up of a defender stays empty.</summary>
		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			int heroCount = LogicJSONHelper.GetInt(jsonObject, "numHeroes", 0);

			m_timers.Clear();
			m_heroes.Clear();
			m_targetLevels.Clear();
			m_workerTargets.Clear();
			m_attackingHeroes.Clear();

			for (int i = 0; i < heroCount; i++)
			{
				m_heroes.Add(LoadHero(jsonObject.GetJSONObject("hero" + i), "hero_global_id"));
				m_timers.Add(null);
				m_targetLevels.Add(0);
				m_workerTargets.Add(null);
			}
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			jsonObject.Put("numHeroes", new LogicJSONNumber(m_heroes.Size()));

			for (int i = 0; i < m_heroes.Size(); i++)
			{
				LogicHeroTavernComponent.SaveNumber(jsonObject, "hero" + i, "hero_global_id", m_heroes[i].GetGlobalID());
			}
		}

		private LogicHeroData LoadHero(LogicJSONObject jsonObject, string key)
		{
			LogicHeroData hero = (LogicHeroData)LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, key, 0), LogicDataType.HERO);

			return hero != null && hero.GetVillageType() == m_parent.GetVillageType() ? hero : null;
		}

		private void LoadHeroUpgrade(LogicJSONObject jsonObject, int index)
		{
			LogicJSONNumber timerObject = jsonObject?.GetJSONNumber("t");

			if (timerObject == null)
			{
				return;
			}

			LogicTimer timer = new LogicTimer();
			timer.StartTimer(timerObject.GetIntValue(), m_parent.GetLevel().GetLogicTime(), false, -1);
			timer.SetEndTimestamp(LogicJSONHelper.GetInt(jsonObject, "t_end", -1));
			timer.SetFastForward(LogicJSONHelper.GetInt(jsonObject, "t_ff", 0));
			m_timers[index] = timer;

			LogicGameObject workerTarget = GetOrCreateWorkerTargetForHero(index);
			// The client reads this without checking that it exists. 0 stands for a temporary builder.
			workerTarget.SetWorkerId(LogicJSONHelper.GetInt(jsonObject, "worker_id", 0));
			workerTarget.SetTempWorker(LogicJSONHelper.GetInt(jsonObject, "worker_id", -1) == 0);
			m_parent.GetLevel().GetWorkerManagerById(m_parent.GetVillageType()).AllocateWorker(workerTarget);
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			jsonObject.Put("numHeroes", new LogicJSONNumber(m_heroes.Size()));

			for (int i = 0; i < m_heroes.Size(); i++)
			{
				LogicHeroTavernComponent.SaveNumber(jsonObject, "hero" + i, "hero_global_id", m_heroes[i].GetGlobalID());

				LogicTimer timer = m_timers[i];

				if (timer != null)
				{
					LogicJSONObject upgradeObject = new LogicJSONObject();
					jsonObject.Put("hero_upg" + i, upgradeObject);
					upgradeObject.Put("t", new LogicJSONNumber(timer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime())));

					if (timer.GetEndTimestamp() != -1)
					{
						upgradeObject.Put("t_end", new LogicJSONNumber(timer.GetEndTimestamp()));
					}

					if (timer.GetFastForward() > 0)
					{
						upgradeObject.Put("t_ff", new LogicJSONNumber(timer.GetFastForward()));
					}

					upgradeObject.Put("worker_id", new LogicJSONNumber(m_workerTargets[i].GetWorkerId()));
				}

				LogicHeroTavernComponent.SaveNumber(jsonObject, "heroLevel" + i, "hero_level", m_targetLevels[i]);
			}

			jsonObject.Put("m_numHeroSlots", new LogicJSONNumber(i_numHeroSlots));
			jsonObject.Put("numAttackingHeroes", new LogicJSONNumber(m_attackingHeroes.Size()));

			for (int i = 0; i < m_attackingHeroes.Size(); i++)
			{
				LogicHeroTavernComponent.SaveNumber(jsonObject, "attacking_hero" + i, "attacking_hero_global_id", m_attackingHeroes[i]?.GetGlobalID() ?? 0);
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
			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();
			LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

			for (int i = 0; i < heroTable.GetItemCount(); i++)
			{
				LogicHeroData hero = (LogicHeroData)heroTable.GetItemAt(i);

				if (hero.GetVillageType() == m_parent.GetVillageType())
				{
					int index = m_heroes.IndexOf(hero);

					LogicGamePlayUtil.LoadingFinishedForHero((LogicBuilding)m_parent, index != -1 ? m_timers[index] : null, hero,
															 hero.GetUpgradeTime(homeOwnerAvatar.GetUnitUpgradeLevel(hero), m_parent.GetLevel()), index != -1);
				}
			}

			homeOwnerAvatar.RefreshHeroLineUpFromTavern();
		}

		public int GetNumHeroSlots()
		{
			return i_numHeroSlots;
		}

		public bool IsMissingPlacedFlags()
		{
			LogicLevel level = m_parent.GetLevel();

			return level.GetHomeOwnerAvatar() != null &&
				   level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.HERO_FLAG).Size() < GetNumHeroSlots();
		}

		// LogicHeroTavernComponent::clearAttackingLineup (0x100b5efec)
		public void ClearAttackingLineup()
		{
			m_attackingHeroes.Clear();
			m_parent.GetLevel().GetHomeOwnerAvatar().RefreshHeroLineUpFromTavern();
		}

		public LogicArrayList<LogicHeroData> GetAttackingLineUp()
		{
			return m_attackingHeroes;
		}

		public LogicHeroData GetHeroFromAttackingLineUp(int index)
		{
			return index >= 0 && index < m_attackingHeroes.Size() ? m_attackingHeroes[index] : null;
		}

		public bool IsHeroUnlocked(LogicHeroData hero)
		{
			return m_heroes.IndexOf(hero) != -1;
		}

		public bool IsHeroUpgrading(LogicHeroData hero)
		{
			int index = m_heroes.IndexOf(hero);
			return index != -1 && m_timers[index] != null;
		}

		public LogicTimer GetTimerForHero(LogicHeroData hero)
		{
			int index = m_heroes.IndexOf(hero);
			return index != -1 ? m_timers[index] : null;
		}

		public int GetRemainingUpgradeSecondsForHero(LogicHeroData hero)
		{
			return IsHeroUpgrading(hero) ? m_timers[m_heroes.IndexOf(hero)].GetRemainingSeconds(m_parent.GetLevel().GetLogicTime()) : 0;
		}

		public LogicHeroData GetHeroFromWorkerTarget(LogicGameObject workerTarget)
		{
			int index = m_workerTargets.IndexOf(workerTarget);
			return index != -1 ? m_heroes[index] : null;
		}

		private LogicGameObject GetOrCreateWorkerTargetForHero(int index)
		{
			if (m_workerTargets[index] == null)
			{
				LogicGameObject workerTarget =
					LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetHeroTavernUpgradeObject(), m_parent.GetLevel(), m_parent.GetVillageType());
				workerTarget.SetPosition(m_parent.GetPosition());
				m_workerTargets[index] = workerTarget;
			}

			return m_workerTargets[index];
		}

		/// <summary>The hall cannot be upgraded while a hero or an attack slot of its level waits to be unlocked.</summary>
		public bool HasPendingUnlocks()
		{
			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();
			LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

			for (int i = 0; i < heroTable.GetItemCount(); i++)
			{
				LogicHeroData hero = (LogicHeroData)heroTable.GetItemAt(i);

				if (ShouldHeroBeUnlocked(hero) && homeOwnerAvatar.GetHeroState(hero) == 0)
				{
					return true;
				}
			}

			return i_numHeroSlots != LogicDataTables.GetGlobals().GetHeroSlotCount(((LogicBuilding)m_parent).GetUpgradeLevel());
		}

		private bool ShouldHeroBeUnlocked(LogicHeroData hero)
		{
			return hero.GetVillageType() == m_parent.GetVillageType() &&
				   ((LogicBuilding)m_parent).GetUpgradeLevel() >= hero.GetRequiredHeroTavernLevel(0);
		}

		/// <summary>Unlocks the heroes and attack slots of the hall's level and fills the new slots.</summary>
		public void AttemptToUnlockNewHeroes()
		{
			LogicBuilding building = (LogicBuilding)m_parent;
			LogicAvatar homeOwnerAvatar = building.GetLevel().GetHomeOwnerAvatar();
			LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);
			LogicArrayList<LogicHeroData> unlockedHeroes = new LogicArrayList<LogicHeroData>();
			int hallLevel = building.GetUpgradeLevel();

			for (int i = 0; i < heroTable.GetItemCount(); i++)
			{
				LogicHeroData hero = (LogicHeroData)heroTable.GetItemAt(i);

				if (ShouldHeroBeUnlocked(hero) && m_heroes.IndexOf(hero) == -1)
				{
					UnlockHero(hero);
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

				int index = m_heroes.IndexOf(hero);

				m_targetLevels[index] = level;
				LogicGamePlayUtil.FinishHeroUpgrade(building, m_workerTargets[index], hero, level);
			}

			i_numHeroSlots = LogicDataTables.GetGlobals().GetHeroSlotCount(hallLevel);

			for (int i = m_attackingHeroes.Size(); i < i_numHeroSlots; i++)
			{
				LogicHeroData bestHero = null;

				for (int j = 0; j < m_heroes.Size(); j++)
				{
					LogicHeroData hero = m_heroes[j];

					if (!homeOwnerAvatar.IsHeroInLineup(hero) &&
						(bestHero == null || bestHero.GetRequiredHeroTavernLevel(0) < hero.GetRequiredHeroTavernLevel(0)))
					{
						bestHero = hero;
					}
				}

				if (bestHero != null)
				{
					AddHeroToAttackingLineUp(bestHero, -1);

					LogicArmyLoadout loadout = building.GetLevel().GetActiveArmyLoadout();

					if (building.GetLevel().GetLiveGlobalManager().IsArmyLoadoutsEnabled() && loadout.GetSlotsCount(LogicArmySlotType.HERO) < i_numHeroSlots)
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
			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();
			LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

			for (int i = 0; i < heroTable.GetItemCount(); i++)
			{
				LogicHeroData hero = (LogicHeroData)heroTable.GetItemAt(i);

				if (homeOwnerAvatar.GetHeroState(hero) != 0 && hero.GetVillageType() == m_parent.GetVillageType() && !IsHeroUnlocked(hero))
				{
					UnlockHero(hero);
				}
			}

			for (int i = 0; i < m_heroes.Size(); i++)
			{
				m_targetLevels[i] = homeOwnerAvatar.GetUnitUpgradeLevel(m_heroes[i]);
			}

			m_attackingHeroes.Clear();
			homeOwnerAvatar.RefreshHeroLineUpFromTavern();
			i_numHeroSlots = LogicDataTables.GetGlobals().GetHeroSlotCount(((LogicBuilding)m_parent).GetUpgradeLevel());

			for (int i = 0; i < i_numHeroSlots; i++)
			{
				LogicHeroData firstHero = null;

				for (int j = 0; j < m_heroes.Size(); j++)
				{
					LogicHeroData hero = m_heroes[j];

					if (!homeOwnerAvatar.IsHeroInLineup(hero) &&
						(firstHero == null || firstHero.GetRequiredHeroTavernLevel(0) > hero.GetRequiredHeroTavernLevel(0)))
					{
						firstHero = hero;
					}
				}

				if (firstHero != null)
				{
					AddHeroToAttackingLineUp(firstHero, -1);
				}
			}
		}

		private void UnlockHero(LogicHeroData hero)
		{
			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();

			m_heroes.Add(hero);
			m_timers.Add(null);
			m_targetLevels.Add(0);
			m_workerTargets.Add(null);
			GetOrCreateWorkerTargetForHero(m_heroes.Size() - 1);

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

			if (i_numHeroSlots <= 0)
			{
				Debugger.Error("Trying to set offensive hero when no slots unlocked!");
				return;
			}

			if (index != -1 && (uint)index >= (uint)i_numHeroSlots)
			{
				Debugger.Warning("Trying to set offensive hero with an out of bound index of " + index);
				return;
			}

			if (m_attackingHeroes.IndexOf(hero) != -1)
			{
				Debugger.Warning("Trying to set offensive hero, but hero is already in lineup!");
				return;
			}

			if (index == -1 || m_attackingHeroes.Size() <= index)
			{
				if (m_attackingHeroes.Size() >= i_numHeroSlots)
				{
					Debugger.Warning("Trying to set offensive hero at free space index, but there are no slots available!");
					return;
				}

				m_attackingHeroes.Add(hero);
			}
			else
			{
				m_attackingHeroes[index] = hero;
			}

			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();
			LogicArmyLoadout activeArmyLoadout = m_parent.GetLevel().GetActiveArmyLoadout();

			homeOwnerAvatar.RefreshHeroLineUpFromTavern();
			m_parent.GetLevel().GetGameListener().OnHeroSelectionChanged(hero, index);

			if (activeArmyLoadout.GetSlotsCount(LogicArmySlotType.HERO) < i_numHeroSlots)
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

			if (i_numHeroSlots <= 0)
			{
				Debugger.Error("Trying to set offensive hero when no slots unlocked!");
				return;
			}

			if (heroes.Size() > i_numHeroSlots)
			{
				Debugger.Warning("Trying to set offensive hero with an out of bound index of " + heroes.Size());
				return;
			}

			m_attackingHeroes.Clear();

			for (int i = 0; i < heroes.Size(); i++)
			{
				if (heroes[i] != null && heroes[i].GetVillageType() != 0)
				{
					Debugger.Warning("Trying to set offensive hero (" + heroes[i].GetName() + ") from another village!");
					return;
				}

				m_attackingHeroes.Add(heroes[i]);
			}

			m_parent.GetLevel().GetHomeOwnerAvatar().RefreshHeroLineUpFromTavern();
		}

		public bool CanStartUpgradingHero(LogicHeroData hero)
		{
			if (m_heroes.IndexOf(hero) == -1 || IsHeroUpgrading(hero))
			{
				return false;
			}

			int upgradeLevel = m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(hero);

			return upgradeLevel != hero.GetUpgradeLevelCount() - 1 &&
				   upgradeLevel != hero.GetMaxUpgradeLevelForHeroTavernLevel(((LogicBuilding)m_parent).GetUpgradeLevel());
		}

		public void StartUpgradingHero(LogicHeroData hero)
		{
			if (CanStartUpgradingHero(hero))
			{
				int index = m_heroes.IndexOf(hero);
				int upgradeLevel = m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(hero);

				m_timers[index] = LogicGamePlayUtil.StartHeroUpgrade((LogicBuilding)m_parent, GetOrCreateWorkerTargetForHero(index), hero,
																		  hero.GetUpgradeTime(upgradeLevel, m_parent.GetLevel()));
				m_targetLevels[index] = upgradeLevel + 1;
			}
		}

		public void FinishUpgradingHero(LogicHeroData hero)
		{
			if (IsHeroUpgrading(hero))
			{
				int index = m_heroes.IndexOf(hero);

				m_timers[index] = null;
				LogicGamePlayUtil.FinishHeroUpgrade((LogicBuilding)m_parent, GetOrCreateWorkerTargetForHero(index), hero, m_targetLevels[index]);
			}
		}

		public void CancelHeroUpgrade(LogicHeroData hero)
		{
			if (IsHeroUpgrading(hero))
			{
				int index = m_heroes.IndexOf(hero);

				LogicGamePlayUtil.CancelHeroUpgrade((LogicBuilding)m_parent, m_workerTargets[index], hero);
				m_timers[index] = null;
			}
		}

		public bool SpeedUpHeroUpgrade(LogicHeroData hero, int costType)
		{
			if (!IsHeroUpgrading(hero) ||
				!LogicGamePlayUtil.SpeedUpHeroUpgrade((LogicBuilding)m_parent, hero, costType, GetRemainingUpgradeSecondsForHero(hero)))
			{
				return false;
			}

			FinishUpgradingHero(hero);
			return true;
		}

		public int GetTotalSecondsForNextHeroUpgrade(LogicHeroData hero)
		{
			// v17.360.13 LogicHeroTavernComponent::getTotalSecondsForNextHeroUpgrade (0x100B5E888)
			return hero != null ? hero.GetUpgradeTime(GetAvatarLevelForHero(hero), m_parent.GetLevel()) : 0;
		}

		public int GetAvatarLevelForHero(LogicHeroData hero)
		{
			return m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(hero);
		}
	}
}