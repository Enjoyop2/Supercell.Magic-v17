namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 UpgradeAllianceDistrictDebugMessage (0x100c6eb40 / 0x100c6eb44).</summary>
    public sealed class UpgradeAllianceDistrictDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19944;

        public UpgradeAllianceDistrictDebugMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
