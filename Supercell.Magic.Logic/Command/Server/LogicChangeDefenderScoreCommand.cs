namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicChangeDefenderScoreCommand : LogicServerCommand
    {
        private int m_scoreChange;
        private bool m_defenseWon;
        private bool m_value29;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_scoreChange = stream.ReadInt();
            this.m_defenseWon = stream.ReadBoolean();
            this.m_value29 = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_scoreChange);
            encoder.WriteBoolean(this.m_defenseWon);
            encoder.WriteBoolean(this.m_value29);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHANGE_DEFENDER_SCORE;
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -2;
            }

            playerAvatar.SetScore(playerAvatar.GetScore() + this.m_scoreChange);
            if (LogicDataTables.GetGlobals().EnableLeagues() && playerAvatar.GetLeagueTier() != 0)
            {
                if (this.m_defenseWon)
                    playerAvatar.SetDefenseWinCount(playerAvatar.GetDefenseWinCount() + 1);
                else
                    playerAvatar.SetDefenseLoseCount(playerAvatar.GetDefenseLoseCount() + 1);
            }

            if (this.m_defenseWon)
            {
                level.GetActionsTracker().LegendLeagueDefenseWon();
            }

            playerAvatar.GetChangeListener().ScoreChanged(playerAvatar.GetAllianceId(), this.m_scoreChange, this.m_defenseWon ? 1 : -1, false,
                                                          playerAvatar.GetLeagueTier(), 0, 0, this.m_value29, level.GetState());
            return 0;
        }
    }
}
