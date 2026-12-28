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
        private LogicData m_value152;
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

            if (stream.ReadBoolean())
            {
                this.m_value104 = stream.ReadLong();
            }

            if (stream.ReadBoolean())
            {
                this.m_value128 = stream.ReadLong();
            }

            this.m_value152 = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_value140 = stream.ReadVInt();
            this.m_value112 = stream.ReadStringReference(900000);
            this.m_value160 = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                this.m_value96 = stream.ReadLong();
            }

            this.m_value136 = stream.ReadVInt();
            this.m_value144 = stream.ReadVInt();
            this.m_value148 = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            if (this.m_value104 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_value104);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            if (this.m_value128 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_value128);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            ByteStreamHelper.WriteDataReference(encoder, this.m_value152);
            encoder.WriteVInt(this.m_value140);
            encoder.WriteStringReference(this.m_value112);
            encoder.WriteVInt(this.m_value160);

            if (this.m_value96 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_value96);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteVInt(this.m_value136);
            encoder.WriteVInt(this.m_value144);
            encoder.WriteVInt(this.m_value148);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value104 = null;
            this.m_value128 = null;
            this.m_value152 = null;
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
