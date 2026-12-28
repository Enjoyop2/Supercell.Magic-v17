namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The trophies that a defense in the Legend League brought or cost.</summary>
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
            // v17.360.13 LogicChangeDefenderScoreCommand::execute (0x10098B344)
            if (level == null)
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -2;
            }

            if (playerAvatar.GetMatchmakingType() != 1)
            {
                return -3;
            }

            LogicLeagueData prevLeagueData = playerAvatar.GetLeagueTypeData();
            int score = playerAvatar.GetScore() + this.m_scoreChange;

            playerAvatar.SetScore(score);

            if (LogicDataTables.GetGlobals().EnableLeagues())
            {
                if (playerAvatar.GetLeagueType() != 0)
                {
                    if (this.m_defenseWon)
                    {
                        playerAvatar.SetDefenseWinCount(playerAvatar.GetDefenseWinCount() + 1);
                    }
                    else
                    {
                        playerAvatar.SetDefenseLoseCount(playerAvatar.GetDefenseLoseCount() + 1);
                    }
                }

                LogicGamePlayUtil.UpdateLeagueRank(playerAvatar, score, true);
            }

            if (this.m_defenseWon)
            {
                level.GetActionsTracker().LegendLeagueDefenseWon();
            }

            playerAvatar.GetChangeListener().ScoreChanged(playerAvatar.GetAllianceId(), this.m_scoreChange, this.m_defenseWon ? 1 : -1, false,
                                                          playerAvatar.GetLeagueTypeData(), prevLeagueData, 0);
            return 0;
        }
    }
}
