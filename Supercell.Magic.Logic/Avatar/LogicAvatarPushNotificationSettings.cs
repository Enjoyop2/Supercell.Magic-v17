namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicAvatarPushNotificationSettings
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
            this.Flags = LogicJSONHelper.GetInt(json, "m_bitField", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_bitField", this.Flags);
        }

        public LogicAvatarPushNotificationSettings Clone()
        {
            return new LogicAvatarPushNotificationSettings
            {
                Flags = this.Flags
            };
        }

        public bool IsValidValue()
        {
            return this.Flags >= 0 && this.Flags < 2;
        }
    }
}
