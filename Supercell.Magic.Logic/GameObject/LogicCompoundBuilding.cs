namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCompoundBuilding: a ruin of the clan capital.</summary>
    public class LogicCompoundBuilding : LogicGameObject
    {
        private int m_repair;
        private bool m_repaired;

        public LogicCompoundBuilding(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            // LogicCompoundBuilding.
        }

        public LogicCompoundBuildingData GetCompoundBuildingData()
        {
            return (LogicCompoundBuildingData) this.m_data;
        }

        public override LogicGameObjectType GetGameObjectType()
        {
            return LogicGameObjectType.COMPOUND_BUILDING;
        }

        public override int GetWidthInTiles()
        {
            return this.GetCompoundBuildingData().GetWidth();
        }

        public override int GetHeightInTiles()
        {
            return this.GetCompoundBuildingData().GetHeight();
        }

        public override int PassableSubtilesAtEdge()
        {
            return 0;
        }

        public override bool IsPassable()
        {
            return false;
        }

        /// <summary>v17.360.13 LogicCompoundBuilding::isPassable (0x100AF790C).</summary>
        public override bool IsPassable(int x, int y)
        {
            return (this.GetCompoundBuildingData().GetValue216(x, y) & 0xF) == 0;
        }

        public override bool ShouldDestruct()
        {
            return this.m_repaired;
        }

        /// <summary>v17.360.13 LogicCompoundBuilding::canRepair (0x100AF793C): whether the clan can start the repair.</summary>
        public bool CanRepair(bool callListener)
        {
            if (this.m_repair > 0 || this.m_repaired)
            {
                return false;
            }

            int requiredHallLevel = this.GetCompoundBuildingData().GetRequiredHallLevel();

            if (requiredHallLevel < 1)
            {
                return true;
            }

            LogicBuilding hall = this.GetGameObjectManager().GetTownHall();

            if (hall != null && hall.GetUpgradeLevel() >= requiredHallLevel)
            {
                return true;
            }

            if (callListener)
            {
                this.m_level.GetGameListener().TownHallLevelTooLow(requiredHallLevel);
            }

            return false;
        }

        /// <summary>v17.360.13 LogicCompoundBuilding::getNeededRepairProgress (0x100AF7A08).</summary>
        public int GetNeededRepairProgress()
        {
            return this.m_repair < 1 ? 0 : LogicMath.Max(0, this.GetCompoundBuildingData().GetRepairCost() - this.m_repair);
        }

        public override bool HasOngoingCapitalUpgrade()
        {
            return this.m_repair > 0;
        }

        public override bool CanHaveCapitalUpgrade()
        {
            return this.CanRepair(false);
        }

        public override AllianceCapitalUpgradeEntry GetCapitalUpgradeEntry()
        {
            // v17.360.13 LogicCompoundBuilding::getCapitalUpgradeEntry (0x100AF7AAC)
            return this.HasOngoingCapitalUpgrade() || this.CanRepair(false)
                ? new AllianceCapitalUpgradeEntry(this, false, 0, this.m_repair, this.GetCompoundBuildingData().GetRepairCost())
                : null;
        }

        public override LogicGameObject ApplyCapitalUpgradeEntry(AllianceCapitalUpgradeEntry entry)
        {
            // v17.360.13 LogicCompoundBuilding::applyCapitalUpgradeEntry (0x100AF7B70)
            if (this.m_repaired)
            {
                return this;
            }

            int repairCost = this.GetCompoundBuildingData().GetRepairCost();

            if (this.m_repair <= 0)
            {
                this.GetListener()?.RefreshState();
            }

            this.m_repair = LogicMath.Min(entry.GetValue40(), repairCost);

            return this.m_repair >= repairCost ? this.FinishRepair() : this;
        }

        /// <summary>Puts the objects of the ruin in its place. Returns the one closest to the corner of the ruin.</summary>
        public LogicGameObject FinishRepair()
        {
            // v17.360.13 LogicCompoundBuilding::finishRepair (0x100AF729C)
            if (!this.m_level.IsInHomeState())
            {
                return this;
            }

            LogicArrayList<LogicCompoundBuildingObject> objects = this.GetCompoundBuildingData().GetObjects();
            LogicBuilding firstWall = this.GetFirstWall();
            LogicGameObject nearest = null;
            int nearestDistance = 0x7FFFFFFF;
            int wallLevel = firstWall != null ? firstWall.GetUpgradeLevel() : -1;
            bool wallsAdded = false;

            this.m_repair = 0;

            for (int i = 0; i < objects.Size(); i++)
            {
                LogicCompoundBuildingObject compoundObject = objects[i];
                LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(compoundObject.GetData(), this.m_level, this.m_villageType);
                int distance = new LogicVector2(compoundObject.GetX(), compoundObject.GetY()).GetLength();

                gameObject.SetInitialPosition(this.GetX() + (compoundObject.GetX() << 9), this.GetY() + (compoundObject.GetY() << 9));
                this.GetGameObjectManager().AddGameObject(gameObject, -1);

                if (distance < nearestDistance)
                {
                    nearest = gameObject;
                    nearestDistance = distance;
                }

                if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
                {
                    LogicBuilding building = (LogicBuilding) gameObject;

                    wallsAdded |= building.IsWall();
                    building.FinishConstruction(false, true);
                    building.SetUpgradeLevel(building.IsWall() && wallLevel >= 0 ? wallLevel : compoundObject.GetLevel());
                }
                else if (gameObject.GetGameObjectType() == LogicGameObjectType.TRAP)
                {
                    LogicTrap trap = (LogicTrap) gameObject;

                    trap.FinishConstruction(false);
                    trap.SetUpgradeLevel(compoundObject.GetLevel());
                }

                this.PlaceInCapitalLayout(gameObject, 0);
                this.PlaceInCapitalLayout(gameObject, 2);
                this.PlaceInCapitalLayout(gameObject, 3);
            }

            if (wallsAdded)
            {
                this.RemoveInvalidGates();
            }

            this.m_repaired = true;
            return nearest;
        }

        /// <summary>A gate between two walls is none any more when a new wall stands next to it.</summary>
        private void RemoveInvalidGates()
        {
            LogicArrayList<LogicGameObject> buildings = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < buildings.Size(); i++)
            {
                if (buildings[i].IsWall())
                {
                    LogicBuilding wall = (LogicBuilding) buildings[i];

                    this.RemoveInvalidGate(wall, 0);
                    this.RemoveInvalidGate(wall, 2);
                    this.RemoveInvalidGate(wall, 3);
                }
            }
        }

        private void RemoveInvalidGate(LogicBuilding wall, int layout)
        {
            if (wall.IsGate(layout, false) && !LogicToggleWallGateCommand.IsGateValid(wall, layout, false))
            {
                wall.SetGate(layout, false, false);

                if (this.m_level.GetLayoutIndex() == layout)
                {
                    wall.GetListener()?.RefreshState();
                }
            }

            if (wall.IsGate(layout, true) && !LogicToggleWallGateCommand.IsGateValid(wall, layout, true))
            {
                wall.SetGate(layout, true, false);
            }
        }

        private void PlaceInCapitalLayout(LogicGameObject gameObject, int layout)
        {
            gameObject.SetPositionLayoutXY(gameObject.GetTileX(), gameObject.GetTileY(), this.m_stage, layout, true);
            gameObject.SetPositionLayoutXY(gameObject.GetTileX(), gameObject.GetTileY(), this.m_stage, layout, false);
        }

        private LogicBuilding GetFirstWall()
        {
            LogicArrayList<LogicGameObject> buildings = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < buildings.Size(); i++)
            {
                if (buildings[i].IsWall())
                {
                    return (LogicBuilding) buildings[i];
                }
            }

            return null;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            this.m_repair = LogicJSONHelper.GetInt(jsonObject, "repair", 0);
            this.m_repaired = LogicJSONHelper.GetBool(jsonObject, "repaired");
            base.Load(jsonObject);
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            this.m_repaired = LogicJSONHelper.GetBool(jsonObject, "repaired");
            base.LoadFromSnapshot(jsonObject, loadState);
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            if (this.m_repair >= 1)
            {
                jsonObject.Put("repair", new LogicJSONNumber(this.m_repair));
            }

            if (this.m_repaired)
            {
                jsonObject.Put("repaired", new LogicJSONBoolean(true));
            }

            base.Save(jsonObject, villageType);
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            if (this.m_repaired)
            {
                jsonObject.Put("repaired", new LogicJSONBoolean(true));
            }

            jsonObject.Put("x", new LogicJSONNumber(this.GetTileX()));
            jsonObject.Put("y", new LogicJSONNumber(this.GetTileY()));

            base.SaveToSnapshot(jsonObject, layoutId, saveState);
        }
    }
}
