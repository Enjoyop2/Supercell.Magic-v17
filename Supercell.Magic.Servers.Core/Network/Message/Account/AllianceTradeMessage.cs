namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    // Home already debited the trade.
    public sealed class AllianceTradeMessage : ServerAccountMessage
    {
        public LogicLong MemberId { get; set; }
        public long? OfferId { get; set; }
        public int Source { get; set; }
        public int Count { get; set; }
        public int Target { get; set; }
        public int Requested { get; set; }
        public int EventId { get; set; }
        public int Diamonds { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.ALLIANCE_TRADE;

        public override void Encode(ByteStream stream)
        {
            stream.WriteLong(this.MemberId);
            stream.WriteBoolean(this.OfferId.HasValue);
            if (this.OfferId.HasValue) stream.WriteLongLong(this.OfferId.Value);
            stream.WriteVInt(this.Source);
            stream.WriteVInt(this.Count);
            stream.WriteVInt(this.Target);
            stream.WriteVInt(this.Requested);
            stream.WriteVInt(this.EventId);
            stream.WriteVInt(this.Diamonds);
        }

        public override void Decode(ByteStream stream)
        {
            this.MemberId = stream.ReadLong();
            this.OfferId = stream.ReadBoolean() ? stream.ReadLongLong() : null;
            this.Source = stream.ReadVInt();
            this.Count = stream.ReadVInt();
            this.Target = stream.ReadVInt();
            this.Requested = stream.ReadVInt();
            this.EventId = stream.ReadVInt();
            this.Diamonds = stream.ReadVInt();
        }
    }
}
