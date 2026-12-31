namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicAvatarPrivacyPreferences
    {
        private int m_bitfield;

        public void Decode(ByteStream stream)
        {
            this.m_bitfield = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_bitfield);
        }

        internal void Load(LogicJSONObject json)
        {
            this.m_bitfield = LogicJSONHelper.GetInt(json, "m_bitfield", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_bitfield", this.m_bitfield);
        }

        public LogicAvatarPrivacyPreferences Clone()
        {
            return new LogicAvatarPrivacyPreferences
            {
                m_bitfield = this.m_bitfield
            };
        }

        public int GetBitField() => this.m_bitfield;
        public void SetBitField(int value) => this.m_bitfield = value;
    }
}
