namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class ClientEventState
    {
        private int m_value0 = -1;
        private int m_value4 = -1;
        private bool m_value8;

        public int GetValue0() => this.m_value0;
        public void SetValue0(int value) => this.m_value0 = value;

        public int GetValue4() => this.m_value4;
        public void SetValue4(int value) => this.m_value4 = value;

        public bool GetValue8() => this.m_value8;
        public void SetValue8(bool value) => this.m_value8 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value0 = stream.ReadVInt();
            this.m_value4 = stream.ReadVInt();
            this.m_value8 = stream.ReadBoolean();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_value0);
            stream.WriteVInt(this.m_value4);
            stream.WriteBoolean(this.m_value8);
        }
    }
}
