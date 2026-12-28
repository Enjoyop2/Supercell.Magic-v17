namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public class ReportUserStatusMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20911;

        private int m_value144;
        private int m_value148;

        public ReportUserStatusMessage() : this(0)
        {
            // ReportUserStatusMessage.
        }

        public ReportUserStatusMessage(short messageVersion) : base(messageVersion)
        {
            // ReportUserStatusMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_value144 = this.m_stream.ReadInt();
            this.m_value148 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_value144);
            this.m_stream.WriteInt(this.m_value148);
        }

        public override short GetMessageType()
        {
            return ReportUserStatusMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value144 = 0;
            this.m_value148 = 0;
        }
    }
}