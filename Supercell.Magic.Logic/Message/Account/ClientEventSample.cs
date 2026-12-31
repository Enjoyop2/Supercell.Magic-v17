namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class ClientEventSample
    {
        private int m_value0 = -1;
        private long m_value8;

        public int GetValue0() => this.m_value0;
        public void SetValue0(int value) => this.m_value0 = value;

        public long GetValue8() => this.m_value8;
        public void SetValue8(long value) => this.m_value8 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value0 = stream.ReadInt();
            this.m_value8 = stream.ReadLongLong();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteInt(this.m_value0);
            stream.WriteLongLong(this.m_value8);
        }
    }
}
