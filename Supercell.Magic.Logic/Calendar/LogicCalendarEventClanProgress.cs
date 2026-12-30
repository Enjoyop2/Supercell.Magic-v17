using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventClanProgress: a clan gathers a resource together and its members get the rewards of a track.</summary>
	public class LogicCalendarEventClanProgress : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 48;

		private const int DIAMOND_SOURCE = 28;
		private const int REWARD_BOX_SOURCE = 11;
		private const int BOOSTER_SOURCE = 22;

		private LogicData m_sourceResource;
		private int i_contributionStartTime;
		private int i_contributionEndTime;
		private int m_boostStartTime = -1;
		private int m_boostEndTime = -1;
		private int i_boostPercentage;
		private int i_minTownHallLevel;
		private bool b_hasClanLocking;

		private LogicEventRewardTrackConfig m_rewardTrack;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_boostPercentage = LogicJSONHelper.GetInt(jsonObject, "boostPercentage");
			b_hasClanLocking = LogicJSONHelper.GetBool(jsonObject, "hasClanLocking");

			LogicJSONObject rewardTrackObject = jsonObject.GetJSONObject("rewardTrack");

			if (rewardTrackObject != null)
			{
				m_rewardTrack = new LogicEventRewardTrackConfig();
				m_rewardTrack.Load(rewardTrackObject);
			}

			DoFieldAssert(i_boostPercentage >= 0, "boostPercentage", "Boost percentage can't be negative.");

			m_sourceResource = LogicJSONHelper.GetLogicData(jsonObject, "sourceResource", null);
			DoFieldAssert(m_sourceResource != null, "sourceResource", "Source resource must be set.");

			i_contributionStartTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "contributionStartTime"), true);
			DoFieldAssert(GetStartTime() <= i_contributionStartTime, "contributionStartTime", "Contribution start time must be after or same as event start time.");
			DoFieldAssert(i_contributionStartTime < GetEndTime(), "contributionStartTime", "Contribution start time must be before event end time.");

			i_contributionEndTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "contributionEndTime"), true);
			DoFieldAssert(i_contributionStartTime < i_contributionEndTime, "contributionEndTime", "Contribution end time must be after contribution start time.");
			DoFieldAssert(i_contributionEndTime <= GetEndTime(), "contributionEndTime", "Contribution end time must be before or same as event end time.");

			string boostStartTime = LogicJSONHelper.GetString(jsonObject, "boostStartTime", string.Empty, false);

			if (boostStartTime.Length != 0)
			{
				m_boostStartTime = LogicCalendarEvent.ConvertStringToTimestamp(boostStartTime, true);
				DoFieldAssert(GetStartTime() <= m_boostStartTime, "boostStartTime", "Boost start time must be after or same as event start time.");
				DoFieldAssert(m_boostStartTime < GetEndTime(), "boostStartTime", "Boost start time must be before event end time.");
			}

			string boostEndTime = LogicJSONHelper.GetString(jsonObject, "boostEndTime", string.Empty, false);

			if (boostEndTime.Length != 0)
			{
				m_boostEndTime = LogicCalendarEvent.ConvertStringToTimestamp(boostEndTime, true);
				DoFieldAssert(m_boostStartTime <= m_boostEndTime, "boostEndTime", "Boost end time must be after or same as boost start time.");
				DoFieldAssert(m_boostEndTime <= GetEndTime(), "boostEndTime", "Boost end time must be before or same as event end time.");
			}

			i_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;
			DoFieldAssert(i_minTownHallLevel >= 0, "minTownHallLevel", "Minimum Town Hall level must be at least 1.");
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("boostPercentage", new LogicJSONNumber(i_boostPercentage));
			jsonObject.Put("hasClanLocking", new LogicJSONBoolean(b_hasClanLocking));

			if (m_rewardTrack != null)
			{
				jsonObject.Put("rewardTrack", m_rewardTrack.Save());
			}

			jsonObject.Put("sourceResource", new LogicJSONNumber(m_sourceResource.GetGlobalID()));
			jsonObject.Put("contributionStartTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(i_contributionStartTime)));
			jsonObject.Put("contributionEndTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(i_contributionEndTime)));

			if (m_boostStartTime != -1)
			{
				jsonObject.Put("boostStartTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(m_boostStartTime)));
			}

			if (m_boostEndTime != -1)
			{
				jsonObject.Put("boostEndTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(m_boostEndTime)));
			}

			jsonObject.Put("minTownHallLevel", new LogicJSONNumber(i_minTownHallLevel + 1));
			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventClanProgress.EVENT_TYPE;
		}

		/// <summary>An event that the player did not see before starts with an empty resource and a new track.</summary>
		public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			if (homeOwnerAvatar == null || !homeOwnerAvatar.IsClientAvatar() || level.GetLastEventIdStore().GetLastEventId(GetCalendarEventType()) == GetId())
			{
				return;
			}

			level.GetLastEventIdStore().SetLastEventId(GetCalendarEventType(), GetId());

			LogicResourceData clanEventResourceData = LogicDataTables.GetClanEventResourceData();

			homeOwnerAvatar.SetResourceCount(clanEventResourceData, 0);
			homeOwnerAvatar.GetChangeListener().CommodityCountChanged(0, clanEventResourceData, 0);

			level.GetLastSeenManager().SetLastSeen(1, 0);
			level.GetLastSeenManager().SetLastSeen(2, 0);

			LogicEventRewardTrackManager eventRewardTrackManager = level.GetEventRewardTrackManager();

			eventRewardTrackManager.RemoveTrack(GetId(), 0);
			eventRewardTrackManager.AddTrack(GetId(), 0, new LogicEventRewardTrack(m_rewardTrack, GetEndTime(), LogicCalendarEventClanProgress.DIAMOND_SOURCE,
																						LogicCalendarEventClanProgress.REWARD_BOX_SOURCE,
																						LogicCalendarEventClanProgress.BOOSTER_SOURCE, homeOwnerAvatar.GetTownHallLevel(),
																						homeOwnerAvatar.GetVillage2TownHallLevel()));
		}

		/// <summary>The track follows the event. What the player claimed stays claimed.</summary>
		public override void EventRefreshed(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() && level.GetLastEventIdStore().GetLastEventId(GetCalendarEventType()) == GetId())
			{
				LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(GetId(), 0);

				if (track != null)
				{
					track.SetEndTime(GetEndTime());
					track.ConfigureRewards(m_rewardTrack, homeOwnerAvatar.GetTownHallLevel(), homeOwnerAvatar.GetVillage2TownHallLevel());
				}
			}
		}

		public bool IsActiveForPlayer(int timestamp, int townHallLevel)
		{
			return i_minTownHallLevel <= townHallLevel && GetStartTime() <= timestamp && GetEndTime() >= timestamp;
		}

		public bool IsShownForPlayer(int townHallLevel)
		{
			return i_minTownHallLevel <= townHallLevel;
		}

		public override long GetMaximumProgress()
		{
			return m_rewardTrack.GetTiers()[m_rewardTrack.GetTiers().Size() - 1].GetProgress();
		}

		public LogicData GetSourceResource()
		{
			return m_sourceResource;
		}

		public int GetContributionStartTime()
		{
			return i_contributionStartTime;
		}

		public int GetContributionEndTime()
		{
			return i_contributionEndTime;
		}

		public int GetBoostStartTime()
		{
			return m_boostStartTime;
		}

		public int GetBoostEndTime()
		{
			return m_boostEndTime;
		}

		public int GetBoostPercentage()
		{
			return i_boostPercentage;
		}

		public LogicEventRewardTrackConfig GetRewardTrack()
		{
			return m_rewardTrack;
		}

		public bool HasClanLocking()
		{
			return b_hasClanLocking;
		}
	}
}