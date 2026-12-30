using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>The clan starts a friendly war with the rules of a tournament.</summary>
	public sealed class LogicStartEsportsArrangedWar : LogicCommand
	{
		private LogicLong m_enemyAllianceId;
		private LogicArrayList<LogicLong> m_playerIds;
		private string s_message;
		private int i_eventId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_enemyAllianceId = stream.ReadBoolean() ? stream.ReadLong() : null;

			m_playerIds = null;

			if (stream.ReadBoolean())
			{
				int count = stream.ReadVInt();

				if (count > 50)
				{
					Debugger.Error("Too many items in array decode, var:tmpvar__8");
				}

				m_playerIds = new LogicArrayList<LogicLong>();

				for (int i = 0; i < count; i++)
				{
					m_playerIds.Add(stream.ReadBoolean() ? stream.ReadLong() : null);
				}
			}

			s_message = stream.ReadStringReference(900000);

			i_eventId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(m_enemyAllianceId != null);

			if (m_enemyAllianceId != null)
			{
				encoder.WriteLong(m_enemyAllianceId);
			}

			encoder.WriteBoolean(m_playerIds != null);

			if (m_playerIds != null)
			{
				encoder.WriteVInt(m_playerIds.Size());

				for (int i = 0; i < m_playerIds.Size(); i++)
				{
					encoder.WriteBoolean(m_playerIds[i] != null);

					if (m_playerIds[i] != null)
					{
						encoder.WriteLong(m_playerIds[i]);
					}
				}
			}

			encoder.WriteStringReference(s_message);

			encoder.WriteVInt(i_eventId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.START_ESPORTS_ARRANGED_WAR;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicStartEsportsArrangedWar::execute (0x10091F118)
			if (!(level.GetCalendar().GetCalendarEventById(i_eventId) is LogicEsportsTournamentEvent calendarEvent))
			{
				return -1;
			}

			if (m_playerIds == null || m_playerIds.Size() != calendarEvent.GetWarSize())
			{
				return -2;
			}

			if (m_enemyAllianceId == null)
			{
				return -3;
			}

			level.GetPlayerAvatar().GetChangeListener().Slot472(m_playerIds, m_enemyAllianceId, i_eventId, s_message);
			return 0;
		}
	}
}