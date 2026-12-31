namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class SetPushNotificationPermissionMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18052;

        private int m_permission;

        public SetPushNotificationPermissionMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetPermission() => this.m_permission;

        public void SetPermission(int value) => this.m_permission = value;

        public override void Decode()
        {
            base.Decode();
            this.m_permission = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_permission);
        }
    }
}
