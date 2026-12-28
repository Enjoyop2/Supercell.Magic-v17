namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidSignupMessage (0x100d40364 / 0x100d40368).</summary>
    public sealed class CapitalRaidSignupMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13073;

        public CapitalRaidSignupMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
