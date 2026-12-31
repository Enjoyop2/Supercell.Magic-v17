namespace Supercell.Magic.Servers.Core.Network.Message.Request.Stream
{
    using Supercell.Magic.Titan.DataStream;

    public class CreateReplayStreamRequestMessage : ServerRequestMessage
    {
        public string JSON { get; set; }
        public long WarId { get; set; }
        public long LiveReplayId { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteString(this.JSON);
            if (this.SenderType == ServerCore.WAR)
            {
                stream.WriteLongLong(this.WarId);
                stream.WriteLongLong(this.LiveReplayId);
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.JSON = stream.ReadString(900000);
            if (this.SenderType == ServerCore.WAR)
            {
                this.WarId = stream.ReadLongLong();
                this.LiveReplayId = stream.ReadLongLong();
            }
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.CREATE_REPLAY_STREAM_REQUEST;
        }
    }
}