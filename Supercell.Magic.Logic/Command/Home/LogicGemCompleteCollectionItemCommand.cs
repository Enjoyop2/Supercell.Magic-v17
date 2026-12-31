namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicGemCompleteCollectionItemCommand : LogicCommand
    {
        private int m_expectedCost;
        private int m_itemId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_expectedCost = stream.ReadVInt();
            this.m_itemId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_itemId, 113))
                this.m_itemId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_expectedCost);
            encoder.WriteInt(this.m_itemId);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            var player = level.GetPlayerAvatar();
            if (player == null)
                return -2;
            var calendar = level.GetCalendar();
            if (calendar == null)
                return -3;
            var active = calendar.GetFirstActiveCalendarEventOfType(69);
            if (active == null)
                return -4;
            int now = level.GetGameMode().GetCurrentTime();
            if (!active.IsActive(now))
                return -5;
            var manager = level?.GetPlayerAvatar() != null ? level.GetCollectionItemManager() : null;
            if (manager == null)
                return -6;
            if (!(active is LogicCalendarEventCollectionSeason collection) || collection.GetSeasonId() != manager.GetSeason())
                return -7;
            var item = LogicDataTables.GetDataById(this.m_itemId) as LogicCollectionItemData;
            if (item == null)
                return -8;
            if (!manager.IsItemInCurrentSeason(item))
                return -9;
            if (manager.GetCount(item) != 0)
                return -10;
            int rarity = item.GetRarity()?.GetInstanceID() ?? -1;
            int cost = collection.GetGemCost(rarity);
            if (cost < 1)
                return -11;
            if (now < collection.GetGemStartTime())
                return -12;
            if (this.m_expectedCost >= 0 && cost != this.m_expectedCost)
                return -13;
            if (!player.HasEnoughDiamonds(cost, false, level))
                return -14;

            player.UseDiamonds(cost);
            player.GetChangeListener().DiamondPurchaseMade(44, item.GetGlobalID(), rarity, cost, level.GetVillageType());
            manager.AddItem(item, 10, 1);
            manager.GemCompleted(item, cost);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.GEM_COMPLETE_COLLECTION_ITEM;
        }
    }
}
