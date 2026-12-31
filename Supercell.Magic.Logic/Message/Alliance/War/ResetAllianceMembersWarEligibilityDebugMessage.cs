namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Message;

    public sealed class ResetAllianceMembersWarEligibilityDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14935;

        public ResetAllianceMembersWarEligibilityDebugMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
