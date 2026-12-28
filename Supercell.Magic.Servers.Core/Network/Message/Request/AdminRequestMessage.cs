namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class AdminRequestMessage : ServerRequestMessage
    {
        public AdminOperation Operation { get; set; }
        public long Player { get; set; }
        public long Clan { get; set; }
        public int Level { get; set; }
        public int Experience { get; set; }
        public override ServerMessageType GetMessageType() => ServerMessageType.ADMIN_REQUEST;

        public override void Encode(ByteStream stream)
        {
            stream.WriteVInt((int)Operation);
            stream.WriteLongLong(Player);
            stream.WriteLongLong(Clan);
            stream.WriteVInt(Level);
            stream.WriteVInt(Experience);
        }

        public override void Decode(ByteStream stream)
        {
            Operation = (AdminOperation)stream.ReadVInt();
            Player = stream.ReadLongLong();
            Clan = stream.ReadLongLong();
            Level = stream.ReadVInt();
            Experience = stream.ReadVInt();
        }
    }
}
