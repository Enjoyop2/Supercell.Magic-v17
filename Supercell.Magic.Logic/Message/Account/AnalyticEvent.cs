namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class AnalyticEvent
    {
        private string m_value0 = string.Empty;
        private string m_value16;

        public string GetValue0() => this.m_value0;
        public void SetValue0(string value) => this.m_value0 = value;

        public string GetValue16() => this.m_value16;
        public void SetValue16(string value) => this.m_value16 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value0 = stream.ReadStringReference(1024);
            this.m_value16 = stream.ReadString(10240);
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteStringReference(this.m_value0 ?? string.Empty);
            stream.WriteString(this.m_value16);
        }
    }
}
