namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicExpendableItem
    {
        private int m_expendableGlobalId;
        private int m_count;
        private int m_expiresAt;
        private int m_matchTypeMask;

        public LogicExpendableItem()
        {
        }

        public LogicExpendableItem(int expendableGlobalId, int count, int expiresAt, int matchTypeMask)
        {
            this.m_expendableGlobalId = expendableGlobalId;
            this.m_count = LogicMath.Max(0, count);
            this.m_expiresAt = expiresAt;
            this.m_matchTypeMask = matchTypeMask;
        }

        public int GetExpendableGlobalId() => this.m_expendableGlobalId;
        public int GetCount() => this.m_count;
        public void SetCount(int count) => this.m_count = LogicMath.Max(0, count);
        public int GetExpiresAt() => this.m_expiresAt;
        public int GetMatchTypeMask() => this.m_matchTypeMask;
        public LogicExpendableCombatItemData GetData() => LogicDataTables.GetDataById(this.m_expendableGlobalId) as LogicExpendableCombatItemData;
        public bool IsAllowed(int matchType) => (uint) matchType < 16 && (this.m_matchTypeMask & (1 << matchType)) != 0;

        internal void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_expendableGlobalId);
            encoder.WriteVInt(this.m_count);
            encoder.WriteVInt(this.m_expiresAt);
            encoder.WriteVInt(this.m_matchTypeMask);
        }

        internal void Decode(ByteStream stream)
        {
            this.m_expendableGlobalId = stream.ReadVInt();
            this.m_count = LogicMath.Max(0, stream.ReadVInt());
            this.m_expiresAt = stream.ReadVInt();
            this.m_matchTypeMask = stream.ReadVInt();
        }

        internal LogicJSONObject Save() => this.CreateJson();

        internal LogicJSONObject CreateJson()
        {
            LogicJSONObject json = new LogicJSONObject();
            LogicJSONHelper.SetInt(json, "m_expendableGlobalId", this.m_expendableGlobalId);
            LogicJSONHelper.SetInt(json, "m_count", this.m_count);
            LogicJSONHelper.SetInt(json, "m_expiresAt", this.m_expiresAt);
            LogicJSONHelper.SetInt(json, "m_matchTypeMask", this.m_matchTypeMask);
            return json;
        }

        internal void ParseJson(LogicJSONObject json)
        {
            this.m_expendableGlobalId = LogicJSONHelper.GetInt(json, "m_expendableGlobalId", 0);
            this.m_count = LogicMath.Max(0, LogicJSONHelper.GetInt(json, "m_count", 0));
            this.m_expiresAt = LogicJSONHelper.GetInt(json, "m_expiresAt", 0);
            this.m_matchTypeMask = LogicJSONHelper.GetInt(json, "m_matchTypeMask", 0);
        }

        internal void GetChecksum(ChecksumHelper helper)
        {
            helper.WriteValue("id", this.m_expendableGlobalId);
            helper.WriteValue("n", this.m_count);
            helper.WriteValue("exp", this.m_expiresAt);
            helper.WriteValue("mask", this.m_matchTypeMask);
        }
    }
}
