namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    /// <summary>The player buys something for league medals.</summary>
    public sealed class LogicBuyPrizeShopItemCommand : LogicCommand
    {
        private const int SOURCE_PRIZE_SHOP = 5;

        private int m_itemIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_itemIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_itemIndex);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_PRIZE_SHOP_ITEM;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuyPrizeShopItemCommand::execute (0x100833340)
            if (this.m_itemIndex < 0)
            {
                return -100;
            }

            LogicArrayList<LogicPrizeShopItem> items = LogicPrizeShopItem.GetAllItems(level);

            if (items == null)
            {
                return -1;
            }

            if (this.m_itemIndex >= items.Size())
            {
                return -2;
            }

            LogicPrizeShopItem item = items[this.m_itemIndex];
            LogicDeliverable deliverable = item.GetDeliverable();

            if (deliverable == null)
            {
                return -3;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicResourceData medalsData = LogicDataTables.GetMedalsData();

            if (!playerAvatar.HasEnoughResources(medalsData, item.GetCost(), true, this, false))
            {
                return -4;
            }

            LogicData data = item.GetCooldownHours() >= 1 ? deliverable.GetData() : null;

            if (data != null && level.GetCooldownManager().GetCooldownSeconds(data.GetGlobalID()) > 0)
            {
                return -7;
            }

            if (deliverable is LogicDeliverableBooster boosterDeliverable)
            {
                LogicBoosterData boosterData = boosterDeliverable.GetBoosterData();
                int count = boosterDeliverable.GetBoosterAmount();

                if (playerAvatar.GetBoosterCount(boosterData) + count > boosterData.GetMaxItems())
                {
                    return -6;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, count);
                playerAvatar.GetChangeListener().Slot856(boosterData, LogicBuyPrizeShopItemCommand.SOURCE_PRIZE_SHOP, count, playerAvatar.GetBoosterCount(boosterData), medalsData,
                                                         item.GetCost());
            }
            else if (!deliverable.CanBeDeliver(level, true) || !deliverable.Deliver(level))
            {
                return -5;
            }

            playerAvatar.CommodityCountChangeHelper(0, medalsData, -item.GetCost());

            if (data != null)
            {
                level.GetCooldownManager().AddCooldown(data.GetGlobalID(), 3600 * item.GetCooldownHours());
            }

            level.GetGameListener().PurchasedPrizeShopItem(item);
            return 0;
        }
    }
}
