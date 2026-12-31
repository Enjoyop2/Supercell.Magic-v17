namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class MaintenanceInboundMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20171;

        private int m_secondsUntilMaintenance;

        public MaintenanceInboundMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public int GetSecondsUntilMaintenance() => this.m_secondsUntilMaintenance;

        public void SetSecondsUntilMaintenance(int value) => this.m_secondsUntilMaintenance = value;

        public override void Decode()
        {
            base.Decode();
            this.m_secondsUntilMaintenance = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_secondsUntilMaintenance);
        }
    }
}
