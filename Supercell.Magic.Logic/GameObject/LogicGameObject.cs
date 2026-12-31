namespace Supercell.Magic.Logic.GameObject
{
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

        private int m_stealthTime;
        private int m_stunTime;
        private int m_spellTimer;
        private bool m_overgrowth;

        public LogicGameObject(LogicGameObjectData data, LogicLevel level, int villageType)
        {
            if (villageType >= 2)
            {
                Debugger.Warning("VillageType not set! Game object has not been added to LogicGameObjectManager.");
            }

            this.m_data = data;
            this.m_level = level;
            this.m_villageType = villageType;

            this.m_position = new LogicVector2();
            this.m_listener = new LogicGameObjectListener();
            this.m_components = new LogicComponent[LogicComponent.COMPONENT_TYPE_COUNT];
        }

        public int GetStealthTime()
        {
            return this.m_stealthTime;
        }

        public void SetOvergrowth(bool value)
        {
            this.m_overgrowth = value;
        }

        public virtual void Destruct()
        {
            if (this.m_level != null && this.m_level.GetVillageType() == this.m_villageType)
            {
                this.GetTileMap().RemoveGameObject(this);
            }

            this.GetCombatComponent()?.RemoveGameObjectReferences(this);

            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                if (this.m_components[i] != null)
                {
                    this.m_components[i].Destruct();
                    this.m_components[i] = null;
                }
            }

            if (this.m_listener != null)
            {
                this.m_listener.Destruct();
                this.m_listener = null;
            }

            this.m_position.Destruct();
            this.m_effectTimerManager = null;
            this.m_slaves = null;
        }

        public int GetWorkerId()
        {
            return this.m_workerId;
        }

        public void SetWorkerId(int value)
        {
            this.m_workerId = value;
        }

        public bool IsTempWorker()
        {
            return this.m_tempWorker;
        }

        public void SetTempWorker(bool value)
        {
            this.m_tempWorker = value;
        }

        public virtual void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            this.RemoveSlave(gameObject);
        }

        public virtual void DeathEvent()
        {
            this.GetTileMap().RefreshPassable(this);

            if (this.m_listener != null)
            {
                this.m_listener.RefreshState();
            }
        }

        public virtual LogicCharacter SpawnEvent(SpawnEventParams spawnEventParams)
        {
            return null;
        }

        public void AddComponent(LogicComponent component)
        {
            LogicComponentType componentType = component.GetComponentType();

            if (this.m_components[(int) componentType] == null)
            {
                this.m_level.GetComponentManagerById(this.m_villageType).AddComponent(component);
                this.m_components[(int) componentType] = component;
            }
            else
            {
                Debugger.Error("LogicGameObject::addComponent - Component is already added.");
            }
        }

        public void EnableComponent(LogicComponentType componentType, bool enable)
        {
            LogicComponent component = this.m_components[(int) componentType];

            if (component != null)
            {
                component.SetEnabled(enable);
            }
        }

        public int GetX()
        {
            return this.m_position.m_x;
        }

        public int GetY()
        {
            return this.m_position.m_y;
        }

        public int GetTileX()
        {
            return this.m_position.m_x >> 9;
        }

        public virtual int GetMidX()
        {
            return this.m_position.m_x + (this.GetWidthInTiles() << 8);
        }

        public int GetTileY()
        {
            return this.m_position.m_y >> 9;
        }

        public virtual int GetMidY()
        {
            return this.m_position.m_y + (this.GetHeightInTiles() << 8);
        }

        public int GetDistanceSquaredTo(LogicGameObject gameObject)
        {
            int midX = this.GetMidX() - gameObject.GetMidX();
            int midY = this.GetMidY() - gameObject.GetMidY();

            return midX * midX + midY * midY;
        }

        // Distance to the nearest point that the object covers.
        public int GetEdgeDistanceSquaredTo(int x, int y)
        {
            int edgeX = LogicMath.Clamp(x, this.m_position.m_x, this.m_position.m_x + (this.GetWidthInTiles() << 9) - 1);
            int edgeY = LogicMath.Clamp(y, this.m_position.m_y, this.m_position.m_y + (this.GetHeightInTiles() << 9) - 1);

            return new LogicVector2(edgeX, edgeY).GetDistanceSquaredTo(x, y);
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }

        public int GetGlobalID()
        {
            return this.m_globalId;
        }

        public LogicGameObjectData GetData()
        {
            return this.m_data;
        }

        public LogicLevel GetLevel()
        {
            return this.m_level;
        }

        public LogicGameObjectListener GetListener()
        {
            return this.m_listener;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public LogicComponent GetComponent(LogicComponentType componentType, bool enabledOnly)
        {
            LogicComponent component = this.m_components[(int) componentType];
            return component != null && enabledOnly && !component.IsEnabled() ? null : component;
        }

        public LogicComponent GetComponent(LogicComponentType componentType)
        {
            LogicComponent component = this.m_components[(int) componentType];

            if (component != null && component.IsEnabled())
            {
                return component;
            }

            return null;
        }

        public LogicCombatComponent GetCombatComponent(bool enabledOnly)
        {
            LogicCombatComponent component = (LogicCombatComponent) this.m_components[(int) LogicComponentType.COMBAT];

            if (component != null && (!enabledOnly || component.IsEnabled()))
            {
                return component;
            }

            return null;
        }

        public LogicCombatComponent GetCombatComponent()
        {
            return (LogicCombatComponent) this.GetComponent(LogicComponentType.COMBAT);
        }

        public LogicHitpointComponent GetHitpointComponent()
        {
            return (LogicHitpointComponent) this.GetComponent(LogicComponentType.HITPOINT);
        }

        public LogicMovementComponent GetMovementComponent()
        {
            return (LogicMovementComponent) this.GetComponent(LogicComponentType.MOVEMENT);
        }

        public LogicResourceProductionComponent GetResourceProductionComponent()
        {
            return (LogicResourceProductionComponent) this.GetComponent(LogicComponentType.RESOURCE_PRODUCTION);
        }

        public LogicSeasonalDefenseComponent GetSeasonalDefenseComponent()
        {
            return (LogicSeasonalDefenseComponent) this.GetComponent(LogicComponentType.SEASONAL_DEFENSE);
        }

        public LogicWeaponComponent GetWeaponComponent()
        {
            return (LogicWeaponComponent) this.GetComponent(LogicComponentType.WEAPON);
        }

        public LogicBuildingCustomizeComponent GetBuildingCustomizeComponent()
        {
            return (LogicBuildingCustomizeComponent) this.GetComponent(LogicComponentType.BUILDING_CUSTOMIZE);
        }

        public LogicAllianceMemberHomeComponent GetAllianceMemberHomeComponent()
        {
            return (LogicAllianceMemberHomeComponent) this.GetComponent(LogicComponentType.ALLIANCE_MEMBER_HOME);
        }

        public void OverrideHitSpell(LogicProjectile projectile)
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null)
            {
                if (specialAbilityComponent.HasOverrideActive(78))
                {
                    projectile.SetHitSpell(specialAbilityComponent.GetHitSpellOverride());
                }

                if (specialAbilityComponent.HasOverrideActive(79))
                {
                    projectile.SetHitSpellLevel(specialAbilityComponent.GetHitSpellLevelOverride());
                }
            }
        }

        public LogicSpecialAbilityComponent GetSpecialAbilityComponent()
        {
            return (LogicSpecialAbilityComponent) this.GetComponent(LogicComponentType.SPECIAL_ABILITY);
        }

        public bool IsImmuneToFriendlySpells()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();
            return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(95);
        }

        public LogicHeroBaseComponent GetHeroBaseComponent()
        {
            return (LogicHeroBaseComponent) this.GetComponent(LogicComponentType.HERO_BASE);
        }

        public LogicGuardianComponent GetGuardianComponent()
        {
            return (LogicGuardianComponent) this.GetComponent(LogicComponentType.GUARDIAN);
        }

        public LogicBunkerComponent GetBunkerComponent()
        {
            return (LogicBunkerComponent) this.GetComponent(LogicComponentType.BUNKER);
        }

        public LogicTriggerComponent GetTriggerComponent()
        {
            return (LogicTriggerComponent) this.GetComponent(LogicComponentType.TRIGGER);
        }

        public LogicSafeResourceStorageComponent GetSafeResourceStorageComponent()
        {
            return (LogicSafeResourceStorageComponent) this.GetComponent(LogicComponentType.SAFE_RESOURCE_STORAGE);
        }

        public LogicLayoutComponent GetLayoutComponent()
        {
            return (LogicLayoutComponent) this.GetComponent(LogicComponentType.LAYOUT);
        }

        public LogicDefenceUnitProductionComponent GetDefenceUnitProduction()
        {
            return (LogicDefenceUnitProductionComponent) this.GetComponent(LogicComponentType.DEFENCE_UNIT_PRODUCTION);
        }

        public void RemoveComponent(LogicComponentType componentType)
        {
            if (this.m_components[(int) componentType] != null)
            {
                this.m_components[(int) componentType].Destruct();
                this.m_components[(int) componentType] = null;
            }
        }

        public void ClearStatusEffects()
        {
            this.ClearEffectTimers();
            this.m_stunTime = 0;
            this.m_stealthTime = 0;
            this.m_overgrowth = false;
        }

        public void ClearEffectTimers()
        {
            this.m_effectTimerManager?.Clear();
        }

        public void Freeze(int time, int delay, int percent)
        {
            if (this.HasMovementOverrideAbility())
            {
                return;
            }

            if (this.m_effectTimerManager == null)
            {
                this.m_effectTimerManager = new LogicEffectTimerManager();
            }

            this.m_effectTimerManager.Freeze(time, delay, percent);
        }

        public bool IsFrozen()
        {
            if (this.m_effectTimerManager == null || !this.m_effectTimerManager.IsFrozen())
            {
                return false;
            }

            LogicMovementComponent movementComponent = this.GetMovementComponent();

            if (movementComponent != null)
            {
                return !movementComponent.IsInNotPassablePosition();
            }

            return true;
        }

        public bool IsFullyFrozen()
        {
            if (this.IsFrozen() && this.m_effectTimerManager.IsFullyFrozen())
            {
                return true;
            }

            if (this.m_stunTime < 1)
            {
                return false;
            }

            LogicMovementComponent movementComponent = this.GetMovementComponent();
            return movementComponent == null || !movementComponent.IsInNotPassablePosition();
        }

        public int GetFreezePercent()
        {
            return this.m_effectTimerManager != null ? this.m_effectTimerManager.GetFreezePercent() : 0;
        }

        public int GetFreezeTime()
        {
            return this.m_effectTimerManager != null ? this.m_effectTimerManager.GetFreezeTimeTicks() : 0;
        }

        public int ScaleValueWithFreeze(int value)
        {
            if (this.IsFrozen())
            {
                return (100 - this.GetFreezePercent()) * value / 100;
            }

            if (this.m_stunTime >= 1)
            {
                LogicMovementComponent movementComponent = this.GetMovementComponent();

                if (movementComponent == null || !movementComponent.IsInNotPassablePosition())
                {
                    return 0;
                }
            }

            return value;
        }

        public void Stun(int time)
        {
            if (this.HasMovementOverrideAbility())
            {
                return;
            }

            this.m_stunTime = LogicMath.Max(this.m_stunTime, time);
        }

        public void ReduceSpeed(int time, int speed)
        {
            LogicMovementComponent movementComponent = this.GetMovementComponent();

            if (movementComponent != null)
            {
                movementComponent.GetMovementSystem().Boost(speed, 4 * time, 5);
            }
        }

        public bool HasMovementOverrideAbility()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();
            return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(69);
        }

        public int GetBarrierRadius()
        {
            int radius = 0;
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null)
            {
                LogicArrayList<LogicSpecialAbility> specialAbilities = specialAbilityComponent.GetSpecialAbilities();

                for (int i = 0, size = specialAbilities.Size(); i < size; i++)
                {
                    if (specialAbilities[i].IsActive())
                    {
                        radius = LogicMath.Max(radius, specialAbilities[i].GetData().GetBarrierRadius(specialAbilities[i].GetLevel()));
                    }
                }
            }

            return radius;
        }

        public bool IsInvisible()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(34) && specialAbilityComponent.GetIsInvisible())
            {
                return true;
            }

            return this.m_stealthTime > 0;
        }

        public bool IsOvergrowthActive()
        {
            if (this.m_stealthTime < 1)
            {
                return false;
            }

            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();
            return hitpointComponent != null && hitpointComponent.HasShield() && this.GetFreezeTime() > 0;
        }

        public int GetOvergrowthTimeTicks()
        {
            return LogicMath.Min(LogicMath.Min(this.m_stealthTime, this.GetFreezeTime()), this.GetHitpointComponent().GetShieldTime());
        }

        public void StartSpellTimer(int time)
        {
            if (time >= 1 && (this.IsWall() || this.IsJumpable()))
            {
                bool started = this.m_spellTimer == 0;

                this.m_spellTimer = time;

                if (started)
                {
                    this.RefreshPassable();
                    this.m_level.ClearAreaIndices(0);
                    this.GetTileMap().GetDeployArea()?.OnGameObjectMadePassable(this);
                }
            }
        }

        public int GetSpellTimer()
        {
            return this.m_spellTimer;
        }

        public bool IsPet()
        {
            return this.m_data.GetDataType() == LogicDataType.PET;
        }

        public void AddSlave(LogicGameObject gameObject)
        {
            if (this.m_slaves == null)
            {
                this.m_slaves = new LogicArrayList<LogicGameObject>();
            }

            if (this.m_slaves.IndexOf(gameObject) == -1)
            {
                this.m_slaves.Add(gameObject);
            }
        }

        public LogicArrayList<LogicGameObject> GetSlaves()
        {
            return this.m_slaves;
        }

        public void RemoveSlave(LogicGameObject gameObject)
        {
            if (this.m_slaves != null)
            {
                int index = this.m_slaves.IndexOf(gameObject);

                if (index != -1)
                {
                    this.m_slaves.Remove(index);
                }
            }
        }

        public void SetStealthTime(int time)
        {
            this.m_stealthTime = time;
        }

        public LogicComponentManager GetComponentManager()
        {
            return this.m_level.GetComponentManagerById(this.m_villageType);
        }

        public LogicGameObjectManager GetGameObjectManager()
        {
            return this.m_level.GetGameObjectManagerAt(this.m_villageType);
        }

        public LogicTileMap GetTileMap()
        {
            return this.m_level.GetTileMap(this.m_stage);
        }

        public int GetStage()
        {
            return this.m_stage;
        }

        public void SetStage(int stage)
        {
            if (this.m_stage != stage)
            {
                this.m_stage = stage;

                LogicLayoutComponent layoutComponent = this.GetLayoutComponent();

                if (layoutComponent != null)
                {
                    layoutComponent.SetPositionLayout(this.m_level.GetActiveLayout(this.m_villageType), this.GetTileX(), this.GetTileY(), stage);
                }
            }
        }

        public void RefreshPassable()
        {
            this.GetTileMap().RefreshPassable(this);
        }

        public LogicVector2 GetPosition()
        {
            return this.m_position;
        }

        public void SetPosition(LogicVector2 vector2)
        {
            this.SetPositionXY(vector2.m_x, vector2.m_y, this.m_stage);
        }

        public void SetPositionXY(int x, int y)
        {
            this.SetPositionXY(x, y, this.m_stage);
        }

        public bool SetPositionXY(int x, int y, int stage)
        {
            if (this.m_position.m_x != x || this.m_position.m_y != y || this.m_stage != stage)
            {
                int prevX = this.GetTileX();
                int prevY = this.GetTileY();

                bool stageChanged = this.m_stage != stage;
                bool onTileMap = this.m_globalId != 0 && this.m_level.GetVillageType() == this.m_villageType;

                if (onTileMap && stageChanged)
                {
                    this.GetTileMap().RemoveGameObject(this);
                }

                this.m_position.Set(x, y);
                this.m_stage = stage;

                LogicLayoutComponent layoutComponent = this.GetLayoutComponent();

                if (layoutComponent != null)
                {
                    layoutComponent.SetPositionLayout(this.m_level.GetActiveLayout(this.m_villageType), x >> 9, y >> 9, stage);
                }

                if (onTileMap)
                {
                    if (stageChanged)
                    {
                        this.GetTileMap().AddGameObject(this);
                    }
                    else
                    {
                        this.GetTileMap().GameObjectMoved(this, prevX, prevY);
                    }
                }

                if (this.m_listener != null)
                {
                    this.m_listener.RefreshPositionFromLogic();
                }

                return true;
            }

            return false;
        }

        public LogicVector2 GetPositionLayout(int layoutId, bool editMode)
        {
            LogicLayoutComponent layoutComponent = this.GetLayoutComponent();
            Debugger.DoAssert(layoutComponent != null, "LayoutComponent is null");

            if (editMode)
            {
                return layoutComponent.GetEditModePositionLayout(layoutId);
            }

            return layoutComponent.GetPositionLayout(layoutId);
        }

        public int GetStageLayout(int layoutId, bool editMode)
        {
            LogicLayoutComponent layoutComponent = this.GetLayoutComponent();
            Debugger.DoAssert(layoutComponent != null, "LayoutComponent is null");

            return editMode ? layoutComponent.GetEditModeStageLayout(layoutId) : layoutComponent.GetStageLayout(layoutId);
        }

        public void SetPositionLayoutXY(int tileX, int tileY, int activeLayout, bool editMode)
        {
            this.SetPositionLayoutXY(tileX, tileY, 0, activeLayout, editMode);
        }

        public void SetPositionLayoutXY(int tileX, int tileY, int stage, int activeLayout, bool editMode)
        {
            if (this.m_components[(int) LogicComponentType.LAYOUT] != null)
            {
                LogicLayoutComponent layoutComponent = (LogicLayoutComponent) this.m_components[(int) LogicComponentType.LAYOUT];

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
            this.m_globalId = globalId;
        }

        public void SetSeed(int seed)
        {
            this.m_seed = seed;
        }

        public int Rand(int rnd)
        {
            int seed = this.m_seed + rnd;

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
            this.m_listener = listener;
        }

        public void XpGainHelper(int xp, LogicAvatar homeOwnerAvatar, bool inHomeState)
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            if (!homeOwnerAvatar.IsInExpLevelCap())
            {
                if (homeOwnerAvatar == playerAvatar && this.m_level.GetState() == 1 && inHomeState)
                {
                    if (this.m_listener != null)
                    {
                        this.m_listener.XpGained(xp);
                    }
                }
            }

            homeOwnerAvatar.XpGainHelper(xp);
        }

        public virtual void SetInitialPosition(int x, int y)
        {
            this.m_position.Set(x, y);

            LogicLayoutComponent layoutComponent = this.GetLayoutComponent();

            if (layoutComponent != null && this.m_level != null)
            {
                layoutComponent.SetPositionLayout(this.m_level.GetActiveLayout(this.m_villageType), x >> 9, y >> 9, this.m_stage);
            }

            if (this.m_listener != null)
            {
                this.m_listener.RefreshPositionFromLogic();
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

        public virtual bool IsValidTarget272()
        {
            return true;
        }

        public bool IsAlive()
        {
            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();
            return hitpointComponent == null || hitpointComponent.GetHitpoints() > 0;
        }

        public virtual bool IsBuilding()
        {
            return false;
        }

        public virtual bool IsFlying()
        {
            LogicMovementComponent movementComponent = this.GetMovementComponent();
            return movementComponent != null && movementComponent.IsFlying();
        }

        public virtual bool IsPassable()
        {
            return true;
        }

        public virtual bool IsPassable(int x, int y)
        {
            return this.IsPassable();
        }

        public virtual bool IsUnbuildable()
        {
            return true;
        }

        public virtual bool IsWall()
        {
            return false;
        }

        public bool IsTargetableByGroundAndAir()
        {
            LogicCombatComponent combatComponent = this.GetCombatComponent();

            return combatComponent != null && combatComponent.GetAttackerItemData().GetTargetableByGroundAndAir();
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

        public virtual bool HasOngoingCapitalUpgrade()
        {
            return false;
        }

        public virtual bool CanHaveCapitalUpgrade()
        {
            return false;
        }

        public virtual AllianceCapitalUpgradeEntry GetCapitalUpgradeEntry()
        {
            return null;
        }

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
                LogicComponent component = this.m_components[i];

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

        public virtual LogicSpell CastAura(LogicSpellData spellData, int upgLevel)
        {
            return null;
        }

        public virtual void RemoveAura(LogicSpell spell)
        {
            // RemoveAura.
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

                checksum.WriteValue("type", (int) this.GetGameObjectType());
                checksum.WriteValue("globalID", this.m_globalId);
                checksum.WriteValue("dataGlobalID", this.m_data.GetGlobalID());
                checksum.WriteValue("dataName", this.m_data.GetName());
                checksum.WriteValue("x", this.GetX());
                checksum.WriteValue("y", this.GetY());
                checksum.WriteValue("seed", this.m_seed);

                LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

                if (hitpointComponent != null)
                {
                    checksum.WriteValue("m_hp", hitpointComponent.GetHitpoints());
                    checksum.WriteValue("m_maxHP", hitpointComponent.GetMaxHitpoints());
                }

                LogicCombatComponent combatComponent = this.GetCombatComponent();

                if (combatComponent != null)
                {
                    LogicGameObject target = combatComponent.GetTarget(0);

                    if (target != null)
                    {
                        checksum.WriteValue("target", target.GetGlobalID());
                    }
                }

                LogicMovementComponent movementComponent = this.GetMovementComponent();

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

                    checksum.WriteValue("position.x", movementSystem.GetPosition().m_x);
                    checksum.WriteValue("position.y", movementSystem.GetPosition().m_y);
                    checksum.WriteValue("pushbackT", movementSystem.GetPushTime());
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
            if (this.m_effectTimerManager != null)
            {
                this.m_effectTimerManager.Tick();
            }

            if (this.m_stunTime > 0)
            {
                this.m_stunTime -= 1;
            }

            if (this.m_stealthTime > 0)
            {
                this.m_stealthTime -= 1;
            }

            if (this.m_spellTimer >= 1)
            {
                this.m_spellTimer = LogicMath.Max(this.m_spellTimer, 64) - 64;

                if (this.m_spellTimer == 0)
                {
                    this.RefreshPassable();
                    this.m_level.ClearAreaIndices(0);
                }
            }
        }

        public virtual void Load(LogicJSONObject jsonObject)
        {
            this.LoadPosition(jsonObject);

            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                LogicComponent component = this.m_components[i];

                if (component != null)
                {
                    component.Load(jsonObject);
                }
            }
        }

        public virtual void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            this.LoadPosition(jsonObject);

            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                LogicComponent component = this.m_components[i];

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

            this.m_stage = LogicJSONHelper.GetInt(jsonObject, "s", 0);
            this.SetInitialPosition(xNumber.GetIntValue() << 9, yNumber.GetIntValue() << 9);
        }

        public virtual void Save(LogicJSONObject jsonObject, int villageType)
        {
            bool offMap = this.GetTileX() == -1 && this.GetTileY() == -1;

            jsonObject.Put("x", new LogicJSONNumber(offMap ? -1 : this.GetTileX() & 63));
            jsonObject.Put("y", new LogicJSONNumber(offMap ? -1 : this.GetTileY() & 63));

            if (this.m_stage >= 1)
            {
                jsonObject.Put("s", new LogicJSONNumber(this.m_stage));
            }

            this.SaveWorker(jsonObject);

            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                LogicComponent component = this.m_components[i];

                if (component != null)
                {
                    component.Save(jsonObject, villageType);
                }
            }
        }

        public virtual void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            this.SaveWorker(jsonObject);

            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                LogicComponent component = this.m_components[i];

                if (component != null)
                {
                    component.SaveToSnapshot(jsonObject, layoutId, saveState);
                }
            }
        }

        private void SaveWorker(LogicJSONObject jsonObject)
        {
            if (this.m_workerId >= 1)
            {
                jsonObject.Put("worker_id", new LogicJSONNumber(this.m_workerId));
            }

            if (this.m_tempWorker)
            {
                jsonObject.Put("temp_worker", new LogicJSONBoolean(true));
            }
        }

        public virtual void LoadingFinished()
        {
            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                LogicComponent component = this.m_components[i];

                if (component != null)
                {
                    component.LoadingFinished();
                }
            }
        }

        public bool IsCapitalObject()
        {
            return this.m_data.IsCapitalObject();
        }

        public bool IsInEditModeInventory(int layoutId)
        {
            LogicVector2 position = this.GetPositionLayout(layoutId, true);
            return position.m_x == -1 && position.m_y == -1;
        }
    }
}
