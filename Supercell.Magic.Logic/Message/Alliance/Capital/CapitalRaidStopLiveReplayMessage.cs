namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class CapitalRaidStopLiveReplayMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10265;

        public CapitalRaidStopLiveReplayMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 63;
    }
}
