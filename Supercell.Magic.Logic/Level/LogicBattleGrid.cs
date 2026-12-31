namespace Supercell.Magic.Logic.Level
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    // Finds the game objects around a point during a battle. The order of the results is the order of the cells.
    public class LogicBattleGrid
    {
        public const int MAX_RADIUS = 10240;

        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicGameObject> m_movedCharacters;

        private LogicBattleGridLayer[] m_layers;
        private int m_width;
        private int m_height;
        private bool m_charactersOutdated;

        public LogicBattleGrid(LogicLevel level)
        {
            this.m_level = level;
            this.m_movedCharacters = new LogicArrayList<LogicGameObject>();
        }

        public void Build()
        {
            if (this.m_level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("disableBattleGrid"))
            {
                return;
            }

            if (this.m_layers == null)
            {
                this.m_width = (this.m_level.GetWidth() + LogicBattleGridLayer.CELL_SIZE - 1) / LogicBattleGridLayer.CELL_SIZE;
                this.m_height = (this.m_level.GetHeight() + LogicBattleGridLayer.CELL_SIZE - 1) / LogicBattleGridLayer.CELL_SIZE;
                this.m_layers = new LogicBattleGridLayer[LogicGameObject.GAMEOBJECT_TYPE_COUNT];

                this.m_layers[(int) LogicGameObjectType.BUILDING] = new LogicBattleGridLayer(this.m_width, this.m_height);
                this.m_layers[(int) LogicGameObjectType.CHARACTER] = new LogicBattleGridLayer(this.m_width, this.m_height);
                this.m_layers[(int) LogicGameObjectType.OBSTACLE] = new LogicBattleGridLayer(this.m_width, this.m_height);
                this.m_layers[(int) LogicGameObjectType.TRAP] = new LogicBattleGridLayer(this.m_width, this.m_height);
                this.m_layers[(int) LogicGameObjectType.DECO] = new LogicBattleGridLayer(this.m_width, this.m_height);
            }

            this.BuildLayer(LogicGameObjectType.BUILDING);
            this.BuildLayer(LogicGameObjectType.TRAP);
            this.BuildLayer(LogicGameObjectType.OBSTACLE);
            this.BuildLayer(LogicGameObjectType.DECO);
            this.BuildCharacters();
        }

        public void BuildCharacters()
        {
            if (this.m_layers != null)
            {
                this.BuildLayer(LogicGameObjectType.CHARACTER);
                this.m_movedCharacters.Clear();
                this.m_charactersOutdated = false;
            }
        }

        // The characters are moving: until the next build they are searched one by one.
        public void SetCharactersOutdated()
        {
            this.m_charactersOutdated = this.m_layers != null;
        }

        public void AddCharacter(LogicCharacter character)
        {
            if (this.m_layers != null)
            {
                this.m_movedCharacters.Add(character);
            }
        }

        public void MoveCharacter(LogicCharacter character, int x, int y)
        {
            if (this.m_layers != null)
            {
                LogicBattleGridLayer layer = this.m_layers[(int) LogicGameObjectType.CHARACTER];

                if (layer.GetCell(character.GetX(), character.GetY()) != layer.GetCell(x, y) && this.m_movedCharacters.IndexOf(character) == -1)
                {
                    layer.Remove(character);
                    this.m_movedCharacters.Add(character);
                }
            }
        }

        public void RemoveGameObject(LogicGameObject gameObject)
        {
            if (this.m_layers != null)
            {
                switch (gameObject.GetGameObjectType())
                {
                    case LogicGameObjectType.OBSTACLE:
                    case LogicGameObjectType.TRAP:
                        this.m_layers[(int) gameObject.GetGameObjectType()].Remove(gameObject);
                        break;
                    case LogicGameObjectType.CHARACTER:
                        if (!this.m_layers[(int) LogicGameObjectType.CHARACTER].Remove(gameObject))
                        {
                            int idx = this.m_movedCharacters.IndexOf(gameObject);

                            if (idx != -1)
                            {
                                this.m_movedCharacters.Remove(idx);
                            }
                        }

                        break;
                }
            }
        }

        // Altitude: 0 any, 1 air, 2 ground.
        public LogicArrayList<LogicCharacter> GetCharactersInRadius(int x, int y, int radius, int altitude, LogicGameObjectFilter filter = null)
        {
            LogicArrayList<LogicCharacter> characters = new LogicArrayList<LogicCharacter>();

            if (radius < 1)
            {
                return characters;
            }

            if (this.m_layers == null || radius > MAX_RADIUS || this.m_charactersOutdated)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

                for (int i = 0, size = gameObjects.Size(); i < size; i++)
                {
                    LogicBattleGrid.AddCharacterInRadius(characters, (LogicCharacter) gameObjects[i], x, y, radius, altitude, filter);
                }

                return characters;
            }

            LogicBattleGridLayer layer = this.m_layers[(int) LogicGameObjectType.CHARACTER];

            if (layer.GetGameObjectCount() >= 1)
            {
                for (int row = layer.GetRow(y - radius), endRow = layer.GetRow(y + radius); row <= endRow; row++)
                {
                    for (int column = layer.GetColumn(x - radius), endColumn = layer.GetColumn(x + radius); column <= endColumn; column++)
                    {
                        int cell = column + this.m_width * row;

                        for (int i = layer.GetCellStart(cell), end = i + layer.GetCellCount(cell); i < end; i++)
                        {
                            LogicBattleGrid.AddCharacterInRadius(characters, (LogicCharacter) layer.GetGameObject(i), x, y, radius, altitude, filter);
                        }
                    }
                }
            }

            for (int i = 0; i < this.m_movedCharacters.Size(); i++)
            {
                LogicBattleGrid.AddCharacterInRadius(characters, (LogicCharacter) this.m_movedCharacters[i], x, y, radius, altitude, filter);
            }

            return characters;
        }

        // Measured from the middle of the game object or from its nearest point.
        public LogicArrayList<LogicGameObject> GetStaticObjectsInRadius(LogicGameObjectType type, int x, int y, int radius, bool nearestPoint, LogicGameObjectFilter filter = null)
        {
            LogicArrayList<LogicGameObject> result = new LogicArrayList<LogicGameObject>();

            if (radius < 1)
            {
                return result;
            }

            if (this.m_layers == null || radius > MAX_RADIUS)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_level.GetGameObjectManager().GetGameObjects(type);

                for (int i = 0, size = gameObjects.Size(); i < size; i++)
                {
                    this.AddStaticObjectInRadius(result, gameObjects[i], x, y, radius, nearestPoint, filter, -1);
                }

                return result;
            }

            LogicBattleGridLayer layer = this.m_layers[(int) type];

            if (layer.GetGameObjectCount() != 0)
            {
                for (int row = layer.GetRow(y - radius), endRow = layer.GetRow(y + radius); row <= endRow; row++)
                {
                    for (int column = layer.GetColumn(x - radius), endColumn = layer.GetColumn(x + radius); column <= endColumn; column++)
                    {
                        int cell = column + this.m_width * row;

                        for (int i = layer.GetCellStart(cell), end = i + layer.GetCellCount(cell); i < end; i++)
                        {
                            this.AddStaticObjectInRadius(result, layer.GetGameObject(i), x, y, radius, nearestPoint, filter, cell);
                        }
                    }
                }
            }

            return result;
        }

        public LogicArrayList<LogicGameObject> GetCombatObjectsInRadius(int x, int y, int radius, bool buildings, bool nearestPoint)
        {
            LogicArrayList<LogicGameObject> result = buildings
                ? this.GetStaticObjectsInRadius(LogicGameObjectType.BUILDING, x, y, radius, nearestPoint)
                : new LogicArrayList<LogicGameObject>();
            LogicArrayList<LogicCharacter> characters = this.GetCharactersInRadius(x, y, radius, 0);

            for (int i = 0; i < characters.Size(); i++)
            {
                result.Add(characters[i]);
            }

            return result;
        }

        public LogicArrayList<LogicGameObject> GetGameObjectsInRadius(int x, int y, int radius, bool nearestPoint)
        {
            LogicArrayList<LogicGameObject> result = this.GetCombatObjectsInRadius(x, y, radius, true, nearestPoint);

            result.AddAll(this.GetStaticObjectsInRadius(LogicGameObjectType.OBSTACLE, x, y, radius, nearestPoint));
            result.AddAll(this.GetStaticObjectsInRadius(LogicGameObjectType.TRAP, x, y, radius, nearestPoint));
            result.AddAll(this.GetStaticObjectsInRadius(LogicGameObjectType.DECO, x, y, radius, nearestPoint));

            return result;
        }

        private void BuildLayer(LogicGameObjectType type)
        {
            this.m_layers[(int) type].Build(this.m_level.GetGameObjectManager().GetGameObjects(type), this.m_level.GetStage());
        }

        private static void AddCharacterInRadius(LogicArrayList<LogicCharacter> characters, LogicCharacter character, int x, int y, int radius, int altitude, LogicGameObjectFilter filter)
        {
            int distanceX = character.GetX() - x;
            int distanceY = character.GetY() - y;

            if ((altitude == 0 || (altitude == 1) == character.IsFlying()) && (!character.GetRecalled() || character.IsRedeploying()) &&
                distanceX * distanceX + distanceY * distanceY < radius * radius && (filter == null || filter.TestGameObject(character)))
            {
                characters.Add(character);
            }
        }

        // A game object covers several cells and is reported by the one that has its point.
        private void AddStaticObjectInRadius(LogicArrayList<LogicGameObject> result, LogicGameObject gameObject, int x, int y, int radius, bool nearestPoint, LogicGameObjectFilter filter,
                                             int cell)
        {
            int pointX = gameObject.GetMidX();
            int pointY = gameObject.GetMidY();

            if (nearestPoint)
            {
                pointX = LogicMath.Max(LogicMath.Min(x, gameObject.GetX() + (gameObject.GetWidthInTiles() << 9) - 1), gameObject.GetX());
                pointY = LogicMath.Max(LogicMath.Min(y, gameObject.GetY() + (gameObject.GetHeightInTiles() << 9) - 1), gameObject.GetY());
            }

            if ((cell == -1 || pointX / LogicBattleGridLayer.CELL_SIZE + this.m_width * (pointY / LogicBattleGridLayer.CELL_SIZE) == cell) &&
                (pointX - x) * (pointX - x) + (pointY - y) * (pointY - y) < radius * radius && (filter == null || filter.TestGameObject(gameObject)))
            {
                result.Add(gameObject);
            }
        }
    }
}
