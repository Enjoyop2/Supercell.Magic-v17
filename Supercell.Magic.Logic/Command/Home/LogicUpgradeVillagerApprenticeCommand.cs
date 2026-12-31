namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicUpgradeVillagerApprenticeCommand : LogicCommand
    {
        private LogicVillagerApprenticeData m_villagerApprenticeData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_villagerApprenticeData = (LogicVillagerApprenticeData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGER_APPRENTICE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_villagerApprenticeData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_VILLAGER_APPRENTICE;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_villagerApprenticeData = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_villagerApprenticeData == null)
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -2;
            }

            LogicVillagerApprentice apprentice = level.GetVillagerApprenticeManager().GetApprentice(this.m_villagerApprenticeData.GetApprenticeType());

            if (apprentice == null)
            {
                return -4;
            }

            if (apprentice.GetLevel() == this.m_villagerApprenticeData.GetLevelCount() - 1)
            {
                return -5;
            }

            LogicResourceData costResource = this.m_villagerApprenticeData.GetCostResource();

            if (costResource == null)
            {
                return -6;
            }

            int upgradeLevel = apprentice.GetLevel() + 1;
            int cost = this.m_villagerApprenticeData.GetCost(upgradeLevel);

            if (costResource.IsPremiumCurrency())
            {
                if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
                {
                    return -7;
                }

                playerAvatar.UseDiamonds(cost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(32, this.m_villagerApprenticeData.GetGlobalID(), upgradeLevel, cost, level.GetVillageType());
            }
            else
            {
                if (!playerAvatar.HasEnoughResources(costResource, cost, true, this, false))
                {
                    return -8;
                }

                playerAvatar.CommodityCountChangeHelper(0, costResource, -cost);
            }

            apprentice.SetLevel(upgradeLevel);

            if (apprentice.GetState() == LogicVillagerApprentice.STATE_LOCKED)
            {
                apprentice.SetState(LogicVillagerApprentice.STATE_READY);
                level.GetGameListener().ApprenticeUnlocked(this.m_villagerApprenticeData);
            }

            level.GetGameListener().ApprenticeLevelChanged(this.m_villagerApprenticeData);

            return 0;
        }
    }
}
