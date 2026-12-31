namespace Supercell.Magic.Logic.Message.Account
{
    using System.IO;
    using Supercell.Magic.Titan.Message;

    public sealed class RequestBanAcknowledgementMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28075;

        private BanAcknowledgementEntry[] m_banAcknowledgements;

        public RequestBanAcknowledgementMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public BanAcknowledgementEntry[] GetBanAcknowledgements() => this.m_banAcknowledgements;
        public void SetBanAcknowledgements(BanAcknowledgementEntry[] value) => this.m_banAcknowledgements = value;

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadInt();
            if (count > (this.m_stream.GetLength() - this.m_stream.GetOffset()) / 16)
                throw new InvalidDataException("Invalid BanAcknowledgementEntry count.");

            this.m_banAcknowledgements = count < 0 ? null : new BanAcknowledgementEntry[count];
            for (int i = 0; i < count; i++)
            {
                this.m_banAcknowledgements[i] = new BanAcknowledgementEntry();
                this.m_banAcknowledgements[i].Decode(this.m_stream);
            }
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_banAcknowledgements?.Length ?? -1;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_banAcknowledgements[i].Encode(this.m_stream);
        }
    }
}
