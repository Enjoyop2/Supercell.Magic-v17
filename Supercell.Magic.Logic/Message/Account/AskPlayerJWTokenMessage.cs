namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskPlayerJWTokenMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19756;

        public AskPlayerJWTokenMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
