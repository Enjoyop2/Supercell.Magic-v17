namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AutomatedAllianceMailAvatarStreamEntry : AvatarStreamEntry
    {
        private string m_message;
        private LogicLong m_allianceId;
        private string m_value56;
        private int m_value64;
        private string m_newLeaderCandidateName;
        private int m_leaderInactiveDays;
        private int m_daysToRotation;

        public AutomatedAllianceMailAvatarStreamEntry()
        {
            this.m_value64 = -1;
            this.m_leaderInactiveDays = -1;
            this.m_daysToRotation = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_message = stream.ReadString(900000);
            this.m_allianceId = stream.ReadLong();
            this.m_value56 = stream.ReadString(900000);
            this.m_value64 = stream.ReadInt();
            this.m_newLeaderCandidateName = stream.ReadString(900000);
            this.m_leaderInactiveDays = stream.ReadInt();
            this.m_daysToRotation = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteString(this.m_message);
            encoder.WriteLong(this.m_allianceId);
            encoder.WriteString(this.m_value56);
            encoder.WriteInt(this.m_value64);
            encoder.WriteString(this.m_newLeaderCandidateName);
            encoder.WriteInt(this.m_leaderInactiveDays);
            encoder.WriteInt(this.m_daysToRotation);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_message = null;
            this.m_allianceId = null;
            this.m_value56 = null;
            this.m_value64 = -1;
            this.m_newLeaderCandidateName = null;
            this.m_leaderInactiveDays = -1;
            this.m_daysToRotation = -1;
        }

        public string GetMessage()
        {
            return this.m_message;
        }

        public LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }

        public string GetNewLeaderCandidateName()
        {
            return this.m_newLeaderCandidateName;
        }

        public int GetLeaderInactiveDays()
        {
            return this.m_leaderInactiveDays;
        }

        public int GetDaysToRotation()
        {
            return this.m_daysToRotation;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return AvatarStreamEntryType.AUTOMATED_ALLIANCE_MAIL;
        }

        public override void UpdateStateFrom(AvatarStreamEntry entry)
        {
            if (entry.GetStreamEntryType() == AvatarStreamEntryType.AUTOMATED_ALLIANCE_MAIL)
            {
                AutomatedAllianceMailAvatarStreamEntry mailEntry = (AutomatedAllianceMailAvatarStreamEntry) entry;

                this.m_message = mailEntry.m_message;
                this.m_newLeaderCandidateName = mailEntry.m_newLeaderCandidateName;
                this.m_leaderInactiveDays = mailEntry.m_leaderInactiveDays;
                this.m_daysToRotation = mailEntry.m_daysToRotation;
            }
        }
    }
}
