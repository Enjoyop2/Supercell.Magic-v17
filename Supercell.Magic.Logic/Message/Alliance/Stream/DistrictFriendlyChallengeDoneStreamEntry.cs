namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class DistrictFriendlyChallengeDoneStreamEntry : StreamEntry
    {
        private LogicLong m_value104;
        private LogicLong m_value128;
        private LogicData m_district;
        private int m_value140;
        private string m_value112;
        private int m_value160;
        private LogicLong m_value96;
        private int m_value136;
        private int m_value144;
        private int m_value148;

        public DistrictFriendlyChallengeDoneStreamEntry()
        {
            this.m_value112 = string.Empty;
            this.m_value136 = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_value104 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value160 = stream.ReadVInt();
            this.m_value136 = stream.ReadVInt();
            this.m_value144 = stream.ReadVInt();
            this.m_district = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_value128 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value112 = stream.ReadStringReference(900000);
            this.m_value96 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value148 = stream.ReadVInt();
            this.m_value140 = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_value104 != null);
            if (this.m_value104 != null)
                encoder.WriteLong(this.m_value104);
            encoder.WriteVInt(this.m_value160);
            encoder.WriteVInt(this.m_value136);
            encoder.WriteVInt(this.m_value144);
            ByteStreamHelper.WriteDataReference(encoder, this.m_district);
            encoder.WriteBoolean(this.m_value128 != null);
            if (this.m_value128 != null)
                encoder.WriteLong(this.m_value128);
            encoder.WriteStringReference(this.m_value112);
            encoder.WriteBoolean(this.m_value96 != null);
            if (this.m_value96 != null)
                encoder.WriteLong(this.m_value96);
            encoder.WriteVInt(this.m_value148);
            encoder.WriteVInt(this.m_value140);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value104 = null;
            this.m_value128 = null;
            this.m_district = null;
            this.m_value140 = 0;
            this.m_value112 = string.Empty;
            this.m_value160 = 0;
            this.m_value96 = null;
            this.m_value136 = -1;
            this.m_value144 = 0;
            this.m_value148 = 0;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.DISTRICT_FRIENDLY_CHALLENGE_DONE;
        }
    }
}
