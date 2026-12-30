using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimEventTrackRewardCommand : LogicCommand
	{
		private int i_trackId;
		private int i_tierIndex;
		private int i_eventId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_trackId = stream.ReadVInt();
			i_tierIndex = stream.ReadVInt();
			i_eventId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_trackId);
			encoder.WriteVInt(i_tierIndex);
			encoder.WriteVInt(i_eventId);
		}

		public override int Execute(LogicLevel level)
		{
			if (LogicEventRewardTrackUtil.GetClientAvatar(level) == null)
			{
				return -2;
			}

			LogicCalendarEvent calendarEvent = level.GetGameMode().GetCalendar().GetCalendarEventById(i_eventId);

			if (calendarEvent == null)
			{
				return -4;
			}

			if (!calendarEvent.IsActive(level.GetGameMode().GetCurrentTime()))
			{
				return -5;
			}

			LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(i_eventId, i_trackId);

			if (track == null)
			{
				return -7;
			}

			if (i_tierIndex < 0 || i_tierIndex >= track.GetTiers().Size())
			{
				return -8;
			}

			LogicEventRewardTrackTier tier = track.GetTiers()[i_tierIndex];

			if (tier?.GetReward() == null)
			{
				return -9;
			}

			long progress = calendarEvent.GetProgress();

			if (progress < tier.GetProgress())
			{
				return -10;
			}

			return LogicEventRewardTrackUtil.ClaimReward(i_tierIndex, progress, track, level) ? 0 : -11;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_EVENT_TRACK_REWARD;
		}
	}
}