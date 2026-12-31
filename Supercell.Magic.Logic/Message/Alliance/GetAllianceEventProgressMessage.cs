namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    public sealed class GetAllianceEventProgressMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17086;

        public GetAllianceEventProgressMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
