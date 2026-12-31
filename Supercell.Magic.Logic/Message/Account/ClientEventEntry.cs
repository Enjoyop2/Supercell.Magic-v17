namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class ClientEventEntry
    {
        private string m_value0 = string.Empty;
        private long m_value16;
        private long m_value24;
        private long m_value32;
        private ClientEventContext m_context;

        private readonly ClientEventAttributes m_attributes = new ClientEventAttributes();

        public ClientEventAttributes GetAttributes() => this.m_attributes;

        public string GetValue0() => this.m_value0;
        public void SetValue0(string value) => this.m_value0 = value;

        public long GetValue16() => this.m_value16;
        public void SetValue16(long value) => this.m_value16 = value;

        public long GetValue24() => this.m_value24;
        public void SetValue24(long value) => this.m_value24 = value;

        public long GetValue32() => this.m_value32;
        public void SetValue32(long value) => this.m_value32 = value;

        public ClientEventContext GetContext() => this.m_context;
        public void SetContext(ClientEventContext value) => this.m_context = value;

        public void Decode(ByteStream stream)
        {
            this.m_value0 = ClientEventAttributes.ReadStringReference(stream, 900000);
            this.m_value16 = stream.ReadLongLong();
            this.m_value24 = stream.ReadLongLong();
            this.m_value32 = stream.ReadLongLong();
            this.m_attributes.Decode(stream, 32, 64);
            this.m_context = stream.ReadBoolean() ? new ClientEventContext() : null;
            this.m_context?.Decode(stream);
        }

        public void Encode(ByteStream stream)
        {
            ClientEventAttributes.WritePrefix(stream, this.m_value0 ?? string.Empty, 32);
            stream.WriteLongLong(this.m_value16);
            stream.WriteLongLong(this.m_value24);
            stream.WriteLongLong(this.m_value32);
            this.m_attributes.Encode(stream, 32, 64, isEventEntry: true);
            stream.WriteBoolean(this.m_context != null);
            this.m_context?.Encode(stream);
        }
    }
}
