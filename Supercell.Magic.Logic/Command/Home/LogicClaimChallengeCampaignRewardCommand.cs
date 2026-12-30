using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimChallengeCampaignRewardCommand : LogicCommand
	{
		private bool m_value20;
		private int m_eventId;
		private int m_rewardIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_value20 = stream.ReadBoolean();
			m_eventId = stream.ReadVInt();
			m_rewardIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(m_value20);
			encoder.WriteVInt(m_eventId);
			encoder.WriteVInt(m_rewardIndex);
		}

		public override int Execute(LogicLevel level)
		{
			LogicCalendarEvent calendarEvent = level.GetGameMode().GetCalendar().GetCalendarEventById(m_eventId);

			if (calendarEvent == null || calendarEvent.GetCalendarEventType() != LogicChallengeCampaignEvent.EVENT_TYPE)
			{
				return -1;
			}

			LogicChallengeCampaignEvent campaignEvent = (LogicChallengeCampaignEvent)calendarEvent;

			if (campaignEvent.HasClaimedReward(m_rewardIndex, level))
			{
				return -2;
			}

			if (!campaignEvent.CanClaimReward(m_rewardIndex, level.GetPlayerAvatar()))
			{
				return -3;
			}

			Reward reward = new Reward(campaignEvent.GetRewardTypes()[m_rewardIndex], campaignEvent.GetRewardQuantities()[m_rewardIndex], false, m_value20, 9);

			if (!RewardHelper.CanTakeReward(level, reward))
			{
				return -4;
			}

			RewardHelper.TakeReward(level, reward, m_eventId, 0, 9);
			level.TrackClaimedAnniversaryReward(m_rewardIndex);

			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_CHALLENGE_CAMPAIGN_REWARD;
		}
	}
}