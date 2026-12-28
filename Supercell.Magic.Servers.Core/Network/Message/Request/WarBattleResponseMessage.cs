namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Titan.DataStream;

    public sealed class WarBattleResponseMessage : ServerResponseMessage
    {
        public int FailureCode { get; set; }
        public GameWarState State { get; set; }
        public long SpectateReplayId { get; set; }
        public bool IsEnemy { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_BATTLE_RESPONSE;

        public override void Encode(ByteStream stream)
        {
            if (!this.Success)
                stream.WriteVInt(this.FailureCode);
            else if (this.State != null)
            {
                stream.WriteBoolean(true);
                this.State.Encode(stream);
            }
            else
            {
                stream.WriteBoolean(false);
                stream.WriteLongLong(this.SpectateReplayId);
                stream.WriteBoolean(this.IsEnemy);
            }
        }

        public override void Decode(ByteStream stream)
        {
            if (!this.Success)
                this.FailureCode = stream.ReadVInt();
            else if (stream.ReadBoolean())
            {
                this.State = new GameWarState();
                this.State.Decode(stream);
            }
            else
            {
                this.SpectateReplayId = stream.ReadLongLong();
                this.IsEnemy = stream.ReadBoolean();
            }
        }
    }
}
