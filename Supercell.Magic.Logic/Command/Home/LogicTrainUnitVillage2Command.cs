namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicTrainUnitVillage2Command : LogicCommand
    {
        private int m_gameObjectId;
        private LogicCharacterData m_unitData;

        public LogicTrainUnitVillage2Command()
        {
            // LogicTrainUnitVillage2Command.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_gameObjectId = stream.ReadVInt();
            this.m_unitData = (LogicCharacterData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_gameObjectId);
            ByteStreamHelper.WriteDataReference(encoder, this.m_unitData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TRAIN_UNIT_VILLAGE2;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_gameObjectId = 0;
            this.m_unitData = null;
        }

        public override int Execute(LogicLevel level)
        {
                        if (this.m_gameObjectId < 1)
                        {
                            return -1;
                        }

                        if (level.GetVillageType() != 1)
                        {
                            return -2;
                        }

                        if (this.m_unitData == null || this.m_unitData.GetVillageType() != 1)
                        {
                            return -3;
                        }

                        if (!level.GetCalendar().IsProductionEnabled(this.m_unitData))
                        {
                            return -4;
                        }

                        LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(1);

                        if (!(gameObjectManager.GetGameObjectByID(this.m_gameObjectId) is LogicBuilding building))
                        {
                            return -5;
                        }

                        LogicVillage2UnitComponent component = building.GetVillage2UnitComponent();

                        if (component == null)
                        {
                            return -6;
                        }

                        if (!this.m_unitData.IsUnlockedForProductionHouseLevel(gameObjectManager.GetHighestBuildingLevel(this.m_unitData.GetProductionHouseData()), level))
                        {
                            return -7;
                        }

                        if (!component.IsEmpty())
                        {
                            return -9;
                        }

                        component.SetUnitType(this.m_unitData);
                        return 0;
        }
    }
}