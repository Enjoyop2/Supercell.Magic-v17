namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Moves a hero of an army to another place.</summary>
    public sealed class LogicReorderLoadoutHeroesCommand : LogicCommand
    {
        private int m_toIndex;
        private int m_loadoutIndex;
        private int m_loadoutType;
        private int m_fromIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_toIndex = stream.ReadVInt();
            this.m_loadoutIndex = stream.ReadVInt();
            this.m_loadoutType = stream.ReadVInt();
            this.m_fromIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_toIndex);
            encoder.WriteVInt(this.m_loadoutIndex);
            encoder.WriteVInt(this.m_loadoutType);
            encoder.WriteVInt(this.m_fromIndex);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REORDER_LOADOUT_HEROES;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicReorderLoadoutHeroesCommand::execute (0x1008B2A44)
            if (this.m_fromIndex == this.m_toIndex)
            {
                return -1;
            }

            LogicArmyLoadout loadout = level.GetArmyLoadout(this.m_loadoutType, this.m_loadoutIndex);

            if (loadout.IsEmpty())
            {
                return -2;
            }

            int slotsCount = loadout.GetSlotsCount(LogicArmySlotType.HERO);

            if (this.m_fromIndex < 0 || this.m_fromIndex >= slotsCount)
            {
                return -3;
            }

            if (this.m_toIndex < 0 || this.m_toIndex >= slotsCount)
            {
                return -4;
            }

            loadout.ReorderSlot(LogicArmySlotType.HERO, this.m_fromIndex, this.m_toIndex);

            if (this.m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
            {
                level.ApplyActiveArmyLoadoutToHeroes(false);
            }

            return 0;
        }
    }
}
