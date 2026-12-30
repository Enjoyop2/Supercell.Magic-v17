using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicForgeJob: one slot of the forge.</summary>
	public class LogicForgeJob
	{
		private LogicForgeData m_data;
		private LogicTimer m_timer;
		private LogicGameObject m_workerTarget;
		private int m_tier;
		private readonly int m_slot;

		public LogicForgeJob(int slot)
		{
			m_slot = slot;
		}

		public LogicForgeData GetData()
		{
			return m_data;
		}

		public void SetData(LogicForgeData data)
		{
			m_data = data;
		}

		public int GetTier()
		{
			return m_tier;
		}

		public void SetTier(int tier)
		{
			m_tier = tier;
		}

		public int GetSlot()
		{
			return m_slot;
		}

		public int GetVillageType()
		{
			return 0;
		}

		public LogicGameObject GetWorkerTarget()
		{
			return m_workerTarget;
		}

		public bool HasTimer()
		{
			return m_timer != null;
		}

		public LogicTimer GetTimer()
		{
			return m_timer;
		}

		public int GetTimeRemaining(LogicLevel level)
		{
			return m_timer != null ? m_timer.GetRemainingSeconds(level.GetLogicTime()) : 0;
		}

		public void StartTimer(int secs, LogicLevel level)
		{
			m_timer ??= new LogicTimer();
			m_timer.StartTimer(secs, level.GetLogicTime(), false, -1);
		}

		public void RemoveTimer()
		{
			if (m_timer != null)
			{
				m_timer.Destruct();
				m_timer = null;
			}

			m_data = null;
		}

		public bool CanCollect(LogicLevel level)
		{
			return m_timer != null && m_timer.GetRemainingSeconds(level.GetLogicTime()) < 1;
		}

		/// <summary>The object that the builder of this slot works at. It stands where the forge stands.</summary>
		public LogicGameObject CreateWorkerTarget(LogicLevel level)
		{
			if (m_workerTarget == null)
			{
				m_workerTarget = LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetForgeVillageObjectData(), level, 0);

				LogicVillageObject forge = level.GetGameObjectManagerAt(0).GetForge();

				if (forge != null)
				{
					m_workerTarget.SetPosition(forge.GetPosition());
				}
			}

			return m_workerTarget;
		}

		public void Load(LogicJSONArray jsonArray, LogicLevel level)
		{
			if (jsonArray.Size() == 0)
			{
				return;
			}

			m_data = (LogicForgeData)LogicDataTables.GetDataById(jsonArray.GetJSONNumber(0).GetIntValue(), LogicDataType.FORGE);
			m_tier = LogicMath.Clamp(jsonArray.GetJSONNumber(1).GetIntValue(), 0, m_data.GetTierCount() - 1);

			int remainingSeconds = LogicMath.Min(jsonArray.GetJSONNumber(2).GetIntValue(), m_data.GetCraftingTime(m_tier, null));

			StartTimer(remainingSeconds, level);

			if (remainingSeconds >= 1)
			{
				CreateWorkerTarget(level);

				if (jsonArray.Size() > 3)
				{
					int workerId = jsonArray.GetJSONNumber(3).GetIntValue();

					if (workerId != 0)
					{
						m_workerTarget.SetWorkerId(workerId);
					}
					else
					{
						m_workerTarget.SetTempWorker(true);
					}

					level.GetWorkerManagerById(0).AllocateWorker(m_workerTarget);
				}
			}
		}

		public LogicJSONArray Save(LogicLevel level)
		{
			LogicJSONArray jsonArray = new LogicJSONArray(4);

			if (m_timer != null)
			{
				jsonArray.Add(new LogicJSONNumber(m_data.GetGlobalID()));
				jsonArray.Add(new LogicJSONNumber(m_tier));
				jsonArray.Add(new LogicJSONNumber(GetTimeRemaining(level)));

				if (HasWorkerAllocated())
				{
					jsonArray.Add(new LogicJSONNumber(m_workerTarget.IsTempWorker() ? 0 : m_workerTarget.GetWorkerId()));
				}
			}

			return jsonArray;
		}

		/// <summary>Lets the builder go when the job is done. What was made waits in the slot.</summary>
		public void Tick(LogicLevel level)
		{
			if (m_timer != null && HasWorkerAllocated())
			{
				LogicGamePlayUtil.ApplyClockTowerBoostToTimer(m_timer, level, GetVillageType());
				LogicGamePlayUtil.ApplyBuilderBoostToTimer(m_timer, level, GetVillageType());
				LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(m_timer, level, m_data.GetGlobalID(), 0, m_slot);

				if (m_timer.GetRemainingSeconds(level.GetLogicTime()) <= 0)
				{
					level.GetWorkerManagerById(m_workerTarget.GetVillageType()).DeallocateWorker(m_workerTarget);
					level.GetGameObjectManager().GetForge()?.GetListener()?.RefreshState();
				}
			}
		}

		public void FastForwardTime(int secs, LogicLevel level)
		{
			if (m_timer != null)
			{
				StartTimer(LogicMath.Max(0, GetTimeRemaining(level) - secs), level);

				if (HasWorkerAllocated())
				{
					LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(m_timer, secs, level, GetVillageType());
					LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(m_timer, secs, level, GetVillageType());
					LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(m_timer, secs, level, m_data.GetGlobalID(), 0, m_slot);
				}
			}
		}

		public bool HasWorkerAllocated()
		{
			return m_workerTarget != null && (m_workerTarget.GetWorkerId() != 0 || m_workerTarget.IsTempWorker());
		}
	}
}