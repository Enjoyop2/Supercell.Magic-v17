namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class DonateToAllianceResourceSinkMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15096;

        public DonateToAllianceResourceSinkMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
