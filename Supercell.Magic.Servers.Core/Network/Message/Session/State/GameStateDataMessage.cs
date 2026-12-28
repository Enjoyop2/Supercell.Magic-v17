namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using Supercell.Magic.Titan.DataStream;

    public class GameStateDataMessage : ServerSessionMessage
    {
        public GameState State { get; set; }

        public override void Encode(ByteStream stream)
        {
            // Keep the revision outside the state payload. Several states consume optional trailing data.
            if (this.State.LastBuilderBaseAttackId != 0)
            {
                stream.WriteVInt(-1);
                stream.WriteLongLong(this.State.LastBuilderBaseAttackId);
            }
            stream.WriteVInt((int) this.State.GetGameStateType());
            this.State.Encode(stream);
        }

        public override void Decode(ByteStream stream)
        {
            int type = stream.ReadVInt();
            long attackId = 0;
            if (type == -1)
            {
                attackId = stream.ReadLongLong();
                type = stream.ReadVInt();
            }
            this.State = GameStateFactory.CreateByType((GameStateType) type);
            this.State.LastBuilderBaseAttackId = attackId;
            this.State.Decode(stream);
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.GAME_STATE_DATA;
        }
    }
}