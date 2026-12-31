namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicBuyCollectionOfferCommand : LogicCommand
    {
        private int m_collectionItemId;
        private int m_offerIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_collectionItemId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_collectionItemId, 113))
                this.m_collectionItemId = 0;
            this.m_offerIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_collectionItemId);
            encoder.WriteVInt(this.m_offerIndex);
        }

        public override int Execute(LogicLevel level)
        {
            var item = LogicDataTables.GetDataById(this.m_collectionItemId) as LogicCollectionItemData;
            if (item == null)
                return -1;
            var active = level.GetCalendar().GetFirstActiveCalendarEventOfType(70);
            if (!(active is LogicCalendarEventCollectionOffer offers))
                return -2;
            int index = this.m_offerIndex;
            if ((uint) index >= offers.GetOfferCount())
                return -3;
            int cost = offers.GetCost(index);
            if (cost < 0)
                return -4;
            var manager = level?.GetPlayerAvatar() != null ? level.GetCollectionItemManager() : null;
            if (manager == null)
                return -5;
            if (!manager.IsItemInCurrentSeason(item))
                return -6;
            if (manager.GetCount(item) <= cost)
                return -7;
            string box = offers.GetRewardBoxId(index);
            if (box == null)
                return -8;

            manager.RemoveItem(item, 9, cost);
            var boxes = level.GetRewardBoxManager();
            if (offers.IsSpecificBox(index))
                boxes.GiveSpecificBox(box, 1, active.GetId(), active.GetVariantId(), index, 14);
            else
                boxes.GiveBox(box, 1, active.GetId(), active.GetVariantId(), index, 14);
            offers.CollectionOfferPurchased();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_COLLECTION_OFFER;
        }
    }
}
