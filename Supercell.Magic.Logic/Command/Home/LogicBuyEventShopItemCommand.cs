namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicBuyEventShopItemCommand : LogicCommand
    {
        private const int SOURCE_EVENT_SHOP = 4;

        private int m_itemId;
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_itemId = stream.ReadVInt();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_itemId);
            encoder.WriteVInt(this.m_eventId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_EVENT_SHOP_ITEM;
        }

        public override int Execute(LogicLevel level)
        {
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

            LogicData data = progressTrackEvent.GetEventShopItem(this.m_itemId);

            if (data == null)
            {
                return -5;
            }

            LogicTraderManager traderManager = level.GetTraderManager();
            int count = progressTrackEvent.GetEventShopItemAmount(this.m_itemId);
            int cost = progressTrackEvent.GetEventShopItemCost(this.m_itemId);
            int remainingBuys = progressTrackEvent.GetEventShopItemPurchaseCount(this.m_itemId) - traderManager.GetBoughtSpecialItemCount(this.m_itemId);
            int status = LogicBuyEventShopItemCommand.GetPurchaseStatusForEventShopItem(level, data, count, cost, remainingBuys);

            if (status != 0)
            {
                return -100 - status;
            }

            LogicResourceData eventTokenData = LogicDataTables.GetEventTokenData();

            playerAvatar.CommodityCountChangeHelper(0, eventTokenData, -cost);
            LogicTraderManager.GiveGoodsForItem(level, data, count, LogicBuyEventShopItemCommand.SOURCE_EVENT_SHOP, eventTokenData, cost);
            traderManager.BoughtSpecialItem(this.m_itemId);
            level.GetGameListener().PurchasedTraderOffer(null, this.m_itemId);
            playerAvatar.GetChangeListener().EventShopItemPurchased(calendarEvent.GetId(), calendarEvent.GetVariantId(), cost, playerAvatar.GetResourceCount(eventTokenData), data, count);
            return 0;
        }

        public static int GetPurchaseStatusForEventShopItem(LogicLevel level, LogicData data, int count, int cost, int remainingBuys)
        {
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
                case LogicEmoteData emoteData:
                    if (!level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("Emotes", true) || level.GetEmoteManager().HasEmote(emoteData) ||
                        emoteData.IsExcludedFromOffers())
                    {
                        return 4;
                    }

                    break;
                case LogicRandomRewardBoxData _:
                case LogicRandomRewardPoolData _:
                    if (LogicCollectionItemAvailability.HasUnavailableCollectionItem(data, level))
                    {
                        return 2;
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
