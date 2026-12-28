namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class LeagueMemberEntry
    {
        private LogicLong m_id;
        private string m_name;
        private int m_order;
        private int m_score;
        private int m_previousOrder;
        private int m_value40;
        private int m_attackWinCount;
        private int m_attackLoseCount;
        private int m_defenseWinCount;
        private int m_defenseLoseCount;
        private LogicLong m_homeId;
        private LogicLong m_value72;
        private LogicLong m_allianceId;
        private string m_allianceName;
        private int m_allianceBadgeData;
        private LogicLong m_value112;

        public LeagueMemberEntry()
        {
            this.m_allianceBadgeData = -1;
        }

        public void Decode(ByteStream stream)
        {
            this.m_id = stream.ReadLong();
            this.m_name = stream.ReadString(900000);
            this.m_order = stream.ReadInt();
            this.m_score = stream.ReadInt();
            this.m_previousOrder = stream.ReadInt();
            this.m_value40 = stream.ReadInt();
            this.m_attackWinCount = stream.ReadInt();
            this.m_attackLoseCount = stream.ReadInt();
            this.m_defenseWinCount = stream.ReadInt();
            this.m_defenseLoseCount = stream.ReadInt();
            this.m_homeId = stream.ReadLong();
            this.m_value72 = stream.ReadLong();

            if (stream.ReadBoolean())
            {
                this.m_allianceId = stream.ReadLong();
                this.m_allianceName = stream.ReadString(900000);
                this.m_allianceBadgeData = stream.ReadInt();
            }

            this.m_value112 = stream.ReadLong();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_id);
            encoder.WriteString(this.m_name);
            encoder.WriteInt(this.m_order);
            encoder.WriteInt(this.m_score);
            encoder.WriteInt(this.m_previousOrder);
            encoder.WriteInt(this.m_value40);
            encoder.WriteInt(this.m_attackWinCount);
            encoder.WriteInt(this.m_attackLoseCount);
            encoder.WriteInt(this.m_defenseWinCount);
            encoder.WriteInt(this.m_defenseLoseCount);
            encoder.WriteLong(this.m_homeId);
            encoder.WriteLong(this.m_value72);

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

            encoder.WriteLong(this.m_value112);
        }

        public void Destruct()
        {
            this.m_id = null;
            this.m_name = null;
            this.m_order = 0;
            this.m_score = 0;
            this.m_previousOrder = 0;
            this.m_value40 = 0;
            this.m_attackWinCount = 0;
            this.m_attackLoseCount = 0;
            this.m_defenseWinCount = 0;
            this.m_defenseLoseCount = 0;
            this.m_homeId = null;
            this.m_value72 = null;
            this.m_allianceId = null;
            this.m_allianceName = null;
            this.m_allianceBadgeData = -1;
            this.m_value112 = null;
        }

        public LogicLong GetId()
        {
            return this.m_id;
        }

        public void SetId(LogicLong value)
        {
            this.m_id = value;
        }

        public string GetName()
        {
            return this.m_name;
        }

        public void SetName(string value)
        {
            this.m_name = value;
        }

        public int GetOrder()
        {
            return this.m_order;
        }

        public void SetOrder(int value)
        {
            this.m_order = value;
        }

        public int GetScore()
        {
            return this.m_score;
        }

        public void SetScore(int value)
        {
            this.m_score = value;
        }

        public int GetPreviousOrder()
        {
            return this.m_previousOrder;
        }

        public void SetPreviousOrder(int value)
        {
            this.m_previousOrder = value;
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