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
	public sealed class LogicObstacle : LogicGameObject
	{
		private LogicTimer m_clearTimer;

		private int i_lootMultiplyVersion;
		private int i_lootCount;
		private int i_value312;
		private int i_fadeTime;
		private bool b_shoveled;

		public LogicObstacle(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
		{
			LogicObstacleData obstacleData = GetObstacleData();

			if (obstacleData.GetSpawnObstacle() != null)
			{
				AddComponent(new LogicSpawnerComponent(this, obstacleData.GetSpawnObstacle(), obstacleData.GetSpawnRadius(), obstacleData.GetSpawnIntervalSeconds(),
														  obstacleData.GetSpawnCount(), obstacleData.GetMaxSpawned(), obstacleData.GetMaxLifetimeSpawns()));
			}

			if (obstacleData.IsLegacyLootCart())
			{
				LogicSafeResourceStorageComponent safeResourceStorageComponent = new LogicSafeResourceStorageComponent(this);
				LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);
				LogicBuilding townHall = GetGameObjectManager().GetTownHall();

				LogicArrayList<int> max = new LogicArrayList<int>();

				for (int i = 0; i < resourceTable.GetItemCount(); i++)
				{
					LogicResourceData resourceData = (LogicResourceData)resourceTable.GetItemAt(i);

					max.Add(townHall != null && resourceData.IsNormalResource()
								? LogicDataTables.GetTownHallLevel(townHall.GetUpgradeLevel()).GetResourceCapLootCart(resourceData)
								: 0);
				}

				safeResourceStorageComponent.SetMaxArray(max);

				AddComponent(safeResourceStorageComponent);
			}
		}

		/// <summary>How many units died at this tombstone.</summary>
		public int GetValue312()
		{
			return i_value312;
		}

		public void SetValue312(int value)
		{
			i_value312 = value;
		}

		public bool HasMaxTombstones()
		{
			// v17.360.13 LogicObstacle::hasMaxTombstones (0x100B1B524)
			return !GetObstacleData().IsTombstone() || i_value312 >= (m_level.GetValue1296() != null ? 3 : 1);
		}

		public LogicObstacleData GetObstacleData()
		{
			return (LogicObstacleData)m_data;
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_clearTimer != null)
			{
				m_clearTimer.Destruct();
				m_clearTimer = null;
			}

			i_fadeTime = 0;
		}

		public override int PassableSubtilesAtEdge()
		{
			return GetObstacleData().GetPassableSubtilesAtEdge();
		}

		public override bool IsPassable()
		{
			// v17.360.13 LogicObstacle::isPassable (0x100B1ABE8)
			LogicObstacleData data = GetObstacleData();

			return IsFrozen() && data.IsWater() || data.IsFadedAndPassableInCombat() && m_level.IsInCombatState() || data.IsPassable();
		}

		public override void FastForwardTime(int time)
		{
			base.FastForwardTime(time);

			if (m_clearTimer != null)
			{
				int remainingSeconds = m_clearTimer.GetRemainingSeconds(m_level.GetLogicTime());

				if (remainingSeconds <= time)
				{
					if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
					{
						m_clearTimer.StartTimer(0, m_level.GetLogicTime(), false, -1);
					}
					else
					{
						ClearingFinished(true);
					}
				}
				else
				{
					m_clearTimer.StartTimer(remainingSeconds - time, m_level.GetLogicTime(), false, -1);
				}
			}
		}

		public override void Tick()
		{
			base.Tick();

			if (m_clearTimer != null)
			{
				LogicGamePlayUtil.ApplyClockTowerBoostToTimer(m_clearTimer, m_level, m_data.GetVillageType());
				LogicGamePlayUtil.ApplyBuilderBoostToTimer(m_clearTimer, m_level, m_data.GetVillageType());
				LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(m_clearTimer, m_level, m_globalId, m_data.GetVillageType(), -1);
			}

			if (i_fadeTime < 1)
			{
				if (m_clearTimer != null)
				{
					if (m_clearTimer.GetRemainingSeconds(m_level.GetLogicTime()) <= 0)
					{
						ClearingFinished(false);
					}
				}
			}
			else
			{
				i_fadeTime = LogicMath.Min(i_fadeTime + 64, GetFadingOutTime());
			}
		}

		public override bool ShouldDestruct()
		{
			return i_fadeTime >= GetFadingOutTime();
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			base.Save(jsonObject, villageType);

			if (m_clearTimer != null)
			{
				jsonObject.Put("clear_t", new LogicJSONNumber(m_clearTimer.GetRemainingSeconds(m_level.GetLogicTime())));
				jsonObject.Put("clear_ff", new LogicJSONNumber(m_clearTimer.GetFastForward()));
			}

			if (b_shoveled)
			{
				jsonObject.Put("sh", new LogicJSONBoolean(true));
			}

			if (i_lootMultiplyVersion != 1)
			{
				jsonObject.Put("lmv", new LogicJSONNumber(i_lootMultiplyVersion));
			}

			if (i_lootCount >= 1)
			{
				jsonObject.Put("lc", new LogicJSONNumber(i_lootCount));
			}

			if (i_value312 >= 1)
			{
				jsonObject.Put("tc", new LogicJSONNumber(i_value312));
			}
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			// A shoveled obstacle belongs to the layouts, so its layout component saves the place.
			if (!b_shoveled)
			{
				jsonObject.Put("x", new LogicJSONNumber(GetTileX() & 63));
				jsonObject.Put("y", new LogicJSONNumber(GetTileY() & 63));

				if (GetStage() >= 1)
				{
					jsonObject.Put("s", new LogicJSONNumber(GetStage()));
				}
			}

			base.SaveToSnapshot(jsonObject, layoutId, saveState);

			if (i_value312 >= 1)
			{
				jsonObject.Put("tc", new LogicJSONNumber(i_value312));
			}

			if (b_shoveled)
			{
				jsonObject.Put("sh", new LogicJSONBoolean(true));
			}
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONBoolean shoveledObject = jsonObject.GetJSONBoolean("sh");

			if (shoveledObject != null && shoveledObject.IsTrue())
			{
				SetShoveled();
			}

			base.Load(jsonObject);

			LogicJSONNumber clearTimeObject = jsonObject.GetJSONNumber("clear_t");

			if (clearTimeObject != null)
			{
				if (m_clearTimer != null)
				{
					m_clearTimer.Destruct();
					m_clearTimer = null;
				}

				m_clearTimer = new LogicTimer();
				m_clearTimer.StartTimer(clearTimeObject.GetIntValue(), m_level.GetLogicTime(), false, -1);
			}

			LogicJSONNumber clearFastForwardObject = jsonObject.GetJSONNumber("clear_ff");

			if (clearFastForwardObject != null)
			{
				if (m_clearTimer != null)
				{
					m_clearTimer.SetFastForward(clearFastForwardObject.GetIntValue());
				}
			}

			i_lootCount = LogicJSONHelper.GetInt(jsonObject, "lc", 0);
			i_value312 = LogicJSONHelper.GetInt(jsonObject, "tc", 0);

			LogicJSONNumber lootMultiplyVersionObject = jsonObject.GetJSONNumber("loot_multiply_ver");

			if (lootMultiplyVersionObject == null)
			{
				lootMultiplyVersionObject = jsonObject.GetJSONNumber("lmv");

				if (lootMultiplyVersionObject == null)
				{
					i_lootMultiplyVersion = 1;
					return;
				}
			}

			i_lootMultiplyVersion = lootMultiplyVersionObject.GetIntValue();
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			if (LogicJSONHelper.GetBool(jsonObject, "sh"))
			{
				SetShoveled();
			}

			base.LoadFromSnapshot(jsonObject, loadState);
			i_value312 = LogicJSONHelper.GetInt(jsonObject, "tc", 0);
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
			return LogicGameObjectType.OBSTACLE;
		}

		public override bool IsJumpable()
		{
			return GetObstacleData().IsJumpable();
		}

		public override bool IsUnbuildable()
		{
			return !GetObstacleData().IsBuildable();
		}

		public override int GetWidthInTiles()
		{
			return GetObstacleData().GetWidth();
		}

		public override int GetHeightInTiles()
		{
			return GetObstacleData().GetHeight();
		}

		/// <summary>Obstacles dug up with a shovel can be moved like decorations.</summary>
		public bool IsShoveled()
		{
			return b_shoveled;
		}

		public void SetShoveled()
		{
			if (!b_shoveled)
			{
				b_shoveled = true;
				AddComponent(new LogicLayoutComponent(this));
			}
		}

		public bool IsTombstone()
		{
			return GetObstacleData().IsTombstone();
		}

		public bool IsGrassTombstone()
		{
			return GetObstacleData().GetTombGroup() == 4;
		}

		public int GetTombGroup()
		{
			return GetObstacleData().GetTombGroup();
		}

		public int GetFadeTime()
		{
			return i_fadeTime;
		}

		public int GetFadingOutTime()
		{
			return GetObstacleData().GetFadeTimeMs();
		}

		public int GetLootMultiplyVersion()
		{
			return i_lootMultiplyVersion;
		}

		public void SetLootMultiplyVersion(int version)
		{
			i_lootMultiplyVersion = version;
		}

		public int GetRemainingClearingTime()
		{
			if (m_clearTimer != null)
			{
				return m_clearTimer.GetRemainingSeconds(m_level.GetLogicTime());
			}

			return 0;
		}

		public int GetRemainingClearingTimeMS()
		{
			if (m_clearTimer != null)
			{
				return m_clearTimer.GetRemainingMS(m_level.GetLogicTime());
			}

			return 0;
		}

		public bool IsFadingOut()
		{
			return i_fadeTime > 0;
		}

		public bool CanStartClearing()
		{
			return m_clearTimer == null && i_fadeTime == 0 && !IsCapitalObject();
		}

		public bool IsClearingOnGoing()
		{
			return m_clearTimer != null;
		}

		public void StartClearing()
		{
			// v17.360.13 LogicObstacle::startClearing (0x100B1A6FC)
			if (m_clearTimer == null && i_fadeTime == 0 && !IsCapitalObject())
			{
				if (GetObstacleData().GetClearTime() != 0)
				{

					m_clearTimer = new LogicTimer();
					m_clearTimer.StartTimer(GetObstacleData().GetClearTime(), m_level.GetLogicTime(), false, -1);

					if (m_listener != null)
					{
						// Listener.
					}
				}
				else
				{
					ClearingFinished(false);
				}
			}
		}

		public void CancelClearing()
		{
			if (m_clearTimer != null)
			{
				m_clearTimer.Destruct();
				m_clearTimer = null;
			}
		}

		public void ClearingFinished(bool ignoreState)
		{
			int state = m_level.GetState();

			if (state == 1 || !LogicDataTables.GetGlobals().CompleteConstructionOnlyHome() && ignoreState)
			{
				if (m_level.GetHomeOwnerAvatar().IsClientAvatar())
				{
					LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar)m_level.GetHomeOwnerAvatar();
					LogicObstacleData obstacleData = GetObstacleData();
					LogicResourceData lootResourceData = obstacleData.GetLootResourceData();

					int lootCount = obstacleData.GetLootCount() - i_lootCount;

					if (!obstacleData.IsTombstone())
					{
						m_level.GetActionsTracker().ObstacleCleared();
					}

					XpGainHelper(LogicGamePlayUtil.TimeToExp(obstacleData.GetClearTime()), homeOwnerAvatar, ignoreState || state == 1);

					if (lootResourceData != null && (lootCount > 0 || lootResourceData.IsPremiumCurrency()))
					{
						if (homeOwnerAvatar != null)
						{
							if (lootResourceData.IsPremiumCurrency())
							{
								int lootMultipler = 1;

								if (i_lootMultiplyVersion >= 2)
								{
									lootMultipler = obstacleData.GetLootMultiplierVersion2();
								}

								int diamondsCount = lootCount > 0
									? lootCount * lootMultipler
									: m_level.GetGameObjectManagerAt(m_villageType).IncreaseObstacleClearCounter(lootMultipler);

								if (diamondsCount > 0)
								{
									homeOwnerAvatar.SetDiamonds(homeOwnerAvatar.GetDiamonds() + diamondsCount);
									homeOwnerAvatar.SetFreeDiamonds(homeOwnerAvatar.GetFreeDiamonds() + diamondsCount);
									homeOwnerAvatar.GetChangeListener().FreeDiamondsAdded(diamondsCount, 6);
								}
							}
							else
							{
								int gainCount = lootResourceData.IsUncapped() ? lootCount : LogicMath.Min(homeOwnerAvatar.GetUnusedResourceCap(lootResourceData), lootCount);

								if (gainCount > 0)
								{
									homeOwnerAvatar.CommodityCountChangeHelper(0, lootResourceData, gainCount);
								}
							}
						}
						else
						{
							Debugger.Error("LogicObstacle::clearingFinished - Home owner avatar is NULL!");
						}
					}

					if (obstacleData.IsEnabledInVillageType(m_level.GetVillageType()))
					{
						// ?
					}

					if (m_clearTimer != null)
					{
						m_clearTimer.Destruct();
						m_clearTimer = null;
					}

					i_fadeTime = 1;
				}
			}
		}

		public bool SpeedUpClearing()
		{
			if (m_clearTimer != null)
			{
				LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
				int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(m_clearTimer.GetRemainingSeconds(m_level.GetLogicTime()), 0, m_villageType);

				if (playerAvatar.HasEnoughDiamonds(speedUpCost, true, m_level))
				{
					playerAvatar.UseDiamonds(speedUpCost);
					playerAvatar.GetChangeListener().DiamondPurchaseMade(3, m_data.GetGlobalID(), 0, speedUpCost, m_level.GetVillageType());

					ClearingFinished(false);
					return true;
				}
			}

			return false;
		}

		/// <summary>Gives a part of the loot to the player. The obstacle goes away with the last part.</summary>
		/// <returns>false when there is no room for the loot</returns>
		public bool CollectLoot(int count, LogicClientAvatar avatar)
		{
			// v17.360.13 LogicObstacle::collectLoot (0x100B1B26C)
			LogicObstacleData obstacleData = GetObstacleData();
			int lootCount = obstacleData.GetLootCount();
			int collectedCount = LogicMath.Clamp(lootCount - i_lootCount, 0, obstacleData.GetCollectLootOnSelect());

			if (collectedCount >= 1)
			{
				LogicResourceData lootResourceData = obstacleData.GetLootResourceData();

				if (!lootResourceData.IsUncapped())
				{
					collectedCount = LogicMath.Min(collectedCount, avatar.GetUnusedResourceCap(lootResourceData));

					if (collectedCount < 1)
					{
						return false;
					}
				}

				avatar.CommodityCountChangeHelper(0, lootResourceData, collectedCount);
				m_listener?.ResourcesCollected(lootResourceData, collectedCount, false);
				i_lootCount += collectedCount;
			}

			if (i_lootCount >= lootCount)
			{
				ClearingFinished(false);
			}

			return true;
		}

		public int GetTotalClearingTime()
		{
			return GetObstacleData().GetClearTime();
		}
	}
}