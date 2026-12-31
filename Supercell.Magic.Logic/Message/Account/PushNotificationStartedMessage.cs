namespace Supercell.Magic.Logic.Message.Account
{
    public sealed class PushNotificationStartedMessage : BasePushNotificationMessage
    {
        public const int MESSAGE_TYPE = 38101;

        public PushNotificationStartedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
