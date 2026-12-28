namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>The clan starts a friendly war with the rules of a tournament.</summary>
    public sealed class LogicStartEsportsArrangedWar : LogicCommand
    {
        private LogicLong m_enemyAllianceId;
        private LogicArrayList<LogicLong> m_playerIds;
        private string m_message;
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_enemyAllianceId = stream.ReadBoolean() ? stream.ReadLong() : null;

            this.m_playerIds = null;

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();

                if (count > 50)
                {
                    Debugger.Error("Too many items in array decode, var:tmpvar__8");
                }

                this.m_playerIds = new LogicArrayList<LogicLong>();

                for (int i = 0; i < count; i++)
                {
                    this.m_playerIds.Add(stream.ReadBoolean() ? stream.ReadLong() : null);
                }
            }

            this.m_message = stream.ReadStringReference(900000);

            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_enemyAllianceId != null);

            if (this.m_enemyAllianceId != null)
            {
                encoder.WriteLong(this.m_enemyAllianceId);
            }

            encoder.WriteBoolean(this.m_playerIds != null);

            if (this.m_playerIds != null)
            {
                encoder.WriteVInt(this.m_playerIds.Size());

                for (int i = 0; i < this.m_playerIds.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_playerIds[i] != null);

                    if (this.m_playerIds[i] != null)
                    {
                        encoder.WriteLong(this.m_playerIds[i]);
                    }
                }
            }

            encoder.WriteStringReference(this.m_message);

            encoder.WriteVInt(this.m_eventId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_ESPORTS_ARRANGED_WAR;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicStartEsportsArrangedWar::execute (0x10091F118)
            if (!(level.GetCalendar().GetCalendarEventById(this.m_eventId) is LogicEsportsTournamentEvent calendarEvent))
            {
                return -1;
            }

            if (this.m_playerIds == null || this.m_playerIds.Size() != calendarEvent.GetWarSize())
            {
                return -2;
            }

            if (this.m_enemyAllianceId == null)
            {
                return -3;
            }

            level.GetPlayerAvatar().GetChangeListener().Slot472(this.m_playerIds, this.m_enemyAllianceId, this.m_eventId, this.m_message);
            return 0;
        }
    }
}
