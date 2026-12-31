namespace Supercell.Magic.Logic.Message.Battle
{
    public sealed class BuilderBaseBattleMatchmakeMessage : BaseBattleRequestMessage
    {
        public const int MESSAGE_TYPE = 17747;

        public BuilderBaseBattleMatchmakeMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;
    }
}
