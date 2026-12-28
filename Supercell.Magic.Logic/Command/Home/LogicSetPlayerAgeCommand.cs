namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Stores a birth date that fits the age the player typed.</summary>
    public sealed class LogicSetPlayerAgeCommand : LogicCommand
    {
        private const int SECONDS_PER_DAY = 86400;

        private int m_age;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_age = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_age);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_PLAYER_AGE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetPlayerAgeCommand::execute (0x1008F8CAC)
            if (this.m_age < 0)
            {
                return -1;
            }

            if (this.m_age > 100)
            {
                return -2;
            }

            LogicGregDate today = new LogicGregDate(level.GetGameMode().GetCurrentTime() / LogicSetPlayerAgeCommand.SECONDS_PER_DAY);
            LogicGregDate birthDate = new LogicGregDate(today.GetYear() - this.m_age, today.GetMonth(), today.GetDay());

            int birthTimestamp = birthDate.GetIndex() != 0 ? LogicSetPlayerAgeCommand.SECONDS_PER_DAY * birthDate.GetIndex() : 1;
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            playerAvatar.SetEstimatedBirthDate(birthTimestamp);
            playerAvatar.GetChangeListener().Slot1048(birthTimestamp);
            level.GetGameListener().PlayerAgeChanged();
            return 0;
        }
    }
}
