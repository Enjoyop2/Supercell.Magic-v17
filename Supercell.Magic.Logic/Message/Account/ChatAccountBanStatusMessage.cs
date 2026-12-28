namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public class ChatAccountBanStatusMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23076;

        private int m_value156;
        private int m_value152;
        private long m_value144;

        public ChatAccountBanStatusMessage() : this(1)
        {
            // ChatAccountBanStatusMessage.
        }

        public ChatAccountBanStatusMessage(short messageVersion) : base(messageVersion)
        {
            // ChatAccountBanStatusMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_value156 = this.m_stream.ReadInt();
            this.m_value152 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadLongLong();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_value156);
            this.m_stream.WriteVInt(this.m_value152);
            this.m_stream.WriteLongLong(this.m_value144);
        }

        public override short GetMessageType()
        {
            return ChatAccountBanStatusMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value156 = 0;
            this.m_value152 = 0;
            this.m_value144 = 0;
        }
    }
}