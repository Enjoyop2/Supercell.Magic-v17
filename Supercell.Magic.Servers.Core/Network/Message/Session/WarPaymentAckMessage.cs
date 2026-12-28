namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarPaymentAckMessage : ServerSessionMessage
    {
        public long Token { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_PAYMENT_ACK;
        public override void Encode(ByteStream stream) => stream.WriteLongLong(this.Token);
        public override void Decode(ByteStream stream) => this.Token = stream.ReadLongLong();
    }
}
