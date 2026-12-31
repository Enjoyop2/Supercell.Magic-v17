namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSwapDefensiveHeroCommand : LogicCommand
    {
        private int m_layoutId;
        private bool m_draft;
        private int m_gameObjectId;
        private LogicHeroData m_heroData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_gameObjectId = stream.ReadVInt();
            this.m_layoutId = stream.ReadVInt();
            this.m_heroData = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
            this.m_draft = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_gameObjectId);
            encoder.WriteVInt(this.m_layoutId);
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
            encoder.WriteBoolean(this.m_draft);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SWAP_DEFENSIVE_HERO;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_heroData = null;
        }

        public override int Execute(LogicLevel level)
        {
            if ((uint) this.m_layoutId >= LogicLevel.LAYOUT_COUNT)
            {
                return -2;
            }

            if (this.m_heroData == null)
            {
                return -3;
            }

            if (this.m_heroData.GetVillageType() != 0)
                return -9;

            LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
            LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return 4;
            }

            if (gameObject.GetGameObjectType() != LogicGameObjectType.HERO_FLAG)
            {
                return -5;
            }

            if (gameObjectManager.GetHeroTavern() == null)
            {
                return -6;
            }

            if (!LogicHeroFlag.IsEnabled(level))
            {
                return -8;
            }

            if (level.GetPlayerAvatar().GetHeroState(this.m_heroData) == 0)
            {
                return -7;
            }

            LogicHeroFlag heroFlag = (LogicHeroFlag) gameObject;
            LogicHeroData replacedHero = heroFlag.GetDefendingHero(this.m_layoutId, this.m_draft);
            LogicArrayList<LogicGameObject> heroFlags = gameObjectManager.GetGameObjects(LogicGameObjectType.HERO_FLAG);

            for (int i = 0; i < heroFlags.Size(); i++)
            {
                LogicHeroFlag otherFlag = (LogicHeroFlag) heroFlags[i];

                if (otherFlag.GetDefendingHero(this.m_layoutId, this.m_draft) == this.m_heroData)
                {
                    otherFlag.SetDefendingHero(replacedHero, this.m_layoutId, this.m_draft);
                    break;
                }
            }

            heroFlag.SetDefendingHero(this.m_heroData, this.m_layoutId, this.m_draft);
            return 0;
        }
    }
}
