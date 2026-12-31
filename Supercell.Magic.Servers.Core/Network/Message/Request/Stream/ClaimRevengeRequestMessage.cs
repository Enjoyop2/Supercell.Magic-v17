namespace Supercell.Magic.Servers.Core.Network.Message.Request.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class ClaimRevengeRequestMessage : ServerRequestMessage
    {
        public LogicLong OwnerId { get; set; }
        public LogicLong EntryId { get; set; }
        public LogicLong TargetId { get; set; }
        public string AttemptId { get; set; }
        public int ExpiresAt { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteLong(this.OwnerId);
            stream.WriteLong(this.EntryId);
            stream.WriteLong(this.TargetId);
            stream.WriteString(this.AttemptId);
            stream.WriteVInt(this.ExpiresAt);
        }

        public override void Decode(ByteStream stream)
        {
            this.OwnerId = stream.ReadLong();
            this.EntryId = stream.ReadLong();
            this.TargetId = stream.ReadLong();
            this.AttemptId = stream.ReadString(32);
            this.ExpiresAt = stream.ReadVInt();
        }

        public override ServerMessageType GetMessageType() => ServerMessageType.CLAIM_REVENGE_REQUEST;
    }
}
