namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarAttackUpdateResponseMessage : ServerResponseMessage
    {
        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_ATTACK_UPDATE_RESPONSE;
        public override void Encode(ByteStream stream) { }
        public override void Decode(ByteStream stream) { }
    }
}
