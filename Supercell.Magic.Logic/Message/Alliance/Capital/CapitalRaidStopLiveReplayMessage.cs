namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidStopLiveReplayMessage (0x100d4122c / 0x100d41230).</summary>
    public sealed class CapitalRaidStopLiveReplayMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18042;

        public CapitalRaidStopLiveReplayMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 63;
    }
}
