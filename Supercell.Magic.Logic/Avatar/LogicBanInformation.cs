namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicBanInformation
    {
        public int Id { get; set; }
        public int BanType { get; set; }
        public long ExpirationTime { get; set; }

        public void Decode(ByteStream stream)
        {
            this.Id = stream.ReadInt();
            this.BanType = stream.ReadVInt();
            this.ExpirationTime = stream.ReadLongLong();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.Id);
            encoder.WriteVInt(this.BanType);
            encoder.WriteLongLong(this.ExpirationTime);
        }

        internal void Load(LogicJSONObject json)
        {
            this.Id = LogicJSONHelper.GetInt(json, "m_id", 0);
            this.BanType = LogicJSONHelper.GetInt(json, "m_banType", 0);
            this.ExpirationTime = LogicJSONHelper.GetLong(json, "m_expirationTime", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_id", this.Id);
            LogicJSONHelper.SetInt(json, "m_banType", this.BanType);
            LogicJSONHelper.SetLong(json, "m_expirationTime", this.ExpirationTime);
        }
    }
}
