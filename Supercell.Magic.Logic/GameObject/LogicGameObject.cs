using System.Runtime.CompilerServices;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.GameObject.Listener;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	public class LogicGameObject
	{
		public const int GAMEOBJECT_TYPE_COUNT = 11;

		protected readonly LogicGameObjectData m_data;
		protected readonly LogicLevel m_level;
		protected readonly LogicComponent[] m_components;

		protected LogicVector2 m_position;
		protected LogicGameObjectListener m_listener;

		protected int m_stage;
		protected int m_villageType;
		protected int m_globalId;
		protected int m_seed;
		protected int m_workerId;
		protected bool m_tempWorker;

		private LogicEffectTimerManager m_effectTimerManager;
		private LogicArrayList<LogicGameObject> m_slaves;

		private int m_damageTime;
		private int m_preventsHealingTime;
		private int m_stealthTime;
		private int m_stunTime;
		private int m_spellTimer;
		private bool m_value269;

		public LogicGameObject(LogicGameObjectData data, LogicLevel level, int villageType)
		{
			if (villageType >= 2)
			{
				Debugger.Warning("VillageType not set! Game object has not been added to LogicGameObjectManager.");
			}

			m_data = data;
			m_level = level;
			m_villageType = villageType;

			m_position = new LogicVector2();
			m_listener = new LogicGameObjectListener();
			m_components = new LogicComponent[LogicComponent.COMPONENT_TYPE_COUNT];
		}

		public int GetStealthTime()
		{
			return m_stealthTime;
		}

		public void SetValue269(bool value)
		{
			m_value269 = value;
		}

		public virtual void Destruct()
		{
			if (m_level != null && m_level.GetVillageType() == m_villageType)
			{
				GetTileMap().RemoveGameObject(this);
			}

			GetCombatComponent()?.RemoveGameObjectReferences(this);

			for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
			{
				if (m_components[i] != null)
				{
					m_components[i].Destruct();
					m_components[i] = null;
				}
			}

			if (m_listener != null)
			{
				m_listener.Destruct();
				m_listener = null;
			}

			m_position.Destruct();
			m_effectTimerManager = null;
			m_slaves = null;
		}

		/// <summary>Global id of the worker building whose builder works here, 0 when none does.</summary>
		public int GetWorkerId()
		{
			return m_workerId;
		}

		public void SetWorkerId(int value)
		{
			m_workerId = value;
		}

		/// <summary>A temporary builder works here, none of the worker buildings.</summary>
		public bool IsTempWorker()
		{
			return m_tempWorker;
		}

		public void SetTempWorker(bool value)
		{
			m_tempWorker = value;
		}

		public virtual void RemoveGameObjectReferences(LogicGameObject gameObject)
		{
			RemoveSlave(gameObject);
		}

		public virtual void DeathEvent()
		{
			GetTileMap().RefreshPassable(this);

			if (m_listener != null)
			{
				m_listener.RefreshState();
			}
		}

		public virtual LogicCharacter SpawnEvent(SpawnEventParams spawnEventParams)
		{
			return null;
		}

		public void AddComponent(LogicComponent component)
		{
			LogicComponentType componentType = component.GetComponentType();

			if (m_components[(int)componentType] == null)
			{
				m_level.GetComponentManagerById(m_villageType).AddComponent(component);
				m_components[(int)componentType] = component;
			}
			else
			{
				Debugger.Error("LogicGameObject::addComponent - Component is already added.");
			}
		}

		public void EnableComponent(LogicComponentType componentType, bool enable)
		{
			LogicComponent component = m_components[(int)componentType];

			if (component != null)
			{
				component.SetEnabled(enable);
			}
		}

		public int GetX()
		{
			return m_position.m_x;
		}

		public int GetY()
		{
			return m_position.m_y;
		}

		public int GetTileX()
		{
			return m_position.m_x >> 9;
		}

		public virtual int GetMidX()
		{
			return m_position.m_x + (GetWidthInTiles() << 8);
		}

		public int GetTileY()
		{
			return m_position.m_y >> 9;
		}

		public virtual int GetMidY()
		{
			return m_position.m_y + (GetHeightInTiles() << 8);
		}

		public int GetDistanceSquaredTo(LogicGameObject gameObject)
		{
			int midX = GetMidX() - gameObject.GetMidX();
			int midY = GetMidY() - gameObject.GetMidY();

			return midX * midX + midY * midY;
		}

		public int GetVillageType()
		{
			return m_villageType;
		}

		public int GetGlobalID()
		{
			return m_globalId;
		}

		public LogicGameObjectData GetData()
		{
			return m_data;
		}

		public LogicLevel GetLevel()
		{
			return m_level;
		}

		public LogicGameObjectListener GetListener()
		{
			return m_listener;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public LogicComponent GetComponent(LogicComponentType componentType, bool enabledOnly)
		{
			LogicComponent component = m_components[(int)componentType];
			return component != null && enabledOnly && !component.IsEnabled() ? null : component;
		}

		public LogicComponent GetComponent(LogicComponentType componentType)
		{
			LogicComponent component = m_components[(int)componentType];

			if (component != null && component.IsEnabled())
			{
				return component;
			}

			return null;
		}

		public LogicCombatComponent GetCombatComponent(bool enabledOnly)
		{
			LogicCombatComponent component = (LogicCombatComponent)m_components[(int)LogicComponentType.COMBAT];

			if (component != null && (!enabledOnly || component.IsEnabled()))
			{
				return component;
			}

			return null;
		}

		public LogicCombatComponent GetCombatComponent()
		{
			return (LogicCombatComponent)GetComponent(LogicComponentType.COMBAT);
		}

		public LogicHitpointComponent GetHitpointComponent()
		{
			return (LogicHitpointComponent)GetComponent(LogicComponentType.HITPOINT);
		}

		public LogicMovementComponent GetMovementComponent()
		{
			return (LogicMovementComponent)GetComponent(LogicComponentType.MOVEMENT);
		}

		public LogicResourceProductionComponent GetResourceProductionComponent()
		{
			return (LogicResourceProductionComponent)GetComponent(LogicComponentType.RESOURCE_PRODUCTION);
		}

		public LogicSeasonalDefenseComponent GetSeasonalDefenseComponent()
		{
			return (LogicSeasonalDefenseComponent)GetComponent(LogicComponentType.SEASONAL_DEFENSE);
		}

		public LogicWeaponComponent GetWeaponComponent()
		{
			return (LogicWeaponComponent)GetComponent(LogicComponentType.WEAPON);
		}

		public LogicBuildingCustomizeComponent GetBuildingCustomizeComponent()
		{
			return (LogicBuildingCustomizeComponent)GetComponent(LogicComponentType.BUILDING_CUSTOMIZE);
		}

		public LogicAllianceMemberHomeComponent GetAllianceMemberHomeComponent()
		{
			return (LogicAllianceMemberHomeComponent)GetComponent(LogicComponentType.ALLIANCE_MEMBER_HOME);
		}

		public LogicSpecialAbilityComponent GetSpecialAbilityComponent()
		{
			return (LogicSpecialAbilityComponent)GetComponent(LogicComponentType.SPECIAL_ABILITY);
		}

		public LogicHeroBaseComponent GetHeroBaseComponent()
		{
			return (LogicHeroBaseComponent)GetComponent(LogicComponentType.HERO_BASE);
		}

		public LogicBunkerComponent GetBunkerComponent()
		{
			return (LogicBunkerComponent)GetComponent(LogicComponentType.BUNKER);
		}

		public LogicTriggerComponent GetTriggerComponent()
		{
			return (LogicTriggerComponent)GetComponent(LogicComponentType.TRIGGER);
		}

		public LogicSafeResourceStorageComponent GetSafeResourceStorageComponent()
		{
			return (LogicSafeResourceStorageComponent)GetComponent(LogicComponentType.SAFE_RESOURCE_STORAGE);
		}

		public LogicLayoutComponent GetLayoutComponent()
		{
			return (LogicLayoutComponent)GetComponent(LogicComponentType.LAYOUT);
		}

		public LogicDefenceUnitProductionComponent GetDefenceUnitProduction()
		{
			return (LogicDefenceUnitProductionComponent)GetComponent(LogicComponentType.DEFENCE_UNIT_PRODUCTION);
		}

		public void RemoveComponent(LogicComponentType componentType)
		{
			if (m_components[(int)componentType] != null)
			{
				m_components[(int)componentType].Destruct();
				m_components[(int)componentType] = null;
			}
		}

		public void Freeze(int time, int delay, int percent)
		{
			if (m_effectTimerManager == null)
			{
				m_effectTimerManager = new LogicEffectTimerManager();
			}

			m_effectTimerManager.Freeze(time, delay, percent);
		}

		public bool IsFrozen()
		{
			if (m_effectTimerManager == null || !m_effectTimerManager.IsFrozen())
			{
				return false;
			}

			LogicMovementComponent movementComponent = GetMovementComponent();

			if (movementComponent != null)
			{
				return !movementComponent.IsInNotPassablePosition();
			}

			return true;
		}

		public bool IsFullyFrozen()
		{
			if (IsFrozen() && m_effectTimerManager.IsFullyFrozen())
			{
				return true;
			}

			if (m_stunTime < 1)
			{
				return false;
			}

			LogicMovementComponent movementComponent = GetMovementComponent();
			return movementComponent == null || !movementComponent.IsInNotPassablePosition();
		}

		public int GetFreezePercent()
		{
			return m_effectTimerManager != null ? m_effectTimerManager.GetFreezePercent() : 0;
		}

		public int GetFreezeTime()
		{
			return m_effectTimerManager != null ? m_effectTimerManager.GetFreezeTimeTicks() : 0;
		}

		public int ScaleValueWithFreeze(int value)
		{
			if (IsFrozen())
			{
				return (100 - GetFreezePercent()) * value / 100;
			}

			if (m_stunTime >= 1)
			{
				LogicMovementComponent movementComponent = GetMovementComponent();

				if (movementComponent == null || !movementComponent.IsInNotPassablePosition())
				{
					return 0;
				}
			}

			return value;
		}

		public void Stun(int time)
		{
			m_stunTime = LogicMath.Max(m_stunTime, time);
		}

		public void ReduceSpeed(int time, int speed)
		{
			LogicMovementComponent movementComponent = GetMovementComponent();

			if (movementComponent != null)
			{
				movementComponent.GetMovementSystem().Boost(speed, 4 * time, 5);
			}
		}

		public bool IsInvisible()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(34) && specialAbilityComponent.GetIsInvisible())
			{
				return true;
			}

			return m_stealthTime > 0;
		}

		public bool IsOvergrowthActive()
		{
			if (m_stealthTime < 1)
			{
				return false;
			}

			LogicHitpointComponent hitpointComponent = GetHitpointComponent();
			return hitpointComponent != null && hitpointComponent.HasShield() && GetFreezeTime() > 0;
		}

		public int GetOvergrowthTimeTicks()
		{
			return LogicMath.Min(LogicMath.Min(m_stealthTime, GetFreezeTime()), GetHitpointComponent().GetShieldTime());
		}

		public void StartSpellTimer(int time)
		{
			if (time >= 1 && (IsWall() || IsJumpable()))
			{
				bool started = m_spellTimer == 0;

				m_spellTimer = time;

				if (started)
				{
					RefreshPassable();
					m_level.ClearAreaIndices(0);
					GetTileMap().GetDeployArea()?.OnGameObjectMadePassable(this);
				}
			}
		}

		public int GetSpellTimer()
		{
			return m_spellTimer;
		}

		public bool IsPet()
		{
			return m_data.GetDataType() == LogicDataType.PET;
		}

		public void AddSlave(LogicGameObject gameObject)
		{
			if (m_slaves == null)
			{
				m_slaves = new LogicArrayList<LogicGameObject>();
			}

			if (m_slaves.IndexOf(gameObject) == -1)
			{
				m_slaves.Add(gameObject);
			}
		}

		public LogicArrayList<LogicGameObject> GetSlaves()
		{
			return m_slaves;
		}

		public void RemoveSlave(LogicGameObject gameObject)
		{
			if (m_slaves != null)
			{
				int index = m_slaves.IndexOf(gameObject);

				if (index != -1)
				{
					m_slaves.Remove(index);
				}
			}
		}

		public void SetStealthTime(int time)
		{
			m_stealthTime = time;
		}

		public LogicComponentManager GetComponentManager()
		{
			return m_level.GetComponentManagerById(m_villageType);
		}

		public LogicGameObjectManager GetGameObjectManager()
		{
			return m_level.GetGameObjectManagerAt(m_villageType);
		}

		public LogicTileMap GetTileMap()
		{
			return m_level.GetTileMap(m_stage);
		}

		/// <summary>The Builder Base stage the object stands on. The home village only has stage 0.</summary>
		public int GetStage()
		{
			return m_stage;
		}

		public void SetStage(int stage)
		{
			if (m_stage != stage)
			{
				m_stage = stage;

				LogicLayoutComponent layoutComponent = GetLayoutComponent();

				if (layoutComponent != null)
				{
					layoutComponent.SetPositionLayout(m_level.GetActiveLayout(m_villageType), GetTileX(), GetTileY(), stage);
				}
			}
		}

		public void RefreshPassable()
		{
			GetTileMap().RefreshPassable(this);
		}

		public LogicVector2 GetPosition()
		{
			return m_position;
		}

		public void SetPosition(LogicVector2 vector2)
		{
			SetPositionXY(vector2.m_x, vector2.m_y, m_stage);
		}

		public void SetPositionXY(int x, int y)
		{
			SetPositionXY(x, y, m_stage);
		}

		public bool SetPositionXY(int x, int y, int stage)
		{
			if (m_position.m_x != x || m_position.m_y != y || m_stage != stage)
			{
				int prevX = GetTileX();
				int prevY = GetTileY();

				bool stageChanged = m_stage != stage;
				bool onTileMap = m_globalId != 0 && m_level.GetVillageType() == m_villageType;

				if (onTileMap && stageChanged)
				{
					GetTileMap().RemoveGameObject(this);
				}

				m_position.Set(x, y);
				m_stage = stage;

				LogicLayoutComponent layoutComponent = GetLayoutComponent();

				if (layoutComponent != null)
				{
					layoutComponent.SetPositionLayout(m_level.GetActiveLayout(m_villageType), x >> 9, y >> 9, stage);
				}

				if (onTileMap)
				{
					if (stageChanged)
					{
						GetTileMap().AddGameObject(this);
					}
					else
					{
						GetTileMap().GameObjectMoved(this, prevX, prevY);
					}
				}

				if (m_listener != null)
				{
					m_listener.RefreshPositionFromLogic();
				}

				return true;
			}

			return false;
		}

		public LogicVector2 GetPositionLayout(int layoutId, bool editMode)
		{
			LogicLayoutComponent layoutComponent = GetLayoutComponent();
			Debugger.DoAssert(layoutComponent != null, "LayoutComponent is null");

			if (editMode)
			{
				return layoutComponent.GetEditModePositionLayout(layoutId);
			}

			return layoutComponent.GetPositionLayout(layoutId);
		}

		public int GetStageLayout(int layoutId, bool editMode)
		{
			LogicLayoutComponent layoutComponent = GetLayoutComponent();
			Debugger.DoAssert(layoutComponent != null, "LayoutComponent is null");

			return editMode ? layoutComponent.GetEditModeStageLayout(layoutId) : layoutComponent.GetStageLayout(layoutId);
		}

		public void SetPositionLayoutXY(int tileX, int tileY, int activeLayout, bool editMode)
		{
			SetPositionLayoutXY(tileX, tileY, 0, activeLayout, editMode);
		}

		public void SetPositionLayoutXY(int tileX, int tileY, int stage, int activeLayout, bool editMode)
		{
			if (m_components[(int)LogicComponentType.LAYOUT] != null)
			{
				LogicLayoutComponent layoutComponent = (LogicLayoutComponent)m_components[(int)LogicComponentType.LAYOUT];

				if (layoutComponent.IsEnabled())
				{
					if (editMode)
					{
						layoutComponent.SetEditModePositionLayout(activeLayout, tileX, tileY, stage);
					}
					else
					{
						layoutComponent.SetPositionLayout(activeLayout, tileX, tileY, stage);
					}
				}
			}
		}

		public void SetGlobalID(int globalId)
		{
			m_globalId = globalId;
		}

		public void SetSeed(int seed)
		{
			m_seed = seed;
		}

		public int Rand(int rnd)
		{
			int seed = m_seed + rnd;

			if (seed == 0)
			{
				seed = -1;
			}

			int tmp1 = seed ^ (seed << 14) ^ ((seed ^ (seed << 14)) >> 16);
			int tmp2 = (tmp1 ^ (32 * tmp1)) & 0x7FFFFFFF;

			return tmp2;
		}

		public void SetListener(LogicGameObjectListener listener)
		{
			m_listener = listener;
		}

		public void XpGainHelper(int xp, LogicAvatar homeOwnerAvatar, bool inHomeState)
		{
			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();

			if (!homeOwnerAvatar.IsInExpLevelCap())
			{
				if (homeOwnerAvatar == playerAvatar && m_level.GetState() == 1 && inHomeState)
				{
					if (m_listener != null)
					{
						m_listener.XpGained(xp);
					}
				}
			}

			homeOwnerAvatar.XpGainHelper(xp);
		}

		public virtual void SetInitialPosition(int x, int y)
		{
			m_position.Set(x, y);

			LogicLayoutComponent layoutComponent = GetLayoutComponent();

			if (layoutComponent != null && m_level != null)
			{
				layoutComponent.SetPositionLayout(m_level.GetActiveLayout(m_villageType), x >> 9, y >> 9, m_stage);
			}

			if (m_listener != null)
			{
				m_listener.RefreshPositionFromLogic();
			}
		}

		public virtual int GetDirection()
		{
			return 0;
		}

		public virtual int PassableSubtilesAtEdge()
		{
			return 1;
		}

		public virtual LogicGameObjectType GetGameObjectType()
		{
			return 0;
		}

		public virtual bool IsStaticObject()
		{
			return true;
		}

		public virtual bool IsHidden()
		{
			return false;
		}

		/// <summary>False while a character still waits to be spawned. The binary has no name for vtable slot 272.</summary>
		public virtual bool IsValidTarget272()
		{
			return true;
		}

		public bool IsAlive()
		{
			LogicHitpointComponent hitpointComponent = GetHitpointComponent();
			return hitpointComponent == null || hitpointComponent.GetHitpoints() > 0;
		}

		public virtual bool IsBuilding()
		{
			return false;
		}

		public virtual bool IsFlying()
		{
			LogicMovementComponent movementComponent = GetMovementComponent();
			return movementComponent != null && movementComponent.IsFlying();
		}

		public virtual bool IsPassable()
		{
			return true;
		}

		/// <summary>Whether one tile of the object, counted from its corner, can be crossed.</summary>
		public virtual bool IsPassable(int x, int y)
		{
			return IsPassable();
		}

		public virtual bool IsUnbuildable()
		{
			return true;
		}

		public virtual bool IsWall()
		{
			return false;
		}

		public virtual bool IsHero()
		{
			return false;
		}

		public virtual bool IsSiegeMachine()
		{
			return false;
		}

		public virtual bool IsJumpable()
		{
			return false;
		}

		public virtual int PathFinderCost()
		{
			return 0;
		}

		public virtual int GetHeightInTiles()
		{
			return 1;
		}

		public virtual int GetWidthInTiles()
		{
			return 1;
		}

		public virtual int GetRemainingBoostTime()
		{
			return 0;
		}

		public virtual bool IsBoostPaused()
		{
			return false;
		}

		public virtual void OnWeaponUpgradeStarted()
		{
			// OnWeaponUpgradeStarted.
		}

		public virtual void OnWeaponUpgradeFinished()
		{
			// OnWeaponUpgradeFinished.
		}

		/// <summary>The clan has started to pay for an upgrade of the object.</summary>
		public virtual bool HasOngoingCapitalUpgrade()
		{
			return false;
		}

		public virtual bool CanHaveCapitalUpgrade()
		{
			return false;
		}

		/// <summary>The upgrade that the clan can pay for, null for none.</summary>
		public virtual AllianceCapitalUpgradeEntry GetCapitalUpgradeEntry()
		{
			return null;
		}

		/// <returns>The object that the listeners shall show: the object itself, or what a repaired ruin turned into.</returns>
		public virtual LogicGameObject ApplyCapitalUpgradeEntry(AllianceCapitalUpgradeEntry entry)
		{
			return this;
		}

		public virtual void StopBoost()
		{
			// StopBoost.
		}

		public virtual int GetMaxFastForwardTime()
		{
			return -1;
		}

		public virtual bool ShouldDestruct()
		{
			return false;
		}

		public virtual int GetStrengthWeight()
		{
			return 0;
		}

		public virtual void FastForwardTime(int secs)
		{
			for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
			{
				LogicComponent component = m_components[i];

				if (component != null && component.IsEnabled())
				{
					component.FastForwardTime(secs);
				}
			}
		}

		public virtual void FastForwardBoost(int secs)
		{
			// FastForwardBoost.
		}

		public virtual int GetTargetedEffectOffset()
		{
			return 0;
		}

		public virtual void OnCausedDamage(LogicGameObject gameObject, int damage)
		{
			// OnCausedDamage.
		}

		public virtual int GetHitEffectOffset()
		{
			return 0;
		}

		public virtual void GetChecksum(ChecksumHelper checksum, bool includeGameObjects)
		{
			if (includeGameObjects)
			{
				checksum.StartObject("LogicGameObject");

				checksum.WriteValue("type", (int)GetGameObjectType());
				checksum.WriteValue("globalID", m_globalId);
				checksum.WriteValue("dataGlobalID", m_data.GetGlobalID());
				checksum.WriteValue("x", GetX());
				checksum.WriteValue("y", GetY());
				checksum.WriteValue("seed", m_seed);

				LogicHitpointComponent hitpointComponent = GetHitpointComponent();

				if (hitpointComponent != null)
				{
					checksum.WriteValue("m_hp", hitpointComponent.GetHitpoints());
					checksum.WriteValue("m_maxHP", hitpointComponent.GetMaxHitpoints());
				}

				LogicCombatComponent combatComponent = GetCombatComponent();

				if (combatComponent != null)
				{
					LogicGameObject target = combatComponent.GetTarget(0);

					if (target != null)
					{
						checksum.WriteValue("target", target.GetGlobalID());
					}
				}

				LogicMovementComponent movementComponent = GetMovementComponent();

				if (movementComponent != null)
				{
					LogicMovementSystem movementSystem = movementComponent.GetMovementSystem();
					LogicArrayList<LogicVector2> path = movementSystem.GetPath();

					checksum.WriteValue("speed", movementSystem.GetSpeed());

					for (int i = 0; i < path.Size(); i++)
					{
						checksum.WriteValue("p" + i + "x", path[i].m_x);
						checksum.WriteValue("p" + i + "y", path[i].m_y);
					}
				}

				checksum.EndObject();
			}
		}

		public virtual void SubTick()
		{
			// SubTick.
		}

		public virtual void Tick()
		{
			if (m_effectTimerManager != null)
			{
				m_effectTimerManager.Tick();
			}

			if (m_stunTime > 0)
			{
				m_stunTime -= 1;
			}

			if (m_preventsHealingTime > 0)
			{
				m_preventsHealingTime -= 1;
			}

			if (m_stealthTime > 0)
			{
				m_stealthTime -= 1;
			}

			if (m_spellTimer >= 1)
			{
				m_spellTimer = LogicMath.Max(m_spellTimer, 64) - 64;

				if (m_spellTimer == 0)
				{
					RefreshPassable();
					m_level.ClearAreaIndices(0);
				}
			}

			if (m_damageTime > 0)
			{
				m_damageTime -= 1;
			}
		}

		public virtual void Load(LogicJSONObject jsonObject)
		{
			LoadPosition(jsonObject);

			for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
			{
				LogicComponent component = m_components[i];

				if (component != null)
				{
					component.Load(jsonObject);
				}
			}
		}

		public virtual void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			LoadPosition(jsonObject);

			for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
			{
				LogicComponent component = m_components[i];

				if (component != null)
				{
					component.LoadFromSnapshot(jsonObject, loadState);
				}
			}
		}

		public void LoadPosition(LogicJSONObject jsonObject)
		{
			LogicJSONNumber xNumber = jsonObject.GetJSONNumber("x");
			LogicJSONNumber yNumber = jsonObject.GetJSONNumber("y");

			if (xNumber == null || yNumber == null)
			{
				Debugger.Error("LogicGameObject::load - x or y is NULL!");
			}

			m_stage = LogicJSONHelper.GetInt(jsonObject, "s", 0);
			SetInitialPosition(xNumber.GetIntValue() << 9, yNumber.GetIntValue() << 9);
		}

		public virtual void Save(LogicJSONObject jsonObject, int villageType)
		{
			bool offMap = GetTileX() == -1 && GetTileY() == -1;

			jsonObject.Put("x", new LogicJSONNumber(offMap ? -1 : GetTileX() & 63));
			jsonObject.Put("y", new LogicJSONNumber(offMap ? -1 : GetTileY() & 63));

			if (m_stage >= 1)
			{
				jsonObject.Put("s", new LogicJSONNumber(m_stage));
			}

			SaveWorker(jsonObject);

			for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
			{
				LogicComponent component = m_components[i];

				if (component != null)
				{
					component.Save(jsonObject, villageType);
				}
			}
		}

		public virtual void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			SaveWorker(jsonObject);

			for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
			{
				LogicComponent component = m_components[i];

				if (component != null)
				{
					component.SaveToSnapshot(jsonObject, layoutId, saveState);
				}
			}
		}

		private void SaveWorker(LogicJSONObject jsonObject)
		{
			if (m_workerId >= 1)
			{
				jsonObject.Put("worker_id", new LogicJSONNumber(m_workerId));
			}

			if (m_tempWorker)
			{
				jsonObject.Put("temp_worker", new LogicJSONBoolean(true));
			}
		}

		public virtual void LoadingFinished()
		{
			for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
			{
				LogicComponent component = m_components[i];

				if (component != null)
				{
					component.LoadingFinished();
				}
			}
		}

		public bool IsCapitalObject()
		{
			return m_data.IsCapitalObject();
		}

		/// <summary>The object has no place in the draft of the layout.</summary>
		public bool IsInEditModeInventory(int layoutId)
		{
			// v17.360.13 LogicGameObject::isInEditModeInventory (0x100AFA834)
			LogicVector2 position = GetPositionLayout(layoutId, true);
			return position.m_x == -1 && position.m_y == -1;
		}
	}

	public enum LogicGameObjectType
	{
		BUILDING,
		CHARACTER,
		PROJECTILE,
		OBSTACLE,
		TRAP,
		ALLIANCE_PORTAL,
		DECO,
		SPELL,
		VILLAGE_OBJECT,
		COMPOUND_BUILDING,
		HERO_FLAG
	}
}