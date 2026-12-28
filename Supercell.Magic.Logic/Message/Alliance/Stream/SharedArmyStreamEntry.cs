namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;

    public class SharedArmyStreamEntry : StreamEntry
    {
        private LogicArmyLoadout m_value96;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value96 = new LogicArmyLoadout(LogicArmyLoadout.TYPE_SAVED);
            this.m_value96.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            this.m_value96.Encode(encoder);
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
            return StreamEntryType.SHARED_ARMY;
        }
    }
}
