namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class AskForAllianceRankingListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12865;

        private LogicLong m_allianceId;
        private bool m_localRankings;
        private int m_villageType;

        public AskForAllianceRankingListMessage() : this(0)
        {
            // AskForAllianceRankingListMessage.
        }

        public AskForAllianceRankingListMessage(short messageVersion) : base(messageVersion)
        {
            // AskForAllianceRankingListMessage.
        }

        public override void Decode()
        {
            base.Decode();

            if (this.m_stream.ReadBoolean())
            {
                this.m_allianceId = this.m_stream.ReadLong();
            }

            this.m_localRankings = this.m_stream.ReadBoolean();
            this.m_villageType = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            if (this.m_allianceId != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_stream.WriteLong(this.m_allianceId);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }

            this.m_stream.WriteBoolean(this.m_localRankings);
            this.m_stream.WriteInt(this.m_villageType);
        }

        public override short GetMessageType()
        {
            return AskForAllianceRankingListMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 28;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceId = null;
            this.m_localRankings = false;
            this.m_villageType = 0;
        }

        public LogicLong RemoveAllianceId()
        {
            LogicLong tmp = this.m_allianceId;
            this.m_allianceId = null;
            return tmp;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public bool GetLocalRankings()
        {
            return this.m_localRankings;
        }

        public void SetLocalRankings(bool value)
        {
            this.m_localRankings = value;
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }

        public void SetVillageType(int value)
        {
            this.m_villageType = value;
        }
    }
}