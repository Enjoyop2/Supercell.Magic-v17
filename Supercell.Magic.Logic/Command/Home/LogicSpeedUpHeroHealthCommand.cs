namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSpeedUpHeroHealthCommand : LogicCommand
    {
        private int m_villageType;
        private LogicHeroData m_heroData;
        private int m_gameObjectId;

        public LogicSpeedUpHeroHealthCommand()
        {
            // LogicSpeedUpHeroUpgradeCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_villageType = stream.ReadVInt();
            this.m_heroData = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_villageType);
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SPEED_UP_HERO_HEALTH;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_heroData != null)
            {
                LogicBuilding heroTavern = level.GetGameObjectManager().GetHeroTavern();

                if (heroTavern == null)
                {
                    return -4;
                }

                return LogicGamePlayUtil.SpeedUpHealth(heroTavern, this.m_heroData) ? 0 : -6;
            }

            LogicGameObjectManager gameObjectManager = (uint) this.m_villageType <= 1 ? level.GetGameObjectManagerAt(this.m_villageType) : level.GetGameObjectManager();
            LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return -1;
            }

            LogicBuilding building = (LogicBuilding) gameObject;
            LogicHeroBaseComponent heroBaseComponent = building.GetHeroBaseComponent();

            if (heroBaseComponent == null)
            {
                return -2;
            }

            return LogicGamePlayUtil.SpeedUpHealth(building, heroBaseComponent.GetHeroData()) ? 0 : -3;
        }
    }
}