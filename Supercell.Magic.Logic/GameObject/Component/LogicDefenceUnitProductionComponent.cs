namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicDefenceUnitProductionComponent : LogicComponent
    {
        private LogicTimer m_spawnCooldownTimer;
        private LogicArrayList<LogicCharacter> m_defenceTroops;
        private LogicCharacterData[] m_defenceTroopData;
        private LogicArrayList<int> m_savedDefenders;

        private bool m_hasSavedDefenders;
        internal int m_defenceUnitType;
        private int m_defenceTroopUpgradeLevel;
        private int m_defenceTroopCooldownSecs;
        private int m_defenceTroopCount;
        private int m_maxDefenceTroopCount;

        public LogicDefenceUnitProductionComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_defenceTroops = new LogicArrayList<LogicCharacter>();
            this.m_defenceTroopData = new LogicCharacterData[2];
            this.m_savedDefenders = new LogicArrayList<int>();
        }

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_defenceTroops != null)
            {
                this.m_defenceTroops.Destruct();
                this.m_defenceTroops = null;
            }

            if (this.m_spawnCooldownTimer != null)
            {
                this.m_spawnCooldownTimer.Destruct();
                this.m_spawnCooldownTimer = null;
            }

            this.m_defenceTroopData = null;
        }

        public override void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            for (int i = 0, size = this.m_defenceTroops.Size(); i < size; i++)
            {
                if (this.m_defenceTroops[i] == gameObject)
                {
                    this.m_defenceTroops.Remove(i);
                    this.StartDefenceUnitRespawnTimer();

                    break;
                }
            }
        }

        public void RefreshPatrolPath()
        {
            for (int i = 0; i < this.m_defenceTroops.Size(); i++)
            {
                this.m_defenceTroops[i]?.GetMovementComponent().GetMovementSystem().CalculatePatrolArea((LogicBuilding) this.m_parent, this.m_parent.GetLevel(), true, i);
            }
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.DEFENCE_UNIT_PRODUCTION;
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            if (!saveState)
            {
                return;
            }

            jsonObject.Put("unit_spawn_cnt", new LogicJSONNumber(this.m_defenceTroopCount));

            if (this.m_spawnCooldownTimer != null)
            {
                LogicTimer timer = this.m_spawnCooldownTimer;
                jsonObject.Put("unit_respawn_timer", new LogicJSONNumber(timer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime())));
                if (timer.GetEndTimestamp() != -1)
                    jsonObject.Put("unit_respawn_timer_end", new LogicJSONNumber(timer.GetEndTimestamp()));
                if (timer.GetFastForward() > 0)
                    jsonObject.Put("unit_respawn_timer_ff", new LogicJSONNumber(timer.GetFastForward()));
            }

            LogicJSONArray unitArray = new LogicJSONArray();

            if (this.m_hasSavedDefenders)
            {
                for (int i = 0; i + 3 < this.m_savedDefenders.Size(); i += 4)
                {
                    LogicJSONObject unitObject = new LogicJSONObject();

                    unitObject.Put("id", new LogicJSONNumber(this.m_savedDefenders[i]));
                    unitObject.Put("x", new LogicJSONNumber(this.m_savedDefenders[i + 1]));
                    unitObject.Put("y", new LogicJSONNumber(this.m_savedDefenders[i + 2]));
                    unitObject.Put("hp", new LogicJSONNumber(this.m_savedDefenders[i + 3]));
                    unitArray.Add(unitObject);
                }
            }

            if (unitArray.Size() == 0)
            {
                for (int i = 0; i < this.m_defenceTroops.Size(); i++)
                {
                    LogicCharacter character = this.m_defenceTroops[i];

                    if (!character.IsAlive())
                    {
                        continue;
                    }

                    LogicJSONObject unitObject = new LogicJSONObject();

                    unitObject.Put("id", new LogicJSONNumber(character.GetData().GetGlobalID()));
                    unitObject.Put("hp", new LogicJSONNumber(character.GetHitpointComponent().GetHitpoints() / 100));

                    if (!this.m_parent.IsAlive())
                    {
                        LogicTile tile = character.GetTileMap().GetTile(character.GetX() >> 9, character.GetY() >> 9);

                        if (tile != null && (character.IsFlying() || !tile.HasWater() && tile.GetWall() == null))
                        {
                            unitObject.Put("x", new LogicJSONNumber(character.GetX()));
                            unitObject.Put("y", new LogicJSONNumber(character.GetY()));
                        }
                    }

                    unitArray.Add(unitObject);
                }
            }

            if (unitArray.Size() > 0)
            {
                jsonObject.Put("units", unitArray);
            }
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            if (!loadState)
            {
                return;
            }

            this.m_defenceTroopCount = LogicJSONHelper.GetInt(jsonObject, "unit_spawn_cnt", this.m_defenceTroopCount);

            this.m_spawnCooldownTimer = LogicTimer.Load(jsonObject, this.m_parent.GetLevel().GetLogicTime(),
                "unit_respawn_timer", "unit_respawn_timer_end", "unit_respawn_timer_ff");

            LogicJSONArray unitArray = jsonObject.GetJSONArray("units");

            if (unitArray == null)
            {
                return;
            }

            for (int i = 0; i < unitArray.Size(); i++)
            {
                LogicJSONObject unitObject = unitArray.GetJSONObject(i);

                if (unitObject == null || !(LogicDataTables.GetDataById(LogicJSONHelper.GetInt(unitObject, "id", 0), this.GetUnitTable()) is LogicCharacterData data))
                {
                    continue;
                }

                int x = this.m_parent.GetX();
                int y = this.m_parent.GetY() + (this.m_parent.GetHeightInTiles() << 8);

                if (unitObject.GetJSONNumber("x") != null && unitObject.GetJSONNumber("y") != null)
                {
                    x = unitObject.GetJSONNumber("x").GetIntValue();
                    y = unitObject.GetJSONNumber("y").GetIntValue();
                }

                this.m_savedDefenders.Add(data.GetGlobalID());
                this.m_savedDefenders.Add(x);
                this.m_savedDefenders.Add(y);
                this.m_savedDefenders.Add(LogicJSONHelper.GetInt(unitObject, "hp", data.GetHitpoints(this.m_defenceTroopUpgradeLevel)));
            }

            this.m_hasSavedDefenders = this.m_savedDefenders.Size() != 0;
        }

        private LogicDataType GetUnitTable()
        {
            return this.m_parent.IsCapitalObject() ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER;
        }

        public override void Tick()
        {
            if (this.m_parent.GetLevel().IsCapitalScout())
            {
                return;
            }

            if (this.m_hasSavedDefenders)
            {
                if (this.m_savedDefenders.Size() == 0)
                {
                    return;
                }

                for (int i = 0; i < this.m_savedDefenders.Size() / 4; i++)
                {
                    LogicCharacterData data = (LogicCharacterData) LogicDataTables.GetDataById(this.m_savedDefenders[4 * i], this.GetUnitTable());
                    LogicCharacter character = this.AddDefenceUnit(data, this.m_savedDefenders[4 * i + 1], this.m_savedDefenders[4 * i + 2], this.m_defenceTroopUpgradeLevel, i);

                    character?.GetHitpointComponent().SetHitpoints(this.m_savedDefenders[4 * i + 3]);
                }

                this.m_savedDefenders.Clear();
            }

            if (this.m_defenceUnitType == 4 && this.m_defenceTroopData[0] == null)
                return;

            if (this.m_parent.IsAlive() && this.IsActive() && this.m_maxDefenceTroopCount > this.m_defenceTroopCount)
            {
                if (this.m_spawnCooldownTimer == null || this.m_spawnCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime()) <= 0)
                {
                    this.SpawnDefenceUnit(this.m_parent.GetX(), this.m_parent.GetY() + (this.m_parent.GetHeightInTiles() << 8));

                    if (this.m_maxDefenceTroopCount > this.m_defenceTroopCount)
                    {
                        this.StartDefenceUnitRespawnTimer();
                    }
                }
            }
        }

        public bool IsActive()
        {
            if (!LogicDataTables.GetGlobals().GuardPostNotFunctionalUnderUpgrade() || this.m_parent.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return true;
            }

            LogicBuilding building = (LogicBuilding) this.m_parent;

            return !building.IsUpgradingAnything() && !building.IsConstructing();
        }

        public void StartDefenceUnitRespawnTimer()
        {
            if (this.m_spawnCooldownTimer == null)
            {
                this.m_spawnCooldownTimer = new LogicTimer();
            }

            if (this.m_spawnCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime()) <= 0)
            {
                this.m_spawnCooldownTimer.StartTimer(this.m_defenceTroopCooldownSecs, this.m_parent.GetLevel().GetLogicTime(), false, -1);
            }
        }

        public LogicCharacter SpawnDefenceUnit(int x, int y)
        {
            int idx = this.m_defenceTroopCount & 1;

            if (this.m_defenceTroopData[idx] == null)
            {
                idx = 0;
            }

            LogicCharacter character = this.AddDefenceUnit(this.m_defenceTroopData[idx], x, y, this.m_defenceTroopUpgradeLevel, this.m_defenceTroopCount);

            if (character != null)
            {
                this.m_defenceTroopCount += 1;
            }

            return character;
        }

        public LogicCharacter AddDefenceUnit(LogicCharacterData data, int x, int y, int upgLevel, int index)
        {
            LogicBuilding building = (LogicBuilding) this.m_parent;
            LogicLevel level = building.GetLevel();

            if (!building.GetBuildingData().IsEnabledInVillageType(level.GetVillageType()) || level.GetState() == 1 || level.GetState() == 4)
            {
                return null;
            }

            LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(data, level, building.GetVillageType(), building.GetStage());

            character.SetUpgradeLevel(upgLevel);
            character.GetHitpointComponent()?.SetTeam(1);

            if (LogicDataTables.GetGlobals().EnableDefendingAllianceTroopJump())
            {
                character.GetMovementComponent().EnableJump(3600000);
            }

            int posX = x;
            int posY = y;

            if (building.GetBuildingData().IsWorkerBuilding())
            {
                character.GetCombatComponent().SetDefenceUnitProductionBuilding(building);

                LogicGameObject workerTarget = level.GetWorkerManagerById(0)?.GetWorkerTarget(building);

                if (workerTarget != null && workerTarget != building && workerTarget.GetGameObjectType() != LogicGameObjectType.VILLAGE_OBJECT)
                {
                    posX = LogicMath.Clamp(building.GetMidX(), workerTarget.GetX(), workerTarget.GetX() + (workerTarget.GetWidthInTiles() << 9) - 1);
                    posY = LogicMath.Clamp(building.GetMidY(), workerTarget.GetY(), workerTarget.GetY() + (workerTarget.GetHeightInTiles() << 9) - 1);
                }
            }

            if (this.m_defenceUnitType == 4)
            {
                int offset = (building.GetHeightInTiles() << 8) - 512;
                posX = building.GetMidX() + ((building.GetWidthInTiles() - building.PassableSubtilesAtEdge()) << 8) + 128;
                posY = building.GetMidY() + ((index & 1) == 0 ? offset : -offset);
            }

            character.SetInitialPosition(posX, posY);
            if (this.m_defenceUnitType == 4)
                character.GetMovementComponent().GetMovementSystem().SetDirection(0);

            this.m_parent.GetGameObjectManager().AddGameObject(character, -1);

            int searchRadius = data.GetMaxSearchRadiusForDefender();
            character.GetCombatComponent().SetSearchRadius(searchRadius >= 1 ? searchRadius / 512 : LogicDataTables.GetGlobals().GetClanCastleRadius() >> 9);

            if (level.GetMatchType() is not (5 or 10 or 15))
            {
                character.GetMovementComponent().GetMovementSystem().CalculatePatrolArea(building, level, posX == x && posY == y, index);
            }

            this.m_defenceTroops.Add(character);

            return character;
        }

        public override void FastForwardTime(int time)
        {
            if (this.m_spawnCooldownTimer != null)
            {
                this.m_spawnCooldownTimer.FastForward(time);
            }
        }

        public void SetConfiguration(LogicCharacterData data, LogicCharacterData secondaryData, int defenceTroopCount, int defenceTroopLevel, int cooldownSecs)
        {
            this.m_defenceTroopData[0] = data;
            this.m_defenceTroopData[1] = secondaryData;
            this.m_maxDefenceTroopCount = defenceTroopCount;
            this.m_defenceTroopUpgradeLevel = defenceTroopLevel - 1;
            this.m_defenceTroopCooldownSecs = cooldownSecs;
        }

        public void SetDefenceTroops(LogicCharacterData defenceTroopCharacter1, LogicCharacterData defenceTroopCharacter2, int defenceTroopCount, int defenceTroopLevel,
                                     int defenseTroopCooldownSecs)
        {
            this.SetConfiguration(defenceTroopCharacter1, defenceTroopCharacter2, defenceTroopCount, defenceTroopLevel, defenseTroopCooldownSecs);
        }
    }
}