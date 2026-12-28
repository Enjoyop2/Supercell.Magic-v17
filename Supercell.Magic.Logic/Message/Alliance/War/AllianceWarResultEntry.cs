namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceWarResultEntry
    {
        private LogicLong m_allianceId;
        private string m_allianceName;
        private int m_allianceBadgeData;
        private int m_allianceExpLevel;
        private int m_allianceLeagueType;
        private int m_warType;
        private int m_seasonStart;
        private int m_value152;
        private int m_position;
        private bool m_value160;
        private LogicLong m_allianceEnemyId;
        private string m_opponentAllianceName;
        private int m_opponentAllianceBadgeData;
        private int m_opponentAllianceExpLevel;
        private int m_starsAcquiredInTotal;
        private int m_defenceStarsAcquiredInTotal;
        private int m_destructionPointsAcquiredInTotal;
        private int m_defenceDestructionPointsAcquiredInTotal;
        private int m_value104;
        private int m_value108;
        private int m_value112;
        private int m_allianceExpEarned;
        private LogicLong m_warId;
        private int m_teamSize;
        private int m_result;
        private bool m_detailsDeleted;
        private int m_ageInSeconds;
        private LogicLong m_value80;
        private int m_value164;
        private int m_value168;

        public AllianceWarResultEntry()
        {
            this.m_allianceName = string.Empty;
            this.m_allianceBadgeData = -1;
            this.m_opponentAllianceName = string.Empty;
            this.m_opponentAllianceBadgeData = -1;
            this.m_result = -1;
        }

        public void Decode(ByteStream stream)
        {
            this.m_allianceId = stream.ReadLong();
            this.m_allianceName = stream.ReadStringReference(900000);
            this.m_allianceBadgeData = stream.ReadInt();
            this.m_allianceExpLevel = stream.ReadInt();
            this.m_allianceLeagueType = stream.ReadInt();
            this.m_warType = stream.ReadInt();

            if (this.m_warType == 3)
            {
                this.m_seasonStart = stream.ReadInt();
                this.m_value152 = stream.ReadInt();
                this.m_position = stream.ReadInt();
                this.m_value160 = stream.ReadBoolean();
            }
            else
            {
                this.m_allianceEnemyId = stream.ReadLong();
                this.m_opponentAllianceName = stream.ReadStringReference(900000);
                this.m_opponentAllianceBadgeData = stream.ReadInt();
                this.m_opponentAllianceExpLevel = stream.ReadInt();
            }

            this.m_starsAcquiredInTotal = stream.ReadInt();
            this.m_defenceStarsAcquiredInTotal = stream.ReadInt();
            this.m_destructionPointsAcquiredInTotal = stream.ReadInt();
            this.m_defenceDestructionPointsAcquiredInTotal = stream.ReadInt();
            this.m_value104 = stream.ReadInt();
            this.m_value108 = stream.ReadInt();
            this.m_value112 = stream.ReadInt();
            this.m_allianceExpEarned = stream.ReadInt();
            this.m_warId = stream.ReadLong();
            this.m_teamSize = stream.ReadInt();
            this.m_result = stream.ReadInt();
            this.m_detailsDeleted = stream.ReadBoolean();
            this.m_ageInSeconds = stream.ReadInt();
            this.m_value80 = stream.ReadLong();
            this.m_value164 = stream.ReadInt();
            this.m_value168 = stream.ReadInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteLong(this.m_allianceId);
            stream.WriteStringReference(this.m_allianceName);
            stream.WriteInt(this.m_allianceBadgeData);
            stream.WriteInt(this.m_allianceExpLevel);
            stream.WriteInt(this.m_allianceLeagueType);
            stream.WriteInt(this.m_warType);

            if (this.m_warType == 3)
            {
                stream.WriteInt(this.m_seasonStart);
                stream.WriteInt(this.m_value152);
                stream.WriteInt(this.m_position);
                stream.WriteBoolean(this.m_value160);
            }
            else
            {
                stream.WriteLong(this.m_allianceEnemyId);
                stream.WriteStringReference(this.m_opponentAllianceName);
                stream.WriteInt(this.m_opponentAllianceBadgeData);
                stream.WriteInt(this.m_opponentAllianceExpLevel);
            }

            stream.WriteInt(this.m_starsAcquiredInTotal);
            stream.WriteInt(this.m_defenceStarsAcquiredInTotal);
            stream.WriteInt(this.m_destructionPointsAcquiredInTotal);
            stream.WriteInt(this.m_defenceDestructionPointsAcquiredInTotal);
            stream.WriteInt(this.m_value104);
            stream.WriteInt(this.m_value108);
            stream.WriteInt(this.m_value112);
            stream.WriteInt(this.m_allianceExpEarned);
            stream.WriteLong(this.m_warId);
            stream.WriteInt(this.m_teamSize);
            stream.WriteInt(this.m_result);
            stream.WriteBoolean(this.m_detailsDeleted);
            stream.WriteInt(this.m_ageInSeconds);
            stream.WriteLong(this.m_value80);
            stream.WriteInt(this.m_value164);
            stream.WriteInt(this.m_value168);
        }

        public void Destruct()
        {
            this.m_allianceId = null;
            this.m_allianceName = string.Empty;
            this.m_allianceBadgeData = -1;
            this.m_allianceExpLevel = 0;
            this.m_allianceLeagueType = 0;
            this.m_warType = 0;
            this.m_seasonStart = 0;
            this.m_value152 = 0;
            this.m_position = 0;
            this.m_value160 = false;
            this.m_allianceEnemyId = null;
            this.m_opponentAllianceName = string.Empty;
            this.m_opponentAllianceBadgeData = -1;
            this.m_opponentAllianceExpLevel = 0;
            this.m_starsAcquiredInTotal = 0;
            this.m_defenceStarsAcquiredInTotal = 0;
            this.m_destructionPointsAcquiredInTotal = 0;
            this.m_defenceDestructionPointsAcquiredInTotal = 0;
            this.m_value104 = 0;
            this.m_value108 = 0;
            this.m_value112 = 0;
            this.m_allianceExpEarned = 0;
            this.m_warId = null;
            this.m_teamSize = 0;
            this.m_result = -1;
            this.m_detailsDeleted = false;
            this.m_ageInSeconds = 0;
            this.m_value80 = null;
            this.m_value164 = 0;
            this.m_value168 = 0;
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

        public int GetAllianceExpLevel()
        {
            return this.m_allianceExpLevel;
        }

        public void SetAllianceExpLevel(int value)
        {
            this.m_allianceExpLevel = value;
        }

        public int GetAllianceLeagueType()
        {
            return this.m_allianceLeagueType;
        }

        public void SetAllianceLeagueType(int value)
        {
            this.m_allianceLeagueType = value;
        }

        public int GetWarType()
        {
            return this.m_warType;
        }

        public void SetWarType(int value)
        {
            this.m_warType = value;
        }

        public int GetSeasonStart()
        {
            return this.m_seasonStart;
        }

        public void SetSeasonStart(int value)
        {
            this.m_seasonStart = value;
        }

        public void SetValue152(int value) => this.m_value152 = value;

        public int GetPosition()
        {
            return this.m_position;
        }

        public void SetPosition(int value)
        {
            this.m_position = value;
        }

        public void SetValue160(bool value) => this.m_value160 = value;

        public LogicLong GetAllianceEnemyId()
        {
            return this.m_allianceEnemyId;
        }

        public void SetAllianceEnemyId(LogicLong value)
        {
            this.m_allianceEnemyId = value;
        }

        public string GetOpponentAllianceName()
        {
            return this.m_opponentAllianceName;
        }

        public void SetOpponentAllianceName(string value)
        {
            this.m_opponentAllianceName = value;
        }

        public int GetOpponentAllianceBadgeData()
        {
            return this.m_opponentAllianceBadgeData;
        }

        public void SetOpponentAllianceBadgeData(int value)
        {
            this.m_opponentAllianceBadgeData = value;
        }

        public int GetOpponentAllianceExpLevel()
        {
            return this.m_opponentAllianceExpLevel;
        }

        public void SetOpponentAllianceExpLevel(int value)
        {
            this.m_opponentAllianceExpLevel = value;
        }

        public int GetStarsAcquiredInTotal()
        {
            return this.m_starsAcquiredInTotal;
        }

        public void SetStarsAcquiredInTotal(int value)
        {
            this.m_starsAcquiredInTotal = value;
        }

        public int GetDefenceStarsAcquiredInTotal()
        {
            return this.m_defenceStarsAcquiredInTotal;
        }

        public void SetDefenceStarsAcquiredInTotal(int value)
        {
            this.m_defenceStarsAcquiredInTotal = value;
        }

        public int GetDestructionPointsAcquiredInTotal()
        {
            return this.m_destructionPointsAcquiredInTotal;
        }

        public void SetDestructionPointsAcquiredInTotal(int value)
        {
            this.m_destructionPointsAcquiredInTotal = value;
        }

        public int GetDefenceDestructionPointsAcquiredInTotal()
        {
            return this.m_defenceDestructionPointsAcquiredInTotal;
        }

        public void SetDefenceDestructionPointsAcquiredInTotal(int value)
        {
            this.m_defenceDestructionPointsAcquiredInTotal = value;
        }

        public void SetValue104(int value) => this.m_value104 = value;

        public void SetValue108(int value) => this.m_value108 = value;

        public void SetValue112(int value) => this.m_value112 = value;

        public int GetAllianceExpEarned()
        {
            return this.m_allianceExpEarned;
        }

        public void SetAllianceExpEarned(int value)
        {
            this.m_allianceExpEarned = value;
        }

        public LogicLong GetWarId()
        {
            return this.m_warId;
        }

        public void SetWarId(LogicLong value)
        {
            this.m_warId = value;
        }

        public int GetTeamSize()
        {
            return this.m_teamSize;
        }

        public void SetTeamSize(int value)
        {
            this.m_teamSize = value;
        }

        public int GetResult()
        {
            return this.m_result;
        }

        public void SetResult(int value)
        {
            this.m_result = value;
        }

        public bool GetDetailsDeleted()
        {
            return this.m_detailsDeleted;
        }

        public void SetDetailsDeleted(bool value)
        {
            this.m_detailsDeleted = value;
        }

        public int GetAgeInSeconds()
        {
            return this.m_ageInSeconds;
        }

        public void SetAgeInSeconds(int value)
        {
            this.m_ageInSeconds = value;
        }

        public void SetValue80(LogicLong value) => this.m_value80 = value;

        public void SetValue164(int value) => this.m_value164 = value;

        public void SetValue168(int value) => this.m_value168 = value;
    }
}