namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class PlayerWarningStreamEntry : AvatarStreamEntry
    {
        private string m_value56;
        private string m_value48;
        private string m_value64;
        private bool m_value72;
        private LogicLong m_value80;
        private int m_value88;

        public PlayerWarningStreamEntry()
        {
            this.m_value88 = 6;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value56 = stream.ReadString(900000);
            this.m_value48 = stream.ReadString(900000);
            this.m_value64 = stream.ReadString(900000);
            this.m_value72 = stream.ReadBoolean();
            this.m_value80 = stream.ReadLong();
            this.m_value88 = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteString(this.m_value56);
            encoder.WriteString(this.m_value48);
            encoder.WriteString(this.m_value64);
            encoder.WriteBoolean(this.m_value72);
            encoder.WriteLong(this.m_value80);
            encoder.WriteInt(this.m_value88);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value56 = null;
            this.m_value48 = null;
            this.m_value64 = null;
            this.m_value72 = false;
            this.m_value80 = null;
            this.m_value88 = 6;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return AvatarStreamEntryType.PLAYER_WARNING;
        }
    }
}
