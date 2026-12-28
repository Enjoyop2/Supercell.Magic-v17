namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    // Game.i64 v17.360.13 encode at 0x100d9d708.
    public sealed class LiveReplayEndedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20377;

        public LiveReplayEndedMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
