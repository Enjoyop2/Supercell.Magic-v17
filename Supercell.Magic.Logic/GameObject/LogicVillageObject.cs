using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	public sealed class LogicVillageObject : LogicGameObject
	{
		private LogicTimer m_constructionTimer;

		private bool b_locked;
		private bool b_upgrading;
		private int i_upgLevel;

		public LogicVillageObject(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
		{
			if (GetVillageObjectData().IsLootCart())
			{
				LogicSafeResourceStorageComponent safeResourceStorageComponent = new LogicSafeResourceStorageComponent(this);
				RefreshResourceStorageCapacity(safeResourceStorageComponent);
				AddComponent(safeResourceStorageComponent);
			}
		}

		public void RefreshResourceStorageCapacity()
		{
			LogicSafeResourceStorageComponent safeResourceStorageComponent = GetSafeResourceStorageComponent();

			if (safeResourceStorageComponent != null)
			{
				RefreshResourceStorageCapacity(safeResourceStorageComponent);
			}
		}

		private void RefreshResourceStorageCapacity(LogicSafeResourceStorageComponent safeResourceStorageComponent)
		{
			LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);
			LogicBuilding townHall = GetGameObjectManager().GetTownHall();
			LogicArrayList<int> max = new LogicArrayList<int>(resourceTable.GetItemCount());

			for (int i = 0; i < resourceTable.GetItemCount(); i++)
			{
				LogicResourceData resourceData = (LogicResourceData)resourceTable.GetItemAt(i);

				max.Add(townHall != null && resourceData.IsNormalResource()
							? LogicDataTables.GetTownHallLevel(townHall.GetUpgradeLevel()).GetResourceCapLootCart(resourceData)
							: 0);
			}

			safeResourceStorageComponent.SetMaxArray(max);
		}

		/// <summary>Native spelling: addReenagementLoot.</summary>
		public void AddReenagementLoot(int percentage)
		{
			LogicSafeResourceStorageComponent safeResourceStorageComponent = GetSafeResourceStorageComponent();
			LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);
			LogicTownhallLevelData townHallLevelData =
				LogicDataTables.GetTownHallLevel(m_level.GetGameObjectManagerAt(0).GetTownHall().GetUpgradeLevel());

			for (int i = 0; i < resourceTable.GetItemCount(); i++)
			{
				int count = townHallLevelData.GetResourceReengagementLootCart((LogicResourceData)resourceTable.GetItemAt(i)) * percentage / 100;

				if (count > safeResourceStorageComponent.GetCount(i))
				{
					safeResourceStorageComponent.SetCount(i, count);
				}
			}

			if (m_listener != null)
			{
				m_listener.RefreshState();
			}
		}

		public LogicVillageObjectData GetVillageObjectData()
		{
			return (LogicVillageObjectData)m_data;
		}

		public bool CanUpgrade(bool callListener)
		{
			if (m_constructionTimer == null)
			{
				LogicVillageObjectData villageObjectData = GetVillageObjectData();

				if (i_upgLevel < villageObjectData.GetUpgradeLevelCount() - 1)
				{
					if (m_level.GetTownHallLevel(m_level.GetVillageType()) >= GetRequiredTownHallLevelForUpgrade())
					{
						return true;
					}

					if (callListener)
					{
						m_level.GetGameListener().TownHallLevelTooLow(GetRequiredTownHallLevelForUpgrade());
					}

					return false;
				}
			}

			return false;
		}

		public void StartUpgrading(bool ignoreListener)
		{
			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			LogicVillageObjectData data = GetVillageObjectData();
			int constructionTime = data.GetBuildTime(GetUpgradeLevel() + 1);

			b_upgrading = true;

			if (constructionTime <= 0)
			{
				FinishConstruction(false, true);
			}
			else
			{
				if (data.IsRequiresBuilder())
				{
					m_level.GetWorkerManagerById(data.GetVillageType()).AllocateWorker(this);
				}

				EnableComponent(LogicComponentType.RESOURCE_PRODUCTION, false);
				EnableComponent(LogicComponentType.UNIT_PRODUCTION, false);
				EnableComponent(LogicComponentType.UNIT_UPGRADE, false);

				m_constructionTimer = new LogicTimer();
				m_constructionTimer.StartTimer(constructionTime, m_level.GetLogicTime(), true, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
			}
		}

		public void FinishConstruction(bool ignoreState, bool ignoreListener)
		{
			bool inHomeState = m_level.IsInHomeState();

			if (inHomeState || !LogicDataTables.GetGlobals().CompleteConstructionOnlyHome() && ignoreState)
			{
				if (m_level.GetHomeOwnerAvatar() != null &&
					m_level.GetHomeOwnerAvatar().IsClientAvatar())
				{
					if (m_constructionTimer != null)
					{
						m_constructionTimer.Destruct();
						m_constructionTimer = null;
					}

					LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();
					LogicVillageObjectData data = GetVillageObjectData();

					if (data.IsRequiresBuilder())
					{
						m_level.GetWorkerManagerById(data.GetVillageType()).DeallocateWorker(this);
					}

					b_locked = false;

					if (i_upgLevel != 0 || b_upgrading)
					{
						int nextUpgLevel = i_upgLevel + 1;

						if (i_upgLevel >= data.GetUpgradeLevelCount() - 1)
						{
							Debugger.Warning("LogicVillageObject - Trying to upgrade to level that doesn't exist! - " + data.GetName());
							nextUpgLevel = data.GetUpgradeLevelCount() - 1;
						}

						int constructionTime = data.GetBuildTime(nextUpgLevel);
						int xpGain = LogicMath.Sqrt(constructionTime);

						i_upgLevel = nextUpgLevel;

						XpGainHelper(xpGain, homeOwnerAvatar, ignoreState);
					}
					else
					{
						int constructionTime = data.GetBuildTime(0);
						int xpGain = LogicMath.Sqrt(constructionTime);

						XpGainHelper(xpGain, homeOwnerAvatar, ignoreState);
					}

					b_upgrading = false;

					if (m_listener != null)
					{
						m_listener.RefreshState();
					}

					if (inHomeState)
					{
						m_level.GetActionsTracker().RefreshStatus();
						m_level.GetOfferManager().RefreshStatus();
					}
				}
				else
				{
					Debugger.Error("LogicVillageObject::finishCostruction failed - Avatar is null or not client avatar");
				}
			}
		}

		public bool SpeedUpCostruction()
		{
			if (m_constructionTimer != null)
			{
				LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
				int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime()), 0, m_villageType);

				if (playerAvatar.HasEnoughDiamonds(speedUpCost, true, m_level))
				{
					playerAvatar.UseDiamonds(speedUpCost);
					playerAvatar.GetChangeListener().DiamondPurchaseMade(0, m_data.GetGlobalID(), i_upgLevel + (b_upgrading ? 2 : 1), speedUpCost,
																		 m_level.GetVillageType());

					FinishConstruction(false, true);

					return true;
				}
			}

			return false;
		}

		public int GetRequiredTownHallLevelForUpgrade()
		{
			return GetVillageObjectData().GetRequiredTownHallLevel(LogicMath.Min(i_upgLevel + 1, GetVillageObjectData().GetUpgradeLevelCount() - 1));
		}

		public int GetRemainingConstructionTime()
		{
			if (m_constructionTimer != null)
			{
				return m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime());
			}

			return 0;
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}
		}

		public override void FastForwardTime(int secs)
		{
			if (m_constructionTimer != null)
			{
				if (m_constructionTimer.GetEndTimestamp() == -1)
				{
					int remainingTime = m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime());

					if (remainingTime > secs)
					{
						base.FastForwardTime(secs);
						m_constructionTimer.StartTimer(remainingTime - secs, m_level.GetLogicTime(), false, -1);
					}
					else
					{
						if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
						{
							base.FastForwardTime(secs);
							m_constructionTimer.StartTimer(0, m_level.GetLogicTime(), false, -1);
						}
						else
						{
							base.FastForwardTime(remainingTime);
							FinishConstruction(true, true);
							base.FastForwardTime(secs - remainingTime);
						}

						return;
					}
				}
				else
				{
					m_constructionTimer.AdjustEndSubtick(m_level);

					if (m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime()) == 0)
					{
						if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
						{
							base.FastForwardTime(secs);
							m_constructionTimer.StartTimer(0, m_level.GetLogicTime(), false, -1);
						}
						else
						{
							base.FastForwardTime(0);
							FinishConstruction(true, true);
							base.FastForwardTime(secs);
						}

						return;
					}

					base.FastForwardTime(secs);
				}

				LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(m_constructionTimer, secs, m_level, m_data.GetVillageType());
			}
			else
			{
				base.FastForwardTime(secs);
			}
		}

		public override void SubTick()
		{
			LogicCombatComponent combatComponent = GetCombatComponent(false);

			if (combatComponent != null)
			{
				combatComponent.SubTick();
			}

			if (m_constructionTimer != null)
			{
				if (m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime()) <= 0)
				{
					FinishConstruction(false, true);
				}
			}
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			if (i_upgLevel != 0 || m_constructionTimer == null || b_upgrading)
			{
				jsonObject.Put("lvl", new LogicJSONNumber(i_upgLevel));
			}
			else
			{
				jsonObject.Put("lvl", new LogicJSONNumber(-1));
			}

			if (m_constructionTimer != null)
			{
				jsonObject.Put("const_t", new LogicJSONNumber(m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime())));

				if (m_constructionTimer.GetEndTimestamp() != -1)
				{
					jsonObject.Put("const_t_end", new LogicJSONNumber(m_constructionTimer.GetEndTimestamp()));
				}

				if (m_constructionTimer.GetFastForward() >= 1)
				{
					jsonObject.Put("con_ff", new LogicJSONNumber(m_constructionTimer.GetFastForward()));
				}
			}

			if (b_locked)
			{
				jsonObject.Put("locked", new LogicJSONBoolean(true));
			}

			base.Save(jsonObject, villageType);
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			jsonObject.Put("x", new LogicJSONNumber(GetTileX() & 63));
			jsonObject.Put("y", new LogicJSONNumber(GetTileY() & 63));

			if (i_upgLevel != 0 || m_constructionTimer == null || b_upgrading)
			{
				jsonObject.Put("lvl", new LogicJSONNumber(i_upgLevel));
			}
			else
			{
				jsonObject.Put("lvl", new LogicJSONNumber(-1));
			}

			if (m_constructionTimer != null)
			{
				jsonObject.Put("const_t", new LogicJSONNumber(m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime())));
			}

			base.SaveToSnapshot(jsonObject, layoutId, saveState);
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LoadUpgradeLevel(jsonObject);

			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			LogicJSONNumber constTimeObject = jsonObject.GetJSONNumber("const_t");

			if (constTimeObject != null)
			{
				int constTime = constTimeObject.GetIntValue();

				if (!LogicDataTables.GetGlobals().ClampBuildingTimes())
				{
					if (i_upgLevel < GetVillageObjectData().GetUpgradeLevelCount() - 1)
					{
						constTime = LogicMath.Min(constTime, GetVillageObjectData().GetBuildTime(i_upgLevel + 1));
					}
				}

				m_constructionTimer = new LogicTimer();
				m_constructionTimer.StartTimer(constTime, m_level.GetLogicTime(), false, -1);

				LogicJSONNumber constTimeEndObject = jsonObject.GetJSONNumber("const_t_end");

				if (constTimeEndObject != null)
				{
					m_constructionTimer.SetEndTimestamp(constTimeEndObject.GetIntValue());
				}

				LogicJSONNumber conffObject = jsonObject.GetJSONNumber("con_ff");

				if (conffObject != null)
				{
					m_constructionTimer.SetFastForward(conffObject.GetIntValue());
				}

				LogicVillageObjectData villageObjectData = GetVillageObjectData();

				if (villageObjectData.IsRequiresBuilder() && !villageObjectData.IsAutomaticUpgrades())
				{
					m_workerId = LogicJSONHelper.GetInt(jsonObject, "worker_id", 0);
					m_tempWorker = LogicJSONHelper.GetBool(jsonObject, "temp_worker");
					m_level.GetWorkerManagerById(m_villageType).AllocateWorker(this);
				}

				b_upgrading = i_upgLevel != -1;
			}

			i_upgLevel = LogicMath.Clamp(i_upgLevel, 0, GetVillageObjectData().GetUpgradeLevelCount() - 1);

			base.Load(jsonObject);

			SetPositionXY((GetVillageObjectData().GetTileX100() << 9) / 100,
							   (GetVillageObjectData().GetTileY100() << 9) / 100);
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			LoadUpgradeLevel(jsonObject);
			base.LoadFromSnapshot(jsonObject, loadState);

			SetPositionXY((GetVillageObjectData().GetTileX100() << 9) / 100,
							   (GetVillageObjectData().GetTileY100() << 9) / 100);
		}

		public void LoadUpgradeLevel(LogicJSONObject jsonObject)
		{
			LogicJSONNumber lvlObject = jsonObject.GetJSONNumber("lvl");

			if (lvlObject != null)
			{
				i_upgLevel = lvlObject.GetIntValue();
				int maxLvl = GetVillageObjectData().GetUpgradeLevelCount();

				if (i_upgLevel >= maxLvl)
				{
					Debugger.Warning(string.Format("LogicVillageObject::load() - Loaded upgrade level {0} is over max! (max = {1}) id {2} data id {3}",
												   lvlObject.GetIntValue(),
												   maxLvl,
												   m_globalId,
												   m_data.GetGlobalID()));
					i_upgLevel = maxLvl - 1;
				}
				else
				{
					if (i_upgLevel < -1)
					{
						Debugger.Error("LogicVillageObject::load() - Loaded an illegal upgrade level!");
					}
				}
			}
			else
			{
				Debugger.Error("LogicVillageObject::load - Upgrade level was not found!");
			}

			if (GetVillageObjectData().IsRequiresBuilder())
			{
				m_level.GetWorkerManagerById(m_villageType).DeallocateWorker(this);
			}

			LogicJSONBoolean lockedObject = jsonObject.GetJSONBoolean("locked");

			if (lockedObject != null)
			{
				b_locked = lockedObject.IsTrue();
			}
		}

		public override void LoadingFinished()
		{
			base.LoadingFinished();

			if (m_listener != null)
			{
				m_listener.LoadedFromJSON();
			}
		}

		public override LogicGameObjectType GetGameObjectType()
		{
			return LogicGameObjectType.VILLAGE_OBJECT;
		}

		public override int GetWidthInTiles()
		{
			return 0;
		}

		public override int GetHeightInTiles()
		{
			return 0;
		}

		public int GetUpgradeLevel()
		{
			return i_upgLevel;
		}

		public void SetUpgradeLevel(int upgLevel)
		{
			i_upgLevel = upgLevel;
		}

		public bool IsConstructing()
		{
			return m_constructionTimer != null;
		}
	}
}