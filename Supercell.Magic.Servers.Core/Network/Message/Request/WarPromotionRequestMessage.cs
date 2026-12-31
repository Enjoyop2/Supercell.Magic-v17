namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarPromotionRequestMessage : ServerRequestMessage
    {
        public long AvatarId { get; set; }
        public long AllianceId { get; set; }
        public int Level { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_PROMOTION_REQUEST;

        public override void Encode(ByteStream stream)
        {
            stream.WriteLongLong(this.AvatarId);
            stream.WriteLongLong(this.AllianceId);
            stream.WriteVInt(this.Level);
        }

        public override void Decode(ByteStream stream)
        {
            this.AvatarId = stream.ReadLongLong();
            this.AllianceId = stream.ReadLongLong();
            this.Level = stream.ReadVInt();
        }
    }
}
