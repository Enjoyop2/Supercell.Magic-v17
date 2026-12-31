namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class LogicDeviceLinkCodeRequestMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12444;

        public LogicDeviceLinkCodeRequestMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
