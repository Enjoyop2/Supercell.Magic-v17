namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Debug;

    public static class LogicGameObjectFactory
    {
        public static LogicGameObject CreateGameObject(LogicGameObjectData data, LogicLevel level, int villageType, int stage = 0)
        {
            LogicGameObject gameObject = null;

            // Matches v17.360.13 LogicGameObjectFactory::createGameObject (0x100afe5ac)
            switch (data.GetDataType())
            {
                case LogicDataType.BUILDING:
                case LogicDataType.CAPITAL_BUILDING:
                    gameObject = new LogicBuilding(data, level, villageType);
                    break;
                case LogicDataType.CHARACTER:
                case LogicDataType.HERO:
                case LogicDataType.PET:
                case LogicDataType.CAPITAL_CHARACTER:
                    gameObject = new LogicCharacter(data, level, villageType);
                    break;
                case LogicDataType.PROJECTILE:
                case LogicDataType.CAPITAL_PROJECTILE:
                    gameObject = new LogicProjectile(data, level, villageType);
                    break;
                case LogicDataType.OBSTACLE:
                case LogicDataType.CAPITAL_OBSTACLE:
                    gameObject = new LogicObstacle(data, level, villageType);
                    break;
                case LogicDataType.TRAP:
                case LogicDataType.CAPITAL_TRAP:
                    gameObject = new LogicTrap(data, level, villageType);
                    break;
                case LogicDataType.ALLIANCE_PORTAL:
                    gameObject = new LogicAlliancePortal(data, level, villageType);
                    break;
                case LogicDataType.DECO:
                case LogicDataType.CAPITAL_DECO:
                    gameObject = new LogicDeco(data, level, villageType);
                    break;
                case LogicDataType.SPELL:
                case LogicDataType.CAPITAL_SPELL:
                    gameObject = new LogicSpell(data, level, villageType);
                    break;
                case LogicDataType.VILLAGE_OBJECT:
                case LogicDataType.CAPITAL_VILLAGE_OBJECT:
                    gameObject = new LogicVillageObject(data, level, villageType);
                    break;
                case LogicDataType.CAPITAL_RUIN:
                    gameObject = new LogicCompoundBuilding(data, level, villageType);
                    break;
                case LogicDataType.HERO_FLAG:
                    gameObject = new LogicHeroFlag(data, level, villageType);
                    break;
                default:
                {
                    Debugger.Warning("Trying to create game object with data that does not inherit LogicGameObjectData. GlobalId=" + data.GetGlobalID());
                    break;
                }
            }

            gameObject?.SetStage(stage);
            return gameObject;
        }

        /// <summary>The kind of game object that the data describes, or -1 when it describes none. v17.360.13 LogicGameObjectFactory::getGameObjectType (0x100AFE810).</summary>
        public static LogicGameObjectType GetGameObjectType(LogicDataType dataType)
        {
            switch (dataType)
            {
                case LogicDataType.BUILDING:
                case LogicDataType.CAPITAL_BUILDING:
                    return LogicGameObjectType.BUILDING;
                case LogicDataType.CHARACTER:
                case LogicDataType.HERO:
                case LogicDataType.PET:
                case LogicDataType.CAPITAL_CHARACTER:
                    return LogicGameObjectType.CHARACTER;
                case LogicDataType.PROJECTILE:
                case LogicDataType.CAPITAL_PROJECTILE:
                    return LogicGameObjectType.PROJECTILE;
                case LogicDataType.OBSTACLE:
                case LogicDataType.CAPITAL_OBSTACLE:
                    return LogicGameObjectType.OBSTACLE;
                case LogicDataType.TRAP:
                case LogicDataType.CAPITAL_TRAP:
                    return LogicGameObjectType.TRAP;
                case LogicDataType.ALLIANCE_PORTAL:
                    return LogicGameObjectType.ALLIANCE_PORTAL;
                case LogicDataType.DECO:
                case LogicDataType.CAPITAL_DECO:
                    return LogicGameObjectType.DECO;
                case LogicDataType.SPELL:
                case LogicDataType.CAPITAL_SPELL:
                    return LogicGameObjectType.SPELL;
                case LogicDataType.VILLAGE_OBJECT:
                case LogicDataType.CAPITAL_VILLAGE_OBJECT:
                    return LogicGameObjectType.VILLAGE_OBJECT;
                case LogicDataType.CAPITAL_RUIN:
                    return LogicGameObjectType.COMPOUND_BUILDING;
                case LogicDataType.HERO_FLAG:
                    return LogicGameObjectType.HERO_FLAG;
                default:
                    return (LogicGameObjectType) (-1);
            }
        }
    }
}