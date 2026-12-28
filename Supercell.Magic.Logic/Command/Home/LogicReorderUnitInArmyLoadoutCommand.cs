namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Moves a unit of an army to another place.</summary>
    public sealed class LogicReorderUnitInArmyLoadoutCommand : LogicCommand
    {
        private int m_loadoutType;
        private int m_loadoutIndex;
        private int m_fromIndex;
        private int m_toIndex;
        private int m_slotType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_loadoutType = stream.ReadVInt();
            this.m_loadoutIndex = stream.ReadVInt();
            this.m_fromIndex = stream.ReadVInt();
            this.m_toIndex = stream.ReadVInt();
            this.m_slotType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_loadoutType);
            encoder.WriteVInt(this.m_loadoutIndex);
            encoder.WriteVInt(this.m_fromIndex);
            encoder.WriteVInt(this.m_toIndex);
            encoder.WriteVInt(this.m_slotType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REORDER_UNIT_IN_ARMY_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicReorderUnitInArmyLoadoutCommand::execute (0x1008B620C)
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            if (this.m_slotType == LogicArmySlotType.COUNT)
            {
                return -3;
            }

            if (this.m_fromIndex < 0 || this.m_toIndex < 0)
            {
                return -4;
            }

            if (this.m_fromIndex == this.m_toIndex)
            {
                return -5;
            }

            LogicArmyLoadout loadout = level.GetArmyLoadout(this.m_loadoutType, this.m_loadoutIndex);
            int slotsCount = loadout.GetSlotsCount(this.m_slotType);

            if (this.m_fromIndex >= slotsCount || this.m_toIndex >= slotsCount)
            {
                return -6;
            }

            loadout.ReorderSlot(this.m_slotType, this.m_fromIndex, this.m_toIndex);

            if (this.m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
            {
                level.ApplyActiveArmyLoadoutToUnits();
                level.GetHomeOwnerAvatar().SortAvatarActiveArmyToLoadoutOrder();
            }
            else if (this.m_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
            {
                level.ApplyFriendlyArmyLoadoutToUnits();
            }

            return 0;
        }
    }
}
