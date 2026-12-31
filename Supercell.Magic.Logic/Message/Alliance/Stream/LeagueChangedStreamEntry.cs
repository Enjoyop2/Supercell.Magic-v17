namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;

    public class LeagueChangedStreamEntry : StreamEntry
    {
        private int m_value100;
        private int m_value96;
        private int m_value104;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value100 = stream.ReadInt();
            this.m_value96 = stream.ReadInt();
            this.m_value104 = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_value100);
            encoder.WriteInt(this.m_value96);
            encoder.WriteInt(this.m_value104);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value100 = 0;
            this.m_value96 = 0;
            this.m_value104 = 0;
        }

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.LEAGUE_CHANGED;
        }
    }
}
