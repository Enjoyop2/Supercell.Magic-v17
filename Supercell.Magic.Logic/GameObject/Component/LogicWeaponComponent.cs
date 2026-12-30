using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.GameObject.Component
{
	/// <summary>
	///     v17.360.13 LogicWeaponComponent: the weapon of a high town hall or a spell tower, with its own upgrade levels.
	/// </summary>
	public class LogicWeaponComponent : LogicComponent
	{
		private readonly LogicWeaponData m_weaponData;
		private LogicTimer m_upgradeTimer;
		private int i_weaponLevel;
		private int m_value36 = -1; // what the clan has paid for the next level in the Clan Capital, -1 for no upgrade

		public LogicWeaponComponent(LogicGameObject gameObject, LogicWeaponData data) : base(gameObject)
		{
			m_weaponData = data;
		}

		public override void Destruct()
		{
			base.Destruct();
			DestructUpgradeTimer();
		}

		private void DestructUpgradeTimer()
		{
			if (m_upgradeTimer != null)
			{
				m_upgradeTimer.Destruct();
				m_upgradeTimer = null;
			}
		}

		public static string GetModeVariableName(int layoutId, bool draftMode)
		{
			switch (layoutId)
			{
				case 0:
					return draftMode ? "attack_mode_draft_weapon" : "attack_mode_weapon";
				case 1:
					return draftMode ? "attack_mode_draft_war_weapon" : "attack_mode_war_weapon";
				case 2:
					return draftMode ? "attack_mode_d2_weapon" : "attack_mode2_weapon";
				case 3:
					return draftMode ? "attack_mode_d3_weapon" : "attack_mode3_weapon";
				case 4:
					return draftMode ? "attack_mode_d4_weapon" : "attack_mode4_weapon";
				case 5:
					return draftMode ? "attack_mode_d5_weapon" : "attack_mode5_weapon";
				case 6:
					return draftMode ? "attack_mode_dchal_weapon" : "attack_mode_chal_weapon";
				case 7:
					return draftMode ? "attack_mode_draft_arrw_weapon" : "attack_mode_arrw_weapon";
				case 8:
					return draftMode ? "attack_mode_d8_weapon" : "attack_mode8_weapon";
				case 9:
					return draftMode ? "attack_mode_d9_weapon" : "attack_mode9_weapon";
				case 10:
					return draftMode ? "attack_mode_d10_weapon" : "attack_mode10_weapon";
				case 11:
					return draftMode ? "attack_mode_d11_weapon" : "attack_mode11_weapon";
				case 12:
					return draftMode ? "attack_mode_leg_d_weapon" : "attack_mode_leg_weapon";
				default:
					Debugger.Error("Layout index out of bounds");
					return "attack_mode_weapon";
			}
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.WEAPON;
		}

		public LogicWeaponData GetWeaponData()
		{
			return m_weaponData;
		}

		public int GetWeaponLevel()
		{
			return i_weaponLevel;
		}

		public int GetValue36()
		{
			return m_value36;
		}

		/// <summary>What the clan pays for the next level.</summary>
		public int GetTotalCapitalUpgradeCost()
		{
			return m_weaponData.GetComponentData(i_weaponLevel + 1).GetUpgradeCost(m_parent.GetLevel(), m_weaponData, i_weaponLevel + 1);
		}

		public void SetWeaponLevel(int level)
		{
			i_weaponLevel = LogicMath.Clamp(level, 0, m_weaponData.GetUpgradeLevelCount() - 1);
		}

		public override void Tick()
		{
			if (m_upgradeTimer != null)
			{
				LogicLevel level = m_parent.GetLevel();

				LogicGamePlayUtil.ApplyClockTowerBoostToTimer(m_upgradeTimer, level, m_parent.GetVillageType());
				LogicGamePlayUtil.ApplyBuilderBoostToTimer(m_upgradeTimer, level, m_parent.GetVillageType());
				LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(m_upgradeTimer, level, m_parent.GetGlobalID(), m_parent.GetVillageType(), -1);

				if (m_upgradeTimer.GetRemainingSeconds(level.GetLogicTime()) <= 0)
				{
					FinishUpgrade(false, true);
				}
			}
		}

		public LogicWeaponComponentData GetWeaponComponentData()
		{
			return m_weaponData.GetComponentData(i_weaponLevel);
		}

		public bool IsUpgrading()
		{
			return m_upgradeTimer != null || m_value36 >= 0;
		}

		public LogicTimer GetUpgradeTimer()
		{
			return m_upgradeTimer;
		}

		public int GetRemainingUpgradeTime()
		{
			return m_upgradeTimer != null ? m_upgradeTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime()) : 0;
		}

		public bool IsMaxUpgradeLevel()
		{
			return i_weaponLevel >= m_weaponData.GetUpgradeLevelCount() - 1;
		}

		public bool CanUpgrade()
		{
			return !IsUpgrading() && !IsMaxUpgradeLevel() && !m_weaponData.CopyOwnerUpgradeLevel();
		}

		public void StartUpgrade(bool updateListener)
		{
			DestructUpgradeTimer();

			m_value36 = -1;

			LogicLevel level = m_parent.GetLevel();

			if (m_parent.IsCapitalObject())
			{
				m_value36 = 0;
				m_parent.OnWeaponUpgradeStarted();
				level.GetActionsTracker().StartedUpgrade(m_weaponData);
				return;
			}

			int upgradeTime = m_weaponData.GetComponentData(i_weaponLevel + 1).GetUpgradeTime(level, m_weaponData, i_weaponLevel + 1);

			if (upgradeTime < 1)
			{
				FinishUpgrade(false, updateListener);
				level.GetActionsTracker().StartedUpgrade(m_weaponData);
				return;
			}

			level.GetWorkerManagerById(m_parent.GetVillageType()).AllocateWorker(m_parent);

			m_upgradeTimer = new LogicTimer();
			m_upgradeTimer.StartTimer(upgradeTime, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
			m_parent.OnWeaponUpgradeStarted();
			level.GetActionsTracker().StartedUpgrade(m_weaponData);
		}

		public void FinishUpgrade(bool ignoreState, bool updateListener)
		{
			if (!IsUpgrading())
			{
				return;
			}

			LogicLevel level = m_parent.GetLevel();
			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			if (!level.IsInHomeState() && (!ignoreState || LogicDataTables.GetGlobals().CompleteConstructionOnlyHome()))
			{
				return;
			}

			if (homeOwnerAvatar == null || !homeOwnerAvatar.IsClientAvatar())
			{
				return;
			}

			if (m_upgradeTimer != null)
			{
				DestructUpgradeTimer();
				level.GetWorkerManagerById(m_parent.GetVillageType()).DeallocateWorker(m_parent);
			}

			m_value36 = -1;
			SetWeaponLevel(i_weaponLevel + 1);
			m_parent.OnWeaponUpgradeFinished();
			m_parent.GetListener()?.RefreshState();

			int upgradeTime = GetWeaponComponentData().GetUpgradeTime(level, m_weaponData, i_weaponLevel);
			m_parent.XpGainHelper(LogicGamePlayUtil.TimeToExp(upgradeTime), homeOwnerAvatar, updateListener && !ignoreState);
			level.UpgradeCompleted(m_weaponData, i_weaponLevel, false);
		}

		public void CancelUpgrade()
		{
			LogicLevel level = m_parent.GetLevel();
			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			if (!IsUpgrading() || !homeOwnerAvatar.IsClientAvatar())
			{
				return;
			}

			DestructUpgradeTimer();

			LogicWeaponComponentData componentData = m_weaponData.GetComponentData(i_weaponLevel + 1);
			int upgradeCost = componentData.GetUpgradeCost(level, m_weaponData, i_weaponLevel + 1);

			homeOwnerAvatar.CommodityCountChangeHelper(0, componentData.GetUpgradeResource(),
													   LogicMath.Max(upgradeCost * LogicDataTables.GetGlobals().GetBuildCancelMultiplier() / 100, 0));

			level.GetWorkerManagerById(m_parent.GetVillageType()).DeallocateWorker(m_parent);
			m_parent.OnWeaponUpgradeFinished();
			m_parent.GetListener()?.RefreshState();
		}

		public bool SpeedUpUpgrading(int costType)
		{
			if (m_upgradeTimer == null)
			{
				return false;
			}

			LogicLevel level = m_parent.GetLevel();
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
			int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(GetRemainingUpgradeTime(), 0, m_parent.GetVillageType());

			if (costType == 1)
			{
				int boosterCost = LogicMath.Max(speedUpCost / LogicDataTables.GetGlobals().GetBoosterDiamondDivider(), 1);
				LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(m_parent.GetData(), playerAvatar, boosterCost);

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
				playerAvatar.GetChangeListener().DiamondPurchaseMade(0, m_weaponData.GetGlobalID(), i_weaponLevel + 2, speedUpCost, m_parent.GetVillageType());
			}

			FinishUpgrade(false, true);
			return true;
		}

		public override void FastForwardTime(int time)
		{
			if (m_upgradeTimer == null)
			{
				return;
			}

			LogicLevel level = m_parent.GetLevel();

			if (m_upgradeTimer.GetEndTimestamp() == -1)
			{
				int remainingTime = m_upgradeTimer.GetRemainingSeconds(level.GetLogicTime());

				if (remainingTime <= time)
				{
					FinishUpgrade(true, true);
					return;
				}

				m_upgradeTimer.StartTimer(remainingTime - time, level.GetLogicTime(), false, -1);
			}
			else
			{
				m_upgradeTimer.AdjustEndSubtick(level);

				if (m_upgradeTimer.GetRemainingSeconds(level.GetLogicTime()) == 0)
				{
					FinishUpgrade(true, true);
					return;
				}
			}

			LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(m_upgradeTimer, time, level, m_parent.GetVillageType());
			LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(m_upgradeTimer, time, level, m_parent.GetVillageType());
			LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(m_upgradeTimer, time, level, m_parent.GetGlobalID(), m_parent.GetVillageType(), -1);
		}

		public override void LoadingFinished()
		{
			if (!IsUpgrading())
			{
				return;
			}

			if (m_upgradeTimer == null)
			{
				if (m_value36 >= GetTotalCapitalUpgradeCost())
				{
					FinishUpgrade(false, false);

					if (!IsUpgrading())
					{
						return;
					}
				}
			}
			else if (LogicDataTables.GetGlobals().ClampBuildingTimes())
			{
				LogicLevel level = m_parent.GetLevel();
				int upgradeTime = m_weaponData.GetComponentData(i_weaponLevel + 1).GetUpgradeTime(level, m_weaponData, i_weaponLevel + 1);

				if (m_upgradeTimer.GetRemainingSeconds(level.GetLogicTime()) > upgradeTime)
				{
					m_upgradeTimer.StartTimer(upgradeTime, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
				}
			}

			m_parent.OnWeaponUpgradeStarted();
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			SaveToSnapshot(jsonObject, 0);

			if (m_upgradeTimer != null)
			{
				if (m_upgradeTimer.GetEndTimestamp() != -1)
				{
					jsonObject.Put("wp_upg_t_end", new LogicJSONNumber(m_upgradeTimer.GetEndTimestamp()));
				}

				if (m_upgradeTimer.GetFastForward() > 0)
				{
					jsonObject.Put("wp_upg_ff", new LogicJSONNumber(m_upgradeTimer.GetFastForward()));
				}
			}
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			jsonObject.Put("wp_lvl", new LogicJSONNumber(i_weaponLevel));

			if (m_parent.IsCapitalObject())
			{
				if (m_value36 >= 0)
				{
					jsonObject.Put("ccc", new LogicJSONNumber(m_value36));
				}
			}
			else if (m_upgradeTimer != null)
			{
				jsonObject.Put("wp_upg_t", new LogicJSONNumber(m_upgradeTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime())));
			}
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LoadFromSnapshot(jsonObject);
			DestructUpgradeTimer();

			m_value36 = -1;

			if (IsMaxUpgradeLevel() || m_weaponData.CopyOwnerUpgradeLevel())
			{
				return;
			}

			if (m_parent.IsCapitalObject())
			{
				m_value36 = LogicJSONHelper.GetInt(jsonObject, "ccc", -1);
				return;
			}

			LogicJSONNumber timerObject = jsonObject.GetJSONNumber("wp_upg_t");

			if (timerObject == null)
			{
				return;
			}

			LogicLevel level = m_parent.GetLevel();
			int upgradeTime = m_weaponData.GetComponentData(i_weaponLevel + 1).GetUpgradeTime(level, m_weaponData, i_weaponLevel + 1);

			m_upgradeTimer = new LogicTimer();
			m_upgradeTimer.StartTimer(LogicMath.Clamp(timerObject.GetIntValue(), 0, upgradeTime), level.GetLogicTime(), false, -1);

			LogicJSONNumber endObject = jsonObject.GetJSONNumber("wp_upg_t_end");

			if (endObject != null)
			{
				m_upgradeTimer.SetEndTimestamp(endObject.GetIntValue());
			}

			LogicJSONNumber fastForwardObject = jsonObject.GetJSONNumber("wp_upg_ff");

			if (fastForwardObject != null)
			{
				m_upgradeTimer.SetFastForward(fastForwardObject.GetIntValue());
			}

			m_parent.SetWorkerId(LogicJSONHelper.GetInt(jsonObject, "worker_id", 0));
			m_parent.SetTempWorker(LogicJSONHelper.GetBool(jsonObject, "temp_worker"));
			level.GetWorkerManagerById(m_parent.GetVillageType()).AllocateWorker(m_parent);
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			SetWeaponLevel(jsonObject.GetJSONNumber("wp_lvl")?.GetIntValue() ?? 0);
		}
	}
}