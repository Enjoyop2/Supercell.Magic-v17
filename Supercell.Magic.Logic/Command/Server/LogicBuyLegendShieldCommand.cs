namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The server sold a shield to a player of the Legend League.</summary>
    public sealed class LogicBuyLegendShieldCommand : LogicServerCommand
    {
        private LogicShieldData m_shieldData;
        private int m_shieldSeconds;

        public override void Decode(ByteStream stream)
        {
            this.m_shieldData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.SHIELD) as LogicShieldData;
            this.m_shieldSeconds = stream.ReadInt();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_shieldData);
            encoder.WriteInt(this.m_shieldSeconds);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_LEGEND_SHIELD;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuyLegendShieldCommand::execute (0x10098704C)
            if (level == null)
            {
                return -1;
            }

            if (this.m_shieldData.GetTimeHours() < 1)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -3;
            }

            int cost = this.m_shieldData.GetDiamondsCost();

            if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
            {
                return -4;
            }

            playerAvatar.UseDiamonds(cost);
            playerAvatar.GetChangeListener().DiamondPurchaseMade(6, this.m_shieldData.GetGlobalID(), this.m_shieldData.GetTimeHours(), cost, level.GetVillageType());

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

            level.GetGameMode().SetPersonalBreakRemainingSeconds(0);
            level.GetGameMode().SetVillageGuardRemainingSeconds(0);
            level.GetGameMode().SetShieldRemainingSeconds(this.m_shieldSeconds);
            level.GetHome().GetChangeListener().ShieldActivated(this.m_shieldSeconds, 0);
            level.GetGameListener().BuyLegendShieldFinished(this.m_shieldData, true);
            return 0;
        }
    }
}
