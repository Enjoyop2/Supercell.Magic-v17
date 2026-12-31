namespace Supercell.Magic.Servers.Core.Network.Message.Core
{
    using Supercell.Magic.Titan.DataStream;

    public class PongMessage : ServerCoreMessage
    {
        public int UptimeSeconds { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteVInt(UptimeSeconds);
        }

        public override void Decode(ByteStream stream)
        {
            UptimeSeconds = stream.IsAtEnd() ? 0 : stream.ReadVInt();
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.PONG;
        }
    }
}