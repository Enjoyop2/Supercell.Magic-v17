using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicForge: the slots that turn resources into capital gold.</summary>
	public class LogicForge
	{
		public const int SLOT_COUNT = 6;
		public const int BATTLE_PASS_SLOT = 5;

		private readonly LogicLevel m_level;
		private readonly LogicForgeJob[] m_jobs;

		public LogicForge(LogicLevel level)
		{
			m_level = level;
			m_jobs = new LogicForgeJob[LogicForge.SLOT_COUNT];

			for (int i = 0; i < LogicForge.SLOT_COUNT; i++)
			{
				m_jobs[i] = new LogicForgeJob(i);
			}
		}

		public void Load(LogicJSONObject root)
		{
			LogicJSONArray jobArray = root.GetJSONArray("forge");

			for (int i = 0; jobArray != null && i < LogicMath.Min(jobArray.Size(), m_jobs.Length); i++)
			{
				m_jobs[i].Load(jobArray.GetJSONArray(i), m_level);
			}

			if (!m_jobs[0].HasTimer())
			{
				LogicDataTable table = LogicDataTables.GetTable(LogicDataType.FORGE);

				for (int i = 0; i < table.GetItemCount(); i++)
				{
					LogicForgeData data = (LogicForgeData)table.GetItemAt(i);

					if (data.IsFreeCraft())
					{
						m_jobs[0].SetData(data);
						m_jobs[0].SetTier(LogicMath.Max(data.GetTier(m_level), 0));
						m_jobs[0].StartTimer(0, m_level);
						break;
					}
				}
			}
		}

		public void Save(LogicJSONObject root)
		{
			LogicJSONArray jobArray = new LogicJSONArray(m_jobs.Length);

			for (int i = 0; i < m_jobs.Length; i++)
			{
				jobArray.Add(m_jobs[i].Save(m_level));
			}

			root.Put("forge", jobArray);
		}

		public void Tick()
		{
			for (int i = 0; i < m_jobs.Length; i++)
			{
				m_jobs[i].Tick(m_level);
			}
		}

		public void FastForwardTime(int secs)
		{
			for (int i = 0; i < m_jobs.Length; i++)
			{
				m_jobs[i].FastForwardTime(secs, m_level);
			}
		}

		/// <summary>The forge opens with the mission that brings the player to the clan capital.</summary>
		public bool IsUnlocked()
		{
			return m_level.GetHomeOwnerAvatar().IsMissionCompleted(LogicDataTables.GetCapitalIntroMissionData());
		}

		public int GetRequiredTownHallLevelForSlot(int slot)
		{
			return LogicDataTables.GetGlobals().GetForgeSlotsRequiredTownHall()[slot];
		}

		public bool IsSlotUnlocked(int slot)
		{
			return IsUnlocked() && GetRequiredTownHallLevelForSlot(slot) <= m_level.GetTownHallLevel(0);
		}

		/// <summary>The slot whose builder works at this object, or -1.</summary>
		public int GetSlot(LogicGameObject workerTarget)
		{
			for (int i = 0; workerTarget != null && i < m_jobs.Length; i++)
			{
				if (m_jobs[i].GetWorkerTarget() == workerTarget)
				{
					return i;
				}
			}

			return -1;
		}

		public LogicForgeData GetData(int slot)
		{
			return m_jobs[slot].GetData();
		}

		public int GetTier(int slot)
		{
			return m_jobs[slot].GetTier();
		}

		public int GetCraftedResourceAmount(int slot)
		{
			LogicForgeData data = m_jobs[slot].GetData();
			return data != null ? data.GetCraftedResourceCount(m_jobs[slot].GetTier()) : -1;
		}

		public LogicTimer GetCraftTimer(int slot)
		{
			return m_jobs[slot].GetTimer();
		}

		public int GetCraftTimeRemaining(int slot)
		{
			return m_jobs[slot].GetTimeRemaining(m_level);
		}

		public int GetCraftTimeRemaining(LogicGameObject workerTarget)
		{
			int slot = GetSlot(workerTarget);
			return slot != -1 ? GetCraftTimeRemaining(slot) : 0;
		}

		public bool IsVacant(int slot)
		{
			return !m_jobs[slot].HasTimer();
		}

		public int GetAllocatedWorkerCount()
		{
			int count = 0;

			for (int i = 0; i < m_jobs.Length; i++)
			{
				if (m_jobs[i].HasWorkerAllocated())
				{
					count += 1;
				}
			}

			return count;
		}

		public bool HasEnoughResourceStorage(int slot)
		{
			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();
			LogicForgeData data = m_jobs[slot].GetData();

			return homeOwnerAvatar != null && data != null &&
				   homeOwnerAvatar.GetUnusedResourceCap(data.GetCraftResource()) >= GetCraftedResourceAmount(slot);
		}

		/// <summary>The first slot makes only the free craft, the others make only what costs something.</summary>
		public bool CanStartCrafting(int slot, LogicForgeData data)
		{
			return IsSlotUnlocked(slot) && IsVacant(slot) && slot != 0 != data.IsFreeCraft() && data.GetTier(m_level) >= 0;
		}

		public void StartCrafting(int slot, LogicForgeData data)
		{
			LogicForgeJob job = m_jobs[slot];
			int tier = data.GetTier(m_level);

			job.SetData(data);
			job.SetTier(tier);
			job.StartTimer(data.GetCraftingTime(tier, m_level), m_level);

			if (!data.IsFreeCraft())
			{
				LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
				int cost = data.GetCost(tier, m_level);

				if (slot == LogicForge.BATTLE_PASS_SLOT && playerAvatar.GetVariableByName("PassPerkAutoForge") >= 1)
				{
					cost -= cost * LogicDataTables.GetGlobals().GetBattlePassAutoForgeSlotDiscountPercentage() / 100;
				}

				playerAvatar.CommodityCountChangeHelper(0, data.GetCostResource(), -cost);

				if (slot != LogicForge.BATTLE_PASS_SLOT)
				{
					m_level.GetWorkerManagerById(job.GetVillageType()).AllocateWorker(job.CreateWorkerTarget(m_level));
				}

				RefreshForgeObject();
			}
		}

		public bool CanCollect(int slot)
		{
			LogicForgeJob job = m_jobs[slot];

			if (!job.CanCollect(m_level) || !IsSlotUnlocked(slot))
			{
				return false;
			}

			LogicForgeData data = job.GetData();

			return data != null && (!data.IsFreeCraft() || data.GetTownHallLevel(0) <= m_level.GetTownHallLevel(data.GetVillageType()));
		}

		public bool CanCollectAny()
		{
			for (int i = 0; i < m_jobs.Length; i++)
			{
				if (CanCollect(i))
				{
					return true;
				}
			}

			return false;
		}

		public int GetSmallestCollectAmount()
		{
			int smallestAmount = 9999999;

			for (int i = 0; i < m_jobs.Length; i++)
			{
				if (CanCollect(i))
				{
					LogicForgeData data = m_jobs[i].GetData();
					int tier = data.IsFreeCraft() ? data.GetTier(m_level) : m_jobs[i].GetTier();

					smallestAmount = LogicMath.Min(smallestAmount, data.GetCraftedResourceCount(tier));
				}
			}

			return smallestAmount == 9999999 ? 0 : smallestAmount;
		}

		/// <summary>Takes what a slot made. It stays there when the storage has no room for all of it. The free craft starts again at once.</summary>
		public int Collect(int slot, bool callListener)
		{
			LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar)m_level.GetHomeOwnerAvatar();
			LogicForgeJob job = m_jobs[slot];
			LogicForgeData data = job.GetData();

			if (homeOwnerAvatar == null || data == null)
			{
				return 0;
			}

			LogicResourceData craftResource = data.GetCraftResource();
			int count = data.GetCraftedResourceCount(job.GetTier());

			if (homeOwnerAvatar.GetUnusedResourceCap(craftResource) < count)
			{
				return 0;
			}

			m_level.GetActionsTracker().CollectedResource(craftResource, count);

			if (craftResource == LogicDataTables.GetCapitalResourceData())
			{
				homeOwnerAvatar.AddCapitalResource(count);
			}
			else
			{
				homeOwnerAvatar.CommodityCountChangeHelper(0, craftResource, count);
			}

			job.RemoveTimer();

			if (data.IsFreeCraft())
			{
				StartCrafting(0, data);
			}

			m_level.GetGameObjectManager().GetForge()?.GetListener()?.ResourcesCollected(craftResource, count, false);
			return count;
		}

		public int CollectAll(bool callListener)
		{
			int total = 0;

			for (int i = 0; i < m_jobs.Length; i++)
			{
				if (CanCollect(i))
				{
					int count = Collect(i, callListener);

					total += count;
					callListener &= count > 0;
				}
			}

			return total;
		}

		public int GetSpeedUpCost(int slot, int speedUpType)
		{
			if (speedUpType != 0)
			{
				Debugger.Error("Unknown resource type");
				return -1;
			}

			return LogicGamePlayUtil.GetSpeedUpCost(GetCraftTimeRemaining(slot), 0, m_jobs[slot].GetVillageType());
		}

		/// <summary>Pays diamonds to finish a job and collects it.</summary>
		public bool SpeedUpForge(int slot, int speedUpType)
		{
			LogicForgeJob job = m_jobs[slot];

			if (job.GetTimeRemaining(m_level) < 1 || job.GetData().IsFreeCraft())
			{
				return false;
			}

			int speedUpCost = GetSpeedUpCost(slot, speedUpType);
			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();

			if (speedUpCost < 0 || !playerAvatar.HasEnoughDiamonds(speedUpCost, true, m_level))
			{
				return false;
			}

			playerAvatar.UseDiamonds(speedUpCost);
			playerAvatar.GetChangeListener().DiamondPurchaseMade(27, job.GetData().GetGlobalID(), job.GetTier(), speedUpCost, m_level.GetVillageType());
			job.StartTimer(0, m_level);

			if (slot != LogicForge.BATTLE_PASS_SLOT)
			{
				m_level.GetWorkerManagerById(job.GetWorkerTarget().GetVillageType()).DeallocateWorker(job.GetWorkerTarget());
			}

			RefreshForgeObject();
			Collect(slot, true);
			return true;
		}

		/// <summary>Stops a job. What it cost is lost.</summary>
		public bool CancelForge(int slot)
		{
			LogicForgeJob job = m_jobs[slot];

			if (job.GetTimeRemaining(m_level) < 1 || job.GetData().IsFreeCraft())
			{
				return false;
			}

			job.RemoveTimer();

			if (slot != LogicForge.BATTLE_PASS_SLOT)
			{
				m_level.GetWorkerManagerById(job.GetWorkerTarget().GetVillageType()).DeallocateWorker(job.GetWorkerTarget());
			}

			RefreshForgeObject();
			return true;
		}

		private void RefreshForgeObject()
		{
			m_level.GetGameObjectManager().GetForge()?.GetListener()?.RefreshState();
		}
	}
}