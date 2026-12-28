namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class LogicAllianceGamesUpdateAllianceProgressCommand : LogicServerCommand
    {
        private int m_value24;
        private LogicLong m_allianceId;
        private int m_allianceScore;
        private int m_personalScore;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_value24 = stream.ReadInt();
            this.m_allianceId = stream.ReadLong();
            this.m_allianceScore = stream.ReadInt();
            this.m_personalScore = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_value24);
            encoder.WriteLong(this.m_allianceId);
            encoder.WriteInt(this.m_allianceScore);
            encoder.WriteInt(this.m_personalScore);
        }

        public override int Execute(LogicLevel level)
        {
            LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

            if (level.GetState() != 1)
            {
                return -1;
            }

            if (level.GetHomeOwnerAvatar() == null)
            {
                return -2;
            }

            if (!LogicLong.Equals(this.m_allianceId, allianceGamesManager.GetJoinedAllianceId()))
            {
                return -3;
            }

            if (level.GetGameMode().GetCurrentTime() < allianceGamesManager.GetLastParticipatedGamesEndTime() ||
                this.m_allianceScore >= 0 && this.m_allianceScore >= this.m_personalScore)
            {
                allianceGamesManager.SetAllianceScore(this.m_allianceScore);
                allianceGamesManager.SetPersonalScore(this.m_personalScore);
            }

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_GAMES_UPDATE_ALLIANCE_PROGRESS;
        }

        public int GetValue24() => this.m_value24;

        public void SetValue24(int value) => this.m_value24 = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public int GetAllianceScore() => this.m_allianceScore;

        public void SetAllianceScore(int value) => this.m_allianceScore = value;

        public int GetPersonalScore() => this.m_personalScore;

        public void SetPersonalScore(int value) => this.m_personalScore = value;
    }
}
