using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicEventRewardTrack: the tiers of one track of an event and the claimed ones.</summary>
	public class LogicEventRewardTrack
	{
		private int m_endTime = -1;
		private int m_diamondSource = -1;
		private int m_rewardBoxSource = -1;
		private int m_boosterSource = -1;

		private readonly LogicArrayList<LogicEventRewardTrackTier> m_tiers = new LogicArrayList<LogicEventRewardTrackTier>();
		private readonly LogicArrayList<int> m_claimed = new LogicArrayList<int>();

		public LogicEventRewardTrack()
		{
			// LogicEventRewardTrack.
		}

		public LogicEventRewardTrack(LogicEventRewardTrackConfig config, int endTime, int diamondSource, int rewardBoxSource, int boosterSource, int townHallLevel,
									 int village2TownHallLevel)
		{
			ConfigureRewards(config, townHallLevel, village2TownHallLevel);

			m_endTime = endTime;
			m_diamondSource = diamondSource;
			m_rewardBoxSource = rewardBoxSource;
			m_boosterSource = boosterSource;
		}

		public void ConfigureRewards(LogicEventRewardTrackConfig config, int townHallLevel, int village2TownHallLevel)
		{
			m_tiers.Clear();

			for (int i = 0; i < config.GetTiers().Size(); i++)
			{
				LogicEventRewardTrackTier tier = config.GetTiers()[i];
				LogicDataSlot reward = tier?.GetReward();

				if (reward?.GetData() != null)
				{
					int scaleFactor = config.IsScaleByTH()
						? LogicEventRewardTrackUtil.GetRewardScaleFactor(reward.GetData(), townHallLevel, village2TownHallLevel)
						: 100;

					m_tiers.Add(new LogicEventRewardTrackTier(tier.GetProgress(), reward.GetData(), reward.GetCount() * scaleFactor / 100));
				}
			}
		}

		public int GetEndTime()
		{
			return m_endTime;
		}

		public void SetEndTime(int value)
		{
			m_endTime = value;
		}

		public int GetDiamondSource()
		{
			return m_diamondSource;
		}

		public int GetRewardBoxSource()
		{
			return m_rewardBoxSource;
		}

		public int GetBoosterSource()
		{
			return m_boosterSource;
		}

		public LogicArrayList<LogicEventRewardTrackTier> GetTiers()
		{
			return m_tiers;
		}

		public bool IsTierUnlocked(int tierIndex, long progress)
		{
			return tierIndex >= 0 && tierIndex < m_tiers.Size() && m_tiers[tierIndex] != null && m_tiers[tierIndex].GetProgress() <= progress;
		}

		public LogicArrayList<int> GetClaimed()
		{
			return m_claimed;
		}

		public void SetRewardClaimed(int tierIndex, bool claimed)
		{
			int index = m_claimed.IndexOf(tierIndex);

			if (claimed && index == -1)
			{
				m_claimed.Add(tierIndex);
			}
			else if (!claimed && index != -1)
			{
				m_claimed.Remove(index);
			}
		}

		public LogicDataSlot GetRewardIfClaimable(int tierIndex, long progress)
		{
			return IsTierUnlocked(tierIndex, progress) && m_claimed.IndexOf(tierIndex) == -1 ? m_tiers[tierIndex].GetReward() : null;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_endTime = LogicJSONHelper.GetInt(jsonObject, "endTime", -1);
			m_diamondSource = LogicJSONHelper.GetInt(jsonObject, "diamondSource", -1);
			m_rewardBoxSource = LogicJSONHelper.GetInt(jsonObject, "rewardBoxSource", -1);
			m_boosterSource = LogicJSONHelper.GetInt(jsonObject, "boosterSource", -1);

			LogicEventRewardTrackTier.Load(jsonObject.GetJSONArray("tiers"), m_tiers);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("claimed"), m_claimed);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("endTime", new LogicJSONNumber(m_endTime));
			jsonObject.Put("diamondSource", new LogicJSONNumber(m_diamondSource));
			jsonObject.Put("rewardBoxSource", new LogicJSONNumber(m_rewardBoxSource));
			jsonObject.Put("boosterSource", new LogicJSONNumber(m_boosterSource));

			if (m_tiers.Size() > 0)
			{
				jsonObject.Put("tiers", LogicEventRewardTrackTier.Save(m_tiers));
			}

			jsonObject.Put("claimed", LogicJSONHelper.CreateJSONArray(m_claimed));
			return jsonObject;
		}
	}
}