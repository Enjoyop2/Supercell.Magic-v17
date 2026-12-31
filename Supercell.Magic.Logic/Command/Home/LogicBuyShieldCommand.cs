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
            LogicShieldData shield = this.m_shieldData;
            if (shield == null)
                return -1;
            var player = level.GetPlayerAvatar();
            int id = shield.GetGlobalID();
            var cooldowns = level.GetCooldownManager();
            if (cooldowns.GetCooldownSeconds(id) > 0)
                return -2;
            if (player.GetScore() < shield.GetScoreLimit())
                return -3;
            int cost = shield.GetDiamondsCost();
            if (!player.HasEnoughDiamonds(cost, true, level))
                return -4;
            if (shield.IsDeprecated())
                return -8;

            int hours = shield.GetTimeHours();
            if (shield.IsLegends())
            {
                if (hours < 1)
                    return -9;
                level.GetGameListener().BuyLegendShieldStarted(shield);
                cooldowns.AddCooldown(id, shield.GetCooldownSecs());
                return 0;
            }

            bool magicShield = LogicDataTables.GetGlobalByName("MAGIC_SHIELD_UNLOCKED", null)?.GetBooleanValue() == true;
            LogicGameMode mode = level.GetGameMode();
            if (hours < 1 && magicShield)
                return -6;
            if (hours < 1 && mode.GetShieldRemainingSeconds() > 0)
                return -2;

            int shieldTime = mode.GetShieldRemainingSeconds() + hours * 3600;
            int extension = shield.GetGuardTimeHours() * 3600;
            int guardTime = 0;
            player.UseDiamonds(cost);
            player.GetChangeListener().DiamondPurchaseMade(6, id, hours, cost, level.GetVillageType());

            if (hours < 1)
            {
                guardTime = mode.GetVillageGuardRemainingSeconds() + extension;
                level.GetHome().GetChangeListener().GuardActivated(guardTime);
            }
            else
            {
                if (!magicShield)
                    guardTime = player.GetLeagueTypeData().GetVillageGuardInMins() * 60;

                if (player.GetCurrentAttackCountSinceShield() != 0)
                {
                    player.SetCurrentAttackCountSinceShield(0);
                    player.GetChangeListener().AttackShieldReduceCounterChanged(0);
                }
                if (player.GetCurrentDefenseCountSinceShield() != 0)
                {
                    player.SetCurrentDefenseCountSinceShield(0);
                    player.GetChangeListener().DefenseVillageGuardCounterChanged(0);
                }
                level.GetHome().GetChangeListener().ShieldActivated(shieldTime, 0);
                level.GetGameListener().ShieldActivated(hours);
            }

            if (!magicShield)
            {
                int limit = LogicDataTables.GetGlobals().GetPersonalBreakLimitSeconds();
                mode.SetPersonalBreakRemainingSeconds(shieldTime > 0 ? shieldTime + limit :
                    LogicMath.Min(limit, mode.GetPersonalBreakRemainingSeconds()) + extension);
            }
            mode.SetShieldRemainingSeconds(shieldTime);
            mode.SetVillageGuardRemainingSeconds(guardTime);
            cooldowns.AddCooldown(id, shield.GetCooldownSecs());
            return 0;
        }
    }
}