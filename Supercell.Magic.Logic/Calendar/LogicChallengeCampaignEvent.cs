using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicChallengeCampaignEvent: a campaign of maps that open day by day, with rewards for their stars.</summary>
	public class LogicChallengeCampaignEvent : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 38;

		private bool m_availableInVillage;
		private bool m_availableInBuilderBase;
		private int m_minTownHallLevel;

		private LogicCalendarInlineFile m_tutorialCsv;

		private readonly LogicArrayList<LogicCampaignChallengeData> m_levels = new LogicArrayList<LogicCampaignChallengeData>();
		private readonly LogicArrayList<int> m_levelUnlockTimes = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_rewardStars = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicData> m_rewardTypes = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<int> m_rewardQuantities = new LogicArrayList<int>();

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_availableInVillage = LogicJSONHelper.GetBool(jsonObject, "availableInVillage");
			m_availableInBuilderBase = LogicJSONHelper.GetBool(jsonObject, "availableInBuilderBase");

			LogicJSONArray levelArray = jsonObject.GetJSONArray("levels");

			for (int i = 0; levelArray != null && i < levelArray.Size(); i++)
			{
				LogicJSONObject levelObject = levelArray.GetJSONObject(i);

				m_levels.Add(new LogicCampaignChallengeData(levelObject, i, GetId()));
				m_levelUnlockTimes.Add(LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(levelObject, "availableFrom"), false));
			}

			LogicJSONArray rewardArray = jsonObject.GetJSONArray("rewards");

			for (int i = 0; rewardArray != null && i < rewardArray.Size(); i++)
			{
				LogicJSONObject rewardObject = rewardArray.GetJSONObject(i);

				m_rewardStars.Add(LogicJSONHelper.GetInt(rewardObject, "stars"));
				m_rewardTypes.Add(LogicJSONHelper.GetLogicData(rewardObject, "type"));
				m_rewardQuantities.Add(LogicJSONHelper.GetInt(rewardObject, "quantity"));
			}

			LogicJSONObject tutorialObject = jsonObject.GetJSONObject("tutorialCsv");

			if (tutorialObject != null)
			{
				m_tutorialCsv = new LogicCalendarInlineFile(tutorialObject);
			}

			m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("availableInVillage", new LogicJSONBoolean(m_availableInVillage));
			jsonObject.Put("availableInBuilderBase", new LogicJSONBoolean(m_availableInBuilderBase));

			LogicJSONArray levelArray = new LogicJSONArray(m_levels.Size());

			for (int i = 0; i < m_levels.Size(); i++)
			{
				LogicJSONObject levelObject = m_levels[i].Save();

				levelObject.Put("availableFrom", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(m_levelUnlockTimes[i])));
				levelArray.Add(levelObject);
			}

			jsonObject.Put("levels", levelArray);

			LogicJSONArray rewardArray = new LogicJSONArray(m_rewardTypes.Size());

			for (int i = 0; i < m_rewardTypes.Size(); i++)
			{
				LogicJSONObject rewardObject = new LogicJSONObject();

				rewardObject.Put("stars", new LogicJSONNumber(m_rewardStars[i]));
				LogicJSONHelper.SetLogicData(rewardObject, "type", m_rewardTypes[i]);
				rewardObject.Put("quantity", new LogicJSONNumber(m_rewardQuantities[i]));
				rewardArray.Add(rewardObject);
			}

			jsonObject.Put("rewards", rewardArray);

			if (m_tutorialCsv != null)
			{
				jsonObject.Put("tutorialCsv", m_tutorialCsv.Save());
			}

			jsonObject.Put("minTownHallLevel", new LogicJSONNumber(m_minTownHallLevel + 1));
			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicChallengeCampaignEvent.EVENT_TYPE;
		}

		public override bool HasEventEntry()
		{
			return false;
		}

		/// <summary>A campaign that the player did not see before starts with its maps empty.</summary>
		public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() && level.GetLastEventIdStore().GetLastEventId(GetCalendarEventType()) != GetId())
			{
				for (int i = 0; i < m_levels.Size(); i++)
				{
					((LogicClientAvatar)homeOwnerAvatar).ResetNpcTaskData(m_levels[i].GetEventSlot());
				}

				level.ClearClaimedAnniversaryRewards();
				level.GetLastEventIdStore().SetLastEventId(GetCalendarEventType(), GetId());
				level.GetLastSeenManager().SetLastSeen(0, 0);
			}
		}

		public LogicArrayList<LogicCampaignChallengeData> GetLevels()
		{
			return m_levels;
		}

		public LogicArrayList<LogicData> GetRewardTypes()
		{
			return m_rewardTypes;
		}

		public LogicArrayList<int> GetRewardQuantities()
		{
			return m_rewardQuantities;
		}

		public bool IsShownForPlayer(int townHallLevel)
		{
			return m_minTownHallLevel <= townHallLevel;
		}

		public bool HasPlayableLevel(int timestamp)
		{
			return m_levels.Size() > 0 && IsLevelTimeRequirementMet(m_levels[0], timestamp);
		}

		public bool IsLevelTimeRequirementMet(LogicCampaignChallengeData level, int timestamp)
		{
			return m_levelUnlockTimes[level.GetIndex()] <= timestamp;
		}

		/// <summary>Each map needs a star on the one before.</summary>
		public bool IsLevelPriorRequirementMet(LogicCampaignChallengeData level, LogicAvatar avatar)
		{
			int index = level.GetIndex();
			return index == 0 || avatar.GetNpcStars(m_levels[index - 1].GetEventSlot()) > 0;
		}

		public int GetLevelUnlockTime(LogicCampaignChallengeData level)
		{
			return m_levelUnlockTimes[level.GetIndex()];
		}

		/// <returns>-1 when no map is open.</returns>
		public int GetLastUnlockedLevelIndex(LogicAvatar avatar, int timestamp)
		{
			for (int i = m_levels.Size() - 1; i >= 0; i--)
			{
				if (IsLevelPriorRequirementMet(m_levels[i], avatar) && IsLevelTimeRequirementMet(m_levels[i], timestamp))
				{
					return i;
				}
			}

			return -1;
		}

		public int GetTotalStars(LogicAvatar avatar)
		{
			int stars = 0;

			for (int i = 0; i < m_levels.Size(); i++)
			{
				stars += avatar.GetNpcStars(m_levels[i].GetEventSlot());
			}

			return stars;
		}

		public bool CanClaimReward(int rewardIndex, LogicClientAvatar avatar)
		{
			return GetTotalStars(avatar) >= m_rewardStars[rewardIndex];
		}

		public bool HasClaimedReward(int rewardIndex, LogicLevel level)
		{
			return level.GetClaimedAnniversaryRewards().IndexOf(rewardIndex) != -1;
		}
	}
}