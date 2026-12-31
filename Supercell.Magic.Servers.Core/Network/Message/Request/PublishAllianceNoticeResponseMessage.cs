namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class PublishAllianceNoticeResponseMessage : ServerResponseMessage
    {
        public int ErrorCode { get; set; }

        public override void Encode(ByteStream stream) => stream.WriteVInt(ErrorCode);
        public override void Decode(ByteStream stream) => ErrorCode = stream.ReadVInt();
        public override ServerMessageType GetMessageType() => ServerMessageType.PUBLISH_ALLIANCE_NOTICE_RESPONSE;
    }
}
