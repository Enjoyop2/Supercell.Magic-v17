using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimEventTrackRewardCommand : LogicCommand
	{
		private int m_trackId;
		private int m_tierIndex;
		private int m_eventId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_trackId = stream.ReadVInt();
			m_tierIndex = stream.ReadVInt();
			m_eventId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_trackId);
			encoder.WriteVInt(m_tierIndex);
			encoder.WriteVInt(m_eventId);
		}

		public override int Execute(LogicLevel level)
		{
			if (LogicEventRewardTrackUtil.GetClientAvatar(level) == null)
			{
				return -2;
			}

			LogicCalendarEvent calendarEvent = level.GetGameMode().GetCalendar().GetCalendarEventById(m_eventId);

			if (calendarEvent == null)
			{
				return -4;
			}

			if (!calendarEvent.IsActive(level.GetGameMode().GetCurrentTime()))
			{
				return -5;
			}

			LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(m_eventId, m_trackId);

			if (track == null)
			{
				return -7;
			}

			if (m_tierIndex < 0 || m_tierIndex >= track.GetTiers().Size())
			{
				return -8;
			}

			LogicEventRewardTrackTier tier = track.GetTiers()[m_tierIndex];

			if (tier?.GetReward() == null)
			{
				return -9;
			}

			long progress = calendarEvent.GetProgress();

			if (progress < tier.GetProgress())
			{
				return -10;
			}

			return LogicEventRewardTrackUtil.ClaimReward(m_tierIndex, progress, track, level) ? 0 : -11;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_EVENT_TRACK_REWARD;
		}
	}
}