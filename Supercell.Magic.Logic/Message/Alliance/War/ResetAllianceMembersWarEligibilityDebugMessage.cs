namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100c63fb8 / 0x100c63fbc.</summary>
    public sealed class ResetAllianceMembersWarEligibilityDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14261;

        public ResetAllianceMembersWarEligibilityDebugMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
