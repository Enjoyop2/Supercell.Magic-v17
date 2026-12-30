using System.Collections.Generic;

using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicBuilderApprentice: the apprentice who speeds up one job of the builders.</summary>
	public class LogicBuilderApprentice : LogicVillagerApprentice
	{
		private const int FORGE_SLOT_FACTOR = 10000;

		private int m_targetId;
		private int m_recurrentTargetId;
		private int m_forgeSlot;
		private int m_recurrentForgeSlot;
		private int m_totalSavedTime;

		// For each target: when a job began, when it would have ended without the help, and so on.
		private readonly Dictionary<int, LogicArrayList<int>> m_jobTimestamps = new Dictionary<int, LogicArrayList<int>>();

		public LogicBuilderApprentice(LogicVillagerApprenticeData data) : base(data)
		{
			m_forgeSlot = -1;
			m_recurrentForgeSlot = -1;
		}

		public override void Load(LogicJSONObject jsonObject, LogicLevel level)
		{
			base.Load(jsonObject, level);

			if (m_state != LogicVillagerApprentice.STATE_LOCKED)
			{
				m_targetId = LogicJSONHelper.GetInt(jsonObject, "targetId", 0);
				m_recurrentTargetId = LogicJSONHelper.GetInt(jsonObject, "recurrentTargetId", 0);
				m_forgeSlot = LogicJSONHelper.GetInt(jsonObject, "forgeSlot", -1);
				m_recurrentForgeSlot = LogicJSONHelper.GetInt(jsonObject, "recurrentForgeSlot", -1);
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
			jsonObject.Put("forgeSlot", new LogicJSONNumber(m_forgeSlot));
			jsonObject.Put("recurrentForgeSlot", new LogicJSONNumber(m_recurrentForgeSlot));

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
			if (m_targetId != 0 && LogicGamePlayUtil.GetWorkTimeRemaining(level, m_targetId, m_forgeSlot) == 0)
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
				m_recurrentForgeSlot = -1;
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
						RemoveJob(level, LogicGamePlayUtil.GetWorkTimeRemaining(level, m_targetId, m_forgeSlot) == 0);
					}
				}
			}
		}

		public void StartJob(LogicLevel level, int secs, int targetId, int forgeSlot)
		{
			m_forgeSlot = forgeSlot;
			m_recurrentForgeSlot = forgeSlot;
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

			m_forgeSlot = -1;
		}

		public override void ProcessRecurrence(LogicLevel level)
		{
			if (!IsRecurrentUsage() || m_recurrentTargetId == 0 ||
				LogicGamePlayUtil.GetWorkTimeRemaining(level, m_recurrentTargetId, m_recurrentForgeSlot) < 1)
			{
				SetRecurrentUsage(false);
				return;
			}

			StartJob(level, m_data.GetBoostTimeSeconds(m_level), m_recurrentTargetId, m_recurrentForgeSlot);
			level.GetVillagerApprenticeManager().StartCooldown(LogicDataTables.GetGlobals().GetVillagersCooldownTime());
		}

		public override void ProcessRecurrenceFastForward(LogicLevel level, int secs)
		{
			if (m_state == LogicVillagerApprentice.STATE_WORKING)
			{
				LogicArrayList<LogicGameObject> workerTargets = level.GetWorkerManagerById(0).GetWorkerTargets();

				for (int i = 0; i < workerTargets.Size(); i++)
				{
					LogicGameObject workerTarget = workerTargets[i];

					if (workerTarget == null || workerTarget is LogicBuilding building && building.IsGearing())
					{
						continue;
					}

					if (IsAllocatedJob(workerTarget, level))
					{
						LogicTimer timer = GetUpgradeTimerForTarget(workerTarget, level);
						int remainingSeconds = GetJobTimeRemaining(level);

						if (timer != null && remainingSeconds >= 1)
						{
							timer.AddSpecialFastForwardedSeconds(GetBoostMultiplier() * LogicMath.Min(secs, remainingSeconds));
						}

						break;
					}
				}
			}
		}

		public int GetBoostMultiplier()
		{
			return m_level >= 0 ? m_data.GetBoostMultiplier(m_level) : 0;
		}

		/// <summary>Says whether the running job helps with this work. Without a slot of the forge any slot will do.</summary>
		public bool IsAllocatedJob(int targetId, int forgeSlot)
		{
			return m_targetId == targetId && (forgeSlot == -1 || m_forgeSlot == forgeSlot);
		}

		/// <summary>A builder in the forge or in the hall of the heroes stands at an object that says nothing about the work, so ask for it.</summary>
		public bool IsAllocatedJob(LogicGameObject gameObject, LogicLevel level)
		{
			int targetId = gameObject.GetGlobalID();
			int forgeSlot = -1;

			if (gameObject.GetGameObjectType() == LogicGameObjectType.VILLAGE_OBJECT)
			{
				LogicVillageObjectData data = ((LogicVillageObject)gameObject).GetVillageObjectData();
				LogicData workData = null;

				if (data.IsForge())
				{
					forgeSlot = level.GetForge().GetSlot(gameObject);
					workData = level.GetForge().GetData(forgeSlot);
				}
				else if (data.IsHeroTavern())
				{
					workData = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent().GetHeroFromWorkerTarget(gameObject);
				}
				else if (data.IsSeasonalDefenseUpgradeObject())
				{
					workData = level.GetGameObjectManager().GetSeasonalDefenseBuilding()?.GetSeasonalDefenseComponent().GetLogicModule(gameObject)?.GetData();
				}

				if (workData != null)
				{
					targetId = workData.GetGlobalID();
				}
			}

			return IsAllocatedJob(targetId, forgeSlot);
		}

		private LogicTimer GetUpgradeTimerForTarget(LogicGameObject gameObject, LogicLevel level)
		{
			switch (gameObject.GetGameObjectType())
			{
				case LogicGameObjectType.VILLAGE_OBJECT:
					LogicVillageObjectData data = ((LogicVillageObject)gameObject).GetVillageObjectData();

					if (data.IsForge())
					{
						return level.GetForge().GetCraftTimer(level.GetForge().GetSlot(gameObject));
					}

					if (data.IsHeroTavern())
					{
						LogicHeroTavernComponent heroTavernComponent = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();
						return heroTavernComponent?.GetTimerForHero(heroTavernComponent.GetHeroFromWorkerTarget(gameObject));
					}

					if (data.IsSeasonalDefenseUpgradeObject())
					{
						return level.GetGameObjectManager().GetSeasonalDefenseBuilding()?.GetSeasonalDefenseComponent().GetLogicModule(gameObject)?.GetUpgradeTimer();
					}

					return null;
				case LogicGameObjectType.BUILDING:
					return ((LogicBuilding)gameObject).GetConstructionTimer() ?? gameObject.GetWeaponComponent()?.GetUpgradeTimer();
				case LogicGameObjectType.TRAP:
					return ((LogicTrap)gameObject).GetConstructionTimer();
				default:
					return null;
			}
		}

		/// <summary>Closes the books of all work that ended while the apprentice was not there.</summary>
		protected override void RefreshPreviousJobs(LogicLevel level)
		{
			if (m_jobTimestamps.Count == 0 || m_state == LogicVillagerApprentice.STATE_LOCKED)
			{
				return;
			}

			if (IsRecurrentUsage() && LogicGamePlayUtil.GetWorkTimeRemaining(level, m_recurrentTargetId, m_recurrentForgeSlot) == 0)
			{
				m_recurrentTargetId = 0;
				m_recurrentForgeSlot = -1;
				SetRecurrentUsage(false);
			}

			int[] jobKeys = new int[m_jobTimestamps.Count];
			m_jobTimestamps.Keys.CopyTo(jobKeys, 0);

			for (int i = 0; i < jobKeys.Length; i++)
			{
				m_forgeSlot = m_recurrentForgeSlot;

				int targetId = m_forgeSlot != -1 ? jobKeys[i] - LogicBuilderApprentice.FORGE_SLOT_FACTOR * m_forgeSlot : jobKeys[i];

				if (LogicGamePlayUtil.GetWorkTimeRemaining(level, targetId, m_forgeSlot) == 0)
				{
					RemoveJobTimestamp(targetId, level.GetGameMode().GetCurrentTime());
				}
			}
		}

		private int GetJobKey(int targetId)
		{
			return m_forgeSlot >= 0 ? targetId + LogicBuilderApprentice.FORGE_SLOT_FACTOR * m_forgeSlot : targetId;
		}

		private int GetLastTimestamp()
		{
			return m_jobTimestamps.TryGetValue(GetJobKey(m_targetId), out LogicArrayList<int> timestamps) ? timestamps[timestamps.Size() - 1] : 0;
		}

		private void UpdateJobTimestamp(int timestamp)
		{
			if (!m_jobTimestamps.TryGetValue(GetJobKey(m_targetId), out LogicArrayList<int> timestamps))
			{
				timestamps = new LogicArrayList<int>();
				m_jobTimestamps.Add(GetJobKey(m_targetId), timestamps);
			}

			timestamps.Add(timestamp);
		}

		/// <summary>The work is done: adds what the apprentice saved on it to the total and forgets it.</summary>
		private void RemoveJobTimestamp(int targetId, int currentTime)
		{
			if (m_jobTimestamps.TryGetValue(GetJobKey(targetId), out LogicArrayList<int> timestamps))
			{
				for (int i = 0; i + 1 < timestamps.Size(); i += 2)
				{
					m_totalSavedTime += timestamps[i + 1] - timestamps[i];
				}

				if (timestamps.Size() % 2 == 1)
				{
					m_totalSavedTime += m_data.GetBoostMultiplier(m_level) * (currentTime - timestamps[timestamps.Size() - 1]);
				}

				m_jobTimestamps.Remove(GetJobKey(targetId));
			}
		}

		/// <summary>Moves the beginning of the job that still runs.</summary>
		private void UpdateLastJobTimestamp(int timestamp)
		{
			if (m_jobTimestamps.TryGetValue(GetJobKey(m_targetId), out LogicArrayList<int> timestamps) && timestamps.Size() % 2 == 1)
			{
				timestamps[timestamps.Size() - 1] = timestamp;
			}
		}
	}
}