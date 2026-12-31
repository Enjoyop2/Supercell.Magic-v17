namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class DistrictFriendlyChallengeStreamEntry : StreamEntry
    {
        private int m_value148;
        private LogicLong m_value136;
        private string m_value96;
        private bool m_value144;
        private int m_value152;
        private string m_value112;
        private LogicData m_district;

        public DistrictFriendlyChallengeStreamEntry()
        {
            this.m_value96 = string.Empty;
            this.m_value112 = string.Empty;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_value136 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_district = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_value96 = stream.ReadStringReference(900000);
            this.m_value144 = stream.ReadBoolean();
            this.m_value152 = stream.ReadVInt();
            this.m_value112 = stream.ReadStringReference(900000);
            this.m_value148 = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_value136 != null);
            if (this.m_value136 != null)
                encoder.WriteLong(this.m_value136);
            ByteStreamHelper.WriteDataReference(encoder, this.m_district);
            encoder.WriteStringReference(this.m_value96);
            encoder.WriteBoolean(this.m_value144);
            encoder.WriteVInt(this.m_value152);
            encoder.WriteStringReference(this.m_value112);
            encoder.WriteVInt(this.m_value148);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value148 = 0;
            this.m_value136 = null;
            this.m_value96 = string.Empty;
            this.m_value144 = false;
            this.m_value152 = 0;
            this.m_value112 = string.Empty;
            this.m_district = null;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.DISTRICT_FRIENDLY_CHALLENGE;
        }
    }
}
