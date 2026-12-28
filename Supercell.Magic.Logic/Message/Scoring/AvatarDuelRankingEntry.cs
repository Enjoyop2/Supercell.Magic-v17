namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AvatarDuelRankingEntry : RankingEntry
    {
        private int m_expLevel;
        private int m_duelWinCount;
        private int m_duelDrawCount;
        private int m_duelLoseCount;
        private int m_allianceBadgeData;
        private int m_value92;
        private int m_value96;

        private string m_country;
        private string m_allianceName;

        private LogicLong m_homeId;
        private LogicLong m_allianceId;

        public AvatarDuelRankingEntry()
        {
            this.m_allianceBadgeData = -1;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_expLevel);
            encoder.WriteInt(this.m_duelWinCount);
            encoder.WriteInt(this.m_duelDrawCount);
            encoder.WriteInt(this.m_duelLoseCount);
            encoder.WriteString(this.m_country);
            encoder.WriteLong(this.m_homeId);
            encoder.WriteInt(this.m_value92);
            encoder.WriteInt(this.m_value96);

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
            this.m_duelWinCount = stream.ReadInt();
            this.m_duelDrawCount = stream.ReadInt();
            this.m_duelLoseCount = stream.ReadInt();
            this.m_country = stream.ReadString(900000);
            this.m_homeId = stream.ReadLong();
            this.m_value92 = stream.ReadInt();
            this.m_value96 = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_allianceId = stream.ReadLong();
                this.m_allianceName = stream.ReadString(900000);
                this.m_allianceBadgeData = stream.ReadInt();
            }
        }

        public override RankingEntry Clone()
        {
            AvatarDuelRankingEntry clone = new AvatarDuelRankingEntry();

            clone.SetId(this.GetId().Clone());
            clone.SetName(this.GetName());
            clone.SetOrder(this.GetOrder());
            clone.SetScore(this.GetScore());
            clone.SetPreviousOrder(this.GetPreviousOrder());

            clone.m_expLevel = this.m_expLevel;
            clone.m_duelWinCount = this.m_duelWinCount;
            clone.m_duelDrawCount = this.m_duelDrawCount;
            clone.m_duelLoseCount = this.m_duelLoseCount;
            clone.m_value92 = this.m_value92;
            clone.m_value96 = this.m_value96;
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
            this.m_duelWinCount = 0;
            this.m_duelDrawCount = 0;
            this.m_duelLoseCount = 0;
            this.m_country = null;
            this.m_homeId = null;
            this.m_value92 = 0;
            this.m_value96 = 0;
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

        public int GetDuelWinCount()
        {
            return this.m_duelWinCount;
        }

        public void SetDuelWinCount(int value)
        {
            this.m_duelWinCount = value;
        }

        public int GetDuelLoseCount()
        {
            return this.m_duelLoseCount;
        }

        public void SetDuelLoseCount(int value)
        {
            this.m_duelLoseCount = value;
        }

        public int GetDuelDrawCount()
        {
            return this.m_duelDrawCount;
        }

        public void SetDuelDrawCount(int value)
        {
            this.m_duelDrawCount = value;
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
    }
}