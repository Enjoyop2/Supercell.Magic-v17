namespace Supercell.Magic.Logic.Command.Home
{
    using System;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicCancelUnitProductionCommand : LogicCommand
    {
        private LogicCombatItemData m_unitData;

        private int m_unitType;
        private int m_unitCount;
        private int m_gameObjectId;
        private int m_slotId;

        public LogicCancelUnitProductionCommand()
        {
            // LogicCancelConstructionCommand.
        }

        public override void Decode(ByteStream stream)
        {
            this.m_gameObjectId = stream.ReadInt();
            this.m_unitType = stream.ReadInt();
            this.m_unitData = (LogicCombatItemData) ByteStreamHelper.ReadDataReference(stream, (this.m_unitType == 0 || this.m_unitType == 3) ? LogicDataType.CHARACTER : LogicDataType.SPELL);
            this.m_unitCount = stream.ReadInt();
            this.m_slotId = stream.ReadInt();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_gameObjectId);
            encoder.WriteInt(this.m_unitType);
            ByteStreamHelper.WriteDataReference(encoder, this.m_unitData);
            encoder.WriteInt(this.m_unitCount);
            encoder.WriteInt(this.m_slotId);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CANCEL_UNIT_PRODUCTION;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_gameObjectId = 0;
            this.m_unitType = 0;
            this.m_slotId = 0;
            this.m_unitCount = 0;
            this.m_unitData = null;
        }

        public override int Execute(LogicLevel level)
        {
                        if (this.m_unitData == null)
                        {
                            return -24;
                        }

                        LogicUnitProduction production = level.GetGameObjectManager().GetUnitProduction(this.m_unitData.GetProductionQueueType());

                        if (production == null)
                        {
                            return -25;
                        }

                        if (production.IsLocked())
                        {
                            return -23;
                        }

                        if (this.m_unitCount < 1)
                        {
                            return -1;
                        }

                        for (int i = 0; i < this.m_unitCount && production.RemoveUnit(this.m_unitData, this.m_slotId); i++)
                        {
                        }

                        return 0;
        }
    }
}