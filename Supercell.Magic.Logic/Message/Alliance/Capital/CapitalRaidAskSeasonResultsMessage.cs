namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class CapitalRaidAskSeasonResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11409;

        public CapitalRaidAskSeasonResultsMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
