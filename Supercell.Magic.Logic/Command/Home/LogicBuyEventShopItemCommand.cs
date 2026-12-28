namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player buys something for the tokens of an event.</summary>
    public sealed class LogicBuyEventShopItemCommand : LogicCommand
    {
        private const int SOURCE_EVENT_SHOP = 4;

        private int m_itemIndex;
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_itemIndex = stream.ReadVInt();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_itemIndex);
            encoder.WriteVInt(this.m_eventId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_EVENT_SHOP_ITEM;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuyEventShopItemCommand::execute (0x10082F4A0)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            LogicCalendarEvent calendarEvent = level.GetCalendar().GetCalendarEventById(this.m_eventId);

            if (calendarEvent == null)
            {
                return -2;
            }

            if (!(calendarEvent is LogicCalendarEventProgressTrack progressTrackEvent))
            {
                return -3;
            }

            if (this.m_itemIndex < 0 || this.m_itemIndex >= progressTrackEvent.GetShopItems().Size())
            {
                return -5;
            }

            LogicTraderManager traderManager = level.GetTraderManager();
            LogicData data = progressTrackEvent.GetShopItems()[this.m_itemIndex];
            int count = progressTrackEvent.GetShopItemAmounts()[this.m_itemIndex];
            int cost = progressTrackEvent.GetShopItemCosts()[this.m_itemIndex];
            int remainingBuys = progressTrackEvent.GetShopItemMaxBuys()[this.m_itemIndex] - traderManager.GetBoughtSpecialItemCount(this.m_itemIndex);
            int status = LogicBuyEventShopItemCommand.GetPurchaseStatusForEventShopItem(level, data, count, cost, remainingBuys);

            if (status != 0)
            {
                return -100 - status;
            }

            LogicResourceData eventTokenData = LogicDataTables.GetEventTokenData();

            playerAvatar.CommodityCountChangeHelper(0, eventTokenData, -cost);
            LogicTraderManager.GiveGoodsForItem(level, data, count, LogicBuyEventShopItemCommand.SOURCE_EVENT_SHOP, eventTokenData, cost);
            traderManager.BoughtSpecialItem(this.m_itemIndex);
            level.GetGameListener().PurchasedTraderOffer(null, this.m_itemIndex);
            playerAvatar.GetChangeListener().Slot952(calendarEvent.GetId(), calendarEvent.GetVariantId(), cost, playerAvatar.GetResourceCount(eventTokenData), data, count);
            return 0;
        }

        /// <returns>The same codes as those of LogicTraderManager.GetItemPurchaseStatus</returns>
        public static int GetPurchaseStatusForEventShopItem(LogicLevel level, LogicData data, int count, int cost, int remainingBuys)
        {
            // v17.360.13 LogicBuyEventShopItemCommand::getPurchaseStatusForEventShopItem (0x10082F6B4)
            if (remainingBuys < 1)
            {
                return 1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            switch (data)
            {
                case LogicBoosterData boosterData:
                    if (playerAvatar.GetBoosterCount(boosterData) + count > boosterData.GetMaxItems())
                    {
                        return 4;
                    }

                    break;
                case LogicResourceData resourceData:
                    int room = playerAvatar.GetUnusedResourceCap(resourceData);

                    if (!resourceData.IsUncapped() && (cost >= 1 && room < count || cost == 0 && room == 0))
                    {
                        return 4;
                    }

                    break;
                case LogicBuildingPartData buildingPartData:
                    if (playerAvatar.IsBuildingPartOwned(buildingPartData))
                    {
                        return 4;
                    }

                    break;
                case LogicDecoData decoData:
                    if (count > decoData.GetMaxCount() - level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()))
                    {
                        return 4;
                    }

                    break;
                case LogicCharacterItemData characterItemData:
                    if (!characterItemData.IsClaimable() || playerAvatar.IsCharacterItemClaimed(characterItemData))
                    {
                        return 4;
                    }

                    break;
                case LogicSkinData skinData:
                    if (level.HasSkin(skinData))
                    {
                        return 4;
                    }

                    break;
                case LogicVillageBackgroundData backgroundData:
                    if (level.HasVillageBackground(backgroundData, false))
                    {
                        return 4;
                    }

                    break;
            }

            return playerAvatar.GetResourceCount(LogicDataTables.GetEventTokenData()) < cost ? 3 : 0;
        }
    }
}
