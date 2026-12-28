namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AvatarTournamentResultEntry : TournamentResultEntry
    {
        private int m_value32;
        private int m_expLevel;
        private int m_attackWinCount;
        private int m_attackLoseCount;
        private int m_defenseWinCount;
        private int m_defenseLoseCount;
        private int m_leagueType;
        private string m_country;
        private LogicLong m_homeId;
        private int m_value100;
        private int m_value104;
        private LogicLong m_allianceId;
        private string m_allianceName;
        private int m_allianceBadgeData;

        public AvatarTournamentResultEntry()
        {
            this.m_allianceBadgeData = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value32 = stream.ReadInt();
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

        public override void Encode(ByteStream stream)
        {
            base.Encode(stream);

            stream.WriteInt(this.m_value32);
            stream.WriteInt(this.m_expLevel);
            stream.WriteInt(this.m_attackWinCount);
            stream.WriteInt(this.m_attackLoseCount);
            stream.WriteInt(this.m_defenseWinCount);
            stream.WriteInt(this.m_defenseLoseCount);
            stream.WriteInt(this.m_leagueType);
            stream.WriteString(this.m_country);
            stream.WriteLong(this.m_homeId);
            stream.WriteInt(this.m_value100);
            stream.WriteInt(this.m_value104);

            if (this.m_allianceId != null)
            {
                stream.WriteBoolean(true);
                stream.WriteLong(this.m_allianceId);
                stream.WriteString(this.m_allianceName);
                stream.WriteInt(this.m_allianceBadgeData);
            }
            else
            {
                stream.WriteBoolean(false);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value32 = 0;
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

        public string GetCountry()
        {
            return this.m_country;
        }

        public void SetCountry(string value)
        {
            this.m_country = value;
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

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value)
        {
            this.m_allianceName = value;
        }

        public int GetAllianceBadgeData()
        {
            return this.m_allianceBadgeData;
        }

        public void SetAllianceBadgeData(int value)
        {
            this.m_allianceBadgeData = value;
        }
    }
}
