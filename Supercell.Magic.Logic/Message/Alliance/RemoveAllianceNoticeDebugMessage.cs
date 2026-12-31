namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    public sealed class RemoveAllianceNoticeDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13836;

        public RemoveAllianceNoticeDebugMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;
    }
}
