namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 getMessageType at 0x100cca85c.</summary>
    public sealed class AllianceWarLockWarParticipantsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17999;

        public AllianceWarLockWarParticipantsMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
