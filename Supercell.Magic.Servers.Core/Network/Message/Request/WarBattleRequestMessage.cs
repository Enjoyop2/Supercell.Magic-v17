namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarBattleRequestMessage : ServerRequestMessage
    {
        public PrepareWarBattleMessage Battle { get; set; }
        public LogicClientAvatar Player { get; set; }
        public long LiveReplayId { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_BATTLE_REQUEST;

        public override void Encode(ByteStream stream)
        {
            this.Battle.Encode(stream);
            this.Player.Encode(stream);
            stream.WriteLongLong(this.LiveReplayId);
        }

        public override void Decode(ByteStream stream)
        {
            this.Battle = new PrepareWarBattleMessage();
            this.Battle.Decode(stream);
            this.Player = new LogicClientAvatar();
            this.Player.Decode(stream);
            this.LiveReplayId = stream.ReadLongLong();
        }
    }
}
