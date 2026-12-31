namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class CapitalChangedMessage : ServerAccountMessage
    {
        public override ServerMessageType GetMessageType() => ServerMessageType.CAPITAL_CHANGED;
        public override void Encode(ByteStream stream) { }
        public override void Decode(ByteStream stream) { }
    }
}
