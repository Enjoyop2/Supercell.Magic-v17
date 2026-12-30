using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicVillagerApprenticeManager: the apprentices of a home. After a job they all rest together.</summary>
	public class LogicVillagerApprenticeManager
	{
		private readonly LogicLevel m_level;
		private readonly LogicArrayList<LogicVillagerApprentice> m_apprentices = new LogicArrayList<LogicVillagerApprentice>();

		private LogicTimer m_cooldownTimer;

		public LogicVillagerApprenticeManager(LogicLevel level)
		{
			m_level = level;

			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.VILLAGER_APPRENTICE);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicVillagerApprenticeData data = (LogicVillagerApprenticeData)table.GetItemAt(i);

				switch (data.GetApprenticeType())
				{
					case LogicVillagerApprenticeData.TYPE_BUILDER:
						m_apprentices.Add(new LogicBuilderApprentice(data));
						break;
					case LogicVillagerApprenticeData.TYPE_RESEARCHER:
						m_apprentices.Add(new LogicResearcherApprentice(data));
						break;
					case LogicVillagerApprenticeData.TYPE_ALCHEMIST:
						m_apprentices.Add(new LogicAlchemistApprentice(data));
						break;
				}
			}
		}

		// v17.360.13 LogicVillagerApprenticeManager::clearAllJobs (0x100BDD240).
		internal void ClearAllJobs()
		{
			for (int i = 0; i < m_apprentices.Size(); i++)
			{
				switch (m_apprentices[i])
				{
					case LogicBuilderApprentice builder:
						builder.RemoveJob(m_level, false);
						break;
					case LogicResearcherApprentice researcher:
						researcher.RemoveJob(m_level, false);
						break;
					case LogicAlchemistApprentice alchemist:
						alchemist.FinishJob(m_level);
						break;
				}
			}
		}

		// v17.360.13 LogicVillagerApprenticeManager::resetApprentices (0x100BDD2F8).
		internal void ResetApprentices()
		{
			for (int i = 0; i < m_apprentices.Size(); i++)
			{
				m_apprentices[i].SetState(LogicVillagerApprentice.STATE_LOCKED);
				m_apprentices[i].SetLevel(-1);
			}
		}

		public void Load(LogicJSONObject root)
		{
			LogicJSONObject jsonObject = root.GetJSONObject("villagerapprentice");

			if (jsonObject == null)
			{
				return;
			}

			// Older homes saved only once whether the player saw the first apprentice.
			bool builderSeen = LogicJSONHelper.GetBool(jsonObject, "seen");

			for (int i = 0; i < m_apprentices.Size(); i++)
			{
				LogicJSONObject apprenticeObject = jsonObject.GetJSONObject("apprentice" + i);

				if (apprenticeObject != null)
				{
					m_apprentices[i].Load(apprenticeObject, m_level);
				}

				if (builderSeen && m_apprentices[i].GetData().GetApprenticeType() == LogicVillagerApprenticeData.TYPE_BUILDER)
				{
					m_apprentices[i].SetSeen(true);
				}
			}

			int remainingSeconds = LogicMath.Min(LogicJSONHelper.GetInt(jsonObject, "timer", 0), LogicDataTables.GetGlobals().GetVillagersCooldownTime());

			if (remainingSeconds > 0)
			{
				m_cooldownTimer = new LogicTimer();
				m_cooldownTimer.StartTimer(remainingSeconds, m_level.GetLogicTime(), false, -1);
			}
		}

		public void Save(LogicJSONObject root)
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			for (int i = 0; i < m_apprentices.Size(); i++)
			{
				LogicJSONObject apprenticeObject = new LogicJSONObject();
				m_apprentices[i].Save(apprenticeObject, m_level);
				jsonObject.Put("apprentice" + i, apprenticeObject);
			}

			if (m_cooldownTimer != null)
			{
				jsonObject.Put("timer", new LogicJSONNumber(m_cooldownTimer.GetRemainingSeconds(m_level.GetLogicTime())));
			}

			root.Put("villagerapprentice", jsonObject);
		}

		public LogicVillagerApprentice GetApprentice(int type)
		{
			for (int i = 0; i < m_apprentices.Size(); i++)
			{
				if (m_apprentices[i].GetData().GetApprenticeType() == type)
				{
					return m_apprentices[i];
				}
			}

			return null;
		}

		public bool IsOnCooldown()
		{
			return m_cooldownTimer != null && m_cooldownTimer.GetRemainingSeconds(m_level.GetLogicTime()) > 0;
		}

		/// <summary>Lets the apprentices rest. A rest that already runs is not made longer.</summary>
		public void StartCooldown(int secs)
		{
			if (m_cooldownTimer == null)
			{
				m_cooldownTimer = new LogicTimer();
			}

			if (m_cooldownTimer.GetRemainingSeconds(m_level.GetLogicTime()) == 0)
			{
				m_cooldownTimer.StartTimer(secs, m_level.GetLogicTime(), false, -1);
			}
		}

		public int GetCooldownRemaining()
		{
			return m_cooldownTimer != null ? m_cooldownTimer.GetRemainingSeconds(m_level.GetLogicTime()) : 0;
		}

		/// <summary>Everybody has seen an apprentice that the home already has.</summary>
		public bool GetHasSeenVillagerApprentice(int type)
		{
			LogicVillagerApprentice apprentice = GetApprentice(type);
			return apprentice != null && (apprentice.IsSeen() || apprentice.GetLevel() >= 0);
		}

		public void SetHasSeenVillagerApprentice(int type, bool seen)
		{
			GetApprentice(type)?.SetSeen(seen);
		}

		public void Tick()
		{
			bool resting = IsOnCooldown();

			if (!resting)
			{
				m_cooldownTimer = null;
			}

			for (int i = 0; i < m_apprentices.Size(); i++)
			{
				LogicVillagerApprentice apprentice = m_apprentices[i];

				if (!resting && apprentice.GetState() == LogicVillagerApprentice.STATE_COOLDOWN)
				{
					apprentice.SetState(LogicVillagerApprentice.STATE_READY);
					apprentice.ProcessRecurrence(m_level);
				}

				apprentice.Tick(m_level);
			}
		}

		/// <summary>Runs the time until the apprentices are rested, then the jobs that they begin again by themselves, and so on.</summary>
		public void FastForwardTime(int secs)
		{
			for (int i = 0; i < 20 && secs >= 1; i++)
			{
				int cooldownSecs = 0;
				int jobSecs = 0;
				bool cooldownEnded = false;

				if (m_cooldownTimer != null)
				{
					int remainingSeconds = GetCooldownRemaining();

					cooldownSecs = LogicMath.Min(remainingSeconds, secs);
					m_cooldownTimer.StartTimer(LogicMath.Max(0, remainingSeconds - secs), m_level.GetLogicTime(), false, -1);
					secs -= cooldownSecs;

					if (!IsOnCooldown())
					{
						m_cooldownTimer = null;
						cooldownEnded = true;
					}
				}

				for (int j = 0; j < m_apprentices.Size(); j++)
				{
					LogicVillagerApprentice apprentice = m_apprentices[j];
					bool rested = false;

					if (cooldownSecs >= 1)
					{
						apprentice.FastForwardTime(cooldownSecs, m_level);
					}

					if (cooldownEnded && (apprentice.GetState() == LogicVillagerApprentice.STATE_COOLDOWN || apprentice.GetState() == LogicVillagerApprentice.STATE_READY))
					{
						apprentice.SetState(LogicVillagerApprentice.STATE_READY);
						apprentice.ProcessRecurrence(m_level);
						rested = true;
					}

					int remainingSeconds = LogicMath.Min(apprentice.GetJobTimeRemaining(m_level), secs);

					if (remainingSeconds >= 1)
					{
						if (rested && apprentice.IsRecurrentUsage())
						{
							apprentice.ProcessRecurrenceFastForward(m_level, remainingSeconds);
						}

						apprentice.FastForwardTime(remainingSeconds, m_level);
						jobSecs = LogicMath.Max(jobSecs, remainingSeconds);
					}
				}

				secs -= jobSecs;

				if (jobSecs == 0 && cooldownSecs == 0)
				{
					return;
				}
			}
		}
	}
}