namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceWarLockWarParticipantsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17999;

        public AllianceWarLockWarParticipantsMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
