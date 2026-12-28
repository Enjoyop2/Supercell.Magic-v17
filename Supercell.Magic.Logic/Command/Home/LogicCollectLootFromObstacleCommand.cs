namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Takes a part of the loot of an obstacle.</summary>
    public sealed class LogicCollectLootFromObstacleCommand : LogicCommand
    {
        private int m_gameObjectId;

        public override void Decode(ByteStream stream)
        {
            this.m_gameObjectId = stream.ReadInt();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_gameObjectId);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.COLLECT_LOOT_FROM_OBSTACLE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicCollectLootFromObstacleCommand::execute (0x100863520)
            if (level.GetState() != 1)
            {
                return -6;
            }

            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.OBSTACLE)
            {
                return -3;
            }

            LogicObstacle obstacle = (LogicObstacle) gameObject;
            LogicObstacleData obstacleData = obstacle.GetObstacleData();

            if (!obstacleData.IsEnabledInVillageType(level.GetVillageType()))
            {
                return -32;
            }

            if (obstacleData.GetCollectLootOnSelect() < 1)
            {
                return -2;
            }

            if (!obstacle.CanStartClearing())
            {
                return -1;
            }

            if (obstacleData.IsBonusGembox() || obstacleData.IsLegacyLootCart())
            {
                return -4;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (obstacle.GetVillageType() == 1 && playerAvatar.GetVillage2TownHallLevel() < LogicDataTables.GetGlobals().GetMinVillage2TownHallLevelForDestructObstacle())
            {
                return -5;
            }

            return obstacle.CollectLoot(obstacleData.GetCollectLootOnSelect(), playerAvatar) ? 0 : -10;
        }
    }
}
