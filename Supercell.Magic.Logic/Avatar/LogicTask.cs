namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicTask
    {
        public LogicData Data { get; set; }
        public int InstanceId { get; set; }
        public int Points { get; set; }
        public int Duration { get; set; }
        public int Quantity { get; set; }
        public int Quantity2 { get; set; }
        public int DataParam { get; set; }
        public int DataParam2 { get; set; }

        public LogicTaskData GetTaskData()
        {
            return (LogicTaskData) this.Data;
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

        /// <summary>A unit or a hero.</summary>
        public LogicCombatItemData GetCharacterParam()
        {
            LogicData data = LogicDataTables.GetDataById(this.DataParam);

            if (data == null || data.GetDataType() != LogicDataType.CHARACTER && data.GetDataType() != LogicDataType.HERO)
            {
                data = LogicDataTables.GetDataById(this.DataParam2);
            }

            return data != null && (data.GetDataType() == LogicDataType.CHARACTER || data.GetDataType() == LogicDataType.HERO) ? (LogicCombatItemData) data : null;
        }

        /// <summary>A hero item. It can only be the first parameter.</summary>
        public LogicData GetEquipmentParam()
        {
            LogicData data = LogicDataTables.GetDataById(this.DataParam);
            return data != null && data.GetDataType() == LogicDataType.CHARACTER_ITEM ? data : null;
        }

        private LogicData GetParamOfType(LogicDataType type)
        {
            LogicData data = LogicDataTables.GetDataById(this.DataParam);

            if (data == null || data.GetDataType() != type)
            {
                data = LogicDataTables.GetDataById(this.DataParam2);
            }

            return data != null && data.GetDataType() == type ? data : null;
        }

        public void Decode(ByteStream stream)
        {
            this.Data = ByteStreamHelper.ReadDataReference(stream);
            this.InstanceId = stream.ReadInt();
            this.Points = stream.ReadVInt();
            this.Duration = stream.ReadVInt();
            this.Quantity = stream.ReadVInt();
            this.Quantity2 = stream.ReadVInt();
            this.DataParam = stream.ReadVInt();
            this.DataParam2 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.Data);
            encoder.WriteInt(this.InstanceId);
            encoder.WriteVInt(this.Points);
            encoder.WriteVInt(this.Duration);
            encoder.WriteVInt(this.Quantity);
            encoder.WriteVInt(this.Quantity2);
            encoder.WriteVInt(this.DataParam);
            encoder.WriteVInt(this.DataParam2);
        }

        internal void Load(LogicJSONObject json)
        {
            this.Data = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(json, "did", 0));
            this.InstanceId = LogicJSONHelper.GetInt(json, "iid", 0);
            this.Points = LogicJSONHelper.GetInt(json, "pts", 0);
            this.Duration = LogicJSONHelper.GetInt(json, "dur", 0);
            this.Quantity = LogicJSONHelper.GetInt(json, "qt", 0);
            this.Quantity2 = LogicJSONHelper.GetInt(json, "qt2", 0);
            this.DataParam = LogicJSONHelper.GetInt(json, "dt1", 0);
            this.DataParam2 = LogicJSONHelper.GetInt(json, "dt2", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            json.Put("did", new LogicJSONNumber(this.Data?.GetGlobalID() ?? 0));
            LogicJSONHelper.SetInt(json, "iid", this.InstanceId);
            LogicJSONHelper.SetInt(json, "pts", this.Points);
            LogicJSONHelper.SetInt(json, "dur", this.Duration);
            LogicJSONHelper.SetInt(json, "qt", this.Quantity);
            LogicJSONHelper.SetInt(json, "qt2", this.Quantity2);
            LogicJSONHelper.SetInt(json, "dt1", this.DataParam);
            LogicJSONHelper.SetInt(json, "dt2", this.DataParam2);
        }
    }
}
