namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public class AllianceRankingEntry : RankingEntry
    {
        public const string JSON_ATTRIBUTE_BADGE_ID = "badgeId";
        public const string JSON_ATTRIBUTE_EXP_LEVEL = "xpLvl";
        public const string JSON_ATTRIBUTE_MEMBER_COUNT = "memberCnt";
        public const string JSON_ATTRIBUTE_ORIGIN = "origin";

        private int m_allianceBadgeData;
        private int m_expLevel;
        private int m_numberOfMembers;

        private LogicData m_region;

        public AllianceRankingEntry()
        {
            this.m_allianceBadgeData = -1;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_allianceBadgeData);
            encoder.WriteInt(this.m_numberOfMembers);
            ByteStreamHelper.WriteDataReference(encoder, this.m_region);
            encoder.WriteInt(this.m_expLevel);
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_allianceBadgeData = stream.ReadInt();
            this.m_numberOfMembers = stream.ReadInt();
            this.m_region = ByteStreamHelper.ReadDataReference(stream);
            this.m_expLevel = stream.ReadInt();
        }

        public override RankingEntry Clone()
        {
            AllianceRankingEntry clone = new AllianceRankingEntry();

            clone.SetId(this.GetId().Clone());
            clone.SetName(this.GetName());
            clone.SetOrder(this.GetOrder());
            clone.SetScore(this.GetScore());
            clone.SetPreviousOrder(this.GetPreviousOrder());

            clone.m_allianceBadgeData = this.m_allianceBadgeData;
            clone.m_numberOfMembers = this.m_numberOfMembers;
            clone.m_region = this.m_region;
            clone.m_expLevel = this.m_expLevel;

            return clone;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceBadgeData = -1;
            this.m_numberOfMembers = 0;
            this.m_region = null;
            this.m_expLevel = 0;
        }

        public int GetAllianceBadgeData()
        {
            return this.m_allianceBadgeData;
        }

        public void SetAllianceBadgeData(int value)
        {
            this.m_allianceBadgeData = value;
        }

        public int GetNumberOfMembers()
        {
            return this.m_numberOfMembers;
        }

        public void SetNumberOfMembers(int value)
        {
            this.m_numberOfMembers = value;
        }

        public int GetExpLevel()
        {
            return this.m_expLevel;
        }

        public void SetExpLevel(int value)
        {
            this.m_expLevel = value;
        }

        public LogicData GetRegion()
        {
            return this.m_region;
        }

        public void SetRegion(LogicData data)
        {
            this.m_region = data;
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_BADGE_ID, new LogicJSONNumber(this.m_allianceBadgeData));
            jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL, new LogicJSONNumber(this.m_expLevel));
            jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_MEMBER_COUNT, new LogicJSONNumber(this.m_numberOfMembers));

            if (this.m_region != null)
                jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_ORIGIN, new LogicJSONNumber(this.m_region.GetGlobalID()));

            return jsonObject;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_allianceBadgeData = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_BADGE_ID).GetIntValue();
            this.m_expLevel = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL).GetIntValue();
            this.m_numberOfMembers = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_MEMBER_COUNT).GetIntValue();

            LogicJSONNumber originNumber = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_ORIGIN);

            if (originNumber != null)
                this.m_region = LogicDataTables.GetDataById(originNumber.GetIntValue());
        }
    }
}