namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicBuyShieldCommand : LogicCommand
    {
        private LogicShieldData m_shieldData;

        public LogicBuyShieldCommand()
        {
            // LogicBuyShieldCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_shieldData = (LogicShieldData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SHIELD);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_shieldData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_SHIELD;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_shieldData = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_shieldData != null)
            {
                int cooldownSecs = level.GetCooldownManager().GetCooldownSeconds(this.m_shieldData.GetGlobalID());

                if (cooldownSecs <= 0)
                {
                    LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

                    if (this.m_shieldData.GetScoreLimit() > playerAvatar.GetScore() || this.m_shieldData.GetScoreLimit() <= 0)
                    {
                        if (playerAvatar.HasEnoughDiamonds(this.m_shieldData.GetDiamondsCost(), true, level))
                        {
                            // LogicBuyShieldCommand::execute (0x100835980). Only
                            // command 350 spends the gems in Legend matchmaking.
                            if (playerAvatar.GetMatchmakingType() == 1)
                            {
                                if (this.m_shieldData.GetTimeHours() < 1)
                                    return -4;

                                level.GetGameListener().BuyLegendShieldStarted(this.m_shieldData);
                                level.GetCooldownManager().AddCooldown(this.m_shieldData.GetGlobalID(), this.m_shieldData.GetCooldownSecs());
                                return 0;
                            }

                            if (playerAvatar.GetMatchmakingType() != 0)
                                return -3;

                            LogicGameMode gameMode = level.GetGameMode();

                            if (this.m_shieldData.GetTimeHours() <= 0 && gameMode.GetShieldRemainingSeconds() > 0)
                            {
                                return -2;
                            }

                            playerAvatar.UseDiamonds(this.m_shieldData.GetDiamondsCost());
                            playerAvatar.GetChangeListener().DiamondPurchaseMade(6, this.m_shieldData.GetGlobalID(), this.m_shieldData.GetTimeHours() * 3600,
                                                                                 this.m_shieldData.GetDiamondsCost(), level.GetVillageType());

                            int shieldTime = gameMode.GetShieldRemainingSeconds() + this.m_shieldData.GetTimeHours() * 3600;
                            int guardTime = gameMode.GetVillageGuardRemainingSeconds();
                            int personalBreak = 0;

                            if (this.m_shieldData.GetTimeHours() <= 0)
                            {
                                guardTime += this.m_shieldData.GetGuardTimeHours() * 3600;
                            }
                            else
                            {
                                LogicLeagueData leagueData = playerAvatar.GetLeagueTypeData();

                                if (playerAvatar.GetCurrentAttackCountSinceShield() != 0)
                                {
                                    playerAvatar.SetCurrentAttackCountSinceShield(0);
                                    playerAvatar.GetChangeListener().AttackShieldReduceCounterChanged(0);
                                }

                                if (playerAvatar.GetCurrentDefenseCountSinceShield() != 0)
                                {
                                    playerAvatar.SetCurrentDefenseCountSinceShield(0);
                                    playerAvatar.GetChangeListener().DefenseVillageGuardCounterChanged(0);
                                }

                                guardTime = leagueData.GetVillageGuardInMins() * 60;
                            }

                            if (shieldTime <= 0)
                            {
                                personalBreak = LogicMath.Min(LogicDataTables.GetGlobals().GetPersonalBreakLimitSeconds() + this.m_shieldData.GetGuardTimeHours() * 3600,
                                                              gameMode.GetPersonalBreakRemainingSeconds() + this.m_shieldData.GetGuardTimeHours() * 3600);
                            }
                            else
                            {
                                personalBreak = shieldTime + LogicDataTables.GetGlobals().GetPersonalBreakLimitSeconds();
                            }

                            gameMode.SetPersonalBreakRemainingSeconds(personalBreak);
                            gameMode.SetShieldRemainingSeconds(shieldTime);
                            gameMode.SetVillageGuardRemainingSeconds(guardTime);

                            level.GetHome().GetChangeListener().ShieldActivated(shieldTime, guardTime);
                            level.GetCooldownManager().AddCooldown(this.m_shieldData.GetGlobalID(), this.m_shieldData.GetCooldownSecs());

                            return 0;
                        }
                    }
                }
            }

            return -1;
        }
    }
}