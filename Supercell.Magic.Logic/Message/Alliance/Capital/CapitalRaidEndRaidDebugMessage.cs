namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidEndRaidDebugMessage (0x100d2d3bc / 0x100d2d3c0).</summary>
    public sealed class CapitalRaidEndRaidDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17260;

        public CapitalRaidEndRaidDebugMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 63;
    }
}
