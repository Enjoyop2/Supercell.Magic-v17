namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicBanInformation
    {
        private int m_id;
        private int m_banType;
        private long m_expirationTime;

        public void Decode(ByteStream stream)
        {
            this.m_id = stream.ReadInt();
            this.m_banType = stream.ReadVInt();
            this.m_expirationTime = stream.ReadLongLong();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_id);
            encoder.WriteVInt(this.m_banType);
            encoder.WriteLongLong(this.m_expirationTime);
        }

        internal void Load(LogicJSONObject json)
        {
            this.m_id = LogicJSONHelper.GetInt(json, "m_id", 0);
            this.m_banType = LogicJSONHelper.GetInt(json, "m_banType", 0);
            this.m_expirationTime = json.GetJSONNumber("m_expirationTime")?.GetLongValue() ?? 0;
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_id", this.m_id);
            LogicJSONHelper.SetInt(json, "m_banType", this.m_banType);
            LogicJSONHelper.SetLong(json, "m_expirationTime", this.m_expirationTime);
        }

        public int GetId() => this.m_id;
        public void SetId(int value) => this.m_id = value;
        public int GetBanType() => this.m_banType;
        public void SetBanType(int value) => this.m_banType = value;
        public long GetExpirationTime() => this.m_expirationTime;
        public void SetExpirationTime(long value) => this.m_expirationTime = value;
    }
}
