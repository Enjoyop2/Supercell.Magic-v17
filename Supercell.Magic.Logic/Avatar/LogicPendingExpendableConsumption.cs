namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicPendingExpendableConsumption
    {
        private int m_expendableGlobalId;
        private int m_matchType;
        private int m_count;

        public LogicPendingExpendableConsumption()
        {
        }

        public LogicPendingExpendableConsumption(LogicData data, int matchType, int count)
        {
            this.m_expendableGlobalId = data?.GetGlobalID() ?? 0;
            this.m_matchType = matchType;
            this.m_count = LogicMath.Max(0, count);
        }

        public LogicData GetData() => LogicDataTables.GetDataById(this.m_expendableGlobalId);
        public int GetLevel() => this.m_matchType;
        public int GetCount() => this.m_count;
        public void SetCount(int count) => this.m_count = LogicMath.Max(0, count);

        internal void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_expendableGlobalId);
            encoder.WriteVInt(this.m_matchType);
            encoder.WriteVInt(this.m_count);
        }

        internal void Decode(ByteStream stream)
        {
            this.m_expendableGlobalId = stream.ReadVInt();
            this.m_matchType = stream.ReadVInt();
            this.m_count = LogicMath.Max(0, stream.ReadVInt());
        }

        internal LogicJSONObject CreateJson()
        {
            LogicJSONObject json = new LogicJSONObject();
            LogicJSONHelper.SetInt(json, "m_expendableGlobalId", this.m_expendableGlobalId);
            LogicJSONHelper.SetInt(json, "m_matchType", this.m_matchType);
            LogicJSONHelper.SetInt(json, "m_count", this.m_count);
            return json;
        }

        internal void ParseJson(LogicJSONObject json)
        {
            this.m_expendableGlobalId = LogicJSONHelper.GetInt(json, "m_expendableGlobalId", 0);
            this.m_matchType = LogicJSONHelper.GetInt(json, "m_matchType", 0);
            this.m_count = LogicMath.Max(0, LogicJSONHelper.GetInt(json, "m_count", 0));
        }
    }
}
