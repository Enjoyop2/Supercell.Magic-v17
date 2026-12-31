namespace Supercell.Magic.Logic.Message.Debug
{
    using Supercell.Magic.Titan.Message;

    public sealed class Unknown12690Message : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12690;

        public Unknown12690Message() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
