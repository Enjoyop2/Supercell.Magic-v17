namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarRewardAckMessage : ServerAccountMessage
    {
        public long WarId { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_REWARD_ACK;
        public override void Encode(ByteStream stream) => stream.WriteLongLong(this.WarId);
        public override void Decode(ByteStream stream) => this.WarId = stream.ReadLongLong();
    }
}
