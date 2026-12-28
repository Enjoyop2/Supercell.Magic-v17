namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    // v17.360.13 0x100CBF4F4 / 0x100CBF4F8 (empty payload)
    public sealed class UnpublishAllianceNoticeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19249;

        public UnpublishAllianceNoticeMessage() : this(0) { }
        public UnpublishAllianceNoticeMessage(short messageVersion) : base(messageVersion) { }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 11;
    }
}
