namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class LogicDeviceLinkMenuClosedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19671;

        public LogicDeviceLinkMenuClosedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;
    }
}
