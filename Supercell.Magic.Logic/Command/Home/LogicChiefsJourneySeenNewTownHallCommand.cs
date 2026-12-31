namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicChiefsJourneySeenNewTownHallCommand : LogicCommand
    {
        private bool m_value20;
        private int m_level;
        private int m_villageType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_villageType = stream.ReadVInt();
            this.m_value20 = stream.ReadBoolean();
            this.m_level = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_villageType);
            encoder.WriteBoolean(this.m_value20);
            encoder.WriteVInt(this.m_level);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHIEFS_JOURNEY_SEEN_NEW_TOWN_HALL;
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            playerAvatar.MarkChiefsJourneyTownHallAsSeen(this.m_villageType, this.m_level);
            level.GetGameListener().ChiefsJourneyTownHallSeen(this.m_villageType, this.m_level, this.m_value20);
            return 0;
        }
    }
}
