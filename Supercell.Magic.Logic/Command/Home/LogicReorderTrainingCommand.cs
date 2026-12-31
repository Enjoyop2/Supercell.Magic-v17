namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicReorderTrainingCommand : LogicCommand
    {
        private int m_productionType = -1;
        private int m_slotIdx;
        private int m_dragIdx;

        public override void Decode(ByteStream stream)
        {
            this.m_productionType = stream.ReadInt();
            this.m_slotIdx = stream.ReadInt();
            this.m_dragIdx = stream.ReadInt();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_productionType);
            encoder.WriteInt(this.m_slotIdx);
            encoder.WriteInt(this.m_dragIdx);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REORDER_TRAINING;
        }

        public override int Execute(LogicLevel level)
        {
            if (!LogicDataTables.GetGlobals().UseDragInTraining())
            {
                return -51;
            }

            LogicUnitProduction unitProduction = level.GetGameObjectManager().GetUnitProduction(this.m_productionType);

            if (unitProduction == null)
            {
                return -6;
            }

            if (this.m_slotIdx >= unitProduction.GetSlotCount())
            {
                return -1;
            }

            if (this.m_dragIdx > unitProduction.GetSlotCount())
            {
                return -2;
            }

            if (this.m_slotIdx < 0)
            {
                return -3;
            }

            if (this.m_dragIdx < 0)
            {
                return -4;
            }

            return unitProduction.DragSlot(this.m_slotIdx, this.m_dragIdx) ? 0 : -5;
        }
    }
}
