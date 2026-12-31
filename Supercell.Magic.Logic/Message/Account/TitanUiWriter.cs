namespace Supercell.Magic.Logic.Message.Account
{
    using System;
    using Supercell.Magic.Titan.DataStream;

    internal sealed class TitanUiWriter : TitanUiSerializer
    {
        private readonly ByteStream m_stream;
        private int m_mask;
        private int m_flagOffset;

        internal TitanUiWriter(ByteStream stream)
        {
            this.m_stream = stream;
        }

        private void WriteBoolean(bool value)
        {
            if (this.m_mask == 0)
            {
                this.m_flagOffset = this.m_stream.GetOffset();
                this.m_stream.WriteByte(0);
                this.m_mask = 1;
            }

            if (value)
                this.m_stream.GetByteArray()[this.m_flagOffset] |= (byte) this.m_mask;

            this.m_mask = (this.m_mask << 1) & 255;
        }

        public override void Serialize(ref bool value) => this.WriteBoolean(value);

        public override void Serialize(ref int value)
        {
            this.WriteBoolean(value != 0);
            if (value != 0)
                this.m_stream.WriteVInt(value);
        }

        public override void Serialize(ref float value)
        {
            this.WriteBoolean(value != 0);
            if (value != 0)
                this.m_stream.WriteInt(BitConverter.SingleToInt32Bits(value));
        }

        public override void Serialize(ref string value)
        {
            this.WriteBoolean(!string.IsNullOrEmpty(value));
            if (!string.IsNullOrEmpty(value))
                this.m_stream.WriteStringReference(value);
        }
    }
}
