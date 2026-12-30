using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Gives a village another scenery.</summary>
	public sealed class LogicChangeVillageBackgroundCommand : LogicCommand
	{
		private int i_homeType;
		private int i_stage;
		private LogicVillageBackgroundData m_backgroundData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_homeType = stream.ReadVInt();
			i_stage = stream.ReadVInt();
			m_backgroundData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND) as LogicVillageBackgroundData;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_homeType);
			encoder.WriteVInt(i_stage);
			ByteStreamHelper.WriteDataReference(encoder, m_backgroundData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CHANGE_VILLAGE_BACKGROUND;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicChangeVillageBackgroundCommand::execute (0x10084BFE4)
			bool isBuilderBase = i_homeType == LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE;

			if (m_backgroundData == null)
			{
				return -1;
			}

			if (i_homeType < LogicVillageBackgroundData.HOME_TYPE_HOME || i_homeType > LogicVillageBackgroundData.HOME_TYPE_CAPITAL ||
				i_homeType == LogicVillageBackgroundData.HOME_TYPE_NPC)
			{
				return -2;
			}

			if (i_stage != 0 && (!isBuilderBase || !level.IsStageUnlocked(1, i_stage)))
			{
				return -8;
			}

			if (level.GetValue1296() != null)
			{
				if (i_homeType != LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
				{
					return -6;
				}
			}
			else if (i_homeType > LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE)
			{
				return -7;
			}

			if (!level.HasVillageBackground(m_backgroundData, false))
			{
				return -3;
			}

			LogicVillageBackgroundData currentBackground = level.GetCurrentVillageBackground(i_homeType, i_stage);

			if (currentBackground == m_backgroundData)
			{
				return -4;
			}

			int townHallLevel = isBuilderBase ? level.GetHomeOwnerAvatar().GetVillage2TownHallLevel() : level.GetHomeOwnerAvatar().GetTownHallLevel();

			if (m_backgroundData.IsEnableByCalendar())
			{
				LogicCalendarEventVillageBackground calendarEvent = GetCalendarEvent(level);

				if (calendarEvent == null)
				{
					return -13;
				}

				if (calendarEvent.GetHomeType() != i_homeType)
				{
					return -10;
				}

				if (calendarEvent.GetRequiredTownHallLevel() > townHallLevel)
				{
					return -11;
				}
			}
			else
			{
				if (m_backgroundData.GetHomeType() != i_homeType)
				{
					return -5;
				}

				if (m_backgroundData.GetRequiredTownHallLevel() > townHallLevel)
				{
					return -6;
				}
			}

			// Two stages never show the same scenery: they swap.
			for (int i = 0; i <= level.GetMaxUnlockedStage(isBuilderBase ? 1 : 0); i++)
			{
				if (i != i_stage && level.GetCurrentVillageBackground(i_homeType, i) == m_backgroundData)
				{
					level.SetCurrentVillageBackground(currentBackground, i_homeType, i);
					break;
				}
			}

			level.SetCurrentVillageBackground(m_backgroundData, i_homeType, i_stage);
			return 0;
		}

		private LogicCalendarEventVillageBackground GetCalendarEvent(LogicLevel level)
		{
			LogicArrayList<LogicCalendarEvent> events = level.GetCalendar().GetActiveCalendarEvents();

			for (int i = 0; i < events.Size(); i++)
			{
				if (events[i] is LogicCalendarEventVillageBackground calendarEvent && calendarEvent.GetVillageBackground() == m_backgroundData)
				{
					return calendarEvent;
				}
			}

			return null;
		}
	}
}