namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicAvatarPrivacyPreferences
    {
        public int Flags { get; set; }

        public void Decode(ByteStream stream)
        {
            this.Flags = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.Flags);
        }

        internal void Load(LogicJSONObject json)
        {
            this.Flags = LogicJSONHelper.GetInt(json, "m_bitfield", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_bitfield", this.Flags);
        }

        public LogicAvatarPrivacyPreferences Clone()
        {
            return new LogicAvatarPrivacyPreferences
            {
                Flags = this.Flags
            };
        }
    }
}
