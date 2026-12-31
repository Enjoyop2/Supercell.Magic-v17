namespace Supercell.Magic.Logic.Message.Debug
{
    using Supercell.Magic.Titan.Message;

    public sealed class GameDebugReportMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28305;

        private string m_report = string.Empty;

        public GameDebugReportMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetReport() => this.m_report;

        public void SetReport(string value) => this.m_report = value;

        public override void Decode()
        {
            base.Decode();
            this.m_report = this.m_stream.ReadStringReference(2048) ?? string.Empty;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_report);
        }
    }
}
