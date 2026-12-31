namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    public sealed class LiveReplayEndedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20377;

        public LiveReplayEndedMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
