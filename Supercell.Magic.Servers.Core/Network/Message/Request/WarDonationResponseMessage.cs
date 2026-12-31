namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarDonationResponseMessage : ServerResponseMessage
    {
        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_DONATION_RESPONSE;
        public int Expires { get; set; }

        public override void Encode(ByteStream stream) => stream.WriteInt(this.Expires);
        public override void Decode(ByteStream stream) => this.Expires = stream.ReadInt();
    }
}
