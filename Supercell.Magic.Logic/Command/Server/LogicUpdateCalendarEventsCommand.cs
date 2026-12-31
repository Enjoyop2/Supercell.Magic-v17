namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public class LogicUpdateCalendarEventsCommand : LogicServerCommand
    {
        private LogicCompressedString m_compressedEvents;

        public override void Destruct()
        {
            base.Destruct();
            this.m_compressedEvents = null;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_compressedEvents = null;

            if (stream.ReadBoolean())
            {
                this.m_compressedEvents = new LogicCompressedString();
                this.m_compressedEvents.Decode(stream);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_compressedEvents != null);

            if (this.m_compressedEvents != null)
            {
                this.m_compressedEvents.Encode(encoder);
            }
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return -1;
            }

            if (this.m_compressedEvents == null)
            {
                return -2;
            }

            string eventsJson = this.m_compressedEvents.Uncompress();

            if (eventsJson == null)
            {
                return -3;
            }

            level.GetCalendar().UpdateEvents(eventsJson);
            level.GetOfferManager().ReloadOffers(level.GetHomeOwnerStoreGroup());
            level.GetOfferManager().RefreshChainOffers();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_CALENDAR_EVENTS;
        }
    }
}
