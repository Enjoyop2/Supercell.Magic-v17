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

        public LogicSwapDefensiveHeroCommand()
        {
            this.m_layoutId = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_draft = stream.ReadBoolean();
            this.m_heroData = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
            this.m_layoutId = stream.ReadVInt();
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_draft);
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
            encoder.WriteVInt(this.m_layoutId);
            encoder.WriteVInt(this.m_gameObjectId);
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

        /// <summary>v17.360.13 LogicSwapDefensiveHeroCommand::execute: a flag that has the hero already takes the replaced one.</summary>
        public override int Execute(LogicLevel level)
        {
            if (this.m_layoutId < 0 || this.m_layoutId >= LogicLevel.LAYOUT_COUNT)
            {
                return -2;
            }

            if (this.m_heroData == null)
            {
                return -3;
            }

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
