using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicUpdateCalendarEventsCommand : LogicServerCommand
	{
		private LogicCompressedString m_compressedEvents;

		public override void Destruct()
		{
			base.Destruct();
			m_compressedEvents = null;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_compressedEvents = null;

			if (stream.ReadBoolean())
			{
				m_compressedEvents = new LogicCompressedString();
				m_compressedEvents.Decode(stream);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(m_compressedEvents != null);

			if (m_compressedEvents != null)
			{
				m_compressedEvents.Encode(encoder);
			}
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetState() != 1)
			{
				return -1;
			}

			if (m_compressedEvents == null)
			{
				return -2;
			}

			string eventsJson = m_compressedEvents.Uncompress();

			if (eventsJson == null)
			{
				return -3;
			}

			level.GetCalendar().UpdateEvents(eventsJson);
			level.GetOfferManager().ReloadOffers(level.GetHomeOwnerStoreGroup());
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPDATE_CALENDAR_EVENTS;
		}
	}
}