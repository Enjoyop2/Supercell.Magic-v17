namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class AdminResponseMessage : ServerResponseMessage
    {
        public bool Live { get; set; }
        public int Count { get; set; }
        public long[] Players { get; set; } = [];
        public override ServerMessageType GetMessageType() => ServerMessageType.ADMIN_RESPONSE;

        public override void Encode(ByteStream stream)
        {
            stream.WriteBoolean(Live);
            stream.WriteInt(Count);
            stream.WriteVInt(Players.Length);
            foreach (long player in Players) stream.WriteLongLong(player);
        }

        public override void Decode(ByteStream stream)
        {
            Live = stream.ReadBoolean();
            Count = stream.ReadInt();
            int length = stream.ReadVInt();
            if (length is < 0 or > 100000) throw new System.IO.InvalidDataException();
            Players = new long[length];
            for (int i = 0; i < length; i++) Players[i] = stream.ReadLongLong();
        }
    }
}
