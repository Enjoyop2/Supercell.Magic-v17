namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicAvatarPushNotificationSettings
    {
        private int m_bitField;

        public void Decode(ByteStream stream)
        {
            this.m_bitField = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_bitField);
        }

        internal void Load(LogicJSONObject json)
        {
            this.m_bitField = LogicJSONHelper.GetInt(json, "m_bitField", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_bitField", this.m_bitField);
        }

        public LogicAvatarPushNotificationSettings Clone()
        {
            return new LogicAvatarPushNotificationSettings
            {
                m_bitField = this.m_bitField
            };
        }

        public bool IsValidValue()
        {
            return this.m_bitField >= 0 && this.m_bitField < 2;
        }

        public int GetBitField() => this.m_bitField;
        public void SetBitField(int value) => this.m_bitField = value;
    }
}
