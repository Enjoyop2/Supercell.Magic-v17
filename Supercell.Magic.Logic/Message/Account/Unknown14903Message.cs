namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class Unknown14903Message : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14903;

        public Unknown14903Message() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;
    }
}
