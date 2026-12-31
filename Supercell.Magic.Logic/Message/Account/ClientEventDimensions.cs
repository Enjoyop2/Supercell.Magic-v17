namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class ClientEventDimensions
    {
        private int m_value0;
        private int m_value4;
        private int m_value8;
        private int m_value12;

        public int GetValue0() => this.m_value0;
        public void SetValue0(int value) => this.m_value0 = value;

        public int GetValue4() => this.m_value4;
        public void SetValue4(int value) => this.m_value4 = value;

        public int GetValue8() => this.m_value8;
        public void SetValue8(int value) => this.m_value8 = value;

        public int GetValue12() => this.m_value12;
        public void SetValue12(int value) => this.m_value12 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value0 = stream.ReadVInt();
            this.m_value4 = stream.ReadVInt();
            this.m_value8 = stream.ReadVInt();
            this.m_value12 = stream.ReadVInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_value0);
            stream.WriteVInt(this.m_value4);
            stream.WriteVInt(this.m_value8);
            stream.WriteVInt(this.m_value12);
        }
    }
}
