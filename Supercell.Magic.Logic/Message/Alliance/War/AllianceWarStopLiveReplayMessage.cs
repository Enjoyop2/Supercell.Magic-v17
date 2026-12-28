namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100cd139c / 0x100cd13a0.</summary>
    public sealed class AllianceWarStopLiveReplayMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14168;

        public AllianceWarStopLiveReplayMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;
    }
}
