namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public class WarLeagueBonusesStreamEntry : StreamEntry
    {
        private LogicArrayList<string> m_value96;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            int count = stream.ReadInt();

            this.m_value96 = null;

            if (count > 0)
            {
                this.m_value96 = new LogicArrayList<string>(count);

                for (int i = 0; i < count; i++)
                {
                    this.m_value96.Add(stream.ReadStringReference(900000));
                }
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            if (this.m_value96 != null)
            {
                encoder.WriteInt(this.m_value96.Size());

                for (int i = 0; i < this.m_value96.Size(); i++)
                {
                    encoder.WriteStringReference(this.m_value96[i]);
                }
            }
            else
            {
                encoder.WriteInt(0);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value96 = null;
        }

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.WAR_LEAGUE_BONUSES;
        }
    }
}
