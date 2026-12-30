using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicReengagementRewardTier: the reward for some points, one for each range of town hall levels.</summary>
	public class LogicReengagementRewardTier
	{
		private int i_points;
		private readonly LogicArrayList<LogicReengagementRewardType> m_rewards = new LogicArrayList<LogicReengagementRewardType>();

		public void Load(LogicJSONObject jsonObject)
		{
			i_points = LogicJSONHelper.GetInt(jsonObject, "points", 0);
			m_rewards.Clear();

			LogicJSONArray rewardArray = jsonObject.GetJSONArray("rewards");

			for (int i = 0; rewardArray != null && i < rewardArray.Size(); i++)
			{
				LogicReengagementRewardType reward = new LogicReengagementRewardType();
				reward.Load(rewardArray.GetJSONObject(i));
				m_rewards.Add(reward);
			}
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("points", new LogicJSONNumber(i_points));

			if (m_rewards.Size() > 0)
			{
				LogicJSONArray rewardArray = new LogicJSONArray(m_rewards.Size());

				for (int i = 0; i < m_rewards.Size(); i++)
				{
					rewardArray.Add(m_rewards[i].Save());
				}

				jsonObject.Put("rewards", rewardArray);
			}

			return jsonObject;
		}

		/// <summary>The last reward that the town hall reaches. The first one also counts below its own level.</summary>
		public LogicReengagementRewardType GetRewardForTownHall(int townHallLevel)
		{
			LogicReengagementRewardType rewardForTownHall = null;

			for (int i = 0; i < m_rewards.Size(); i++)
			{
				if (i > 0 && m_rewards[i].GetMinTownHall() - 1 > townHallLevel)
				{
					break;
				}

				rewardForTownHall = m_rewards[i];
			}

			return rewardForTownHall;
		}

		public int GetPoints()
		{
			return i_points;
		}

		public int GetRewardCount()
		{
			return m_rewards.Size();
		}

		public LogicReengagementRewardType GetReward(int index)
		{
			return m_rewards[index];
		}
	}
}