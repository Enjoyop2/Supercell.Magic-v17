namespace Supercell.Magic.Logic.Message.Account
{
    using System;
    using Supercell.Magic.Titan.DataStream;

    public sealed class SCIDAccessPolicy
    {
        private int m_value8;
        private bool m_value88;

        private readonly bool[] m_values12 = new bool[15];
        private readonly int[] m_values28 = new int[15];

        public SCIDAccessPolicy()
        {
            Array.Fill(this.m_values12, true);
        }

        public bool GetValue12(int index) => this.m_values12[index];
        public void SetValue12(int index, bool value) => this.m_values12[index] = value;
        public int GetValue28(int index) => this.m_values28[index];
        public void SetValue28(int index, int value) => this.m_values28[index] = value;

        public int GetValue8() => this.m_value8;
        public void SetValue8(int value) => this.m_value8 = value;

        public bool GetValue88() => this.m_value88;
        public void SetValue88(bool value) => this.m_value88 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value8 = stream.ReadVInt();
            int count = stream.ReadVInt();
            for (int i = 0; i < count; i++)
            {
                bool flag = stream.ReadBoolean();
                int value = stream.ReadVInt();
                if (i < this.m_values12.Length)
                {
                    this.m_values12[i] = flag;
                    this.m_values28[i] = value;
                }
            }
            this.m_value88 = stream.ReadBoolean();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_value8);
            stream.WriteVInt(this.m_values12.Length);
            for (int i = 0; i < this.m_values12.Length; i++)
            {
                stream.WriteBoolean(this.m_values12[i]);
                stream.WriteVInt(this.m_values28[i]);
            }
            stream.WriteBoolean(this.m_value88);
        }
    }
}
