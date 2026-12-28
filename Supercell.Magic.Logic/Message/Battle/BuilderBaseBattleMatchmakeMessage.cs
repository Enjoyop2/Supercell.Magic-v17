namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Message;

    public sealed class BuilderBaseBattleMatchmakeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17602;

        public BuilderBaseBattleMatchmakeMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;
    }
}
