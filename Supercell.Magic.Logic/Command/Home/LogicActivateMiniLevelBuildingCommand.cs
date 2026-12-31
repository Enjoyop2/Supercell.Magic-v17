namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicActivateMiniLevelBuildingCommand : LogicCommand
    {
        private int m_gameObjectId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override int Execute(LogicLevel level)
        {
            var obj = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);
            if (obj == null)
                return -1;
            if (obj.GetGameObjectType() is not (LogicGameObjectType.DECO or LogicGameObjectType.OBSTACLE))
                return -2;
            if (obj.GetVillageType() != 0 || obj.IsCapitalObject())
                return -5;

            var resource = LogicDataTables.GetResourceByName("SparkyStone", null);
            int cost = LogicDataTables.GetGlobalByName("MINI_LEVEL_DECOS_COST", null).GetNumberValue();
            var player = level.GetPlayerAvatar();
            if (!player.HasEnoughResources(resource, cost, true, this, false))
                return -4;

            if (obj is LogicDeco deco)
            {
                if (deco.IsMiniLeveled())
                    return -3;
                if (!deco.CanActivateMiniLevel())
                    return -6;
                deco.ActivateMiniLevel();
            }
            else
            {
                var obstacle = (LogicObstacle) obj;
                if (obstacle.IsMiniLeveled())
                    return -3;
                if (!obstacle.IsShoveled())
                    return -7;
                if (!obstacle.CanActivateMiniLevel())
                    return -8;
                obstacle.ActivateMiniLevel();
            }

            player.CommodityCountChangeHelper(0, resource, -cost);
            obj.GetListener()?.RefreshState();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ACTIVATE_MINI_LEVEL_BUILDING;
        }
    }
}
