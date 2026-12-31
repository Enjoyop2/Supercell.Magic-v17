namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicBuyLegendShieldCommand : LogicServerCommand
    {
        private LogicShieldData m_shieldData;
        private int m_shieldEndTime;

        public LogicShieldData GetShieldData() => this.m_shieldData;
        public int GetShieldEndTime() => this.m_shieldEndTime;

        public void SetData(LogicShieldData shieldData, int endTime)
        {
            this.m_shieldData = shieldData;
            this.m_shieldEndTime = endTime;
        }

        public override void Decode(ByteStream stream)
        {
            this.m_shieldData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.SHIELD) as LogicShieldData;
            this.m_shieldEndTime = stream.ReadInt();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_shieldData);
            encoder.WriteInt(this.m_shieldEndTime);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_LEGEND_SHIELD;
        }

        public override int Execute(LogicLevel level)
        {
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
            playerAvatar.GetChangeListener().DiamondPurchaseMade(6, this.m_shieldData.GetGlobalID(), this.m_shieldData.GetTimeHours(), cost, level.GetVillageType(), -1, -1);

            level.GetHome().GetChangeListener().LegendShieldActivated(this.m_shieldEndTime);
            level.GetGameMode().SetLegendShieldRemainingSeconds(this.m_shieldEndTime - level.GetGameMode().GetCurrentTime());
            level.GetGameListener().BuyLegendShieldFinished(this.m_shieldData, true);
            return 0;
        }
    }
}
