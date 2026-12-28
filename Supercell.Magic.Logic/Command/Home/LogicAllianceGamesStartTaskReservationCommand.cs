namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicAllianceGamesStartTaskReservationCommand : LogicCommand
    {
        private int m_taskId;

        public override void Decode(ByteStream stream)
        {
            this.m_taskId = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_taskId);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

            if (level.GetGameListener() == null)
            {
                return -1;
            }

            if (playerAvatar == null)
            {
                return -2;
            }

            if (!playerAvatar.IsInAlliance())
            {
                return -3;
            }

            if (allianceGamesManager.GetPersonalScore() >= allianceGamesManager.GetPersonalMaxScore())
            {
                return -4;
            }

            level.GetGameListener().StartAllianceGamesTaskReservation(playerAvatar.GetAllianceId(), this.m_taskId);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_GAMES_START_TASK_RESERVATION;
        }
    }
}
