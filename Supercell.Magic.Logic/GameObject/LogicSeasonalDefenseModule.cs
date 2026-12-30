using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.GameObject
{
	/// <summary>v17.360.13 LogicSeasonalDefenseModule: one part of a seasonal defense with its level and its upgrade.</summary>
	public class LogicSeasonalDefenseModule
	{
		private readonly LogicGameObject m_parent;

		private LogicDataSlot m_slot;
		private LogicTimer m_upgradeTimer;

		// The builder stands at an object of its own, so that several modules of the platform could be upgraded at once.
		private LogicGameObject m_workerTarget;

		public LogicSeasonalDefenseModule(LogicGameObject parent)
		{
			m_parent = parent;
		}

		public LogicSeasonalDefenseModule(LogicGameObject parent, LogicSeasonalDefenseModuleData data, int level) : this(parent)
		{
			m_slot = new LogicDataSlot(data, level);
			m_workerTarget = LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetSeasonalDefenseUpgradeObject(), parent.GetLevel(), parent.GetVillageType());
			m_workerTarget.SetPosition(parent.GetPosition());

			parent.GetSpecialAbilityComponent().AddSpecialAbility(data.GetSpecialAbility(), 0);
		}

		public void Destruct()
		{
			DestructUpgradeTimer();

			if (m_workerTarget != null)
			{
				m_parent.GetLevel().GetWorkerManagerById(m_parent.GetVillageType()).RemoveGameObjectReference(m_workerTarget);
			}

			if (m_slot != null)
			{
				m_parent.GetSpecialAbilityComponent()?.RemoveSpecialAbility(GetData().GetSpecialAbility());
				m_slot = null;
			}

			if (m_workerTarget != null)
			{
				m_workerTarget.Destruct();
				m_workerTarget = null;
			}
		}

		private void DestructUpgradeTimer()
		{
			if (m_upgradeTimer != null)
			{
				m_upgradeTimer.Destruct();
				m_upgradeTimer = null;
			}
		}

		public LogicSeasonalDefenseModuleData GetData()
		{
			return (LogicSeasonalDefenseModuleData)m_slot.GetData();
		}

		public LogicGameObject GetWorkerTarget()
		{
			return m_workerTarget;
		}

		public int GetLevel()
		{
			return m_slot.GetCount();
		}

		internal void DebugSetLevel(int level)
		{
			m_slot.SetCount(level);
			RefreshAbilityLevel();
		}

		public int GetNextLevel()
		{
			return LogicMath.Min(GetLevel() + 1, GetData().GetLevelCount() - 1);
		}

		public bool IsAtMaxLevel()
		{
			return GetLevel() >= GetData().GetLevelCount() - 1;
		}

		public bool IsUpgrading()
		{
			return m_upgradeTimer != null;
		}

		public LogicTimer GetUpgradeTimer()
		{
			return m_upgradeTimer;
		}

		public int GetRemainingUpgradeSeconds()
		{
			return m_upgradeTimer != null ? m_upgradeTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime()) : 0;
		}

		/// <summary>The time of one level with the discounts of today. They look at the level that comes next.</summary>
		public int GetTotalSecondsForUpgrade(int level)
		{
			// v17.360.13 LogicSeasonalDefenseModule::getTotalSecondsForUpgrade (0x100B23D2C)
			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(GetData().GetBuildTime(level), m_parent.GetLevel(),
																  m_parent.GetData(), GetNextLevel());
		}

		public void SetActive(bool active)
		{
			m_parent.GetSpecialAbilityComponent()?.GetSpecialAbility(GetData().GetSpecialAbility())?.SetActivatedFromGameSystem(active);
		}

		public void RefreshAbilityLevel()
		{
			// v17.360.13 LogicSeasonalDefenseModule::refreshAbilityLevel (0x100B238F0)
			LogicSpecialAbility specialAbility = m_parent.GetSpecialAbilityComponent()?.GetSpecialAbility(GetData().GetSpecialAbility());

			if (specialAbility != null)
			{
				specialAbility.SetLevel(GetLevel());
				bool active = specialAbility.IsActive();
				specialAbility.SetActivatedFromGameSystem(false);
				specialAbility.SetActivatedFromGameSystem(active);
			}
		}

		public void StartUpgrading()
		{
			// v17.360.13 LogicSeasonalDefenseModule::startUpgrading (0x100B23958)
			LogicLevel level = m_parent.GetLevel();

			m_upgradeTimer = new LogicTimer();
			m_upgradeTimer.StartTimer(GetTotalSecondsForUpgrade(GetNextLevel()), level.GetLogicTime(), true,
										   level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
			level.GetWorkerManagerById(m_parent.GetVillageType()).AllocateWorker(m_workerTarget);
		}

		public void FinishUpgrading()
		{
			m_slot.SetCount(GetNextLevel());
			RefreshAbilityLevel();
			CancelUpgrading();
		}

		public void CancelUpgrading()
		{
			m_parent.GetLevel().GetWorkerManagerById(m_parent.GetVillageType()).DeallocateWorker(m_workerTarget);
			DestructUpgradeTimer();
		}

		public void Tick()
		{
			if (m_upgradeTimer != null)
			{
				LogicGamePlayUtil.ApplyBuilderBoostToTimer(m_upgradeTimer, m_parent.GetLevel(), m_parent.GetVillageType());
				LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(m_upgradeTimer, m_parent.GetLevel(), GetData().GetGlobalID(), m_parent.GetVillageType(), -1);

				if (GetRemainingUpgradeSeconds() <= 0)
				{
					m_parent.GetSeasonalDefenseComponent().FinishUpgrading(GetData(), true);
				}
			}
		}

		public void FastForward(int secs)
		{
			if (m_upgradeTimer == null)
			{
				return;
			}

			LogicLevel level = m_parent.GetLevel();

			if (m_upgradeTimer.GetEndTimestamp() == -1)
			{
				int remainingTime = GetRemainingUpgradeSeconds();

				if (remainingTime > secs)
				{
					m_upgradeTimer.StartTimer(remainingTime - secs, level.GetLogicTime(), false, -1);
					LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(m_upgradeTimer, secs, level, m_parent.GetVillageType());
					LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(m_upgradeTimer, secs, level, GetData().GetGlobalID(), m_parent.GetVillageType(), -1);
					return;
				}
			}
			else
			{
				m_upgradeTimer.AdjustEndSubtick(level);

				if (GetRemainingUpgradeSeconds() != 0)
				{
					LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(m_upgradeTimer, secs, level, m_parent.GetVillageType());
					LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(m_upgradeTimer, secs, level, GetData().GetGlobalID(), m_parent.GetVillageType(), -1);
					return;
				}
			}

			if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
			{
				m_upgradeTimer.StartTimer(0, level.GetLogicTime(), false, -1);
			}
			else
			{
				m_parent.GetSeasonalDefenseComponent().FinishUpgrading(GetData(), false);
			}
		}

		public void LoadingFinished()
		{
			m_parent.GetSpecialAbilityComponent()?.AddSpecialAbility(GetData().GetSpecialAbility(), 0);

			if (m_upgradeTimer != null)
			{
				LogicLevel level = m_parent.GetLevel();
				int upgradeTime = GetTotalSecondsForUpgrade(GetNextLevel());

				if (GetRemainingUpgradeSeconds() > upgradeTime)
				{
					m_upgradeTimer.StartTimer(upgradeTime, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
				}
			}
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = SaveToSnapshot();

			if (m_workerTarget != null && (m_workerTarget.GetWorkerId() != 0 || m_workerTarget.IsTempWorker()))
			{
				LogicJSONObject workerObject = new LogicJSONObject();
				workerObject.Put("worker_id", new LogicJSONNumber(m_workerTarget.IsTempWorker() ? 0 : m_workerTarget.GetWorkerId()));
				jsonObject.Put("m_pWorkerTarget", workerObject);
			}

			if (m_upgradeTimer != null)
			{
				LogicJSONObject timerObject = new LogicJSONObject();
				timerObject.Put("t", new LogicJSONNumber(GetRemainingUpgradeSeconds()));

				if (m_upgradeTimer.GetEndTimestamp() != -1)
				{
					timerObject.Put("t_end", new LogicJSONNumber(m_upgradeTimer.GetEndTimestamp()));
				}

				if (m_upgradeTimer.GetFastForward() >= 1)
				{
					timerObject.Put("t_ff", new LogicJSONNumber(m_upgradeTimer.GetFastForward()));
				}

				jsonObject.Put("m_pUpgradeTimer", timerObject);
			}

			return jsonObject;
		}

		public LogicJSONObject SaveToSnapshot()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();
			LogicJSONObject slotObject = new LogicJSONObject();

			m_slot.WriteToJSON(slotObject);
			jsonObject.Put("slot", slotObject);

			return jsonObject;
		}

		/// <summary>LogicSeasonalDefenseModule::loadSnapShot (0x100B242A0) reads only the slot.</summary>
		public void LoadFromSnapshot(LogicJSONObject jsonObject)
		{
			m_slot = new LogicDataSlot(null, 0);
			m_slot.ReadFromJSON(jsonObject.GetJSONObject("slot"));
		}

		public void Load(LogicJSONObject jsonObject)
		{
			LoadFromSnapshot(jsonObject);
			LoadCustom(jsonObject);
		}

		private void LoadCustom(LogicJSONObject jsonObject)
		{
			LogicLevel level = m_parent.GetLevel();
			LogicJSONObject workerObject = jsonObject.GetJSONObject("m_pWorkerTarget");
			LogicJSONObject timerObject = jsonObject.GetJSONObject("m_pUpgradeTimer");

			m_workerTarget = LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetSeasonalDefenseUpgradeObject(), level, m_parent.GetVillageType());
			m_workerTarget.SetPosition(m_parent.GetPosition());

			if (workerObject != null)
			{
				int workerId = LogicJSONHelper.GetInt(workerObject, "worker_id", 0);

				m_workerTarget.SetWorkerId(workerId);
				m_workerTarget.SetTempWorker(workerId == 0);

				level.GetWorkerManagerById(m_parent.GetVillageType()).AllocateWorker(m_workerTarget);
			}

			if (timerObject != null)
			{
				m_upgradeTimer = new LogicTimer();
				m_upgradeTimer.StartTimer(LogicJSONHelper.GetInt(timerObject, "t", 0), level.GetLogicTime(), false, -1);
				m_upgradeTimer.SetEndTimestamp(LogicJSONHelper.GetInt(timerObject, "t_end", -1));
				m_upgradeTimer.SetFastForward(LogicJSONHelper.GetInt(timerObject, "t_ff", 0));
			}
		}
	}
}