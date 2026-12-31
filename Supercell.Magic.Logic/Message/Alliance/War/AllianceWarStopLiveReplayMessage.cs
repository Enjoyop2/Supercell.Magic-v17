namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceWarStopLiveReplayMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14168;

        public AllianceWarStopLiveReplayMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;
    }
}
