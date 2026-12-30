using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicEventRewardTrackTier: the progress that a reward needs.</summary>
	public class LogicEventRewardTrackTier
	{
		private long m_progress;
		private LogicDataSlot m_reward;

		public LogicEventRewardTrackTier()
		{
			// LogicEventRewardTrackTier.
		}

		public LogicEventRewardTrackTier(long progress, LogicData data, int count)
		{
			m_progress = progress;
			m_reward = new LogicDataSlot(data, count);
		}

		public long GetProgress()
		{
			return m_progress;
		}

		public LogicDataSlot GetReward()
		{
			return m_reward;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_progress = LogicJSONHelper.GetLong(jsonObject, "progress", 0);

			LogicJSONObject rewardObject = jsonObject.GetJSONObject("reward");

			if (rewardObject != null)
			{
				m_reward = new LogicDataSlot(LogicDataTables.GetDataById(LogicJSONHelper.GetInt(rewardObject, "data", 0)),
												  LogicJSONHelper.GetInt(rewardObject, "count", 0));
			}
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			LogicJSONHelper.SetLong(jsonObject, "progress", m_progress);

			if (m_reward != null)
			{
				LogicJSONObject rewardObject = new LogicJSONObject();

				LogicJSONHelper.PutDataToObjectAsInt(rewardObject, "data", m_reward.GetData());
				rewardObject.Put("count", new LogicJSONNumber(m_reward.GetCount()));
				jsonObject.Put("reward", rewardObject);
			}

			return jsonObject;
		}

		/// <summary>A tier can be missing.</summary>
		public static void Load(LogicJSONArray tierArray, LogicArrayList<LogicEventRewardTrackTier> tiers)
		{
			tiers.Clear();

			for (int i = 0; tierArray != null && i < tierArray.Size(); i++)
			{
				LogicEventRewardTrackTier tier = null;

				if (tierArray.Get(i) is LogicJSONObject tierObject)
				{
					tier = new LogicEventRewardTrackTier();
					tier.Load(tierObject);
				}

				tiers.Add(tier);
			}
		}

		public static LogicJSONArray Save(LogicArrayList<LogicEventRewardTrackTier> tiers)
		{
			LogicJSONArray tierArray = new LogicJSONArray(tiers.Size());

			for (int i = 0; i < tiers.Size(); i++)
			{
				tierArray.Add(tiers[i] != null ? (LogicJSONNode)tiers[i].Save() : new LogicJSONNull());
			}

			return tierArray;
		}
	}
}