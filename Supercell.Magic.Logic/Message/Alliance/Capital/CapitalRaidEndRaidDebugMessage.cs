namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class CapitalRaidEndRaidDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15796;

        public CapitalRaidEndRaidDebugMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 63;
    }
}
