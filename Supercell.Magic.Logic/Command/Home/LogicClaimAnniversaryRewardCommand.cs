using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimAnniversaryRewardCommand : LogicCommand
	{
		private int i_rewardIndex;
		private bool b_value20;
		private int i_eventId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_rewardIndex = stream.ReadVInt();
			b_value20 = stream.ReadBoolean();
			i_eventId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_rewardIndex);
			encoder.WriteBoolean(b_value20);
			encoder.WriteVInt(i_eventId);
		}

		public override int Execute(LogicLevel level)
		{
			LogicCalendarEvent calendarEvent = level.GetGameMode().GetCalendar().GetCalendarEventById(i_eventId);

			if (calendarEvent == null || calendarEvent.GetCalendarEventType() != LogicAnniversaryEvent.EVENT_TYPE)
			{
				return -1;
			}

			LogicAnniversaryEvent anniversaryEvent = (LogicAnniversaryEvent)calendarEvent;

			if (anniversaryEvent.HasClaimedReward(i_rewardIndex, level))
			{
				return -2;
			}

			if (!anniversaryEvent.CanClaimReward(i_rewardIndex, level.GetPlayerAvatar()))
			{
				return -3;
			}

			Reward reward = new Reward(anniversaryEvent.GetRewardTypes()[i_rewardIndex], anniversaryEvent.GetRewardQuantities()[i_rewardIndex], false, b_value20, 9);

			if (!RewardHelper.CanTakeReward(level, reward))
			{
				return -4;
			}

			RewardHelper.TakeReward(level, reward, anniversaryEvent.GetId(), anniversaryEvent.GetVariantId(), 8);
			level.TrackClaimedAnniversaryReward(i_rewardIndex);

			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_ANNIVERSARY_REWARD;
		}
	}
}