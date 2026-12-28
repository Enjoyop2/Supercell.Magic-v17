namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class AvatarRankingEntry : RankingEntry
    {
        private const string JSON_ATTRIBUTE_EXP_LEVEL = "xpLvl";
        private const string JSON_ATTRIBUTE_ATTACK_WIN_COUNT = "attWinCnt";
        private const string JSON_ATTRIBUTE_ATTACK_LOSE_COUNT = "attLoseCnt";
        private const string JSON_ATTRIBUTE_DEFENSE_WIN_COUNT = "defWinCnt";
        private const string JSON_ATTRIBUTE_DEFENSE_LOSE_COUNT = "defLoseCnt";
        private const string JSON_ATTRIBUTE_LEAGUE_TYPE = "leagueT";
        private const string JSON_ATTRIBUTE_ALLIANCE = "alli";
        private const string JSON_ATTRIBUTE_ALLIANCE_ID = "id";
        private const string JSON_ATTRIBUTE_ALLIANCE_NAME = "name";
        private const string JSON_ATTRIBUTE_ALLIANCE_BADGE_ID = "badgeId";

        private int m_expLevel;
        private int m_attackWinCount;
        private int m_attackLoseCount;
        private int m_defenseWinCount;
        private int m_defenseLoseCount;
        private int m_leagueType;
        private int m_allianceBadgeData;
        private int m_value100;
        private int m_value104;

        private string m_country;
        private string m_allianceName;

        private LogicLong m_homeId;
        private LogicLong m_allianceId;

        public AvatarRankingEntry()
        {
            this.m_allianceBadgeData = -1;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_expLevel);
            encoder.WriteInt(this.m_attackWinCount);
            encoder.WriteInt(this.m_attackLoseCount);
            encoder.WriteInt(this.m_defenseWinCount);
            encoder.WriteInt(this.m_defenseLoseCount);
            encoder.WriteInt(this.m_leagueType);
            encoder.WriteString(this.m_country);
            encoder.WriteLong(this.m_homeId);
            encoder.WriteInt(this.m_value100);
            encoder.WriteInt(this.m_value104);

            if (this.m_allianceId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_allianceId);
                encoder.WriteString(this.m_allianceName);
                encoder.WriteInt(this.m_allianceBadgeData);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_expLevel = stream.ReadInt();
            this.m_attackWinCount = stream.ReadInt();
            this.m_attackLoseCount = stream.ReadInt();
            this.m_defenseWinCount = stream.ReadInt();
            this.m_defenseLoseCount = stream.ReadInt();
            this.m_leagueType = stream.ReadInt();
            this.m_country = stream.ReadString(900000);
            this.m_homeId = stream.ReadLong();
            this.m_value100 = stream.ReadInt();
            this.m_value104 = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_allianceId = stream.ReadLong();
                this.m_allianceName = stream.ReadString(900000);
                this.m_allianceBadgeData = stream.ReadInt();
            }
        }

        public override RankingEntry Clone()
        {
            AvatarRankingEntry clone = new AvatarRankingEntry();

            clone.SetId(this.GetId().Clone());
            clone.SetName(this.GetName());
            clone.SetOrder(this.GetOrder());
            clone.SetScore(this.GetScore());
            clone.SetPreviousOrder(this.GetPreviousOrder());

            clone.m_expLevel = this.m_expLevel;
            clone.m_attackWinCount = this.m_attackWinCount;
            clone.m_attackLoseCount = this.m_attackLoseCount;
            clone.m_defenseWinCount = this.m_defenseWinCount;
            clone.m_defenseLoseCount = this.m_defenseLoseCount;
            clone.m_leagueType = this.m_leagueType;
            clone.m_value100 = this.m_value100;
            clone.m_value104 = this.m_value104;
            clone.m_country = this.m_country;
            clone.m_allianceName = this.m_allianceName;
            clone.m_allianceBadgeData = this.m_allianceBadgeData;
            clone.m_homeId = this.m_homeId.Clone();
            clone.m_allianceId = this.m_allianceId?.Clone();

            return clone;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_expLevel = 0;
            this.m_attackWinCount = 0;
            this.m_attackLoseCount = 0;
            this.m_defenseWinCount = 0;
            this.m_defenseLoseCount = 0;
            this.m_leagueType = 0;
            this.m_country = null;
            this.m_homeId = null;
            this.m_value100 = 0;
            this.m_value104 = 0;
            this.m_allianceId = null;
            this.m_allianceName = null;
            this.m_allianceBadgeData = -1;
        }

        public int GetExpLevel()
        {
            return this.m_expLevel;
        }

        public void SetExpLevel(int value)
        {
            this.m_expLevel = value;
        }

        public int GetAttackWinCount()
        {
            return this.m_attackWinCount;
        }

        public void SetAttackWinCount(int value)
        {
            this.m_attackWinCount = value;
        }

        public int GetAttackLoseCount()
        {
            return this.m_attackLoseCount;
        }

        public void SetAttackLoseCount(int value)
        {
            this.m_attackLoseCount = value;
        }

        public int GetDefenseWinCount()
        {
            return this.m_defenseWinCount;
        }

        public void SetDefenseWinCount(int value)
        {
            this.m_defenseWinCount = value;
        }

        public int GetDefenseLoseCount()
        {
            return this.m_defenseLoseCount;
        }

        public void SetDefenseLoseCount(int value)
        {
            this.m_defenseLoseCount = value;
        }

        public int GetLeagueType()
        {
            return this.m_leagueType;
        }

        public void SetLeagueType(int value)
        {
            this.m_leagueType = value;
        }

        public int GetAllianceBadgeData()
        {
            return this.m_allianceBadgeData;
        }

        public void SetAllianceBadgeData(int value)
        {
            this.m_allianceBadgeData = value;
        }

        public string GetCountry()
        {
            return this.m_country;
        }

        public void SetCountry(string value)
        {
            this.m_country = value;
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value)
        {
            this.m_allianceName = value;
        }

        public LogicLong GetHomeId()
        {
            return this.m_homeId;
        }

        public void SetHomeId(LogicLong value)
        {
            this.m_homeId = value;
        }

        public LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL, new LogicJSONNumber(this.m_expLevel));
            jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_WIN_COUNT, new LogicJSONNumber(this.m_attackWinCount));
            jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_LOSE_COUNT, new LogicJSONNumber(this.m_attackLoseCount));
            jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_WIN_COUNT, new LogicJSONNumber(this.m_defenseWinCount));
            jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_LOSE_COUNT, new LogicJSONNumber(this.m_defenseLoseCount));
            jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_LEAGUE_TYPE, new LogicJSONNumber(this.m_leagueType));

            if (this.m_allianceId != null)
            {
                LogicJSONObject allianceObject = new LogicJSONObject();
                LogicJSONArray allianceIdArray = new LogicJSONArray(2);

                allianceIdArray.Add(new LogicJSONNumber(this.m_allianceId.GetHigherInt()));
                allianceIdArray.Add(new LogicJSONNumber(this.m_allianceId.GetLowerInt()));

                allianceObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_ID, allianceIdArray);
                allianceObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_NAME, new LogicJSONString(this.m_allianceName));
                allianceObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_BADGE_ID, new LogicJSONNumber(this.m_allianceBadgeData));

                jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE, allianceObject);
            }

            return jsonObject;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_expLevel = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL).GetIntValue();
            this.m_attackWinCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_WIN_COUNT).GetIntValue();
            this.m_attackLoseCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_LOSE_COUNT).GetIntValue();
            this.m_defenseWinCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_WIN_COUNT).GetIntValue();
            this.m_defenseLoseCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_LOSE_COUNT).GetIntValue();
            this.m_leagueType = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_LEAGUE_TYPE).GetIntValue();

            LogicJSONObject allianceObject = jsonObject.GetJSONObject(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE);

            if (allianceObject != null)
            {
                LogicJSONArray allianceIdArray = allianceObject.GetJSONArray(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_ID);

                this.m_allianceId = new LogicLong(allianceIdArray.GetJSONNumber(0).GetIntValue(), allianceIdArray.GetJSONNumber(1).GetIntValue());
                this.m_allianceName = allianceObject.GetJSONString(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_NAME).GetStringValue();
                this.m_allianceBadgeData = allianceObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_BADGE_ID).GetIntValue();
            }

            this.m_homeId = this.GetId().Clone();
        }
    }
}