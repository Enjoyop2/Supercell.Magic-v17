namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Titan.DataStream;

    // Only Home sends these after executing the native command. Stream owns the points.
    public sealed class ClanGamesActionMessage : ServerAccountMessage
    {
        public LogicCommandType Action { get; set; }
        public long Player { get; set; }
        public int Event { get; set; }
        public int TaskId { get; set; }
        public int Progress { get; set; }
        public int Expiration { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.CLAN_GAMES_ACTION;

        public override void Encode(ByteStream stream)
        {
            stream.WriteVInt((int)this.Action);
            stream.WriteLongLong(this.Player);
            stream.WriteInt(this.Event);
            stream.WriteInt(this.TaskId);
            stream.WriteInt(this.Progress);
            stream.WriteInt(this.Expiration);
        }

        public override void Decode(ByteStream stream)
        {
            this.Action = (LogicCommandType)stream.ReadVInt();
            this.Player = stream.ReadLongLong();
            this.Event = stream.ReadInt();
            this.TaskId = stream.ReadInt();
            this.Progress = stream.ReadInt();
            this.Expiration = stream.ReadInt();
        }
    }
}
