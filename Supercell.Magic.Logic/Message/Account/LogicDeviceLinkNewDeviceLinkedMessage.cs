namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class LogicDeviceLinkNewDeviceLinkedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29257;

        private string m_deviceName = string.Empty;

        public LogicDeviceLinkNewDeviceLinkedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetDeviceName() => this.m_deviceName;

        public void SetDeviceName(string value) => this.m_deviceName = value;

        public override void Decode()
        {
            base.Decode();
            this.m_deviceName = this.m_stream.ReadStringReference(900000) ?? string.Empty;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_deviceName);
        }
    }
}
