namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Debug;

    public sealed class LogicTrainUnitCommand : LogicCommand
    {
        private LogicCombatItemData m_unitData;

        private int m_unitType;
        private int m_trainCount;
        private int m_gameObjectId;
        private int m_slotId;

        public LogicTrainUnitCommand()
        {
            // LogicTrainUnitCommand.
        }

        public override void Decode(ByteStream stream)
        {
            this.m_gameObjectId = stream.ReadInt();
            this.m_unitType = stream.ReadInt();
            // v17.360.13 LogicTrainUnitCommand::decode (0x10093ece0): unitType 0 or 3 -> CHARACTER, else SPELL
            this.m_unitData = (LogicCombatItemData) ByteStreamHelper.ReadDataReference(stream, (this.m_unitType == 0 || this.m_unitType == 3) ? LogicDataType.CHARACTER : LogicDataType.SPELL);
            this.m_trainCount = stream.ReadInt();
            this.m_slotId = stream.ReadInt();

            if (!LogicDataTables.GetGlobals().UseDragInTraining())
            {
                this.m_slotId = -1;
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_gameObjectId);
            encoder.WriteInt(this.m_unitType);
            ByteStreamHelper.WriteDataReference(encoder, this.m_unitData);
            encoder.WriteInt(this.m_trainCount);
            encoder.WriteInt(this.m_slotId);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TRAIN_UNIT;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_gameObjectId = 0;
            this.m_unitType = 0;
            this.m_slotId = 0;
            this.m_trainCount = 0;
            this.m_unitData = null;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicTrainUnitCommand::execute (0x10093EAA0)
            if (level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            if (this.m_trainCount < 1 || this.m_trainCount > 100)
            {
                return -20;
            }

            if (this.m_unitData == null || !level.GetCalendar().IsProductionEnabled(this.m_unitData) ||
                !level.GetSuperLicencesManager().IsAllowed(this.m_unitData))
            {
                return -50;
            }

            LogicUnitProduction production = level.GetGameObjectManagerAt(0).GetUnitProduction(this.m_unitData.GetProductionQueueType());

            if (production == null || !production.CanAddUnitToQueue(this.m_unitData, false))
            {
                return -40;
            }

            // Not in Game.i64: a slot the queue does not have leaves a gap in it, which crashes the server.
            if (this.m_slotId < -1 || this.m_slotId > production.GetSlotCount())
            {
                return -41;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            for (int i = 0; i < this.m_trainCount && production.CanAddUnitToQueue(this.m_unitData, false); i++)
            {
                if (playerAvatar.GetFreeUnitCount(this.m_unitData) > 0)
                {
                    playerAvatar.CommodityCountChangeHelper(9, this.m_unitData, -1);
                }

                // The queue gets shorter when the added unit joins two slots of the same troop.
                int slotCount = production.GetSlotCount();
                production.AddUnitToQueue(this.m_unitData, this.m_slotId == -1 ? slotCount : LogicMath.Min(this.m_slotId, slotCount), false);
            }

            return 0;
        }
    }
}