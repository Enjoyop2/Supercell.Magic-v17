namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Logic.Message.Friend;
    using Supercell.Magic.Titan.DataStream;

    public sealed class FriendChangedMessage : ServerAccountMessage
    {
        public FriendEntry Entry { get; set; }
        public int Activity { get; set; }

        public override void Encode(ByteStream stream)
        {
            this.Entry.Encode(stream);
            stream.WriteVInt(this.Activity);
        }

        public override void Decode(ByteStream stream)
        {
            this.Entry = new FriendEntry();
            this.Entry.Decode(stream);
            this.Activity = stream.ReadVInt();
        }

        public override ServerMessageType GetMessageType() => ServerMessageType.FRIEND_CHANGED;
    }
}
