namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSpeedUpUpgradeUnitCommand : LogicCommand
    {
        private int m_gameObjectId;
        private int m_costType;
        private LogicCombatItemData m_unitData;
        private LogicCommand m_command;

        public LogicSpeedUpUpgradeUnitCommand()
        {
            // LogicSpeedUpUpgradeUnitCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_gameObjectId = stream.ReadInt();
            this.m_unitData = ByteStreamHelper.ReadDataReference(stream) as LogicCombatItemData;
            this.m_costType = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_command = LogicCommandManager.DecodeCommand(stream);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_gameObjectId);
            ByteStreamHelper.WriteDataReference(encoder, this.m_unitData);
            encoder.WriteInt(this.m_costType);
            encoder.WriteBoolean(this.m_command != null);

            if (this.m_command != null)
            {
                LogicCommandManager.EncodeCommand(encoder, this.m_command);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SPEED_UP_UPGRADE_UNIT;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_gameObjectId = 0;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSpeedUpUpgradeUnitCommand::execute
            if (this.m_unitData == null)
            {
                return -2;
            }

            LogicBuilding building = level.GetGameObjectManagerAt(this.m_unitData.GetVillageType()).GetGameObjectByID(this.m_gameObjectId) as LogicBuilding;

            if (building == null)
            {
                return -1;
            }

            LogicUnitUpgradeComponent unitUpgradeComponent = building.GetUnitUpgradeComponent();

            if (unitUpgradeComponent == null)
            {
                return -3;
            }

            if (unitUpgradeComponent.GetCurrentlyUpgradedUnit() == this.m_unitData)
            {
                if (!unitUpgradeComponent.SpeedUp(this.m_costType))
                {
                    return -5;
                }
            }
            else
            {
                LogicUnitUpgradeSlot temporaryUpgradeSlot = unitUpgradeComponent.GetTemporaryUpgradeSlot();

                if (temporaryUpgradeSlot == null || temporaryUpgradeSlot.GetUnit() != this.m_unitData)
                {
                    return -7;
                }

                if (!unitUpgradeComponent.SpeedUpTemp(this.m_costType))
                {
                    return -6;
                }
            }

            if (this.m_command != null)
            {
                int commandType = (int) this.m_command.GetCommandType();

                if (commandType >= 5000 && commandType < 7000)
                {
                    this.m_command.Execute(level);
                }
            }

            return 0;
        }
    }
}