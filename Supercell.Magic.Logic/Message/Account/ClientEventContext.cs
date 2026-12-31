namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class ClientEventContext
    {
        private ClientEventState m_state;
        private ClientEventCounters m_value8;
        private ClientEventCounters m_value16;
        private ClientEventDimensions m_dimensions;
        private ClientEventSample m_sample;
        private ClientEventCounters m_value40;

        public ClientEventState GetState() => this.m_state;
        public void SetState(ClientEventState value) => this.m_state = value;

        public ClientEventCounters GetValue8() => this.m_value8;
        public void SetValue8(ClientEventCounters value) => this.m_value8 = value;

        public ClientEventCounters GetValue16() => this.m_value16;
        public void SetValue16(ClientEventCounters value) => this.m_value16 = value;

        public ClientEventDimensions GetDimensions() => this.m_dimensions;
        public void SetDimensions(ClientEventDimensions value) => this.m_dimensions = value;

        public ClientEventSample GetSample() => this.m_sample;
        public void SetSample(ClientEventSample value) => this.m_sample = value;

        public ClientEventCounters GetValue40() => this.m_value40;
        public void SetValue40(ClientEventCounters value) => this.m_value40 = value;

        public void Decode(ByteStream stream)
        {
            this.m_state = stream.ReadBoolean() ? new ClientEventState() : null;
            this.m_value8 = stream.ReadBoolean() ? new ClientEventCounters() : null;
            this.m_value16 = stream.ReadBoolean() ? new ClientEventCounters() : null;
            this.m_dimensions = stream.ReadBoolean() ? new ClientEventDimensions() : null;
            this.m_sample = stream.ReadBoolean() ? new ClientEventSample() : null;
            this.m_value40 = stream.ReadBoolean() ? new ClientEventCounters() : null;

            this.m_state?.Decode(stream);
            this.m_value8?.Decode(stream);
            this.m_value16?.Decode(stream);
            this.m_dimensions?.Decode(stream);
            this.m_sample?.Decode(stream);
            this.m_value40?.Decode(stream);
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteBoolean(this.m_state != null);
            stream.WriteBoolean(this.m_value8 != null);
            stream.WriteBoolean(this.m_value16 != null);
            stream.WriteBoolean(this.m_dimensions != null);
            stream.WriteBoolean(this.m_sample != null);
            stream.WriteBoolean(this.m_value40 != null);

            this.m_state?.Encode(stream);
            this.m_value8?.Encode(stream);
            this.m_value16?.Encode(stream);
            this.m_dimensions?.Encode(stream);
            this.m_sample?.Encode(stream);
            this.m_value40?.Encode(stream);
        }
    }
}
