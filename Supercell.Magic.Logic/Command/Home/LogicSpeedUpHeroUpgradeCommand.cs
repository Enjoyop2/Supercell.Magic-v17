namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSpeedUpHeroUpgradeCommand : LogicCommand
    {
        private int m_villageType;
        private int m_costType;
        private LogicHeroData m_heroData;
        private int m_gameObjectId;

        public LogicSpeedUpHeroUpgradeCommand()
        {
            // LogicSpeedUpHeroUpgradeCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_villageType = stream.ReadVInt();
            this.m_costType = stream.ReadVInt();
            this.m_heroData = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_villageType);
            encoder.WriteVInt(this.m_costType);
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SPEED_UP_HERO_UPGRADE;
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

                return heroTavern.GetHeroTavernComponent().SpeedUpHeroUpgrade(this.m_heroData, this.m_costType) ? 0 : -7;
            }

            LogicGameObjectManager gameObjectManager = (uint) this.m_villageType <= 1 ? level.GetGameObjectManagerAt(this.m_villageType) : level.GetGameObjectManager();
            LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return -1;
            }

            LogicHeroBaseComponent heroBaseComponent = ((LogicBuilding) gameObject).GetHeroBaseComponent();

            if (heroBaseComponent == null)
            {
                return -2;
            }

            return heroBaseComponent.SpeedUpUpgrade(this.m_costType) ? 0 : -3;
        }
    }
}