namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class CapitalRaidSignupMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11701;

        public CapitalRaidSignupMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
