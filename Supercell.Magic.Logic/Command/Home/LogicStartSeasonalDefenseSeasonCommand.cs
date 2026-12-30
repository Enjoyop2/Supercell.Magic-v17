using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>A season of the seasonal defense began while the player plays.</summary>
	public sealed class LogicStartSeasonalDefenseSeasonCommand : LogicCommand
	{
		private int i_eventId;
		private bool b_eligible;

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicStartSeasonalDefenseSeasonCommand::decode (0x100926DB4)
			base.Decode(stream);
			b_eligible = stream.ReadBoolean();
			i_eventId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(b_eligible);
			encoder.WriteVInt(i_eventId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.START_SEASONAL_DEFENSE_SEASON;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicStartSeasonalDefenseSeasonCommand::execute (0x100926C40)
			LogicSeasonalDefenseManager seasonalDefenseManager = level.GetSeasonalDefenseManager();
			LogicCalendarEventSeasonalDefense calendarEvent = seasonalDefenseManager.FindSeasonById(i_eventId);

			if (calendarEvent == null)
			{
				return -1;
			}

			if (!calendarEvent.IsActive(level.GetGameMode().GetCurrentTime()))
			{
				return -2;
			}

			if (b_eligible)
			{
				if (!seasonalDefenseManager.CanStartSeason(calendarEvent, false))
				{
					return -3;
				}

				seasonalDefenseManager.StartSeason(calendarEvent);
			}
			else
			{
				if (!seasonalDefenseManager.CanHandleIneligibleSeasonStarted(calendarEvent, false))
				{
					return -4;
				}

				seasonalDefenseManager.IneligibleSeasonStarted(calendarEvent);
			}

			return 0;
		}
	}
}