using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
	public sealed class LogicDefenceUnitProductionComponent : LogicComponent
	{
		private LogicTimer m_spawnCooldownTimer;
		private LogicArrayList<LogicCharacter> m_defenceTroops;
		private LogicCharacterData[] m_defenceTroopData;
		private LogicArrayList<int> m_value88; // id, x, y and hitpoints of each unit that an earlier attack on the district left

		private bool b_value104;
		internal int m_value108; // LogicDebugCommand::execute, 0x100969390
		private int i_defenceTroopUpgradeLevel;
		private int i_defenceTroopCooldownSecs;
		private int i_defenceTroopCount;
		private int i_maxDefenceTroopCount;

		public LogicDefenceUnitProductionComponent(LogicGameObject gameObject) : base(gameObject)
		{
			m_defenceTroops = new LogicArrayList<LogicCharacter>();
			m_defenceTroopData = new LogicCharacterData[2];
			m_value88 = new LogicArrayList<int>();
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_defenceTroops != null)
			{
				m_defenceTroops.Destruct();
				m_defenceTroops = null;
			}

			if (m_spawnCooldownTimer != null)
			{
				m_spawnCooldownTimer.Destruct();
				m_spawnCooldownTimer = null;
			}

			m_defenceTroopData = null;
		}

		public override void RemoveGameObjectReferences(LogicGameObject gameObject)
		{
			for (int i = 0, size = m_defenceTroops.Size(); i < size; i++)
			{
				if (m_defenceTroops[i] == gameObject)
				{
					m_defenceTroops.Remove(i);
					StartDefenceUnitRespawnTimer();

					break;
				}
			}
		}

		public void RefreshPatrolPath()
		{
			for (int i = 0; i < m_defenceTroops.Size(); i++)
			{
				m_defenceTroops[i]?.GetMovementComponent().GetMovementSystem().CalculatePatrolArea((LogicBuilding)m_parent, m_parent.GetLevel(), true, i);
			}
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.DEFENCE_UNIT_PRODUCTION;
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			// v17.360.13 LogicDefenceUnitProductionComponent::saveSnapShot (0x100B57D8C)
			if (!saveState)
			{
				return;
			}

			jsonObject.Put("unit_spawn_cnt", new LogicJSONNumber(i_defenceTroopCount));

			int respawnTime = m_spawnCooldownTimer?.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime()) ?? 0;

			if (respawnTime != 0)
			{
				jsonObject.Put("unit_respawn_timer", new LogicJSONNumber(respawnTime));
			}

			LogicJSONArray unitArray = new LogicJSONArray();

			if (b_value104)
			{
				for (int i = 0; i + 3 < m_value88.Size(); i += 4)
				{
					LogicJSONObject unitObject = new LogicJSONObject();

					unitObject.Put("id", new LogicJSONNumber(m_value88[i]));
					unitObject.Put("x", new LogicJSONNumber(m_value88[i + 1]));
					unitObject.Put("y", new LogicJSONNumber(m_value88[i + 2]));
					unitObject.Put("hp", new LogicJSONNumber(m_value88[i + 3]));
					unitArray.Add(unitObject);
				}
			}

			if (unitArray.Size() == 0)
			{
				for (int i = 0; i < m_defenceTroops.Size(); i++)
				{
					LogicCharacter character = m_defenceTroops[i];

					if (!character.IsAlive())
					{
						continue;
					}

					LogicJSONObject unitObject = new LogicJSONObject();

					unitObject.Put("id", new LogicJSONNumber(character.GetData().GetGlobalID()));
					unitObject.Put("hp", new LogicJSONNumber(character.GetHitpointComponent().GetHitpoints() / 100));

					// The units of a living building start the next attack at the building.
					if (!m_parent.IsAlive())
					{
						LogicTile tile = character.GetTileMap().GetTile(character.GetX() >> 9, character.GetY() >> 9);

						if (tile != null && (character.IsFlying() || !tile.IsWater() && tile.GetWall() == null))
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
			// v17.360.13 LogicDefenceUnitProductionComponent::loadSnapShot (0x100B58214)
			if (!loadState)
			{
				return;
			}

			i_defenceTroopCount = LogicJSONHelper.GetInt(jsonObject, "unit_spawn_cnt", i_defenceTroopCount);

			LogicJSONNumber respawnTimerNumber = jsonObject.GetJSONNumber("unit_respawn_timer");

			if (respawnTimerNumber != null)
			{
				m_spawnCooldownTimer ??= new LogicTimer();
				m_spawnCooldownTimer.StartTimer(respawnTimerNumber.GetIntValue(), m_parent.GetLevel().GetLogicTime(), false, -1);
			}

			LogicJSONArray unitArray = jsonObject.GetJSONArray("units");

			if (unitArray == null)
			{
				return;
			}

			for (int i = 0; i < unitArray.Size(); i++)
			{
				LogicJSONObject unitObject = unitArray.GetJSONObject(i);

				if (unitObject == null || !(LogicDataTables.GetDataById(LogicJSONHelper.GetInt(unitObject, "id", 0), GetUnitTable()) is LogicCharacterData data))
				{
					continue;
				}

				int x = m_parent.GetX();
				int y = m_parent.GetY() + (m_parent.GetHeightInTiles() << 8);

				if (unitObject.GetJSONNumber("x") != null && unitObject.GetJSONNumber("y") != null)
				{
					x = unitObject.GetJSONNumber("x").GetIntValue();
					y = unitObject.GetJSONNumber("y").GetIntValue();
				}

				m_value88.Add(data.GetGlobalID());
				m_value88.Add(x);
				m_value88.Add(y);
				m_value88.Add(LogicJSONHelper.GetInt(unitObject, "hp", data.GetHitpoints(i_defenceTroopUpgradeLevel)));
			}

			b_value104 = m_value88.Size() != 0;
		}

		private LogicDataType GetUnitTable()
		{
			return m_parent.IsCapitalObject() ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER;
		}

		public override void Tick()
		{
			// v17.360.13 LogicDefenceUnitProductionComponent::tick (0x100B5887C)
			if (m_parent.GetLevel().IsCapitalScout())
			{
				return;
			}

			if (b_value104)
			{
				if (m_value88.Size() == 0)
				{
					return;
				}

				for (int i = 0; i < m_value88.Size() / 4; i++)
				{
					LogicCharacterData data = (LogicCharacterData)LogicDataTables.GetDataById(m_value88[4 * i], GetUnitTable());
					LogicCharacter character = AddDefenceUnit(data, m_value88[4 * i + 1], m_value88[4 * i + 2], i_defenceTroopUpgradeLevel, i);

					character?.GetHitpointComponent().SetHitpoints(m_value88[4 * i + 3]);
				}

				m_value88.Clear();
			}

			// Action 251 attaches the component even when this asset set lacks Guardian Inferno Artillery.
			if (m_value108 == 4 && m_defenceTroopData[0] == null)
				return;

			if (m_parent.IsAlive() && IsActive() && i_maxDefenceTroopCount > i_defenceTroopCount)
			{
				if (m_spawnCooldownTimer == null || m_spawnCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime()) <= 0)
				{
					SpawnDefenceUnit(m_parent.GetX(), m_parent.GetY() + (m_parent.GetHeightInTiles() << 8));

					if (i_maxDefenceTroopCount > i_defenceTroopCount)
					{
						StartDefenceUnitRespawnTimer();
					}
				}
			}
		}

		public bool IsActive()
		{
			if (!LogicDataTables.GetGlobals().GuardPostNotFunctionalUnderUpgrade() || m_parent.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return true;
			}

			LogicBuilding building = (LogicBuilding)m_parent;

			return !building.IsUpgradingAnything() && !building.IsConstructing();
		}

		public void StartDefenceUnitRespawnTimer()
		{
			if (m_spawnCooldownTimer == null)
			{
				m_spawnCooldownTimer = new LogicTimer();
			}

			if (m_spawnCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime()) <= 0)
			{
				m_spawnCooldownTimer.StartTimer(i_defenceTroopCooldownSecs, m_parent.GetLevel().GetLogicTime(), false, -1);
			}
		}

		public LogicCharacter SpawnDefenceUnit(int x, int y)
		{
			int idx = i_defenceTroopCount & 1;

			if (m_defenceTroopData[idx] == null)
			{
				idx = 0;
			}

			LogicCharacter character = AddDefenceUnit(m_defenceTroopData[idx], x, y, i_defenceTroopUpgradeLevel, i_defenceTroopCount);

			if (character != null)
			{
				i_defenceTroopCount += 1;
			}

			return character;
		}

		/// <summary>The unit of a builder's hut comes out at the building that its builder works on.</summary>
		public LogicCharacter AddDefenceUnit(LogicCharacterData data, int x, int y, int upgLevel, int index)
		{
			LogicBuilding building = (LogicBuilding)m_parent;
			LogicLevel level = building.GetLevel();

			if (!building.GetBuildingData().IsEnabledInVillageType(level.GetVillageType()) || level.GetState() == 1 || level.GetState() == 4)
			{
				return null;
			}

			LogicCharacter character = (LogicCharacter)LogicGameObjectFactory.CreateGameObject(data, level, building.GetVillageType(), building.GetStage());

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
				character.GetCombatComponent().SetValue1288(building);

				LogicGameObject workerTarget = level.GetWorkerManagerById(0)?.GetWorkerTarget(building);

				if (workerTarget != null && workerTarget != building && workerTarget.GetGameObjectType() != LogicGameObjectType.VILLAGE_OBJECT)
				{
					posX = LogicMath.Clamp(building.GetMidX(), workerTarget.GetX(), workerTarget.GetX() + (workerTarget.GetWidthInTiles() << 9) - 1);
					posY = LogicMath.Clamp(building.GetMidY(), workerTarget.GetY(), workerTarget.GetY() + (workerTarget.GetHeightInTiles() << 9) - 1);
				}
			}

			// LogicDefenceUnitProductionComponent::addDefenceUnit (0x100B58A3C).
			if (m_value108 == 4)
			{
				int offset = (building.GetHeightInTiles() << 8) - 512;
				posX = building.GetMidX() + ((building.GetWidthInTiles() - building.PassableSubtilesAtEdge()) << 8) + 128;
				posY = building.GetMidY() + ((index & 1) == 0 ? offset : -offset);
			}

			character.SetInitialPosition(posX, posY);
			if (m_value108 == 4)
				character.GetMovementComponent().GetMovementSystem().SetDirection(0);

			m_parent.GetGameObjectManager().AddGameObject(character, -1);

			character.GetCombatComponent().SetSearchRadius(LogicDataTables.GetGlobals().GetClanCastleRadius() >> 9);

			if (level.GetMatchType() != 5 && level.GetMatchType() != 10)
			{
				character.GetMovementComponent().GetMovementSystem().CalculatePatrolArea(building, level, posX == x && posY == y, index);
			}

			m_defenceTroops.Add(character);

			return character;
		}

		public override void FastForwardTime(int time)
		{
			if (m_spawnCooldownTimer != null)
			{
				m_spawnCooldownTimer.FastForward(time);
			}
		}

		public void SetConfiguration(LogicCharacterData data, LogicCharacterData secondaryData, int defenceTroopCount, int defenceTroopLevel, int cooldownSecs)
		{
			m_defenceTroopData[0] = data;
			m_defenceTroopData[1] = secondaryData;
			i_maxDefenceTroopCount = defenceTroopCount;
			i_defenceTroopUpgradeLevel = defenceTroopLevel - 1;
			i_defenceTroopCooldownSecs = cooldownSecs;
		}

		public void SetDefenceTroops(LogicCharacterData defenceTroopCharacter1, LogicCharacterData defenceTroopCharacter2, int defenceTroopCount, int defenceTroopLevel,
									 int defenseTroopCooldownSecs)
		{
			SetConfiguration(defenceTroopCharacter1, defenceTroopCharacter2, defenceTroopCount, defenceTroopLevel, defenseTroopCooldownSecs);
		}
	}
}