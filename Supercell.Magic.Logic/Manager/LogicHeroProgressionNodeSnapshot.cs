namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;

    // The settings of a node when it was opened. They stay valid when a later event no longer has the node.
    internal sealed class LogicHeroProgressionNodeSnapshot
    {
        private int m_sub;
        private LogicData m_rd;
        private int m_ra;
        private int m_mt = -1;
        private LogicHeroData m_mh;
        private int m_mel;
        private LogicTaskData m_td;
        private int m_sr;
        private int m_rgc;
        private LogicCharacterItemData m_qe;
        private int m_tds;

        internal int GetNodeSubType() => this.m_sub;
        internal LogicData GetRewardData() => this.m_rd;
        internal int GetRewardAmount() => this.m_ra;
        internal int GetMilestoneType() => this.m_mt;
        internal LogicHeroData GetMilestoneHero() => this.m_mh;
        internal int GetMilestoneEquipmentLevel() => this.m_mel;
        internal LogicTaskData GetQuestTaskData() => this.m_td;
        internal int GetQuestStarsRequired() => this.m_sr;
        internal int GetReactivationGemCost() => this.m_rgc;
        internal LogicCharacterItemData GetQuestEquipment() => this.m_qe;
        internal void SetQuestEquipment(LogicCharacterItemData value) => this.m_qe = value;
        internal int GetDuration() => this.m_tds;

        internal void SetReward(int nodeSubType, LogicDataSlot reward, int milestoneType, LogicHeroData milestoneHero, int milestoneEquipmentLevel, int duration)
        {
            this.m_sub = nodeSubType;
            this.m_rd = reward?.GetData();
            this.m_ra = reward?.GetCount() ?? 0;
            this.m_mt = milestoneType;
            this.m_mh = milestoneHero;
            this.m_mel = milestoneEquipmentLevel;
            this.m_tds = duration;
        }

        internal void SetQuest(LogicTaskData questTaskData, int questStarsRequired, int reactivationGemCost, LogicCharacterItemData questEquipment, int duration)
        {
            this.m_td = questTaskData;
            this.m_sr = questStarsRequired;
            this.m_rgc = reactivationGemCost;
            this.m_qe = questEquipment;
            this.m_tds = duration;
        }

        internal void Load(LogicJSONObject json, int nodeType)
        {
            this.m_tds = LogicJSONHelper.GetInt(json, "tds", 0);

            if (nodeType != LogicHeroProgressionNode.TYPE_REWARD)
            {
                this.m_td = LogicJSONHelper.GetLogicData(json, "td", null) as LogicTaskData;
                this.m_sr = LogicJSONHelper.GetInt(json, "sr", 0);
                this.m_rgc = LogicJSONHelper.GetInt(json, "rgc", 0);
                this.m_qe = LogicJSONHelper.GetLogicData(json, "qe", null) as LogicCharacterItemData;
            }
            else
            {
                this.m_sub = LogicJSONHelper.GetInt(json, "sub", 0);
                this.m_rd = LogicJSONHelper.GetLogicData(json, "rd", null);
                this.m_ra = LogicJSONHelper.GetInt(json, "ra", 0);
                this.m_mt = LogicJSONHelper.GetInt(json, "mt", -1);
                this.m_mh = LogicJSONHelper.GetLogicData(json, "mh", null) as LogicHeroData;
                this.m_mel = LogicJSONHelper.GetInt(json, "mel", 0);
            }
        }

        internal LogicJSONObject Save()
        {
            LogicJSONObject json = new LogicJSONObject();
            json.Put("tds", new LogicJSONNumber(this.m_tds));
            json.Put("sub", new LogicJSONNumber(this.m_sub));
            json.Put("rd", new LogicJSONNumber(this.m_rd?.GetGlobalID() ?? 0));
            json.Put("ra", new LogicJSONNumber(this.m_ra));
            json.Put("mt", new LogicJSONNumber(this.m_mt));
            json.Put("mh", new LogicJSONNumber(this.m_mh?.GetGlobalID() ?? 0));
            json.Put("mel", new LogicJSONNumber(this.m_mel));
            json.Put("td", new LogicJSONNumber(this.m_td?.GetGlobalID() ?? 0));
            json.Put("sr", new LogicJSONNumber(this.m_sr));
            json.Put("rgc", new LogicJSONNumber(this.m_rgc));
            json.Put("qe", new LogicJSONNumber(this.m_qe?.GetGlobalID() ?? 0));
            return json;
        }
    }
}
