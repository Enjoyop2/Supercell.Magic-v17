namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarClanUpdateAckMessage : ServerAccountMessage
    {
        public long WarId { get; set; }
        public long Version { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_CLAN_UPDATE_ACK;

        public override void Encode(ByteStream stream)
        {
            stream.WriteLongLong(this.WarId);
            stream.WriteLongLong(this.Version);
        }

        public override void Decode(ByteStream stream)
        {
            this.WarId = stream.ReadLongLong();
            this.Version = stream.ReadLongLong();
        }
    }
}
