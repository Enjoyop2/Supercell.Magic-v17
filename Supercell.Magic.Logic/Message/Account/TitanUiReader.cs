namespace Supercell.Magic.Logic.Message.Account
{
    using System;
    using Supercell.Magic.Titan.DataStream;

    // Presence bits span intervening fields.
    internal sealed class TitanUiReader : TitanUiSerializer
    {
        private readonly ByteStream m_stream;
        private int m_mask;
        private byte m_flags;

        internal TitanUiReader(ByteStream stream)
        {
            this.m_stream = stream;
        }

        private bool ReadBoolean()
        {
            if (this.m_mask == 0)
            {
                this.m_flags = this.m_stream.ReadByte();
                this.m_mask = 1;
            }

            bool value = (this.m_flags & this.m_mask) != 0;
            this.m_mask = (this.m_mask << 1) & 255;
            return value;
        }

        public override void Serialize(ref bool value) => value = this.ReadBoolean();

        public override void Serialize(ref int value) => value = this.ReadBoolean() ? this.m_stream.ReadVInt() : 0;

        public override void Serialize(ref float value) => value = this.ReadBoolean() ? BitConverter.Int32BitsToSingle(this.m_stream.ReadInt()) : 0;

        public override void Serialize(ref string value) => value = this.ReadBoolean() ? this.m_stream.ReadStringReference(900000) : string.Empty;
    }
}
