namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The server could not carry out a command of the player.</summary>
    public sealed class LogicCommandFailedCommand : LogicServerCommand
    {
        private const int REENGAGEMENT_BATTLE_FAILED = 130;

        private int m_errorCode;
        private int m_failedCommandType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_errorCode = stream.ReadVInt();
            this.m_failedCommandType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_errorCode);
            encoder.WriteVInt(this.m_failedCommandType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.COMMAND_FAILED;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicCommandFailedCommand::execute (0x10098D510)
            switch ((LogicCommandType) this.m_failedCommandType)
            {
                case LogicCommandType.SET_CREATOR_TAG:
                    level.GetGameListener().SetCreatorTagFailed(this.m_errorCode);
                    return 0;
                case LogicCommandType.SHARE_REPLAY:
                    LogicBuilding allianceCastle = level.GetGameObjectManagerAt(0).GetAllianceCastle();

                    if (allianceCastle == null)
                    {
                        return -1;
                    }

                    allianceCastle.GetBunkerComponent().StopReplayShareCooldownTime();
                    level.GetGameListener().ShareReplayFailed(this.m_errorCode);
                    return 0;
                case LogicCommandType.START_ALLIANCE_WAR:
                case LogicCommandType.ACCEPT_ARRANGED_WAR:
                case LogicCommandType.SEND_ARRANGED_WAR_REQUEST:
                    level.GetGameListener().StartAllianceWarFailed(this.m_errorCode);
                    return 0;
                case LogicCommandType.TAKE_ALLIANCE_WAR_SNAP_SHOT:
                    level.GetGameListener().AllianceWarSnapShotFailed(this.m_errorCode);
                    return 0;
                case LogicCommandType.CHALLENGE:
                    level.GetGameListener().ChallengeFailed(this.m_errorCode);
                    return 0;
                case LogicCommandType.ALLIANCE_GAMES_START_TASK_RESERVATION:
                case LogicCommandType.ALLIANCE_GAMES_COMPLETE_TASK:
                case LogicCommandType.ALLIANCE_GAMES_DISCARD_TASK:
                    level.GetGameListener().AllianceGameOperationFailed(this.m_errorCode);
                    return 0;
                case LogicCommandType.SEND_WAR_LEAGUE_BONUSES:
                    level.GetGameListener().SendWarLeagueBonusesFailed(this.m_errorCode);
                    return 0;
                case LogicCommandType.SIGN_UP_LEGENDARY_MATCHMAKING:
                    level.GetGameListener().LegendLeagueSignUpFailed(this.m_errorCode);
                    return 0;
                case LogicCommandType.BUY_SHIELD:
                    level.GetGameListener().BuyLegendShieldFinished(null, false);
                    return 0;
            }

            if (this.m_errorCode == LogicCommandFailedCommand.REENGAGEMENT_BATTLE_FAILED)
            {
                level.GetGameListener().ReengagementBattleVesusOwnVillageFailed(LogicCommandFailedCommand.REENGAGEMENT_BATTLE_FAILED);
                return 0;
            }

            return -1;
        }
    }
}
