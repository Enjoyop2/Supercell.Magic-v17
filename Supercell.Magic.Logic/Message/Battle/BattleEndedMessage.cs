namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Message;

    public sealed class BattleEndedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20284;

        public BattleEndedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 27;
    }
}
