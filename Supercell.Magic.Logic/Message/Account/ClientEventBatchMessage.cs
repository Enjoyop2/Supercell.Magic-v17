namespace Supercell.Magic.Logic.Message.Account
{
    using System;
    using Supercell.Magic.Titan.Message;

    public sealed class ClientEventBatchMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 38000;

        private long m_value144;
        private long m_value152;
        private long m_value160;
        private ClientEventContext m_context;
        private ClientEventEntry[] m_events;

        private readonly ClientEventAttributes m_attributes = new ClientEventAttributes();

        public ClientEventAttributes GetAttributes() => this.m_attributes;

        public ClientEventBatchMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public long GetValue144() => this.m_value144;
        public void SetValue144(long value) => this.m_value144 = value;

        public long GetValue152() => this.m_value152;
        public void SetValue152(long value) => this.m_value152 = value;

        public long GetValue160() => this.m_value160;
        public void SetValue160(long value) => this.m_value160 = value;

        public ClientEventContext GetContext() => this.m_context;
        public void SetContext(ClientEventContext value) => this.m_context = value;

        public ClientEventEntry[] GetEvents() => this.m_events;
        public void SetEvents(ClientEventEntry[] value) => this.m_events = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadLongLong();
            this.m_value152 = this.m_stream.ReadLongLong();
            this.m_value160 = this.m_stream.ReadLongLong();
            this.m_attributes.Decode(this.m_stream, 32, 64);
            this.m_context = this.m_stream.ReadBoolean() ? new ClientEventContext() : null;
            this.m_context?.Decode(this.m_stream);

            int count = Math.Clamp(this.m_stream.ReadVInt(), 0, 32);
            this.m_events = new ClientEventEntry[count];
            for (int i = 0; i < count; i++)
            {
                this.m_events[i] = new ClientEventEntry();
                this.m_events[i].Decode(this.m_stream);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLongLong(this.m_value144);
            this.m_stream.WriteLongLong(this.m_value152);
            this.m_stream.WriteLongLong(this.m_value160);
            this.m_attributes.Encode(this.m_stream, 32, 64);
            this.m_stream.WriteBoolean(this.m_context != null);
            this.m_context?.Encode(this.m_stream);

            int count = Math.Min(this.m_events?.Length ?? 0, 32);
            this.m_stream.WriteVInt(count);
            for (int i = 0; i < count; i++)
                this.m_events[i].Encode(this.m_stream);
        }
    }
}
