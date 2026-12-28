namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSpeedUpConstructionCommand : LogicCommand
    {
        private int m_gameObjectId;
        private int m_villageType;
        private int m_boosterType;
        private LogicSpecialAbilityData m_specialAbilityData;

        public LogicSpeedUpConstructionCommand()
        {
            // LogicSpeedUpConstructionCommand.
        }

        public LogicSpeedUpConstructionCommand(int gameObjectId)
        {
            this.m_gameObjectId = gameObjectId;
        }

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicSpeedUpConstructionCommand::decode (0x100910c64)
            this.m_gameObjectId = stream.ReadVInt();
            this.m_villageType = stream.ReadVInt();
            this.m_boosterType = stream.ReadVInt();
            this.m_specialAbilityData = (LogicSpecialAbilityData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SPECIAL_ABILITY);

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_gameObjectId);
            encoder.WriteVInt(this.m_villageType);
            encoder.WriteVInt(this.m_boosterType);
            ByteStreamHelper.WriteDataReference(encoder, this.m_specialAbilityData);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SPEED_UP_CONSTRUCTION;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSpeedUpConstructionCommand::execute
            if (this.m_villageType < 0 || this.m_villageType > 1)
            {
                return -5;
            }

            LogicGameObject gameObject = level.GetGameObjectManagerAt(this.m_villageType).GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return -5;
            }

            switch (gameObject.GetGameObjectType())
            {
                case LogicGameObjectType.BUILDING:
                    LogicWeaponComponent weaponComponent = gameObject.GetWeaponComponent();

                    if (weaponComponent != null && weaponComponent.IsUpgrading())
                    {
                        return weaponComponent.SpeedUpUpgrading(this.m_boosterType) ? 0 : -4;
                    }

                    LogicSeasonalDefenseComponent seasonalDefenseComponent = gameObject.GetSeasonalDefenseComponent();

                    if (seasonalDefenseComponent != null && seasonalDefenseComponent.IsArchetypeUpgrading(this.m_specialAbilityData))
                    {
                        LogicSeasonalDefenseModuleData moduleData = seasonalDefenseComponent.GetUpgradingModuleForArchetype(this.m_specialAbilityData);
                        return seasonalDefenseComponent.SpeedUpUpgrading(moduleData, this.m_boosterType) ? 0 : -5;
                    }

                    return ((LogicBuilding) gameObject).SpeedUpConstruction(this.m_boosterType) ? 0 : -1;
                case LogicGameObjectType.TRAP:
                    return ((LogicTrap) gameObject).SpeedUpConstruction(this.m_boosterType) ? 0 : -2;
                case LogicGameObjectType.VILLAGE_OBJECT:
                    return ((LogicVillageObject) gameObject).SpeedUpCostruction() ? 0 : -1;
                default:
                    return -3;
            }
        }
    }
}