namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.DataStream;

    // Game sends the same avatar twice. Home needs independent attacker and defender inventories.
    public sealed class GameReengagementAttackState : GameState
    {
        public LogicClientAvatar HomeOwnerAvatar { get; set; }

        public override void Encode(ByteStream stream)
        {
            base.Encode(stream);
            this.HomeOwnerAvatar.Encode(stream);
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.HomeOwnerAvatar = new LogicClientAvatar();
            this.HomeOwnerAvatar.Decode(stream);
        }

        public override GameStateType GetGameStateType() => GameStateType.REENGAGEMENT_ATTACK;
    }
}
