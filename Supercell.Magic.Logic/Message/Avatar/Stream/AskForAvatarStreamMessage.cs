namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskForAvatarStreamMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13248;

        public AskForAvatarStreamMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
