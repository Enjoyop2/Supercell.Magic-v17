namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceCollectionAlbumDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21829;

        private int m_itemCount;
        private LogicLong m_avatarId;
        private LogicArrayList<int> m_itemIds;
        private LogicArrayList<int> m_itemCounts;
        private int m_seasonId;

        public AllianceCollectionAlbumDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public override void Decode()
        {
            base.Decode();
            this.m_itemCount = this.m_stream.ReadVInt();
            this.m_avatarId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_itemIds = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_itemIds = new LogicArrayList<int>();
                ByteStreamHelper.ReadIntArrayList(this.m_stream, this.m_itemIds);
            }
            this.m_itemCounts = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_itemCounts = new LogicArrayList<int>();
                ByteStreamHelper.ReadIntArrayList(this.m_stream, this.m_itemCounts);
            }
            this.m_seasonId = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_itemCount);
            this.m_stream.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                this.m_stream.WriteLong(this.m_avatarId);
            this.m_stream.WriteBoolean(this.m_itemIds != null);
            if (this.m_itemIds != null)
            {
                ByteStreamHelper.WriteIntArrayList(this.m_stream, this.m_itemIds);
            }
            this.m_stream.WriteBoolean(this.m_itemCounts != null);
            if (this.m_itemCounts != null)
            {
                ByteStreamHelper.WriteIntArrayList(this.m_stream, this.m_itemCounts);
            }
            this.m_stream.WriteVInt(this.m_seasonId);
        }

        public int GetItemCount() => this.m_itemCount;
        public void SetItemCount(int value) => this.m_itemCount = value;
        public LogicLong GetAvatarId() => this.m_avatarId;
        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;
        public LogicArrayList<int> GetItemIds() => this.m_itemIds;
        public void SetItemIds(LogicArrayList<int> value) => this.m_itemIds = value;
        public LogicArrayList<int> GetItemCounts() => this.m_itemCounts;
        public void SetItemCounts(LogicArrayList<int> value) => this.m_itemCounts = value;
        public int GetSeasonId() => this.m_seasonId;
        public void SetSeasonId(int value) => this.m_seasonId = value;
    }
}
