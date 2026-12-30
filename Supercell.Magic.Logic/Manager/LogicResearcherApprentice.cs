using System.Collections.Generic;

using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicResearcherApprentice: the apprentice who speeds up one upgrade of the Laboratory.</summary>
	public class LogicResearcherApprentice : LogicVillagerApprentice
	{
		private int m_targetId;
		private int m_recurrentTargetId;
		private int m_totalSavedTime;

		// For each target: when a job began, when it would have ended without the help, and so on.
		private readonly Dictionary<int, LogicArrayList<int>> m_jobTimestamps = new Dictionary<int, LogicArrayList<int>>();

		public LogicResearcherApprentice(LogicVillagerApprenticeData data) : base(data)
		{
			// LogicResearcherApprentice.
		}

		public override void Load(LogicJSONObject jsonObject, LogicLevel level)
		{
			base.Load(jsonObject, level);

			if (m_state != LogicVillagerApprentice.STATE_LOCKED)
			{
				m_targetId = LogicJSONHelper.GetInt(jsonObject, "targetId", 0);
				m_recurrentTargetId = LogicJSONHelper.GetInt(jsonObject, "recurrentTargetId", 0);
			}

			LogicJSONArray timestampArray = jsonObject.GetJSONArray("jobTimestamps");

			for (int i = 0; timestampArray != null && i < timestampArray.Size();)
			{
				int count = timestampArray.GetJSONNumber(i++).GetIntValue();
				int targetId = timestampArray.GetJSONNumber(i++).GetIntValue();
				LogicArrayList<int> timestamps = new LogicArrayList<int>(count);

				for (int j = 0; j < count; j++)
				{
					timestamps.Add(timestampArray.GetJSONNumber(i++).GetIntValue());
				}

				m_jobTimestamps[targetId] = timestamps;
			}

			m_totalSavedTime = LogicJSONHelper.GetInt(jsonObject, "m_totalSavedTime", 0);
		}

		public override void Save(LogicJSONObject jsonObject, LogicLevel level)
		{
			base.Save(jsonObject, level);

			jsonObject.Put("targetId", new LogicJSONNumber(m_targetId));
			jsonObject.Put("recurrentTargetId", new LogicJSONNumber(m_recurrentTargetId));

			if (m_jobTimestamps.Count > 0)
			{
				LogicJSONArray timestampArray = new LogicJSONArray();

				foreach (KeyValuePair<int, LogicArrayList<int>> job in m_jobTimestamps)
				{
					timestampArray.Add(new LogicJSONNumber(job.Value.Size()));
					timestampArray.Add(new LogicJSONNumber(job.Key));

					for (int i = 0; i < job.Value.Size(); i++)
					{
						timestampArray.Add(new LogicJSONNumber(job.Value[i]));
					}
				}

				jsonObject.Put("jobTimestamps", timestampArray);
			}

			jsonObject.Put("m_totalSavedTime", new LogicJSONNumber(m_totalSavedTime));
		}

		public override void Tick(LogicLevel level)
		{
			// The apprentice rests as soon as there is nothing left to help with.
			if (m_targetId != 0 && LogicGamePlayUtil.GetWorkTimeRemaining(level, m_targetId, -1) == 0)
			{
				RemoveJob(level, true);
			}

			if (m_jobTimer == null)
			{
				RefreshPreviousJobs(level);
			}
			else if (GetJobTimeRemaining(level) <= 0)
			{
				RemoveJob(level, false);
			}

			if (!IsRecurrentUsage())
			{
				m_recurrentTargetId = 0;
			}
		}

		public override void FastForwardTime(int secs, LogicLevel level)
		{
			if (m_jobTimer != null)
			{
				StartJobTimer(LogicMath.Max(0, GetJobTimeRemaining(level) - secs), level);

				if (m_targetId != 0)
				{
					int remainingSeconds = GetJobTimeRemaining(level);

					// The clock already shows the time after the jump, so the job began that much later too.
					UpdateLastJobTimestamp(level.GetGameMode().GetCurrentTime() + LogicMath.Max(0, remainingSeconds) - m_data.GetBoostTimeSeconds(m_level));

					if (remainingSeconds <= 0)
					{
						RemoveJob(level, LogicGamePlayUtil.GetWorkTimeRemaining(level, m_targetId, -1) == 0);
					}
				}
			}
		}

		public void StartJob(LogicLevel level, int secs, int targetId)
		{
			StartJobTimer(secs, level);
			m_targetId = targetId;
			m_recurrentTargetId = targetId;
			UpdateJobTimestamp(level.GetGameMode().GetCurrentTime());
			m_state = LogicVillagerApprentice.STATE_WORKING;
		}

		public void RemoveJob(LogicLevel level, bool targetDone)
		{
			m_jobTimer = null;

			if (m_state == LogicVillagerApprentice.STATE_WORKING)
			{
				m_state = level.GetVillagerApprenticeManager().IsOnCooldown() ? LogicVillagerApprentice.STATE_COOLDOWN : LogicVillagerApprentice.STATE_READY;
			}

			if (m_targetId != 0)
			{
				int currentTime = level.GetGameMode().GetCurrentTime();

				if (targetDone)
				{
					m_recurrentTargetId = 0;
					RemoveJobTimestamp(m_targetId, currentTime);
				}
				else
				{
					int lastTimestamp = GetLastTimestamp();
					UpdateJobTimestamp(lastTimestamp + m_data.GetBoostMultiplier(m_level) * (currentTime - lastTimestamp));
				}

				m_targetId = 0;
			}
		}

		public override void ProcessRecurrence(LogicLevel level)
		{
			if (!IsRecurrentUsage() || m_recurrentTargetId == 0 || LogicGamePlayUtil.GetWorkTimeRemaining(level, m_recurrentTargetId, -1) < 1)
			{
				SetRecurrentUsage(false);
				return;
			}

			StartJob(level, m_data.GetBoostTimeSeconds(m_level), m_recurrentTargetId);
			level.GetVillagerApprenticeManager().StartCooldown(LogicDataTables.GetGlobals().GetVillagersCooldownTime());
		}

		public override void ProcessRecurrenceFastForward(LogicLevel level, int secs)
		{
			LogicUnitUpgradeComponent unitUpgradeComponent = level.GetGameObjectManagerAt(0).GetLaboratory()?.GetUnitUpgradeComponent();

			if (m_state == LogicVillagerApprentice.STATE_WORKING && unitUpgradeComponent != null)
			{
				LogicUnitUpgradeSlot[] upgradeSlots = { unitUpgradeComponent.GetUpgradeSlot(), unitUpgradeComponent.GetTemporaryUpgradeSlot() };
				int boostedSeconds = GetBoostMultiplier() * LogicMath.Min(secs, GetJobTimeRemaining(level));

				for (int i = 0; i < upgradeSlots.Length; i++)
				{
					if (upgradeSlots[i]?.GetUnit() != null && upgradeSlots[i].GetUnit().GetGlobalID() == m_targetId)
					{
						upgradeSlots[i].GetTimer().AddSpecialFastForwardedSeconds(boostedSeconds);
					}
				}
			}
		}

		public int GetBoostMultiplier()
		{
			return m_level >= 0 ? m_data.GetBoostMultiplier(m_level) : 0;
		}

		public bool IsAllocatedJob(int targetId)
		{
			return m_targetId == targetId;
		}

		/// <summary>Closes the books of all upgrades that ended while the apprentice was not there.</summary>
		protected override void RefreshPreviousJobs(LogicLevel level)
		{
			int[] targetIds = new int[m_jobTimestamps.Count];
			m_jobTimestamps.Keys.CopyTo(targetIds, 0);

			for (int i = 0; i < targetIds.Length; i++)
			{
				if (LogicGamePlayUtil.GetWorkTimeRemaining(level, targetIds[i], -1) == 0)
				{
					RemoveJobTimestamp(targetIds[i], level.GetGameMode().GetCurrentTime());
				}
			}
		}

		private int GetLastTimestamp()
		{
			return m_jobTimestamps.TryGetValue(m_targetId, out LogicArrayList<int> timestamps) ? timestamps[timestamps.Size() - 1] : 0;
		}

		private void UpdateJobTimestamp(int timestamp)
		{
			if (!m_jobTimestamps.TryGetValue(m_targetId, out LogicArrayList<int> timestamps))
			{
				timestamps = new LogicArrayList<int>();
				m_jobTimestamps.Add(m_targetId, timestamps);
			}

			timestamps.Add(timestamp);
		}

		/// <summary>The work is done: adds what the apprentice saved on it to the total and forgets it.</summary>
		private void RemoveJobTimestamp(int targetId, int currentTime)
		{
			if (m_jobTimestamps.TryGetValue(targetId, out LogicArrayList<int> timestamps))
			{
				for (int i = 0; i + 1 < timestamps.Size(); i += 2)
				{
					m_totalSavedTime += timestamps[i + 1] - timestamps[i];
				}

				if (timestamps.Size() % 2 == 1)
				{
					m_totalSavedTime += m_data.GetBoostMultiplier(m_level) * (currentTime - timestamps[timestamps.Size() - 1]);
				}

				m_jobTimestamps.Remove(targetId);
			}
		}

		/// <summary>Moves the beginning of the job that still runs.</summary>
		private void UpdateLastJobTimestamp(int timestamp)
		{
			if (m_jobTimestamps.TryGetValue(m_targetId, out LogicArrayList<int> timestamps) && timestamps.Size() % 2 == 1)
			{
				timestamps[timestamps.Size() - 1] = timestamp;
			}
		}
	}
}