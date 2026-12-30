using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicAlchemistApprentice: the apprentice who turns one resource into others.</summary>
	public class LogicAlchemistApprentice : LogicVillagerApprentice
	{
		private LogicResourceData m_source;
		private LogicResourceData m_target;
		private int m_amountSelected = 50;

		public LogicAlchemistApprentice(LogicVillagerApprenticeData data) : base(data)
		{
			m_source = data.GetSourceResources()[0];
		}

		public override void Load(LogicJSONObject jsonObject, LogicLevel level)
		{
			base.Load(jsonObject, level);

			// The home keeps only what the alchemist takes, under the name of the target.
			m_source = (LogicResourceData)LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "targetId", -1), LogicDataType.RESOURCE) ?? m_data.GetSourceResources()[0];
			m_amountSelected = LogicJSONHelper.GetInt(jsonObject, "amountSelected", 0);
		}

		public override void Save(LogicJSONObject jsonObject, LogicLevel level)
		{
			base.Save(jsonObject, level);

			jsonObject.Put("targetId", new LogicJSONNumber(m_source.GetGlobalID()));
			jsonObject.Put("amountSelected", new LogicJSONNumber(m_amountSelected));
		}

		public LogicResourceData GetSourceResource()
		{
			return m_source;
		}

		public void SetSourceResource(LogicResourceData data)
		{
			m_source = data;
		}

		public LogicResourceData GetTargetResource()
		{
			return m_target;
		}

		public void SetTargetResource(LogicResourceData data)
		{
			m_target = data;
		}

		/// <summary>How many percent of the largest trade the player wants.</summary>
		public int GetAmountSelected()
		{
			return m_amountSelected;
		}

		public void SetAmountSelected(int amount)
		{
			m_amountSelected = amount;
		}

		public void StartJob(int secs, LogicLevel level)
		{
			StartJobTimer(secs, level);
			m_state = LogicVillagerApprentice.STATE_WORKING;
		}

		public void FinishJob(LogicLevel level)
		{
			m_jobTimer = null;

			if (m_state == LogicVillagerApprentice.STATE_WORKING)
			{
				m_state = level.GetVillagerApprenticeManager().IsOnCooldown() ? LogicVillagerApprentice.STATE_COOLDOWN : LogicVillagerApprentice.STATE_READY;
			}
		}

		public override void Tick(LogicLevel level)
		{
			if (m_jobTimer != null && GetJobTimeRemaining(level) <= 0)
			{
				FinishJob(level);
			}
		}

		public override void FastForwardTime(int secs, LogicLevel level)
		{
			if (m_jobTimer != null)
			{
				int remainingSeconds = GetJobTimeRemaining(level);

				StartJobTimer(LogicMath.Max(0, remainingSeconds - secs), level);

				if (remainingSeconds >= 1 && remainingSeconds <= secs)
				{
					FinishJob(level);
				}
			}
		}
	}
}