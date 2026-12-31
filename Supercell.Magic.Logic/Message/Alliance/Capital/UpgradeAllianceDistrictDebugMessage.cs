namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class UpgradeAllianceDistrictDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18869;

        public UpgradeAllianceDistrictDebugMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
