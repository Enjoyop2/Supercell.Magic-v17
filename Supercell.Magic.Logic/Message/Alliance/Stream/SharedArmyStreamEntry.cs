namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;

    public class SharedArmyStreamEntry : StreamEntry
    {
        private LogicArmyLoadout m_armyLoadout;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_armyLoadout = new LogicArmyLoadout(LogicArmyLoadout.TYPE_SAVED);
            this.m_armyLoadout.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            this.m_armyLoadout.Encode(encoder);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_armyLoadout = null;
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
