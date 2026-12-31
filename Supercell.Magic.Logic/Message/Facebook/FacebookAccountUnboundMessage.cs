namespace Supercell.Magic.Logic.Message.Facebook
{
    using Supercell.Magic.Titan.Message;

    public sealed class FacebookAccountUnboundMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23883;

        public FacebookAccountUnboundMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;
    }
}
