namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class BanAcknowledgementEntry
    {
        private int m_value164;
        private string m_value144;
        private string m_value152;
        private int m_value160 = 6;

        public int GetValue164() => this.m_value164;
        public void SetValue164(int value) => this.m_value164 = value;

        public string GetValue144() => this.m_value144;
        public void SetValue144(string value) => this.m_value144 = value;

        public string GetValue152() => this.m_value152;
        public void SetValue152(string value) => this.m_value152 = value;

        public int GetValue160() => this.m_value160;
        public void SetValue160(int value) => this.m_value160 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value164 = stream.ReadInt();
            this.m_value144 = stream.ReadString(900000);
            this.m_value152 = stream.ReadString(900000);
            this.m_value160 = stream.ReadInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteInt(this.m_value164);
            stream.WriteString(this.m_value144);
            stream.WriteString(this.m_value152);
            stream.WriteInt(this.m_value160);
        }
    }
}
