namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarDonationRequestMessage : ServerRequestMessage
    {
        public const int CHECK = -2;
        public const int CANCEL = -1;
        public int PaidAt { get; set; }
        public long ClanId { get; set; }
        public long AvatarId { get; set; }
        public long Token { get; set; }
        public int UnitId { get; set; }
        public int Level { get; set; }

        // Only Home and Game need the exact debit. War receives the reservation identity.
        public const int RECEIPT_SIZE = 3 * sizeof(long) + 8 * sizeof(int);
        public int Diamonds { get; set; }
        public int FreeDiamonds { get; set; }
        public int ResourceId { get; set; }
        public int ResourceAmount { get; set; }
        public int Units { get; set; }

        public void EncodeReceipt(ByteStream stream)
        {
            this.Encode(stream);
            stream.WriteInt(this.Diamonds);
            stream.WriteInt(this.FreeDiamonds);
            stream.WriteInt(this.ResourceId);
            stream.WriteInt(this.ResourceAmount);
            stream.WriteInt(this.Units);
        }

        public void DecodeReceipt(ByteStream stream)
        {
            this.Decode(stream);
            this.Diamonds = stream.ReadInt();
            this.FreeDiamonds = stream.ReadInt();
            this.ResourceId = stream.ReadInt();
            this.ResourceAmount = stream.ReadInt();
            this.Units = stream.ReadInt();
        }

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_DONATION_REQUEST;

        public override void Encode(ByteStream stream)
        {
            stream.WriteInt(this.PaidAt);
            stream.WriteLongLong(this.ClanId);
            stream.WriteLongLong(this.AvatarId);
            stream.WriteLongLong(this.Token);
            stream.WriteInt(this.UnitId);
            stream.WriteInt(this.Level);
        }

        public override void Decode(ByteStream stream)
        {
            this.PaidAt = stream.ReadInt();
            this.ClanId = stream.ReadLongLong();
            this.AvatarId = stream.ReadLongLong();
            this.Token = stream.ReadLongLong();
            this.UnitId = stream.ReadInt();
            this.Level = stream.ReadInt();
        }
    }
}
