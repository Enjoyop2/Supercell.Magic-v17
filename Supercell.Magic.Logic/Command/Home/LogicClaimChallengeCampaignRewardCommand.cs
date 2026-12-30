using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimChallengeCampaignRewardCommand : LogicCommand
	{
		private bool b_value20;
		private int i_eventId;
		private int i_rewardIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			b_value20 = stream.ReadBoolean();
			i_eventId = stream.ReadVInt();
			i_rewardIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(b_value20);
			encoder.WriteVInt(i_eventId);
			encoder.WriteVInt(i_rewardIndex);
		}

		public override int Execute(LogicLevel level)
		{
			LogicCalendarEvent calendarEvent = level.GetGameMode().GetCalendar().GetCalendarEventById(i_eventId);

			if (calendarEvent == null || calendarEvent.GetCalendarEventType() != LogicChallengeCampaignEvent.EVENT_TYPE)
			{
				return -1;
			}

			LogicChallengeCampaignEvent campaignEvent = (LogicChallengeCampaignEvent)calendarEvent;

			if (campaignEvent.HasClaimedReward(i_rewardIndex, level))
			{
				return -2;
			}

			if (!campaignEvent.CanClaimReward(i_rewardIndex, level.GetPlayerAvatar()))
			{
				return -3;
			}

			Reward reward = new Reward(campaignEvent.GetRewardTypes()[i_rewardIndex], campaignEvent.GetRewardQuantities()[i_rewardIndex], false, b_value20, 9);

			if (!RewardHelper.CanTakeReward(level, reward))
			{
				return -4;
			}

			RewardHelper.TakeReward(level, reward, i_eventId, 0, 9);
			level.TrackClaimedAnniversaryReward(i_rewardIndex);

			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_CHALLENGE_CAMPAIGN_REWARD;
		}
	}
}