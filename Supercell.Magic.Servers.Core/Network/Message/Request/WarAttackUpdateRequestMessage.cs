namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarAttackUpdateRequestMessage : ServerRequestMessage
    {
        public const int REVEAL = 1;
        public const int ABORT = 2;
        public const int FINISH = 3;

        public int Action { get; set; }
        public long ClanId { get; set; }
        public long WarId { get; set; }
        public long LiveReplayId { get; set; }
        public int Timestamp { get; set; }
        public int Stars { get; set; }
        public int Destruction { get; set; }
        public int Duration { get; set; }
        public string Replay { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_ATTACK_UPDATE_REQUEST;

        public override void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.Action);
            stream.WriteLongLong(this.ClanId);
            stream.WriteLongLong(this.WarId);
            stream.WriteLongLong(this.LiveReplayId);
            stream.WriteInt(this.Timestamp);
            if (this.Action == FINISH)
            {
                stream.WriteVInt(this.Stars);
                stream.WriteVInt(this.Destruction);
                stream.WriteVInt(this.Duration);
                stream.WriteString(this.Replay);
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.Action = stream.ReadVInt();
            this.ClanId = stream.ReadLongLong();
            this.WarId = stream.ReadLongLong();
            this.LiveReplayId = stream.ReadLongLong();
            this.Timestamp = stream.ReadInt();
            if (this.Action == FINISH)
            {
                this.Stars = stream.ReadVInt();
                this.Destruction = stream.ReadVInt();
                this.Duration = stream.ReadVInt();
                this.Replay = stream.ReadString(900000);
            }
        }
    }
}
