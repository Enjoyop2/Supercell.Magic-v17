namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    public sealed class UnpublishAllianceNoticeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19857;

        public UnpublishAllianceNoticeMessage() : this(0) { }
        public UnpublishAllianceNoticeMessage(short messageVersion) : base(messageVersion) { }

        public override int GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 11;
    }
}
