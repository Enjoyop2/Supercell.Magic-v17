namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 ResetAllianceDistrictDebugMessage (0x100c630cc / 0x100c630d0).</summary>
    public sealed class ResetAllianceDistrictDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12422;

        public ResetAllianceDistrictDebugMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;
    }
}
