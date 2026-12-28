namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceWarHeaderData
    {
        private long m_allianceWarStateId;
        private int m_allianceWarState;
        private int m_allianceWarType;
        private LogicLong m_allianceWarId;
        private LogicLong m_enemyAllianceId;

        public void Decode(ByteStream stream)
        {
            this.m_allianceWarStateId = stream.ReadLongLong();
            this.m_allianceWarState = stream.ReadInt();
            this.m_allianceWarType = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_allianceWarId = stream.ReadLong();
            }

            if (stream.ReadBoolean())
            {
                this.m_enemyAllianceId = stream.ReadLong();
            }
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteLongLong(this.m_allianceWarStateId);
            stream.WriteInt(this.m_allianceWarState);
            stream.WriteInt(this.m_allianceWarType);

            if (this.m_allianceWarId != null)
            {
                stream.WriteBoolean(true);
                stream.WriteLong(this.m_allianceWarId);
            }
            else
            {
                stream.WriteBoolean(false);
            }

            if (this.m_enemyAllianceId != null)
            {
                stream.WriteBoolean(true);
                stream.WriteLong(this.m_enemyAllianceId);
            }
            else
            {
                stream.WriteBoolean(false);
            }
        }

        public void Destruct()
        {
            this.m_allianceWarStateId = 0;
            this.m_allianceWarState = 0;
            this.m_allianceWarType = 0;
            this.m_allianceWarId = null;
            this.m_enemyAllianceId = null;
        }

        public long GetAllianceWarStateId()
        {
            return this.m_allianceWarStateId;
        }

        public void SetAllianceWarStateId(long value)
        {
            this.m_allianceWarStateId = value;
        }

        public int GetAllianceWarState()
        {
            return this.m_allianceWarState;
        }

        public void SetAllianceWarState(int value)
        {
            this.m_allianceWarState = value;
        }

        public int GetAllianceWarType()
        {
            return this.m_allianceWarType;
        }

        public void SetAllianceWarType(int value)
        {
            this.m_allianceWarType = value;
        }

        public LogicLong GetAllianceWarId()
        {
            return this.m_allianceWarId;
        }

        public void SetAllianceWarId(LogicLong value)
        {
            this.m_allianceWarId = value;
        }

        public LogicLong GetEnemyAllianceId()
        {
            return this.m_enemyAllianceId;
        }

        public void SetEnemyAllianceId(LogicLong value)
        {
            this.m_enemyAllianceId = value;
        }

        public static bool IsRaidType(int type)
        {
            return type >= 4 && type <= 6;
        }

        public AllianceWarHeaderData Clone()
        {
            AllianceWarHeaderData clone = new AllianceWarHeaderData();

            clone.m_allianceWarStateId = this.m_allianceWarStateId;
            clone.m_allianceWarState = this.m_allianceWarState;
            clone.m_allianceWarType = this.m_allianceWarType;
            clone.m_allianceWarId = this.m_allianceWarId?.Clone();
            clone.m_enemyAllianceId = this.m_enemyAllianceId?.Clone();

            return clone;
        }
    }
}
