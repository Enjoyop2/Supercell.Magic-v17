namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class TencentAntiAddictionInstruction
    {
        private int m_value8;
        private string m_value16 = string.Empty;
        private string m_value32 = string.Empty;
        private string m_value48 = string.Empty;
        private int m_value64;
        private string m_value72 = string.Empty;

        public int GetValue8() => this.m_value8;
        public void SetValue8(int value) => this.m_value8 = value;

        public string GetValue16() => this.m_value16;
        public void SetValue16(string value) => this.m_value16 = value;

        public string GetValue32() => this.m_value32;
        public void SetValue32(string value) => this.m_value32 = value;

        public string GetValue48() => this.m_value48;
        public void SetValue48(string value) => this.m_value48 = value;

        public int GetValue64() => this.m_value64;
        public void SetValue64(int value) => this.m_value64 = value;

        public string GetValue72() => this.m_value72;
        public void SetValue72(string value) => this.m_value72 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value8 = stream.ReadVInt();
            this.m_value16 = stream.ReadStringReference(900000);
            this.m_value32 = stream.ReadStringReference(900000);
            this.m_value48 = stream.ReadStringReference(900000);
            this.m_value64 = stream.ReadVInt();
            this.m_value72 = stream.ReadStringReference(900000);
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_value8);
            stream.WriteStringReference(this.m_value16 ?? string.Empty);
            stream.WriteStringReference(this.m_value32 ?? string.Empty);
            stream.WriteStringReference(this.m_value48 ?? string.Empty);
            stream.WriteVInt(this.m_value64);
            stream.WriteStringReference(this.m_value72 ?? string.Empty);
        }
    }
}
