namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskForBookmarksListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15450;

        public AskForBookmarksListMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
