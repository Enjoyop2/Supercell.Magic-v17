namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicSetMatchmakingTypeCommand : LogicServerCommand
    {
        private int m_matchmakingType;
        private int m_shieldEndTime;
        private int m_value32;
        private int m_value36;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_matchmakingType = stream.ReadInt();
            this.m_shieldEndTime = stream.ReadInt();
            this.m_value32 = stream.ReadInt();
            this.m_value36 = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_matchmakingType);
            encoder.WriteInt(this.m_shieldEndTime);
            encoder.WriteInt(this.m_value32);
            encoder.WriteInt(this.m_value36);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_MATCHMAKING_TYPE;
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

            if (playerAvatar.GetMatchmakingType() == this.m_matchmakingType)
            {
                return -3;
            }

            if (level.GetHome() == null)
            {
                return -4;
            }

            if (level.GetHome().GetChangeListener() == null)
            {
                return -5;
            }

            if (level.GetGameMode() == null)
            {
                return -6;
            }

            if (playerAvatar.GetChangeListener() == null)
            {
                return -7;
            }

            if ((uint) this.m_matchmakingType > 1)
                return -8;

            playerAvatar.SetMatchmakingType(this.m_matchmakingType);
            playerAvatar.GetChangeListener().MatchmakingTypeChanged(this.m_matchmakingType);
            if (this.m_matchmakingType == 0 && LogicDataTables.GetGlobalByName("MAGIC_SHIELD_UNLOCKED", null)?.GetBooleanValue() != true)
            {
                int guardSeconds = 60 * playerAvatar.GetLeagueTypeData().GetVillageGuardInMins();
                int shieldSeconds = LogicMath.Max(this.m_shieldEndTime - level.GetGameMode().GetCurrentTime(), 0);

                level.GetGameMode().SetShieldRemainingSeconds(shieldSeconds);
                level.GetGameMode().SetVillageGuardRemainingSeconds(guardSeconds);
                level.GetGameMode().SetPersonalBreakRemainingSeconds(guardSeconds + shieldSeconds);

                if (shieldSeconds > 0)
                {
                    level.GetHome().GetChangeListener().ShieldActivated(shieldSeconds, guardSeconds);
                }
                else
                {
                    level.GetHome().GetChangeListener().GuardActivated(guardSeconds);
                }

                if (playerAvatar.GetCurrentDefenseCountSinceShield() != 0)
                {
                    playerAvatar.SetCurrentDefenseCountSinceShield(0);
                    playerAvatar.GetChangeListener().DefenseVillageGuardCounterChanged(0);
                }

                if (playerAvatar.GetCurrentAttackCountSinceShield() != 0)
                {
                    playerAvatar.SetCurrentAttackCountSinceShield(0);
                    playerAvatar.GetChangeListener().AttackShieldReduceCounterChanged(0);
                }
            }

            playerAvatar.GetChangeListener().ScoreChanged(playerAvatar.GetAllianceId(), 0, 0, true, playerAvatar.GetLeagueTier(),
                                                          0, 0, false, level.GetState());
            return 0;
        }
    }
}
