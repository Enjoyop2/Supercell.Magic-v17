namespace Supercell.Magic.Logic.Message.Facebook
{
    using Supercell.Magic.Titan.Message;

    public sealed class UnbindFacebookAccountMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12647;

        public UnbindFacebookAccountMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 30;
    }
}
