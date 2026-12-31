namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicTask
    {
        private LogicData m_data;
        private int m_instanceId;
        private int m_points;
        private int m_duration;
        private int m_quantity;
        private int m_quantity2;
        private int m_dataParam;
        private int m_dataParam2;

        public LogicTaskData GetTaskData()
        {
            return (LogicTaskData) this.m_data;
        }

        public LogicBuildingData GetBuildingParam()
        {
            return (LogicBuildingData) this.GetParamOfType(LogicDataType.BUILDING);
        }

        public LogicResourceData GetResourceParam()
        {
            return (LogicResourceData) this.GetParamOfType(LogicDataType.RESOURCE);
        }

        public LogicSpellData GetSpellParam()
        {
            return (LogicSpellData) this.GetParamOfType(LogicDataType.SPELL);
        }

        public LogicHeroData GetHeroParam()
        {
            return (LogicHeroData) this.GetParamOfType(LogicDataType.HERO);
        }

        public LogicLeagueData GetLeagueParam()
        {
            return (LogicLeagueData) this.GetParamOfType(LogicDataType.LEAGUE);
        }

        public LogicNpcData GetNpcParam()
        {
            return (LogicNpcData) this.GetParamOfType(LogicDataType.NPC);
        }

        public LogicCombatItemData GetCharacterParam()
        {
            LogicData data = LogicDataTables.GetDataById(this.m_dataParam);

            if (data == null || data.GetDataType() != LogicDataType.CHARACTER && data.GetDataType() != LogicDataType.HERO)
            {
                data = LogicDataTables.GetDataById(this.m_dataParam2);
            }

            return data != null && (data.GetDataType() == LogicDataType.CHARACTER || data.GetDataType() == LogicDataType.HERO) ? (LogicCombatItemData) data : null;
        }

        public LogicData GetEquipmentParam()
        {
            LogicData data = LogicDataTables.GetDataById(this.m_dataParam);
            return data != null && data.GetDataType() == LogicDataType.CHARACTER_ITEM ? data : null;
        }

        private LogicData GetParamOfType(LogicDataType type)
        {
            LogicData data = LogicDataTables.GetDataById(this.m_dataParam);

            if (data == null || data.GetDataType() != type)
            {
                data = LogicDataTables.GetDataById(this.m_dataParam2);
            }

            return data != null && data.GetDataType() == type ? data : null;
        }

        public void Decode(ByteStream stream)
        {
            this.m_data = ByteStreamHelper.ReadDataReference(stream);
            this.m_instanceId = stream.ReadInt();
            this.m_points = stream.ReadVInt();
            this.m_duration = stream.ReadVInt();
            this.m_quantity = stream.ReadVInt();
            this.m_quantity2 = stream.ReadVInt();
            this.m_dataParam = stream.ReadVInt();
            this.m_dataParam2 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteInt(this.m_instanceId);
            encoder.WriteVInt(this.m_points);
            encoder.WriteVInt(this.m_duration);
            encoder.WriteVInt(this.m_quantity);
            encoder.WriteVInt(this.m_quantity2);
            encoder.WriteVInt(this.m_dataParam);
            encoder.WriteVInt(this.m_dataParam2);
        }

        internal void Load(LogicJSONObject json)
        {
            this.m_data = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(json, "did", 0));
            this.m_instanceId = LogicJSONHelper.GetInt(json, "iid", 0);
            this.m_points = LogicJSONHelper.GetInt(json, "pts", 0);
            this.m_duration = LogicJSONHelper.GetInt(json, "dur", 0);
            this.m_quantity = LogicJSONHelper.GetInt(json, "qt", 0);
            this.m_quantity2 = LogicJSONHelper.GetInt(json, "qt2", 0);
            this.m_dataParam = LogicJSONHelper.GetInt(json, "dt1", 0);
            this.m_dataParam2 = LogicJSONHelper.GetInt(json, "dt2", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            json.Put("did", new LogicJSONNumber(this.m_data?.GetGlobalID() ?? 0));
            LogicJSONHelper.SetInt(json, "iid", this.m_instanceId);
            LogicJSONHelper.SetInt(json, "pts", this.m_points);
            LogicJSONHelper.SetInt(json, "dur", this.m_duration);
            LogicJSONHelper.SetInt(json, "qt", this.m_quantity);
            LogicJSONHelper.SetInt(json, "qt2", this.m_quantity2);
            LogicJSONHelper.SetInt(json, "dt1", this.m_dataParam);
            LogicJSONHelper.SetInt(json, "dt2", this.m_dataParam2);
        }

        public LogicData GetData() => this.m_data;
        public void SetData(LogicData value) => this.m_data = value;
        public int GetInstanceId() => this.m_instanceId;
        public void SetInstanceId(int value) => this.m_instanceId = value;
        public int GetPoints() => this.m_points;
        public void SetPoints(int value) => this.m_points = value;
        public int GetDuration() => this.m_duration;
        public void SetDuration(int value) => this.m_duration = value;
        public int GetQuantity() => this.m_quantity;
        public void SetQuantity(int value) => this.m_quantity = value;
        public int GetQuantity2() => this.m_quantity2;
        public void SetQuantity2(int value) => this.m_quantity2 = value;
        public int GetDataParam() => this.m_dataParam;
        public void SetDataParam(int value) => this.m_dataParam = value;
        public int GetDataParam2() => this.m_dataParam2;
        public void SetDataParam2(int value) => this.m_dataParam2 = value;
    }
}
