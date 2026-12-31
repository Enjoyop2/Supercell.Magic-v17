namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class ClientEventCounters
    {
        private readonly long[] m_values = { -1, -1, -1, -1, -1, -1, -1, -1, -1, 0 };

        public long GetValue(int index) => this.m_values[index];
        public void SetValue(int index, long value) => this.m_values[index] = value;

        public void Decode(ByteStream stream)
        {
            for (int i = 0; i < this.m_values.Length; i++)
                this.m_values[i] = stream.ReadLongLong();
        }

        public void Encode(ByteStream stream)
        {
            foreach (long value in this.m_values)
                stream.WriteLongLong(value);
        }
    }
}
