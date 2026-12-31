namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class FriendlyChallengeAvatarStreamEntry : AvatarStreamEntry
    {
        private LogicLong m_value56;
        private string m_allianceName;
        private int m_allianceBadgeData;
        private int m_allianceExpLevel;
        private bool m_builderBase;
        private string m_message;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value56 = stream.ReadLong();
            this.m_allianceName = stream.ReadString(900000);
            this.m_allianceBadgeData = stream.ReadInt();
            this.m_allianceExpLevel = stream.ReadInt();
            this.m_builderBase = stream.ReadBoolean();
            this.m_message = stream.ReadString(900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteLong(this.m_value56);
            encoder.WriteString(this.m_allianceName);
            encoder.WriteInt(this.m_allianceBadgeData);
            encoder.WriteInt(this.m_allianceExpLevel);
            encoder.WriteBoolean(this.m_builderBase);
            encoder.WriteString(this.m_message);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value56 = null;
            this.m_allianceName = null;
            this.m_allianceBadgeData = 0;
            this.m_allianceExpLevel = 0;
            this.m_builderBase = false;
            this.m_message = null;
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public int GetAllianceBadgeData()
        {
            return this.m_allianceBadgeData;
        }

        public int GetAllianceExpLevel()
        {
            return this.m_allianceExpLevel;
        }

        public bool GetBuilderBase()
        {
            return this.m_builderBase;
        }

        public string GetMessage()
        {
            return this.m_message;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return AvatarStreamEntryType.FRIENDLY_CHALLENGE;
        }

        public override void UpdateStateFrom(AvatarStreamEntry entry)
        {
            if (entry.GetStreamEntryType() == AvatarStreamEntryType.FRIENDLY_CHALLENGE)
            {
                this.m_message = ((FriendlyChallengeAvatarStreamEntry) entry).m_message;
            }
        }
    }
}
