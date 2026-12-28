namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class PublishAllianceNoticeRequestMessage : ServerRequestMessage
    {
        public LogicLong AllianceId { get; set; }
        public LogicLong MemberId { get; set; }
        public int Cost { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteLong(AllianceId);
            stream.WriteLong(MemberId);
            stream.WriteVInt(Cost);
        }

        public override void Decode(ByteStream stream)
        {
            AllianceId = stream.ReadLong();
            MemberId = stream.ReadLong();
            Cost = stream.ReadVInt();
        }

        public override ServerMessageType GetMessageType() => ServerMessageType.PUBLISH_ALLIANCE_NOTICE_REQUEST;
    }
}
