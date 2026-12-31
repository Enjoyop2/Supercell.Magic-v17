namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskTokenMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12855;

        public AskTokenMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;
    }
}
