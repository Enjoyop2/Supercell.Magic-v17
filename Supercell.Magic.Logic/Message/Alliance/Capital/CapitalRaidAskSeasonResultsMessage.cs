namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidAskSeasonResultsMessage (0x100d24cf0 / 0x100d24cf4).</summary>
    public sealed class CapitalRaidAskSeasonResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10482;

        public CapitalRaidAskSeasonResultsMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
