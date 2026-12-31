namespace Supercell.Magic.Logic.Message.Debug
{
    using Supercell.Magic.Titan.Message;

    public sealed class Unknown17708Message : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17708;

        public Unknown17708Message() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
