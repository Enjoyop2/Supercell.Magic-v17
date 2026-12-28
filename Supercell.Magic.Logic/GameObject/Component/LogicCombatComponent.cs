namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.GameObject;
    using System;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Worker;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;
    using Debugger = Supercell.Magic.Titan.Debug.Debugger;

    public sealed class LogicCombatComponent : LogicComponent
    {
        private LogicGameObject m_master; // 1280
        private LogicGameObject m_value1288;
        private LogicGameObject m_targetOverride; // 1304
        private LogicData m_value1248;
        private readonly LogicTargetList m_value288;
        private LogicAttackerItemData m_attackerData;
        private LogicEffectData m_value200;
        private readonly LogicVector2 m_value216 = new LogicVector2();
        private readonly LogicComponentFilter m_enemyFilter; // 48
        private readonly LogicComponentFilter m_groupEnemyFilter; // 616
        private LogicGameObject m_originalTarget; // 44
        private readonly LogicArrayList<LogicGameObject> m_enemyList; // 416
        private readonly LogicRandom m_random; // 484
        private LogicData m_preferredTarget; // 428
        private readonly LogicVector2 m_rangePosition; // 88
        private readonly LogicVector2 m_unk604; // 844
        private readonly LogicVector2 m_targetGroupPosition; // 652
        private readonly LogicVector2 m_unk660; // 944
        private readonly LogicTargetList m_preferredTargetList; // 104
        private readonly LogicTargetList m_targetList; // 192
        private LogicGameObject m_targetGroup; // 612

        private readonly LogicArrayList<LogicGameObject> m_targetGroups; // 640
        private readonly LogicArrayList<LogicGameObject> m_targetGroupEnemyList; // 668
        private readonly LogicArrayList<int> m_targetGroupWeights; // 692
        private readonly LogicArrayList<int> m_groupWeights; // 680
        private readonly LogicArrayList<int> m_targetGroupWeightMultiplier; // 704

        private int[] m_healerTargetWeights; // 488

        private bool m_readyForAttack; // 496
        private readonly bool m_attackMultipleBuildings; // 500
        private bool m_hasAltAttackMode; // 498
        private bool m_attackWithGroups; // 598
        private bool m_groupNoDamageMod; // 597
        private bool m_preferredTargetNotTargeting; // 436
        private bool m_spawnOnAttack; // 503
        private bool m_alerted; // 438
        private bool m_unk497; // 688
        private bool m_unk502; // 694
        private bool m_unk596; // 707

        private readonly bool[] m_forceNewTarget; // 505
        private readonly bool[] m_useAltAttackMode; // 510
        private readonly bool[] m_draftUseAltAttackMode;

        private readonly int[] m_boostTime; // 448
        private readonly int[] m_boostDamage; // 456

        private readonly int[] m_attackDelay; // 356
        private readonly int[] m_hitTime; // 284
        private readonly int[] m_burstTime;
        private readonly int[] m_forgetTargetTime;
        private readonly int[] m_attackCooldownOverride; // 304
        private readonly int[] m_hideTime; // 396
        private readonly int[] m_damage2Time; // 724
        private readonly int[] m_damage2X; // 744
        private readonly int[] m_damage2Y; // 764
        private readonly int[] m_aimAngle;
        private readonly int[] m_draftAimAngle;

        private readonly LogicGameObject[] m_targets; // 24

        private int m_ammo;
        private int m_damage;
        private int m_targetGroupsRadius; // 592
        private int m_prepareSpeed; // 344
        private int m_preferredTargetDamageMod;
        private int m_wakeUpTime;
        private int m_undergroundTime; // 492
        private int m_hitCount; // 280
        private int m_targetCount; // 20
        private int m_searchRadius; // 72
        private int m_damageTime; // 16
        private int m_damageLevelEffect; // 192
        private int m_summonCooldownTime; // 352
        private int m_totalTargets; // 444
        private int m_ammoReloadingTotalTime; // 476
        private int m_ammoReloadingTime; // 480
        private int m_deployedHousingSpace; // 788
        private int m_slowTime; // 464
        private int m_slowDamage; // 468
        private int m_attackSpeedBoost; // 716
        private int m_attackSpeedBoostTime; // 720
        private int m_alertTime; // 440
        private int m_value324;
        private int m_value456;
        private int m_value460;
        private int m_value464;
        private int m_value716;
        private int m_value836;
        private int m_value840;
        private int m_value1024;
        private int m_value1028;
        private int m_damageBoostPercentage; // 1160
        private int m_value1164;
        private int m_waitIdleTime; // 1168
        private int m_value1192;
        private int m_value1196;
        private int m_value1200;
        private int m_value1204;
        private int m_value1208;
        private int m_value1212;
        private int m_value1216;
        private int m_value1220;
        private int m_value1224;
        private int m_value1232;
        private int m_value1236;
        private int m_value1240;
        private int m_value1256;
        private int m_value1272; // Number of targeted deployments with a TargetedAgainEffect.
        private int m_value1316;
        private int m_value1328;
        private bool m_value685;
        private bool m_value690;
        private bool m_value691;
        private bool m_value706;
        private bool m_value710;
        private bool m_value711;
        private bool m_value1228;
        private bool m_value1296;
        private bool m_value1312;
        private readonly LogicArrayList<LogicGameObject> m_value1176 = new LogicArrayList<LogicGameObject>();
        private LogicVector2 m_value1320;

        public LogicCombatComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_targetCount = 1;

            this.m_targets = new LogicGameObject[10];

            this.m_boostTime = new int[3];
            this.m_boostDamage = new int[3];

            this.m_forceNewTarget = new bool[10];
            this.m_attackDelay = new int[10];
            this.m_hitTime = new int[10];
            this.m_burstTime = new int[10];
            this.m_forgetTargetTime = new int[10];
            this.m_attackCooldownOverride = new int[10];
            this.m_hideTime = new int[10];
            this.m_damage2Time = new int[10];
            this.m_damage2X = new int[10];
            this.m_damage2Y = new int[10];

            for (int i = 0; i < 10; i++)
            {
                this.m_damage2X[i] = -1;
                this.m_damage2Y[i] = -1;
            }

            this.m_aimAngle = new int[LogicLevel.LAYOUT_COUNT];
            this.m_draftAimAngle = new int[LogicLevel.LAYOUT_COUNT];
            this.m_useAltAttackMode = new bool[LogicLevel.LAYOUT_COUNT];
            this.m_draftUseAltAttackMode = new bool[LogicLevel.LAYOUT_COUNT];

            this.m_unk502 = true;
            this.m_value685 = true;
            this.m_value691 = true;

            this.m_rangePosition = new LogicVector2();
            this.m_unk604 = new LogicVector2(-1, -1);
            this.m_targetGroupPosition = new LogicVector2(-1, -1);
            this.m_unk660 = new LogicVector2(-1, -1);
            this.m_preferredTargetList = new LogicTargetList();
            this.m_targetList = new LogicTargetList();
            this.m_value288 = new LogicTargetList();
            this.m_enemyFilter = new LogicComponentFilter();
            this.m_groupEnemyFilter = new LogicComponentFilter();
            this.m_random = new LogicRandom();

            this.m_targetGroups = new LogicArrayList<LogicGameObject>();
            this.m_targetGroupEnemyList = new LogicArrayList<LogicGameObject>();
            this.m_targetGroupWeights = new LogicArrayList<int>();
            this.m_groupWeights = new LogicArrayList<int>();
            this.m_targetGroupWeightMultiplier = new LogicArrayList<int>();

            this.m_enemyFilter.SetComponentType(LogicComponentType.HITPOINT);
            this.m_groupEnemyFilter.SetComponentType(LogicComponentType.HITPOINT);

            if (gameObject.GetHitpointComponent() == null)
            {
                Debugger.Error("LogicCombatComponent::constructor - Enemy filter works only if Hitpoint component is initialized!");
            }

            this.m_enemyFilter.PassEnemyOnly(gameObject);
            this.m_enemyList = new LogicArrayList<LogicGameObject>(20);

            if (this.m_parent.GetData().GetDataType() == LogicDataType.CHARACTER)
            {
                LogicCharacterData characterData = (LogicCharacterData) this.m_parent.GetData();

                if (characterData.IsSecondaryTroop() || gameObject.IsSiegeMachine())
                {
                    this.m_totalTargets = 1;
                }

                this.m_attackMultipleBuildings = characterData.GetAttackMultipleBuildings();
            }

            this.m_preferredTargetDamageMod = 100;
            this.m_random.SetIteratedRandomSeed(5512);
        }

        public override void Destruct()
        {
            for (int i = 0; i < this.m_targets.Length; i++)
            {
                this.m_targets[i] = null;
            }

            this.m_preferredTargetList.Destruct();
            this.m_targetList.Destruct();
            this.m_value288.Destruct();
            this.m_enemyFilter.Destruct();
            this.m_groupEnemyFilter.Destruct();

            this.m_enemyList.Clear();
            this.m_targetGroups.Clear();
            this.m_targetGroupEnemyList.Clear();
            this.m_targetGroupWeights.Clear();
            this.m_groupWeights.Clear();
            this.m_targetGroupWeightMultiplier.Clear();

            this.m_attackerData = null;
            this.m_healerTargetWeights = null;
            this.m_originalTarget = null;
            this.m_preferredTarget = null;
            this.m_targetGroup = null;
            this.m_value1320 = null;

            base.Destruct();
        }

        /// <summary>How long the player keeps control of the hero.</summary>
        public void SetValue1316(int value)
        {
            this.m_value1316 = value;
        }

        public bool GetValue685()
        {
            return this.m_value685;
        }

        public int GetDamageTime()
        {
            return this.m_damageTime;
        }

        public void SetTotalTargets(int value)
        {
            this.m_totalTargets = value;
        }

        public void SetAttackCooldownOverride(int idx, int time)
        {
            this.m_attackCooldownOverride[idx] = time;
        }

        public int GetAttackCooldownOverride(int idx)
        {
            return this.m_attackCooldownOverride[idx];
        }

        public bool GetSpawnOnAttack()
        {
            return this.m_spawnOnAttack;
        }

        public int GetWaitIdleTime()
        {
            return this.m_waitIdleTime;
        }

        public void SetValue836(int value)
        {
            this.m_value836 = value;
        }

        public int GetValue840()
        {
            return this.m_value840;
        }

        public bool GetValue706()
        {
            return this.m_value706;
        }

        public override void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            base.RemoveGameObjectReferences(gameObject);

            for (int i = 0; i < this.m_targetCount; i++)
            {
                if (this.m_targets[i] == gameObject || this.m_originalTarget == gameObject)
                {
                    this.StopLoopingAttackEffect(this.m_targets[i]);
                    this.m_targets[i] = null;
                    this.m_hitTime[i] = 0;

                    if (this.m_burstTime[i] != 0)
                    {
                        this.m_attackCooldownOverride[i] = this.m_attackerData.GetAttackCooldownOverride();
                    }

                    this.m_burstTime[i] = 0;
                    this.m_originalTarget = null;

                    if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        if (((LogicCharacter) this.m_parent).GetCharacterData().IsUnderground())
                        {
                            this.m_hideTime[0] = LogicDataTables.GetGlobals().GetMinerHideTime() + this.m_parent.Rand(0) % LogicDataTables.GetGlobals().GetMinerHideTimeRandom();
                        }
                        else if (this.GetIsIncreasingDamage())
                        {
                            this.m_hideTime[0] = LogicDataTables.GetGlobals().GetInfernoDragonBeamCooldownTime();
                        }
                    }
                }
            }

            for (int i = 0; i < this.m_enemyList.Size(); i++)
            {
                if (this.m_enemyList[i] == gameObject)
                {
                    this.m_enemyList.Remove(i);
                }
            }

            for (int i = 0; i < this.m_targetGroups.Size(); i++)
            {
                if (this.m_targetGroups[i] == gameObject)
                {
                    this.m_targetGroups.Remove(i);
                }
            }

            if (this.m_targetGroup == gameObject)
            {
                this.m_targetGroup = null;
            }

            for (int i = 0; i < this.m_value1176.Size(); i++)
            {
                if (this.m_value1176[i] == gameObject)
                {
                    this.m_value1176[i] = null;
                }
            }

            if (this.m_master == gameObject)
            {
                this.m_master = null;
            }

            if (this.m_targetOverride == gameObject)
            {
                this.m_targetOverride = null;
            }
        }

        public void SetPreferredTarget(LogicData data, int preferredTargetDamageMod, bool preferredTargetNotTargeting)
        {
            this.m_preferredTarget = data;
            this.m_preferredTargetDamageMod = preferredTargetDamageMod;
            this.m_preferredTargetNotTargeting = preferredTargetNotTargeting;
        }

        public LogicData GetPreferredTarget()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(19))
            {
                return specialAbilityComponent.GetPreferredTarget();
            }

            return this.m_preferredTarget;
        }

        public void SetSearchRadius(int radius)
        {
            this.m_searchRadius = radius;
        }

        public int Rand(int rnd)
        {
            return this.m_parent.Rand(rnd);
        }

        public LogicGameObject GetTarget(int idx)
        {
            return this.m_targets[idx];
        }

        public bool IsTargetValid(LogicGameObject gameObject)
        {
            if (gameObject == null)
            {
                return false;
            }

            bool friendlyTarget = this.ShouldTargetFriendlyUnits();
            LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

            if (combatComponent != null && (combatComponent.m_undergroundTime > 0 || combatComponent.m_value1288 != null) && !friendlyTarget)
            {
                return false;
            }

            LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();
            LogicHitpointComponent parentHitpointComponent = this.m_parent.GetHitpointComponent();

            if (friendlyTarget)
            {
                if (hitpointComponent != null)
                {
                    return hitpointComponent.GetTeam() == parentHitpointComponent.GetTeam() && gameObject.IsAlive();
                }

                return this.m_value1288 != null && this.m_parent.GetLevel().GetGameMode().IsInAttackPreparationMode();
            }

            if (this.m_attackerData.IsMeteoriteGolemSmall() && hitpointComponent != null && gameObject.IsAlive() && gameObject.GetData() == this.m_parent.GetData() &&
                hitpointComponent.GetTeam() == parentHitpointComponent.GetTeam() && !((LogicCharacter) this.m_parent).GetIsClonedUnit() &&
                !((LogicCharacter) gameObject).GetIsClonedUnit())
            {
                return true;
            }

            if (hitpointComponent == null || !hitpointComponent.IsEnemy(this.m_parent))
            {
                return false;
            }

            return this.IsMovingObject() || this.IsInRange(gameObject, 100);
        }

        public LogicAttackerItemData GetAttackerItemData()
        {
            return this.m_attackerData;
        }

        public bool HasAltAttackMode()
        {
            return this.m_hasAltAttackMode;
        }

        public bool UseAltAttackMode(int layoutId, bool draft)
        {
            if (draft)
            {
                return this.m_draftUseAltAttackMode[layoutId];
            }

            return this.m_useAltAttackMode[layoutId];
        }

        public int GetAttackRange(int layout, bool draft)
        {
            int attackRange = this.m_attackerData.GetAttackRange(false);

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;

                if (character.IsHero() && character.IsFlying())
                {
                    int altAttackRange = this.m_attackerData.GetAttackRange(true);

                    if (altAttackRange > 0)
                    {
                        attackRange = altAttackRange;
                    }
                }

                if (character.GetIsOldSpecialAbilityActive() &&
                    character.GetCharacterData().GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE)
                {
                    attackRange += this.m_attackerData.GetAttackRange(false) *
                        character.GetCharacterData().GetSpecialAbilityAttribute2(character.GetUpgradeLevel()) / 100;
                }

                if (character.IsHero() && character.GetValue391() && character.GetAbilityTime() >= 1)
                {
                    attackRange = LogicMath.Max(((LogicHeroData) character.GetData()).GetAbilityProjectileRange(), attackRange);
                }
            }

            if (draft ? this.m_draftUseAltAttackMode[layout] : this.m_useAltAttackMode[layout])
            {
                attackRange = this.m_attackerData.GetAttackRange(true);
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(0))
            {
                return specialAbilityComponent.GetAttackRange();
            }

            return attackRange;
        }

        public bool IsWallBreaker()
        {
            if (this.m_preferredTargetNotTargeting)
            {
                return false;
            }

            LogicData preferredTarget = this.GetPreferredTarget();

            return preferredTarget != null && preferredTarget.GetDataType() == LogicDataType.BUILDING_CLASS && ((LogicBuildingClassData) preferredTarget).IsWall();
        }

        public void SelectTarget(LogicGameObject gameObject, int idx)
        {
            if (LogicDataTables.GetGlobals().ClearAlertStateIfNoTargetFound() && idx == 0 && this.m_alertTime >= 1 &&
                (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER))
            {
                this.m_alertTime = 0;
            }

            this.m_targets[idx] = gameObject;
            this.m_originalTarget = null;
            this.m_damageTime = 0;

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null)
            {
                specialAbilityComponent.TargetingTimerReset();
            }

            if (this.m_unk502)
            {
                this.m_damageLevelEffect = 0;
            }

            this.m_forgetTargetTime[idx] = LogicDataTables.GetGlobals().GetForgetTargetTime();

            if (this.CanTrackMultipleTargets() && this.m_attackerData.GetMultiHitsTarget())
            {
                int attackCooldownOverride = this.m_attackCooldownOverride[0];
                int hitTime = this.m_hitTime[0];

                for (int i = 0; i < this.m_targetCount; i++)
                {
                    if (i != idx && this.m_targets[i] != null)
                    {
                        attackCooldownOverride = LogicMath.Max(this.m_attackCooldownOverride[i], attackCooldownOverride);
                        hitTime = LogicMath.Min(this.m_hitTime[i], hitTime);
                    }
                }

                this.m_attackCooldownOverride[idx] = attackCooldownOverride;
                this.m_hitTime[idx] = hitTime;
            }
        }

        public bool GetTrackAirTargets(int layout, bool draft)
        {
            if (this.m_attackerData.GetTrackAirTargets(draft ? this.m_draftUseAltAttackMode[layout] : this.m_useAltAttackMode[layout]))
            {
                return true;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(5) && specialAbilityComponent.GetTargetsAir();
        }

        public bool GetTrackGroundTargets(int layout, bool draft)
        {
            if (this.m_attackerData.GetTrackGroundTargets(draft ? this.m_draftUseAltAttackMode[layout] : this.m_useAltAttackMode[layout]))
            {
                return true;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(6) && specialAbilityComponent.GetTargetsGround();
        }

        public int GetTotalTargets()
        {
            return this.m_totalTargets;
        }

        public int GetHitCount()
        {
            return this.m_hitCount;
        }

        public bool GetAttackMultipleBuildings()
        {
            return this.m_attackMultipleBuildings;
        }

        public int GetMaxAmmo()
        {
            return this.m_attackerData.GetAmmoCount();
        }

        public int GetUndergroundTime()
        {
            return this.m_undergroundTime;
        }

        public int GetAmmoCount()
        {
            return this.m_ammo;
        }

        public bool UseAmmo()
        {
            return this.UsesAmmo();
        }

        public void LoadAmmo()
        {
            int maxAmmo = this.m_attackerData.GetAmmoCount();

            if (maxAmmo > 0)
            {
                this.m_ammo = maxAmmo;
                this.GetParentListener()?.RefreshState();
            }
        }

        public void RemoveAmmo()
        {
            this.UnLoadAmmo();
        }

        public void ToggleAttackMode(int layout, bool draft)
        {
            if (this.m_hasAltAttackMode)
            {
                bool[] array = this.m_useAltAttackMode;

                if (draft)
                {
                    array = this.m_draftUseAltAttackMode;
                }

                array[layout] ^= true;
            }
        }

        public void ToggleAimAngle(int count, int layout, bool draft)
        {
            this.RotateAimAngle(count, layout, draft);
        }

        public int GetAimAngle(int layout, bool draft)
        {
            if (this.m_attackerData.GetTargetingConeAngle() != 0)
            {
                if (draft)
                {
                    return this.m_draftAimAngle[layout];
                }

                return this.m_aimAngle[layout];
            }

            return 0;
        }

        public bool GetAttackFinished()
        {
            return this.m_readyForAttack;
        }

        public void StopAttack()
        {
            for (int i = 0; i < this.m_targetCount; i++)
            {
                this.m_hitTime[i] = 0;

                if (this.m_burstTime[i] != 0)
                {
                    this.m_attackCooldownOverride[i] = this.GetCooldownSpeed();
                }

                this.m_burstTime[i] = 0;
            }

            this.m_readyForAttack = false;
            this.m_unk497 = false;
        }

        public void RefreshTarget(bool forced)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicLevel level = this.m_parent.GetLevel();

            if (this.m_attackerData.GetCustomTargetHitBuildingInRange())
            {
                if (!this.m_value711)
                {
                    LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

                    int attackRange = this.m_attackerData.GetAttackRange(false);
                    int midX = this.m_parent.GetMidX();
                    int midY = this.m_parent.GetMidY();

                    for (int i = 0; i < buildings.Size(); i++)
                    {
                        int distanceX = midX - buildings[i].GetMidX();
                        int distanceY = midY - buildings[i].GetMidY();

                        if (distanceX * distanceX + distanceY * distanceY <= attackRange * attackRange)
                        {
                            buildings[i].GetHitpointComponent().SetHitByCharacterListener(this);
                        }
                    }

                    this.m_value711 = true;
                }

                for (int i = 0; i < this.m_targetCount; i++)
                {
                    if (this.m_targets[i] != null && !this.m_targets[i].IsAlive() || this.m_attackCooldownOverride[i] >= 1)
                    {
                        this.m_targets[i] = null;
                    }
                }

                return;
            }

            LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.GetCustomTarget() != null)
            {
                this.m_readyForAttack = false;

                for (int i = 0; i < this.m_targetCount; i++)
                {
                    this.m_targets[i] = null;
                    this.m_attackCooldownOverride[i] = 0;
                    this.m_burstTime[i] = 0;
                    this.m_attackDelay[i] = 0;
                    this.m_forceNewTarget[i] = false;
                    this.m_hitTime[i] = 0;
                    this.m_value706 = false;
                }

                this.m_targets[0] = specialAbilityComponent.GetCustomTarget();
                movementComponent.NewTargetFound();
                return;
            }

            if (!this.m_attackerData.CanAttackWhileMoving() && movementComponent != null && movementComponent.GetPreferredMovementTarget() != null)
            {
                if (movementComponent.GetValue417() && (!((LogicCharacter) this.m_parent).GetRecalled() || ((LogicCharacter) this.m_parent).GetValue394()))
                {
                    bool notMoving = movementComponent.GetMovementSystem().NotMoving();

                    if (notMoving && this.m_targets[0] != null && this.m_targets[0].IsAlive() && this.IsInRange(this.m_targets[0], 100))
                    {
                        return;
                    }

                    this.m_readyForAttack = false;

                    for (int i = 0; i < this.m_targetCount; i++)
                    {
                        if (notMoving)
                        {
                            this.m_targets[i] = null;
                        }

                        this.m_attackCooldownOverride[i] = 0;
                        this.m_burstTime[i] = 0;
                        this.m_attackDelay[i] = 0;
                        this.m_forceNewTarget[i] = false;
                        this.m_hitTime[i] = 0;
                        this.m_value706 = false;
                    }

                    if (notMoving)
                    {
                        if (this.m_value691)
                        {
                            movementComponent.NewTargetFound();
                        }

                        this.m_value691 = !this.m_value691;
                    }
                }

                return;
            }

            if (this.m_parent.IsSiegeMachine() && this.AttacksTowardsTarget())
            {
                this.m_targets[0] = level.GetGameObjectManager().GetTownHall();
                return;
            }

            if (this.m_targets[0] != null && this.m_value690 && !this.IsInRange(this.m_targets[0], 100))
            {
                this.ForceNewTarget(-1, false);
            }

            if (this.ShouldTargetFriendlyUnits())
            {
                this.m_enemyFilter.PassFriendlyOnly(this.m_parent);
            }
            else
            {
                this.m_enemyFilter.PassEnemyOnly(this.m_parent);
            }

            if (this.m_unk596)
            {
                this.FindGroups(this.m_groupNoDamageMod);
                return;
            }

            if (this.m_attackerData.GetTargetGroups())
            {
                if (this.m_burstTime[0] == 0 &&
                    (this.m_targetGroups.Size() <= 0 && this.m_attackCooldownOverride[0] <= 0 && this.m_attackDelay[0] == 0 || this.m_forceNewTarget[0]))
                {
                    this.FindGroups(this.ShouldTargetFriendlyUnits());

                    this.m_forceNewTarget[0] = false;
                    this.m_value706 = false;
                    this.m_attackDelay[0] = 500;
                    this.m_hitTime[0] = 0;
                    this.m_readyForAttack = false;
                }

                return;
            }

            if (this.m_value1288 != null && !this.m_value1288.IsAlive() && (movementComponent == null || !movementComponent.IsInNotPassablePosition()))
            {
                if (!this.m_value710)
                {
                    this.m_value710 = true;
                    this.m_targets[0] = null;

                    movementComponent.GetMovementSystem().ClearPatrolPath();
                    movementComponent.GetMovementSystem().MoveTo(this.m_value1288.GetMidX(), this.m_value1288.GetMidY(), this.m_parent.GetTileMap(), false);
                }
                else if (movementComponent.GetMovementSystem().NotMoving())
                {
                    this.m_value1288 = null;

                    this.m_parent.GetHitpointComponent().SetHitpoints(0);
                    this.m_parent.GetHitpointComponent().ProcessDeath();
                }
            }

            for (int i = 0; i < this.m_targetCount; i++)
            {
                if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacter character = (LogicCharacter) this.m_parent;

                    if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() >= 1)
                    {
                        this.m_targets[i] = null;
                        this.m_originalTarget = null;
                        continue;
                    }
                }

                bool retarget = this.m_targets[i] != null && this.m_forgetTargetTime[i] == 0 && this.IsMovingObject() && !this.IsWallBreaker();
                bool blocked = movementComponent != null &&
                               (movementComponent.IsInNotPassablePosition() || !globals.RepathDuringFly() && movementComponent.GetMovementSystem().IgnorePush() &&
                                movementComponent.GetMovementSystem().IsPushed());
                int delay = 0;

                LogicGameObject oldTarget = this.m_targets[i];
                LogicGameObject prevTarget = this.m_originalTarget ?? this.m_targets[i];

                if (!blocked && this.GetFightWithGroups() && this.m_targetOverride == null && this.m_hitTime[i] <= 64 && this.m_targets[i] != null &&
                    (this.m_value836 == 0 || this.m_targetGroups.Size() != 0))
                {
                    bool groupRetarget = true;
                    int maxDelay = 0;

                    for (int j = 0; j < this.m_targetGroups.Size() && this.m_value836 != 0; j++)
                    {
                        LogicCombatComponent combatComponent = this.m_targetGroups[j].GetCombatComponent();

                        if (combatComponent == null)
                        {
                            continue;
                        }

                        if (combatComponent.m_targets[0] == null)
                        {
                            if (this.m_targetGroups[j].IsFullyFrozen() || combatComponent.m_unk497)
                            {
                                groupRetarget = false;
                                break;
                            }

                            maxDelay = LogicMath.Max(combatComponent.m_attackDelay[0], maxDelay);
                        }

                        if (combatComponent.m_targets[0] == this.m_targets[i] || combatComponent.m_originalTarget == this.m_targets[i])
                        {
                            groupRetarget = false;
                            break;
                        }
                    }

                    if (groupRetarget)
                    {
                        if (maxDelay >= 1 && this.m_parent.IsFlying())
                        {
                            delay = LogicMath.Min(level.GetLiveGlobalManager().GetAirWardenRetargetingDelay(), maxDelay + 64);
                        }

                        retarget = true;
                    }
                }

                if (this.m_master != null && this.m_master.IsValidTarget272())
                {
                    if (!this.m_master.IsAlive() && this.m_parent.IsValidTarget272())
                    {
                        if (this.m_parent.GetData().GetDataType() == LogicDataType.PET)
                        {
                            this.m_master.RemoveSlave(this.m_parent);
                            this.m_master = this.ActivateHeroDeathAbility();

                            if (this.m_master != null)
                            {
                                this.m_master.AddSlave(this.m_parent);
                            }
                        }
                        else
                        {
                            this.m_master = null;
                        }

                        this.m_value840 = 0;
                        this.m_value1296 = false;

                        if (this.m_targets[i] != null && this.m_targets[i].IsWall() &&
                            (this.m_parent.IsFlying() || movementComponent.HasPermanentJumping() || this.m_originalTarget == null))
                        {
                            delay = 64;
                            retarget = true;
                        }
                    }
                    else if (!blocked && !this.ShouldTargetFriendlyUnits())
                    {
                        LogicGameObject target = this.m_originalTarget ?? this.m_targets[i];
                        LogicGameObject masterTarget = this.m_master.GetCombatComponent().m_targets[0];

                        bool preferMasterTarget = this.m_attackerData.GetPreferMasterTarget() || this.m_value1296;

                        if (target != null && (masterTarget != target || this.GetPreferredTarget() != null || this.m_attackerData.GetPreferHeroes()) &&
                            (this.m_hitTime[i] < 65 || !this.IsInRange(target, 100)))
                        {
                            int distance = this.m_value840 + movementComponent.GetAttackDist(target);
                            bool outOfMasterRange = distance * distance < LogicGamePlayUtil.GetDistSqFromMaster(this.m_parent.IsFlying(), target, this.m_master);

                            if (this.GetPreferredTarget() == null && !this.m_attackerData.GetPreferHeroes() && !preferMasterTarget)
                            {
                                if (target.IsWall() && (this.m_parent.IsFlying() || movementComponent.HasPermanentJumping() || this.m_originalTarget == null))
                                {
                                    delay = 64;
                                    retarget = true;
                                }
                                else if (masterTarget != null && outOfMasterRange && this.CanAttackHeightCheck(masterTarget) && this.IsTargetValid(masterTarget) &&
                                         this.IsReachable(masterTarget))
                                {
                                    delay = 64;
                                    retarget = true;
                                }
                            }
                            else
                            {
                                LogicTargetList targetList = this.GetTargetList(target);

                                outOfMasterRange &= masterTarget != target;

                                if (targetList == this.m_value288 || outOfMasterRange ||
                                    this.m_attackerData.GetPreferHeroes() && preferMasterTarget && targetList == this.m_targetList)
                                {
                                    this.PopulateTargetLists(i, target, false);

                                    if (this.m_preferredTargetList.GetValue20() != 0 || outOfMasterRange && this.m_targetList.GetValue20() != 0)
                                    {
                                        delay = 64;
                                        retarget = true;
                                    }
                                }
                            }
                        }
                    }
                }

                if (retarget || forced || this.m_forceNewTarget[i])
                {
                    this.StopLoopingAttackEffect(this.m_targets[i]);
                    this.m_forceNewTarget[i] = false;
                    this.m_value706 = false;
                    this.m_targets[i] = null;
                    this.m_originalTarget = null;
                    this.m_targetGroup = null;
                    this.m_attackDelay[i] = retarget || forced ? delay : LogicMath.Abs(this.m_parent.Rand(0)) % this.m_value716;
                }

                if (this.m_targets[i] != null)
                {
                    LogicGameObject target = this.m_targets[i];

                    int abortRangeMultiplier = level.GetLiveGlobalManager().GetAbortAttackAtRangeMultiplier();
                    bool lost = false;

                    if (abortRangeMultiplier >= 101 && (this.m_readyForAttack || this.m_attackCooldownOverride[0] >= 1) && this.m_waitIdleTime <= 0 &&
                        (target.GetMovementComponent() != null && target.GetMovementComponent().GetMovementSystem().IsPushed() ||
                         movementComponent != null && movementComponent.GetMovementSystem().IsPushed()))
                    {
                        lost = !this.IsInRange(target, abortRangeMultiplier);
                    }

                    if (!this.IsTargetValid(target) || target.IsInvisible() && !this.ShouldTargetFriendlyUnits() ||
                        this.m_originalTarget != null && !this.IsTargetValid(this.m_originalTarget))
                    {
                        lost = true;
                    }

                    if (lost)
                    {
                        this.StopLoopingAttackEffect(target);
                        this.m_targets[i] = null;
                        this.m_originalTarget = null;

                        if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                        {
                            if (((LogicCharacter) this.m_parent).GetCharacterData().IsUnderground())
                            {
                                this.m_hideTime[i] = this.m_parent.Rand(0) % globals.GetMinerHideTimeRandom() + globals.GetMinerHideTime();
                            }
                            else if (this.GetIsIncreasingDamage())
                            {
                                this.m_hideTime[i] = globals.GetInfernoDragonBeamCooldownTime();
                            }

                            if (!this.ShouldTargetFriendlyUnits() && !this.m_parent.IsHero())
                            {
                                this.m_attackDelay[i] = LogicMath.Abs(this.m_parent.Rand(0)) % 800 + 200;
                            }
                        }

                        if (this.m_parent.IsHero() && this.m_parent.IsFlying() && level.GetLiveGlobalManager().GetAirWardenRetargetingDelay() >= 1)
                        {
                            int maxDelay = 0;

                            for (int j = 0; j < this.m_targetGroups.Size(); j++)
                            {
                                LogicCombatComponent combatComponent = this.m_targetGroups[j].GetCombatComponent();

                                if (combatComponent != null && !this.m_targetGroups[j].IsFullyFrozen() && !combatComponent.m_unk497 && combatComponent.m_targets[0] == null)
                                {
                                    maxDelay = LogicMath.Max(combatComponent.m_attackDelay[0], maxDelay);
                                }
                            }

                            if (maxDelay > 0)
                            {
                                this.m_attackDelay[i] = LogicMath.Min(level.GetLiveGlobalManager().GetAirWardenRetargetingDelay(), maxDelay + 64);
                            }
                        }
                    }
                }

                if (this.m_hideTime[i] != 0 || this.m_attackDelay[i] != 0 || blocked)
                {
                    continue;
                }

                if (this.m_targets[i] != null && !(this.ShouldTargetFriendlyUnits() && this.m_master != this.m_targets[i]) && !this.m_attackerData.IsMeteoriteGolemSmall())
                {
                    continue;
                }

                if (this.m_value1288 != null && this.m_targets[i] != null)
                {
                    LogicHitpointComponent hitpointComponent = this.m_targets[i].GetHitpointComponent();

                    if (hitpointComponent != null && hitpointComponent.GetHitpoints() != hitpointComponent.GetMaxHitpoints() && !this.m_targets[i].IsInvisible())
                    {
                        return;
                    }
                }

                if ((globals.RestartAttackTimerOnAreaDamageTurrets() || this.GetDamageRadius() == 0 || this.IsMovingObject()) &&
                    (this.m_targets[i] == null || level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("DisableHealerRetargetingFix")))
                {
                    this.m_hitTime[i] = 0;

                    if (this.m_burstTime[i] != 0)
                    {
                        this.m_attackCooldownOverride[i] = this.GetCooldownSpeed();
                    }

                    this.m_burstTime[i] = 0;
                }

                this.m_originalTarget = null;
                this.SearchTarget(i, prevTarget, retarget);

                bool movingTarget = this.m_targets[i] != null && this.m_targets[i].GetMovementComponent() != null;
                bool reusablePath = this.m_targets[i] != null && movementComponent != null && movementComponent.IsCurrentPathReusable();

                if (reusablePath && this.GetAttackRange(level.GetLayoutIndex(), false) == this.m_attackerData.GetAttackRange(false) &&
                    level.GetLiveGlobalManager().SkipRetargetingIfOldTargetIsValid() && this.m_targets[i] == oldTarget && this.IsTargetValid(this.m_targets[i]) &&
                    !movingTarget && this.IsMovingObject())
                {
                    this.m_forgetTargetTime[i] = globals.GetForgetTargetTime();
                }
                else if (this.m_targets[i] != null)
                {
                    if (this.IsTargetValid(this.m_targets[i]))
                    {
                        if (movementComponent != null)
                        {
                            movementComponent.NewTargetFound();
                        }

                        this.m_totalTargets += 1;
                    }
                    else
                    {
                        this.StopLoopingAttackEffect(this.m_targets[i]);
                        this.m_targets[i] = null;
                    }
                }

                if (this.m_targets[i] == null && movementComponent != null)
                {
                    movementComponent.NoTargetFound();
                }

                if (this.m_targets[i] == null)
                {
                    this.m_hitTime[i] = 0;

                    if (this.m_burstTime[i] != 0)
                    {
                        this.m_attackCooldownOverride[i] = this.GetCooldownSpeed();
                    }

                    this.m_burstTime[i] = 0;
                }

                this.m_attackDelay[i] = 500;
            }
        }

        public bool GetUnk596()
        {
            return this.m_unk596;
        }
        
        public LogicGameObject SelectWall()
        {
            if (this.m_parent.GetHitpointComponent().GetTeam() == 1)
            {
                return null;
            }

            LogicArrayList<LogicGameObject> gameObjects = this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
            LogicGameObject closestWall = this.GetBestWallToBreak(gameObjects);

            if (closestWall != null)
            {
                return closestWall;
            }

            int minDistance = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicGameObject gameObject = gameObjects[i];

                if (gameObject.IsWall() && gameObject.IsAlive())
                {
                    this.m_rangePosition.m_x = gameObject.GetMidX() - this.m_parent.GetMidX();
                    this.m_rangePosition.m_y = gameObject.GetMidY() - this.m_parent.GetMidY();

                    int lengthSquared = this.m_rangePosition.GetLengthSquared();

                    if ((lengthSquared < minDistance || closestWall == null) && ((LogicBuilding) gameObject).IsConnectedWall())
                    {
                        minDistance = lengthSquared;
                        closestWall = gameObject;
                    }
                }
            }

            return closestWall;
        }

        public bool CanAttackHeightCheck(LogicGameObject gameObject)
        {
            bool flying = gameObject.IsFlying();

            if (this.CanTrackMultipleTargets())
            {
                return true;
            }

            int layout = this.m_parent.GetLevel().GetLayoutIndex();

            if (flying && !this.GetTrackAirTargets(layout, false))
            {
                return false;
            }

            return flying || this.GetTrackGroundTargets(layout, false);
        }

        public bool IsAlerted()
        {
            return this.m_alertTime > 0;
        }

        public void StartAllianceAlert(LogicGameObject gameObject, LogicGameObject target)
        {
            if (this.GetPreferredTarget() == null || ((LogicCharacter) this.m_parent).GetCharacterData().GetForceRetaliation() ||
                this.m_attackerData.GetPreferredTargetNoTargeting())
            {
                if ((this.m_parent == target || this.m_alertTime <= 0) && (!LogicDataTables.GetGlobals().IgnoreAllianceAlertForNonValidTargets() ||
                                                                           this.IsTargetValid(gameObject) && this.CanAttackHeightCheck(gameObject)))
                {
                    for (int i = 0; i < this.m_targetCount; i++)
                    {
                        if (this.m_targets[i] != null && this.m_targets[i].GetGameObjectType() == LogicGameObjectType.CHARACTER)
                        {
                            return;
                        }
                    }

                    this.m_alertTime = 1000;
                    this.m_alerted = true;
                }
            }
        }

        public void ObstacleToDestroy(LogicGameObject obstacle)
        {
            if (this.m_parent.GetMovementComponent().GetPreferredMovementTarget() != null)
            {
                this.SelectTarget(obstacle, 0);
            }
            else if (this.m_targets[0] == null || !this.IsInRange(this.m_targets[0], 100))
            {
                if (this.IsTargetValid(obstacle))
                {
                    if (LogicDataTables.GetGlobals().RememberOriginalTarget() && this.m_originalTarget == null)
                    {
                        this.m_originalTarget = this.m_targets[0];
                    }

                    this.m_targets[0] = obstacle;

                    if (obstacle.GetGameObjectType() == LogicGameObjectType.BUILDING)
                    {
                        ((LogicBuilding) obstacle).AttachAttacker();
                    }
                }
                else
                {
                    this.m_attackDelay[0] = 2500;
                    this.m_targets[0] = null;
                }
            }
        }

        public LogicGameObject GetBestWallToBreak(LogicArrayList<LogicGameObject> gameObjects)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            if (globals.GetWallBreakerSmartCountLimit() == 0 || this.m_totalTargets >= globals.GetWallBreakerSmartRetargetLimit())
            {
                return null;
            }

            LogicArrayList<LogicGameObject> characters = this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

            int wallBreakerCount = 0;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCombatComponent combatComponent = characters[i].GetCombatComponent();

                if (combatComponent != null && combatComponent.IsWallBreaker() && characters[i].IsAlive())
                {
                    wallBreakerCount += 1;
                }
            }

            if (wallBreakerCount > globals.GetWallBreakerSmartCountLimit())
            {
                return null;
            }

            int smartRadius = globals.GetWallBreakerSmartRadius();

            LogicArrayList<int> distances = new LogicArrayList<int>(50);
            LogicArrayList<int> indices = new LogicArrayList<int>(50);

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicGameObject gameObject = gameObjects[i];

                if (gameObject.IsWall() || gameObject.IsHidden() || !gameObject.IsAlive())
                {
                    continue;
                }

                this.m_rangePosition.m_x = gameObject.GetMidX() - this.m_parent.GetMidX();
                this.m_rangePosition.m_y = gameObject.GetMidY() - this.m_parent.GetMidY();

                int distance = this.m_rangePosition.GetLengthSquared();

                if (distance > smartRadius * smartRadius || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
                {
                    continue;
                }

                if (distances.Size() >= 50)
                {
                    distances.Remove(49);
                    indices.Remove(49);
                }

                int insertIdx = 0;

                while (insertIdx < distances.Size() && distances[insertIdx] <= distance)
                {
                    insertIdx += 1;
                }

                distances.Add(insertIdx, distance);
                indices.Add(insertIdx, i);
            }

            LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

            for (int i = 0; i < indices.Size(); i++)
            {
                movementComponent.MoveTo(gameObjects[indices[i]], false);

                LogicGameObject obstacle = movementComponent.GetMovementSystem().GetBlockingObstacle();

                if (obstacle != null && obstacle.IsWall())
                {
                    return obstacle;
                }
            }

            return null;
        }

        public override void SubTick()
        {
            if (!this.m_value685)
            {
                return;
            }

            if (this.m_waitIdleTime >= 1)
            {
                this.m_waitIdleTime -= 16;
                return;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();
            bool reflectsDamage = this.m_attackerData.GetReflectsDamage();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(23))
            {
                reflectsDamage = specialAbilityComponent.GetReflectsDamage();
            }

            if (reflectsDamage)
            {
                this.m_hitTime[0] += (int) ((long) (this.m_value1024 + 100) * this.m_parent.ScaleValueWithFreeze(16) * (this.m_attackSpeedBoost + 100) / 10000);
                return;
            }

            if (this.m_attackerData.GetTargetGroups() || this.m_unk596 || this.GetFightWithGroups())
            {
                LogicVector2 previousPosition = new LogicVector2(this.m_unk604.m_x, this.m_unk604.m_y);

                this.UpdateGroupTarget();

                if (this.m_targetGroups.Size() < 1)
                {
                    return;
                }

                int targetGroupsRadius = this.m_unk596 || this.GetFightWithGroups() ? this.m_targetGroupsRadius : this.m_attackerData.GetTargetGroupsRadius();

                if (!this.IsMovingObject())
                {
                    LogicVector2 step = new LogicVector2(this.m_unk604.m_x - previousPosition.m_x, this.m_unk604.m_y - previousPosition.m_y);
                    int length = step.Normalize(30);

                    if (length <= 2 * targetGroupsRadius && length >= 31)
                    {
                        this.m_unk604.Set(previousPosition.m_x + step.m_x, previousPosition.m_y + step.m_y);
                    }
                }

                LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

                if (this.m_unk596 && movementComponent != null && !movementComponent.IsInNotPassablePosition())
                {
                    LogicVector2 pathEndPosition = movementComponent.GetMovementSystem().GetPathEndPosition();
                    LogicVector2 position = new LogicVector2(pathEndPosition.m_x << 8, pathEndPosition.m_y << 8);

                    if (position.GetDistanceSquaredTo(this.m_unk604.m_x, this.m_unk604.m_y) > 0x10000 &&
                        this.m_parent.GetTileMap().GetNearestPassablePosition(this.m_unk604.m_x, this.m_unk604.m_y, this.m_unk604, 512))
                    {
                        movementComponent.MoveTo(this.m_unk604.m_x, this.m_unk604.m_y, false);
                    }
                }
            }
            else if (this.HasFixedTargeting())
            {
                LogicBuilding building = (LogicBuilding) this.m_parent;
                int turnSpeed = building.GetTurnSpeed();

                if (turnSpeed >= 1 && this.m_readyForAttack)
                {
                    building.SetDirection((1000 * building.GetDirection() + 16 * turnSpeed) % 360000);
                }
            }
        }

        public override void Tick()
        {
            this.UpdateChainedAttack(64);

            if (this.m_value1316 >= 1)
            {
                this.m_value1316 -= 1;
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicBattleLog battleLog = this.m_parent.GetLevel().GetBattleLog();
            LogicHitpointComponent hitpointComponent = this.m_parent.GetHitpointComponent();

            if (!this.m_value685)
            {
                bool activated = true;

                if (battleLog.GetDestructionPercentage() <= globals.GetHiddenBuildingAppearDestructionPercentage())
                {
                    if (this.m_attackerData.GetActivateCombatOnDamageTaken() >= 1)
                    {
                        if (hitpointComponent != null)
                        {
                            activated = hitpointComponent.GetValue252() >= this.m_attackerData.GetActivateCombatOnDamageTaken();
                        }
                    }
                    else if (this.m_attackerData.GetActivateAfterSeconds() >= 1 && hitpointComponent != null && hitpointComponent.GetTeam() == 1)
                    {
                        activated = this.m_value1328 >= 15 * this.m_attackerData.GetActivateAfterSeconds();

                        if (battleLog.HasDeployedUnitsOrSpells())
                        {
                            this.m_value1328 += 1;
                        }
                    }
                }

                if (!activated || this.m_parent.GetLevel().GetValue1216() && this.m_parent == this.m_parent.GetLevel().GetGameObjectManager().GetTownHall() ||
                    this.m_parent.GetDefenceUnitProduction() != null)
                {
                    return;
                }

                this.m_value685 = true;
                this.m_waitIdleTime = this.m_attackerData.GetCombatActivationDelay();
                this.RefreshCharacterTargets();
                this.m_parent.GetListener()?.PlayEffect(this.m_attackerData.GetCombatActivationEffect());
            }

            if (this.m_waitIdleTime > 0)
            {
                return;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();
            bool reflectsDamage = this.m_attackerData.GetReflectsDamage();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(23))
            {
                reflectsDamage = specialAbilityComponent.GetReflectsDamage();
            }

            if (reflectsDamage)
            {
                return;
            }

            int layout = this.m_parent.GetLevel().GetLayoutIndex();
            bool altAttackMode = this.m_useAltAttackMode[layout];

            this.m_targetCount = this.m_attackerData.GetNumMultiTargets(altAttackMode);

            if (!this.m_parent.IsAlive() || this.m_parent.IsHidden() || this.m_attackerData.GetAmmoCount() >= 1 && this.m_ammo == 0 || this.m_parent.IsFullyFrozen())
            {
                for (int i = 0; i < this.m_targetCount; i++)
                {
                    this.m_targets[i] = null;
                    this.m_hitTime[i] = 0;
                    this.m_burstTime[i] = 0;
                    this.m_damage2Time[i] = 0;

                    if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        if (((LogicCharacter) this.m_parent).GetCharacterData().IsUnderground())
                        {
                            this.m_hideTime[i] = globals.GetMinerHideTime() + this.m_parent.Rand(0) % globals.GetMinerHideTimeRandom();
                        }
                        else if (this.GetIsIncreasingDamage())
                        {
                            this.m_hideTime[i] = globals.GetInfernoDragonBeamCooldownTime();
                        }
                    }
                }

                this.m_originalTarget = null;
                this.m_prepareSpeed = this.m_attackerData.GetPrepareSpeed();
                this.m_targetGroups.Clear();
                this.m_unk604.Set(0, 0);
                this.m_targetGroupPosition.Set(0, 0);
                this.m_targetGroup = null;

                // 0x100B44658 clears all slots on freeze, hiding, death or exhaustion.
                if (this.m_value200 != null && this.m_value200.GetLooping())
                {
                    this.StopAttackEffect();
                }

                this.BoostTick();
                return;
            }

            int tickLength = this.GetTickLength();

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING && this.m_attackerData.GetWakeUpSpace() >= 1)
            {
                int wakeUpSpace = this.m_attackerData.GetWakeUpSpace();
                int previousHousingSpace = this.m_deployedHousingSpace;

                this.m_deployedHousingSpace = battleLog.GetDeployedHousingSpace();

                if (globals.GetAllianceUnitHousingCostMultiplierForTotal() < 100 && battleLog.GetCastedAllianceUnits().Size() >= 1)
                {
                    this.m_deployedHousingSpace += 1;
                }

                if (this.m_deployedHousingSpace < wakeUpSpace)
                {
                    return;
                }

                if (previousHousingSpace < wakeUpSpace)
                {
                    this.GetParentListener()?.RefreshState();
                }

                int previousWakeUpTime = this.m_wakeUpTime;

                this.m_wakeUpTime = LogicMath.Max(previousWakeUpTime - tickLength, 0);

                if (previousWakeUpTime > tickLength)
                {
                    return;
                }
            }

            this.RefreshTarget(false);

            int scaledTickLength = this.GetScaledAttackTickLength();

            if ((this.m_readyForAttack || this.m_attackCooldownOverride[0] >= 1) && this.m_waitIdleTime <= 0)
            {
                this.m_damageTime += tickLength;
            }

            this.m_alertTime = LogicMath.Max(this.m_alertTime - tickLength, 0);
            this.m_value836 = LogicMath.Max(this.m_value836 - tickLength, 0);

            bool hasTarget = false;

            for (int i = 0; i < this.m_targetCount; i++)
            {
                this.m_forgetTargetTime[i] = LogicMath.Max(this.m_forgetTargetTime[i] - tickLength, 0);
                this.m_attackDelay[i] = LogicMath.Max(this.m_attackDelay[i] - tickLength, 0);
                this.m_attackCooldownOverride[i] = LogicMath.Max(this.m_attackCooldownOverride[i] - scaledTickLength, 0);
                this.m_damage2Time[i] = LogicMath.Max(this.m_damage2Time[i] - scaledTickLength, 0);

                if (this.m_targets[i] != null)
                {
                    hasTarget = true;
                }
            }

            if (this.m_targetGroups.Size() >= 1)
            {
                for (int i = 0; i < this.m_targetGroups.Size(); i++)
                {
                    LogicGameObject gameObject = this.m_targetGroups[i];

                    if (gameObject.IsAlive() && !gameObject.IsHidden() &&
                        (this.ShouldTargetFriendlyUnits() || this.GetFightWithGroups() || !gameObject.IsInvisible()) &&
                        (this.IsMovingObject() || this.IsInRange(gameObject, 100)) &&
                        (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER || !((LogicCharacter) gameObject).GetRecalled() ||
                         ((LogicCharacter) gameObject).GetValue394()))
                    {
                        continue;
                    }

                    this.m_targetGroups.Remove(i--);

                    if (this.m_targetGroup == gameObject)
                    {
                        this.m_targetGroup = null;
                    }
                }

                if (this.m_targetGroups.Size() == 0 && this.GetFightWithGroups() && this.m_targets[0] != null && this.m_targets[0].IsWall())
                {
                    this.ForceNewTarget(-1, false);
                }
            }

            bool targetGroups = this.m_attackerData.GetTargetGroups();

            if (targetGroups ? this.m_targetGroups.Size() > 0 || this.m_burstTime[0] > 0 : hasTarget)
            {
                this.m_prepareSpeed = LogicMath.Max(this.m_prepareSpeed - tickLength, 0);
            }
            else
            {
                this.m_prepareSpeed = LogicMath.Min(this.m_prepareSpeed + tickLength, this.m_attackerData.GetPrepareSpeed());
            }

            bool wasReadyForAttack = this.m_readyForAttack;

            this.m_readyForAttack = false;

            if (this.m_attackerData.GetAmmoCount() >= 1 && this.m_ammoReloadingTime >= 1)
            {
                this.m_ammoReloadingTime -= 1;
            }

            // With fewer targets than beams the free beams go to the targets again, in turn.
            int[] hitCounts = new int[10];
            bool multiHitsTarget = this.CanTrackMultipleTargets() && this.m_attackerData.GetMultiHitsTarget();

            if (multiHitsTarget)
            {
                int remainingHits = this.m_attackerData.GetNumMultiTargets(false);
                bool hitAdded = true;

                while (remainingHits >= 1 && hitAdded)
                {
                    hitAdded = false;

                    for (int i = 0; i < this.m_targetCount; i++)
                    {
                        LogicGameObject target = this.m_targets[i];

                        if (remainingHits >= 1 && (target != null && this.CanHitTarget(target) || this.m_attackerData.GetCustomTargetHitBuildingInRange()) &&
                            this.IsTargetValid(target))
                        {
                            hitCounts[i] += 1;
                            remainingHits -= 1;
                            hitAdded = true;
                        }
                    }
                }
            }

            bool attackPending = false;
            bool newTarget = false;
            bool multiHitDone = false;

            for (int i = 0; i < this.m_targetCount; i++)
            {
                if (this.m_hideTime[i] >= 1)
                {
                    this.m_hideTime[i] = LogicMath.Max(this.m_hideTime[i] - tickLength, 0);
                }

                bool attacksAround = this.m_attackerData.IsSelfAsAoeCenter() && this.m_attackerData.CanAttackWhileMoving();
                bool attackBlocked = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(48);

                if (attackBlocked || this.m_targets[i] == null && !attacksAround)
                {
                    if (targetGroups && (this.m_targetGroups.Size() > 0 || this.m_burstTime[0] > 0 || this.m_hitTime[i] >= this.GetFiringSpeed()))
                    {
                        this.m_forgetTargetTime[i] = globals.GetForgetTargetTime();
                        this.m_readyForAttack = true;

                        if (this.m_prepareSpeed != 0 || this.m_attackCooldownOverride[i] != 0)
                        {
                            attackPending = true;
                        }
                        else
                        {
                            this.m_hitTime[i] += scaledTickLength;

                            if (this.m_hitTime[i] < this.GetFiringSpeed())
                            {
                                attackPending = true;
                            }
                            else
                            {
                                int burstCount = altAttackMode ? this.m_attackerData.GetAltBurstCount() : this.GetBurstCount();
                                int burstDelay = altAttackMode ? this.m_attackerData.GetAltBurstDelay() : this.GetBurstDelay();
                                bool attackFinished = true;

                                if (burstCount < 1 || burstDelay < 1)
                                {
                                    this.Hit(i, newTarget);
                                }
                                else
                                {
                                    this.m_hitTime[i] = this.GetFiringSpeed();

                                    int previousHits = (burstDelay - 1 + this.m_burstTime[i]) / burstDelay;

                                    this.m_burstTime[i] += scaledTickLength;

                                    int hits = (burstDelay - 1 + this.m_burstTime[i]) / burstDelay;

                                    if (hits > previousHits)
                                    {
                                        this.Hit(i, newTarget);
                                    }

                                    attackFinished = hits > previousHits && hits >= burstCount;
                                }

                                if (attackFinished)
                                {
                                    this.m_attackCooldownOverride[i] = this.GetCooldownSpeed();
                                    this.m_hitTime[i] = LogicMath.Min(this.m_hitTime[i] - this.GetFiringSpeed(), this.GetFiringSpeed());
                                    this.m_burstTime[i] = 0;
                                    this.m_targetGroups.Clear();
                                    this.m_unk604.Set(-1, -1);
                                    this.m_targetGroupPosition.Set(-1, -1);
                                    this.m_targetGroup = null;
                                }
                            }
                        }
                    }
                    else
                    {
                        this.m_hitTime[i] = 0;

                        if (this.m_burstTime[i] != 0)
                        {
                            this.m_attackCooldownOverride[i] = this.GetCooldownSpeed();
                        }

                        this.m_burstTime[i] = 0;

                        if (targetGroups)
                        {
                            this.m_unk604.Set(-1, -1);
                            this.m_targetGroupPosition.Set(-1, -1);
                        }
                    }
                }
                else
                {
                    bool canHitTarget = attacksAround || this.CanHitTarget(this.m_targets[i]) || this.m_attackerData.GetCustomTargetHitBuildingInRange();

                    if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        LogicCharacter character = (LogicCharacter) this.m_parent;

                        if (character.GetRecalled() && !character.GetValue394())
                        {
                            canHitTarget = false;
                        }
                    }

                    if (canHitTarget && !wasReadyForAttack)
                    {
                        this.m_hitTime[i] = this.m_attackerData.GetNewTargetAttackDelay();
                        newTarget = true;
                    }

                    if (!canHitTarget && this.m_hitTime[i] < 1)
                    {
                        this.m_hitTime[i] = 0;

                        if (this.m_burstTime[i] != 0)
                        {
                            this.m_attackCooldownOverride[i] = this.GetCooldownSpeed();
                        }

                        this.m_burstTime[i] = 0;

                        if (this.GetIsIncreasingDamage() && wasReadyForAttack)
                        {
                            this.m_damageTime = 0;

                            specialAbilityComponent?.TargetingTimerReset();

                            if (this.m_unk502)
                            {
                                this.m_damageLevelEffect = 0;
                            }
                        }
                    }
                    else
                    {
                        this.m_forgetTargetTime[i] = globals.GetForgetTargetTime();
                        this.m_readyForAttack = true;

                        if (this.m_prepareSpeed != 0 || this.m_attackCooldownOverride[i] != 0)
                        {
                            attackPending = true;
                        }
                        else
                        {
                            this.m_hitTime[i] += scaledTickLength;

                            if (this.m_hitTime[i] < this.GetFiringSpeed())
                            {
                                attackPending = true;
                            }
                            else
                            {
                                int burstCount = altAttackMode ? this.m_attackerData.GetAltBurstCount() : this.GetBurstCount();
                                int burstDelay = altAttackMode ? this.m_attackerData.GetAltBurstDelay() : this.GetBurstDelay();
                                bool attackFinished = true;

                                if (burstCount < 1 || burstDelay < 1)
                                {
                                    if (multiHitsTarget)
                                    {
                                        for (int j = 0; j < hitCounts[i]; j++)
                                        {
                                            this.Hit(i, newTarget);
                                            multiHitDone = true;
                                        }
                                    }
                                    else
                                    {
                                        this.Hit(i, newTarget);
                                    }
                                }
                                else
                                {
                                    this.m_hitTime[i] = this.GetFiringSpeed();

                                    int previousHits = (burstDelay - 1 + this.m_burstTime[i]) / burstDelay % (burstCount + 1);

                                    this.m_burstTime[i] += scaledTickLength;

                                    int hits = (burstDelay - 1 + this.m_burstTime[i]) / burstDelay % (burstCount + 1);

                                    if (hits > previousHits)
                                    {
                                        this.Hit(i, newTarget);
                                    }

                                    attackFinished = hits > previousHits && hits == burstCount;
                                }

                                if (attackFinished)
                                {
                                    this.m_attackCooldownOverride[i] = this.GetCooldownSpeed();
                                    this.m_burstTime[i] = 0;
                                    this.m_hitTime[i] = canHitTarget ? LogicMath.Min(this.m_hitTime[i] - this.GetFiringSpeed(), this.GetFiringSpeed()) : 0;
                                }
                            }
                        }
                    }
                }

                if (this.m_damage2Time[i] == 0 && this.m_damage2X[i] >= 0)
                {
                    int damage2 = this.m_attackerData.GetDamage2();
                    int damage2Min = this.m_attackerData.GetDamage2Min();
                    int damage2Radius = this.m_attackerData.GetDamage2Radius();

                    if (damage2Radius >= 1)
                    {
                        int targetType = this.GetTrackAirTargets(layout, false) ? this.GetTrackGroundTargets(layout, false) ? 2 : 0 : 1;
                        int immunityMask = damage2 < 0 ? 60 : 0;

                        if (damage2Min >= 1 && damage2Min != damage2)
                        {
                            this.m_parent.GetLevel().AreaDamageFalloff(this.m_parent.GetGlobalID(), this.m_damage2X[i], this.m_damage2Y[i], damage2Radius, damage2, damage2Min,
                                                                       this.m_attackerData.GetDamage2FalloffStart(), this.m_attackerData.GetDamage2FalloffEnd(),
                                                                       this.GetDamageMultiplierTarget(), this.GetDamageMultiplierPercent(), null, hitpointComponent.GetTeam(), null,
                                                                       targetType, immunityMask, this.m_attackerData.GetPushback(), this.m_attackerData.GetPushbackTime(),
                                                                       this.m_attackerData.GetPushbackHousingLimit(), false, this.m_attackerData.GetHeroDamageMultiplier(), 0,
                                                                       this.m_parent, 0, 0, false, 0);
                        }
                        else
                        {
                            this.m_parent.GetLevel().AreaDamage(this.m_parent.GetGlobalID(), this.m_damage2X[i], this.m_damage2Y[i], damage2Radius, damage2,
                                                                this.GetDamageMultiplierTarget(), this.GetDamageMultiplierPercent(), null, hitpointComponent.GetTeam(), null, targetType,
                                                                immunityMask, this.m_attackerData.GetPushback(), this.m_attackerData.GetPushbackTime(),
                                                                this.m_attackerData.GetPushbackHousingLimit(), false, this.m_attackerData.GetHeroDamageMultiplier(), 0,
                                                                this.m_parent, 100, 0, 0, 0, false);
                        }
                    }

                    this.m_damage2X[i] = -1;
                    this.m_damage2Y[i] = -1;
                }
            }

            if (multiHitDone)
            {
                for (int i = 0; i < this.m_targetCount; i++)
                {
                    this.m_attackCooldownOverride[i] = this.GetCooldownSpeed();
                    this.m_burstTime[i] = 0;
                    this.m_hitTime[i] = 0;
                }
            }

            if (!attackPending && this.m_alerted)
            {
                this.m_targets[0] = null;
                this.m_originalTarget = null;
                this.m_attackDelay[0] = 0;
                this.m_alerted = false;
            }

            if (this.m_attackerData.GetSummonTroop() != null && !this.m_attackerData.GetSpawnOnAttack())
            {
                this.m_summonCooldownTime = LogicMath.Max(this.m_summonCooldownTime - scaledTickLength, 0);
                this.m_value456 = LogicMath.Max(this.m_value456 - scaledTickLength, 0);
                this.m_unk497 = this.m_value456 > 0;

                if (this.m_value456 <= 0 && this.m_summonCooldownTime <= 0 && this.m_targets[0] != null &&
                    ((LogicCharacter) this.m_parent).GetSummonTroopCount() < this.m_attackerData.GetSummonLimit())
                {
                    SpawnEventParams spawnEventParams = new SpawnEventParams(null, 0, 0);
                    spawnEventParams.SetPosition(this.m_parent.GetMidX(), this.m_parent.GetMidY());

                    this.m_parent.SpawnEvent(spawnEventParams);

                    this.m_unk497 = true;
                    this.m_value456 = this.m_attackerData.GetSummonTime();
                    this.m_summonCooldownTime = this.m_attackerData.GetSummonCooldown();
                    this.m_targets[0] = null;
                    this.m_originalTarget = null;
                    this.m_attackDelay[0] = this.m_value456;
                }
            }

            if (this.HasFixedTargeting())
            {
                this.m_value460 += scaledTickLength;

                if (this.m_value460 >= this.GetFiringSpeed())
                {
                    int burstCount = this.GetBurstCount();

                    this.m_readyForAttack = true;

                    if (burstCount < 1)
                    {
                        this.Hit(0, false);
                        this.m_value460 = 0;
                    }
                    else
                    {
                        int burstDelay = this.GetBurstDelay();
                        int previousHits = (burstDelay - 1 + this.m_value464) / burstDelay % (burstCount + 1);

                        this.m_value464 += scaledTickLength;

                        int hits = (burstDelay - 1 + this.m_value464) / burstDelay % (burstCount + 1);

                        if (hits > previousHits)
                        {
                            this.Hit(0, false);

                            if (hits == burstCount)
                            {
                                this.m_readyForAttack = false;
                                this.m_value464 = 0;
                                this.m_value460 = 0;
                            }
                        }
                    }

                    LogicBuilding building = (LogicBuilding) this.m_parent;

                    if (building.GetTurnSpeed() == 0)
                    {
                        int direction = building.GetDirection();

                        building.SetDirection(1000 * ((direction + 180) % 360));
                        this.Hit(0, false);

                        if (this.m_hitCount % 6 == 0)
                        {
                            building.SetDirection(1000 * ((direction + 270) % 360));
                        }
                    }
                }
            }

            this.BoostTick();

            if (this.m_undergroundTime >= 1)
            {
                this.m_undergroundTime -= 1;

                if (this.m_parent.GetMovementComponent() != null && this.m_parent.GetMovementComponent().GetMovementSystem().NotMoving())
                {
                    LogicCharacter character = (LogicCharacter) this.m_parent;

                    if ((!character.GetRecalled() || character.GetValue394()) &&
                        character.GetCharacterData().GetSpecialAbilityType() != LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG && character.GetSpawnIdleTime() == 0 &&
                        (specialAbilityComponent == null || !specialAbilityComponent.HasOverrideActive(51)))
                    {
                        this.m_undergroundTime = 0;
                    }
                }

                if (this.m_undergroundTime <= 0)
                {
                    if (this.m_parent.GetData().GetName() == "Battle Drill")
                    {
                        LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetSpellByName("DrillerSurfacing", null), this.m_parent.GetLevel(),
                                                                                               this.m_parent.GetVillageType(), this.m_parent.GetStage());

                        spell.SetInitialPosition(this.m_parent.GetMidX(), this.m_parent.GetMidY());
                        this.m_parent.GetGameObjectManager().AddGameObject(spell, -1);
                    }

                    if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        LogicCharacter character = (LogicCharacter) this.m_parent;
                        LogicGameObject target = this.m_targets[0];

                        if (character.GetCharacterData().GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_STUN_TARGET_ON_SURFACING && target != null &&
                            target.IsAlive() && target.GetCombatComponent() != null && target.GetGameObjectType() == LogicGameObjectType.BUILDING)
                        {
                            target.Stun(character.GetCharacterData().GetSpecialAbilityAttribute(character.GetUpgradeLevel()) / 64);
                        }
                    }
                }
            }
        }

        public void AttackedBy(LogicGameObject gameObject)
        {
            if (this.m_parent.GetHitpointComponent().GetTeam() == 1 || this.m_alertTime > 0 || gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER)
            {
                return;
            }

            LogicArrayList<LogicGameObject> characters = this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
            LogicGlobals globals = LogicDataTables.GetGlobals();

            this.m_rangePosition.Set(this.m_parent.GetMidX(), this.m_parent.GetMidY());

            int alertRadius = globals.GetAllianceAlertRadius() * globals.GetAllianceAlertRadius();
            int attackerRadius = globals.GetCharVersusCharRadiusForAttacker() * globals.GetCharVersusCharRadiusForAttacker();

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicGameObject character = characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || this.m_rangePosition.GetDistanceSquared(character.GetPosition()) >= alertRadius)
                {
                    continue;
                }

                if (globals.AlertOnlyWhenCloseEnough())
                {
                    // The radius around the attacker stays in place for the characters after this one.
                    this.m_rangePosition.Set(gameObject.GetMidX(), gameObject.GetMidY());

                    if (this.m_rangePosition.GetDistanceSquared(character.GetPosition()) >= attackerRadius)
                    {
                        continue;
                    }
                }

                character.GetCombatComponent()?.StartAllianceAlert(gameObject, this.m_parent);
            }
        }

        public int GetDamageLevel()
        {
            int value = 0;

            if (this.m_unk502)
            {
                value = this.m_damageTime;
            }
            else if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                value = this.m_hitCount;
            }

            if (!this.GetIsIncreasingDamage() || this.m_attackerData.GetMultiTargets(this.m_useAltAttackMode[this.m_parent.GetLevel().GetLayoutIndex()]))
            {
                return 0;
            }

            if (value >= this.m_attackerData.GetSwitchTimeLv3())
            {
                return 2;
            }

            return value >= this.m_attackerData.GetSwitchTimeLv2() ? 1 : 0;
        }

        public int GetWakeUpTime()
        {
            return this.m_wakeUpTime;
        }

        public int GetDeployedHousingSpace()
        {
            return this.m_deployedHousingSpace;
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.COMBAT;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            if (this.m_hasAltAttackMode)
            {
                for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                {
                    LogicJSONBoolean attackModeObject = jsonObject.GetJSONBoolean(this.GetLayoutVariableNameAttackMode(i, false));
                    this.m_useAltAttackMode[i] = attackModeObject != null && attackModeObject.IsTrue();

                    LogicJSONBoolean draftAttackModeObject = jsonObject.GetJSONBoolean(this.GetLayoutVariableNameAttackMode(i, true));
                    this.m_draftUseAltAttackMode[i] = draftAttackModeObject != null && draftAttackModeObject.IsTrue();
                }
            }

            if (this.m_attackerData.GetAmmoCount() > 0)
            {
                LogicJSONNumber ammoObject = jsonObject.GetJSONNumber("ammo");
                this.m_ammo = ammoObject != null ? ammoObject.GetIntValue() : 0;
            }

            if (this.m_attackerData.GetTargetingConeAngle() > 0)
            {
                for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                {
                    LogicJSONNumber aimAngleObject = jsonObject.GetJSONNumber(this.GetLayoutVariableNameAimAngle(i, false));
                    this.m_aimAngle[i] = aimAngleObject != null ? aimAngleObject.GetIntValue() : 0;

                    LogicJSONNumber draftAimAngleObject = jsonObject.GetJSONNumber(this.GetLayoutVariableNameAimAngle(i, true));
                    this.m_draftAimAngle[i] = draftAimAngleObject != null ? draftAimAngleObject.GetIntValue() : 0;
                }
            }
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            if (this.m_hasAltAttackMode)
            {
                for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                {
                    LogicJSONBoolean attackModeObject = jsonObject.GetJSONBoolean(this.GetLayoutVariableNameAttackMode(i, false));
                    this.m_useAltAttackMode[i] = attackModeObject != null ? attackModeObject.IsTrue() : i > 0 && this.m_useAltAttackMode[0];
                }
            }

            if (this.m_attackerData.GetAmmoCount() > 0)
            {
                this.m_ammo = loadState ? LogicJSONHelper.GetInt(jsonObject, "ammo", 0) : this.m_attackerData.GetAmmoCount();
            }

            if (this.m_attackerData.GetTargetingConeAngle() > 0)
            {
                for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                {
                    LogicJSONNumber aimAngleObject = jsonObject.GetJSONNumber(this.GetLayoutVariableNameAimAngle(i, false));
                    this.m_aimAngle[i] = aimAngleObject != null ? aimAngleObject.GetIntValue() : i > 0 ? this.m_aimAngle[0] : 0;
                }
            }
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            LogicLevel level = this.m_parent.GetLevel();

            if (this.m_hasAltAttackMode)
            {
                for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                {
                    if (level.IsLayoutLocked(i))
                    {
                        continue;
                    }

                    jsonObject.Put(this.GetLayoutVariableNameAttackMode(i, false), new LogicJSONBoolean(this.m_useAltAttackMode[i]));
                    jsonObject.Put(this.GetLayoutVariableNameAttackMode(i, true), new LogicJSONBoolean(this.m_draftUseAltAttackMode[i]));
                }
            }

            if (this.m_ammo > 0)
            {
                jsonObject.Put("ammo", new LogicJSONNumber(this.m_ammo));
            }

            if (this.m_attackerData.GetTargetingConeAngle() > 0)
            {
                for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                {
                    if (level.IsLayoutLocked(i))
                    {
                        continue;
                    }

                    jsonObject.Put(this.GetLayoutVariableNameAimAngle(i, false), new LogicJSONNumber(this.m_aimAngle[i]));
                    jsonObject.Put(this.GetLayoutVariableNameAimAngle(i, true), new LogicJSONNumber(this.m_draftAimAngle[i]));
                }
            }
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            if (this.m_hasAltAttackMode)
            {
                jsonObject.Put(this.GetLayoutVariableNameAttackMode(0, false), new LogicJSONBoolean(this.m_useAltAttackMode[layoutId]));
            }

            if (saveState && this.m_ammo >= 1)
            {
                jsonObject.Put("ammo", new LogicJSONNumber(this.m_ammo));
            }

            if (this.m_attackerData.GetTargetingConeAngle() > 0)
            {
                jsonObject.Put(this.GetLayoutVariableNameAimAngle(0, false), new LogicJSONNumber(this.m_aimAngle[layoutId]));
            }
        }

        public string GetLayoutVariableNameAttackMode(int idx, bool draftMode)
        {
            switch (idx)
            {
                case 0: return draftMode ? "attack_mode_draft" : "attack_mode";
                case 1: return draftMode ? "attack_mode_draft_war" : "attack_mode_war";
                case 2: return draftMode ? "attack_mode_d2" : "attack_mode2";
                case 3: return draftMode ? "attack_mode_d3" : "attack_mode3";
                case 4: return draftMode ? "attack_mode_d4" : "attack_mode4";
                case 5: return draftMode ? "attack_mode_d5" : "attack_mode5";
                case 6: return draftMode ? "attack_mode_dchal" : "attack_mode_chal";
                case 7: return draftMode ? "attack_mode_draft_arrw" : "attack_mode_arrw";
                case 8: return draftMode ? "attack_mode_d8" : "attack_mode8";
                case 9: return draftMode ? "attack_mode_d9" : "attack_mode9";
                case 10: return draftMode ? "attack_mode_d10" : "attack_mode10";
                case 11: return draftMode ? "attack_mode_d11" : "attack_mode11";
                case 12: return draftMode ? "attack_mode_leg_d" : "attack_mode_leg";
                default:
                    Debugger.Error("Layout index out of bounds");
                    return draftMode ? "attack_mode_draft" : "attack_mode";
            }
        }

        public string GetLayoutVariableNameAimAngle(int idx, bool draftMode)
        {
            switch (idx)
            {
                case 0: return draftMode ? "aim_angle_draft" : "aim_angle";
                case 1: return draftMode ? "aim_angle_draft_war" : "aim_angle_war";
                case 2: return draftMode ? "aim_angle_d2" : "aim_angle2";
                case 3: return draftMode ? "aim_angle_d3" : "aim_angle3";
                case 4: return draftMode ? "aim_angle_d4" : "aim_angle4";
                case 5: return draftMode ? "aim_angle_d5" : "aim_angle5";
                case 6: return draftMode ? "aim_angle_dchal" : "aim_angle5_chal";
                case 7: return draftMode ? "aim_angle_draft_arrw" : "aim_angle_arrw";
                case 8: return draftMode ? "aim_angle_d8" : "aim_angle8";
                case 9: return draftMode ? "aim_angle_d9" : "aim_angle9";
                case 10: return draftMode ? "aim_angle_d10" : "aim_angle10";
                case 11: return draftMode ? "aim_angle_d11" : "aim_angle11";
                case 12: return draftMode ? "aim_angle_leg_d" : "aim_angle_leg";
                default:
                    Debugger.Error("Layout index out of bounds");
                    return draftMode ? "aim_angle_draft" : "aim_angle";
            }
        }

        public static bool IsPreferredTarget(LogicData target, LogicGameObject gameObject)
        {
            if (target == null || gameObject == null)
            {
                return false;
            }

            LogicGameObjectData data = gameObject.GetData();

            if (target.GetDataType() != LogicDataType.BUILDING_CLASS || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                if (target.GetDataType() == data.GetDataType() && gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
                    ((LogicCharacter) gameObject).GetCharacterData().IsSecondaryTroop() && ((LogicCharacter) gameObject).GetSummoner() == target)
                {
                    return true;
                }

                return data == target;
            }

            LogicBuildingData buildingData = (LogicBuildingData) data;

            if (((LogicBuildingClassData) target).IsAnyBuilding() && !gameObject.IsWall())
            {
                return true;
            }

            if (buildingData.GetBuildingClass().IsA(target))
            {
                return true;
            }

            if (buildingData.GetSecondaryTargetingClass() != null && buildingData.GetSecondaryTargetingClass().IsA(target))
            {
                return true;
            }

            if (buildingData.GetActivatedCombatAddBuildingClass() != null && buildingData.GetActivatedCombatAddBuildingClass().IsA(target))
            {
                LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                return combatComponent != null && combatComponent.m_value685;
            }

            return false;
        }

        internal int GetValue1272()
        {
            return this.m_value1272;
        }

        internal void SetValue1272(int value)
        {
            this.m_value1272 = value;
        }

        public LogicGameObject GetMaster()
        {
            return this.m_master;
        }

        /// <summary>The building whose LogicDefenceUnitProductionComponent created this unit.</summary>
        public LogicGameObject GetValue1288()
        {
            return this.m_value1288;
        }

        public void SetValue1288(LogicGameObject gameObject)
        {
            this.m_value1288 = gameObject;
        }

        public int Noise(int value)
        {
            return this.m_parent.Rand(value);
        }

        public bool GetIsIncreasingDamage()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(20))
            {
                return specialAbilityComponent.GetIncreasingDamage();
            }

            return this.m_attackerData.IsIncreasingDamage();
        }

        public int GetTickLength()
        {
            return this.m_parent.ScaleValueWithFreeze(64);
        }

        public int GetScaledAttackTickLength()
        {
            return (this.m_value1024 + 100) * this.m_parent.ScaleValueWithFreeze(64) * (this.m_attackSpeedBoost + this.m_value1164 + 100) / 10000;
        }

        public bool ShouldTargetFriendlyUnits()
        {
            return this.GetDamage(0) <= 0 && this.m_attackerData.GetShockwavePushStrength() == 0 && this.m_attackerData.GetDamage2() < 1;
        }

        public bool IsMovingObject()
        {
            LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

            return movementComponent != null && movementComponent.GetMovementSystem().GetValue136() > 0;
        }

        public bool IsInRange(LogicGameObject gameObject, int percentage)
        {
            int layout = this.m_parent.GetLevel().GetLayoutIndex();
            int targetingConeAngle = this.m_attackerData.GetTargetingConeAngle();
            int aimAngle = targetingConeAngle != 0 ? this.m_aimAngle[layout] : 0;

            this.GetDistanceSquaredAndAngleTo(gameObject, this.m_rangePosition);

            int distanceSquared = this.m_rangePosition.m_x;
            int angle = this.m_rangePosition.m_y;

            if (this.m_parent.IsFlying() || gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                int minAttackRange = this.GetMinAttackRange();

                if (distanceSquared < minAttackRange * minAttackRange)
                {
                    return false;
                }

                int hitBoxRadius = 256;

                if (!LogicDataTables.GetGlobals().ConstantHitBoxRadiusForFlyingUnits() && this.m_parent.IsFlying())
                {
                    hitBoxRadius = LogicMath.Max(gameObject.GetWidthInTiles() - gameObject.PassableSubtilesAtEdge(), 2) << 8;
                }

                int attackRange = (this.GetAttackRange(layout, false) + hitBoxRadius) * percentage / 100;

                if (distanceSquared > attackRange * attackRange)
                {
                    return false;
                }

                int damageRadius = this.m_attackerData.GetDamageRadius();

                if (this.m_attackerData.IsSelfAsAoeCenter() && attackRange > damageRadius && this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicVector2 position = this.m_parent.GetMovementComponent()?.GetMovementSystem().GetPosition();

                    int x = position != null ? position.m_x : this.m_parent.GetMidX();
                    int y = position != null ? position.m_y : this.m_parent.GetMidY();

                    LogicGamePlayUtil.GetClosestPointInObject(x, y, gameObject, this.m_rangePosition);

                    if (this.m_rangePosition.GetDistanceSquaredTo(x, y) > damageRadius * damageRadius)
                    {
                        return false;
                    }
                }
            }
            else
            {
                int attackRange = this.GetAttackRange(layout, false) * percentage / 100;

                if (distanceSquared > attackRange * attackRange)
                {
                    return false;
                }
            }

            return targetingConeAngle < 1 || LogicMath.GetAngleBetween(angle, LogicMath.NormalizeAngle180(aimAngle)) <= targetingConeAngle / 2;
        }

        public void GetDistanceSquaredAndAngleTo(LogicGameObject gameObject, LogicVector2 distanceSquaredAndAngle)
        {
            LogicVector2 position = this.m_parent.GetMovementComponent()?.GetMovementSystem().GetPosition();

            int x = position != null ? position.m_x : this.m_parent.GetMidX();
            int y = position != null ? position.m_y : this.m_parent.GetMidY();

            int distanceSquared;
            int distanceX;
            int distanceY;

            if (this.m_parent.IsFlying() || gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                distanceSquared = this.m_parent.GetDistanceSquaredTo(gameObject);
                distanceX = gameObject.GetMidX() - x;
                distanceY = gameObject.GetMidY() - y;
            }
            else
            {
                LogicVector2 closestPoint = new LogicVector2();
                LogicGamePlayUtil.GetClosestPointInObject(x, y, gameObject, closestPoint);

                distanceX = closestPoint.m_x - x;
                distanceY = closestPoint.m_y - y;
                distanceSquared = distanceX * distanceX + distanceY * distanceY;
            }

            int angle = this.m_attackerData.GetTargetingConeAngle() >= 1 ? LogicMath.NormalizeAngle180(LogicMath.GetAngle(distanceX, distanceY)) : 0;

            distanceSquaredAndAngle.Set(distanceSquared, angle);
        }

        public int GetDistanceSquaredTo(LogicGameObject gameObject)
        {
            if (this.m_parent.IsFlying() || gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                return this.m_parent.GetDistanceSquaredTo(gameObject);
            }

            int midX = this.m_parent.GetMidX();
            int midY = this.m_parent.GetMidY();

            LogicGamePlayUtil.GetClosestPointInObject(midX, midY, gameObject, this.m_rangePosition);

            return this.m_rangePosition.GetDistanceSquaredTo(midX, midY);
        }

        public int GetMinAttackRange()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(1))
            {
                return specialAbilityComponent.GetMinAttackRange();
            }

            return this.m_attackerData.GetMinAttackRange();
        }

        public bool AttacksTowardsTarget()
        {
            if (!this.m_parent.IsSiegeMachine())
            {
                return false;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(41) || this.m_attackerData.IsPenetratingProjectile();
        }

        public void ForceNewTarget(int maxNoise, bool value706)
        {
            LogicData preferredTarget = this.GetPreferredTarget();

            if (preferredTarget == null || preferredTarget.GetDataType() != LogicDataType.BUILDING_CLASS || !((LogicBuildingClassData) preferredTarget).IsWall())
            {
                this.m_value706 = value706;
                this.m_value716 = maxNoise < 0 ? LogicDataTables.GetGlobals().GetForceNewTargetDefaultMaxNoise() : maxNoise;

                if (!value706)
                {
                    this.m_forceNewTarget[0] = true;
                }
            }
        }

        public bool FindGroups(bool friendly)
        {
            int radius = this.m_unk596 || this.GetFightWithGroups() ? this.m_targetGroupsRadius : this.m_attackerData.GetTargetGroupsRadius();
            int tileSize = LogicMath.Max(2 * radius / 5, 1);
            int tileCount = 25600 / tileSize;

            if (25600 % tileSize > tileSize / 3)
            {
                tileCount += 1;
            }

            this.m_targetGroupWeights.Clear();
            this.m_targetGroupWeights.EnsureCapacity(tileCount * tileCount);

            for (int i = 0; i < tileCount * tileCount; i++)
            {
                this.m_targetGroupWeights.Add(0);
            }

            this.m_targetGroups.Clear();
            this.m_targetGroups.EnsureCapacity(20);

            if (friendly)
            {
                this.m_groupEnemyFilter.PassFriendlyOnly(this.m_parent);
            }
            else
            {
                this.m_groupEnemyFilter.PassEnemyOnly(this.m_parent);
            }

            this.m_targetGroupEnemyList.Clear();
            this.m_parent.GetGameObjectManager().GetGameObjects(this.m_targetGroupEnemyList, this.m_groupEnemyFilter);

            int range = this.m_attackerData.GetTargetGroupsRange();
            int groupSize = 2 * radius / tileSize;
            int maxTileWeight = 0;

            for (int i = 0; i < this.m_targetGroupEnemyList.Size(); i++)
            {
                LogicGameObject gameObject = this.m_targetGroupEnemyList[i];

                if (gameObject == this.m_parent || gameObject.IsHidden() || gameObject.IsInvisible() && !friendly || !gameObject.IsAlive() || !this.CanAttackHeightCheck(gameObject) ||
                    friendly && gameObject.GetCombatComponent() != null && gameObject.GetCombatComponent().ShouldTargetFriendlyUnits())
                {
                    continue;
                }

                int weight = 1;

                if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacter character = (LogicCharacter) gameObject;

                    if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
                    {
                        continue;
                    }

                    weight = this.GetFightWithGroups() ? character.GetCharacterData().GetFriendlyGroupWeight() : character.GetCharacterData().GetEnemyGroupWeight();
                }

                if (!this.IsMovingObject() && !this.IsInRange(gameObject, 100))
                {
                    continue;
                }

                int midX = gameObject.GetMidX();
                int midY = gameObject.GetMidY();

                if (range != 0)
                {
                    int distanceX = this.m_parent.GetMidX() - midX;
                    int distanceY = this.m_parent.GetMidY() - midY;

                    if (distanceX * distanceX + distanceY * distanceY > range * range)
                    {
                        continue;
                    }
                }

                if (midX < 0 || midY < 0 || midX / tileSize >= tileCount || midY / tileSize >= tileCount)
                {
                    continue;
                }

                int tileIdx = midX / tileSize + tileCount * (midY / tileSize);

                this.m_targetGroupWeights[tileIdx] += weight;

                if (this.m_targetGroupWeights[tileIdx] > maxTileWeight)
                {
                    maxTileWeight = this.m_targetGroupWeights[tileIdx];
                }
            }

            if (maxTileWeight == 0)
            {
                return false;
            }

            if (this.m_targetGroupWeightMultiplier.Size() == 0)
            {
                this.m_targetGroupWeightMultiplier.EnsureCapacity(groupSize * groupSize);

                int halfTileSize = tileSize >> 1;
                int halfGroupSize = (groupSize * tileSize) >> 1;

                if (this.IsMovingObject())
                {
                    for (int i = 0; i < groupSize; i++)
                    {
                        int distanceY = halfTileSize - halfGroupSize + tileSize * i;

                        for (int j = 0; j < groupSize; j++)
                        {
                            int distanceX = halfTileSize - halfGroupSize + tileSize * j;
                            int distance = LogicMath.Clamp(radius - LogicMath.Sqrt(distanceX * distanceX + distanceY * distanceY), -halfTileSize, halfTileSize);

                            this.m_targetGroupWeightMultiplier.Add(100 * (distance + halfTileSize) / (2 * halfTileSize));
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < groupSize; i++)
                    {
                        int distanceY = halfTileSize + i * tileSize - halfGroupSize;

                        if (distanceY != 0)
                        {
                            distanceY += distanceY < 0 ? halfTileSize : -halfTileSize;
                        }

                        for (int j = 0; j < groupSize; j++)
                        {
                            int distanceX = halfTileSize + j * tileSize - halfGroupSize;

                            if (distanceX != 0)
                            {
                                distanceX += distanceX < 0 ? halfTileSize : -halfTileSize;
                            }

                            this.m_targetGroupWeightMultiplier.Add(100 * LogicMath.Max(radius - LogicMath.Sqrt(distanceX * distanceX + distanceY * distanceY), 0) / radius);
                        }
                    }
                }
            }

            if (tileCount < groupSize)
            {
                return false;
            }

            int groupX = 0;
            int groupY = 0;
            int minWeight = this.m_attackerData.GetTargetGroupsMinWeight();
            long maxScore = 0;

            for (int i = 0; i <= tileCount - groupSize; i++)
            {
                for (int j = 0; j <= tileCount - groupSize; j++)
                {
                    long weight = 0;
                    long score = 0;

                    for (int k = 0; k < groupSize; k++)
                    {
                        for (int l = 0; l < groupSize; l++)
                        {
                            int tileWeight = this.m_targetGroupWeights[j + l + (i + k) * tileCount];

                            weight += tileWeight;
                            score += this.m_targetGroupWeightMultiplier[l + k * groupSize] * tileWeight;
                        }
                    }

                    if (weight < minWeight)
                    {
                        continue;
                    }

                    if (1000 * score > maxScore)
                    {
                        int distanceX = tileSize * groupSize / -2 - tileSize * j + this.m_parent.GetMidX();
                        int distanceY = tileSize * groupSize / -2 - tileSize * i + this.m_parent.GetMidY();
                        int distance = LogicMath.Sqrt(distanceX * distanceX + distanceY * distanceY);
                        int maxDistance = LogicMath.Sqrt(20000);
                        int distanceFactor = 1000 * (maxDistance - (distance >> 8)) / maxDistance;

                        score = Math.Max(score * (distanceFactor * distanceFactor / 1000), 1L);
                    }

                    if (score > maxScore)
                    {
                        groupX = j;
                        groupY = i;
                        maxScore = score;
                    }
                }
            }

            if (maxScore == 0)
            {
                return false;
            }

            int startX = groupX * tileSize;
            int startY = groupY * tileSize;
            int endX = startX + tileSize * groupSize;
            int endY = startY + tileSize * groupSize;
            int totalWeight = 0;

            for (int i = 0; i < this.m_targetGroupEnemyList.Size(); i++)
            {
                LogicGameObject gameObject = this.m_targetGroupEnemyList[i];

                if (gameObject == this.m_parent || gameObject.IsHidden() || gameObject.IsInvisible() && !friendly || !gameObject.IsAlive() || !this.CanAttackHeightCheck(gameObject) ||
                    friendly && gameObject.GetCombatComponent() != null && gameObject.GetCombatComponent().ShouldTargetFriendlyUnits())
                {
                    continue;
                }

                int weight = 1;

                if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacter character = (LogicCharacter) gameObject;

                    if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
                    {
                        continue;
                    }

                    weight = this.GetFightWithGroups() ? character.GetCharacterData().GetFriendlyGroupWeight() : character.GetCharacterData().GetEnemyGroupWeight();
                }

                int midX = gameObject.GetMidX();
                int midY = gameObject.GetMidY();

                if (midX >= startX && midX <= endX && midY >= startY && midY <= endY && (this.IsMovingObject() || this.IsInRange(gameObject, 100)))
                {
                    this.m_targetGroups.Add(gameObject);
                    totalWeight += weight;
                }
            }

            if (totalWeight >= minWeight)
            {
                this.UpdateGroupTarget();
                return this.m_targetGroups.Size() != 0;
            }

            this.m_targetGroups.Clear();
            return false;
        }

        public int GetCooldownSpeed()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(2))
            {
                return specialAbilityComponent.GetCooldownSpeed();
            }

            return this.m_attackerData.GetAttackCooldownOverride();
        }

        public bool GetFightWithGroups()
        {
            LogicHitpointComponent hitpointComponent = this.m_parent.GetHitpointComponent();

            if (hitpointComponent != null && hitpointComponent.GetTeam() == 1)
            {
                return false;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(33))
            {
                return specialAbilityComponent.GetFightWithGroups();
            }

            return this.m_attackWithGroups;
        }

        public void SetMaster(LogicGameObject master, int value840, bool value1296)
        {
            if (master == null && this.m_parent.GetData().GetDataType() == LogicDataType.PET)
            {
                if (this.m_master != null)
                {
                    this.m_master.RemoveSlave(this.m_parent);
                }

                master = this.ActivateHeroDeathAbility();
            }

            this.m_master = master;

            if (master != null)
            {
                master.AddSlave(this.m_parent);
            }

            this.m_value840 = value840;
            this.m_value1296 = value1296;
        }

        public LogicTargetList GetTargetList(LogicGameObject gameObject)
        {
            if ((this.m_attackerData.GetPreferMasterTarget() || this.m_value1296) && this.m_attackerData.GetPreferHeroes())
            {
                if (gameObject.IsHero())
                {
                    return this.m_preferredTargetList;
                }

                if (this.m_master == null)
                {
                    return this.m_value288;
                }

                if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    return this.m_preferredTargetList;
                }

                return this.m_master.GetCombatComponent().m_targets[0] == gameObject ? this.m_targetList : this.m_value288;
            }

            LogicData preferredTarget = this.GetPreferredTarget();

            if (preferredTarget != null && preferredTarget.GetDataType() == LogicDataType.BUILDING)
            {
                if (this.IsPreferredTarget(gameObject))
                {
                    return this.m_preferredTargetList;
                }

                return LogicCombatComponent.IsPreferredTarget(((LogicBuildingData) preferredTarget).GetBuildingClass(), gameObject) ? this.m_targetList : this.m_value288;
            }

            return this.IsPreferredTarget(gameObject) ? this.m_targetList : this.m_value288;
        }

        public LogicGameObject PopulateTargetLists(int idx, LogicGameObject prevTarget, bool stickToPrevTarget)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

            bool simpleSelect = !globals.MorePreciseTargetSelection() || globals.MovingUnitsUseSimpleSelect() && movementComponent != null;
            bool wallBreaker = this.IsWallBreaker();

            this.m_value288.Clear();
            this.m_targetList.Clear();
            this.m_preferredTargetList.Clear();
            this.m_enemyList.Clear();

            if (this.m_attackerData.IsMeteoriteGolemSmall())
            {
                LogicGameObjectFilter filter = new LogicGameObjectFilter();

                filter.AddObjectData(this.m_parent.GetData());
                filter.PassFriendlyOnly(this.m_parent);

                this.m_parent.GetGameObjectManager().GetGameObjects(this.m_enemyList, filter);

                filter.Destruct();

                for (int i = 0; i < this.m_enemyList.Size(); i++)
                {
                    LogicGameObject gameObject = this.m_enemyList[i];

                    if (gameObject == this.m_parent || !gameObject.IsAlive() || gameObject.IsHidden() || !this.CanAttackHeightCheck(gameObject))
                    {
                        continue;
                    }

                    LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                    if (hitpointComponent == null || gameObject.GetData() != this.m_parent.GetData() ||
                        hitpointComponent.GetTeam() != this.m_parent.GetHitpointComponent().GetTeam())
                    {
                        continue;
                    }

                    LogicCharacter character = (LogicCharacter) gameObject;
                    LogicCombatComponent combatComponent = character.GetCombatComponent();

                    if (((LogicCharacter) this.m_parent).GetIsClonedUnit() || character.GetIsClonedUnit() || character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 ||
                        combatComponent.m_undergroundTime > 0 || combatComponent.m_value1288 != null || !this.IsReachable(character))
                    {
                        continue;
                    }

                    if (!character.GetMovementComponent().IsInNotPassablePosition() || this.IsInRange(character, 100))
                    {
                        this.m_targetList.AddCandidate(character, this.GetDistanceSquaredTo(character));
                    }
                }

                if (this.m_targetList.GetValue20() >= 1)
                {
                    return null;
                }
            }

            this.m_parent.GetGameObjectManager().GetGameObjects(this.m_enemyList, this.m_enemyFilter);

            if (this.m_value1288 != null)
            {
                LogicCombatComponent combatComponent = this.m_value1288.GetCombatComponent();

                for (int i = 0; i < this.m_enemyList.Size(); i++)
                {
                    LogicGameObject gameObject = this.m_enemyList[i];

                    if (gameObject.IsHidden() || gameObject.IsInvisible() || !this.CanAttackHeightCheck(gameObject) ||
                        gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER || gameObject == this.m_parent || !gameObject.IsAlive() || gameObject.IsWall())
                    {
                        continue;
                    }

                    LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                    if (hitpointComponent == null || hitpointComponent.IsDamagedRecently(globals.GetAllowRepairAfterDamageTicks()) ||
                        hitpointComponent.GetHitpoints() == hitpointComponent.GetMaxHitpoints())
                    {
                        continue;
                    }

                    if (gameObject == this.m_value1288)
                    {
                        this.m_targetList.AddCandidate(gameObject, this.GetDistanceSquaredTo(gameObject));
                    }
                    else if (combatComponent != null)
                    {
                        int distanceSquared = combatComponent.GetDistanceSquaredTo(gameObject);
                        int attackRange = combatComponent.GetAttackRange(0, false);

                        if (distanceSquared <= attackRange * attackRange)
                        {
                            this.m_value288.AddCandidate(gameObject, this.GetDistanceSquaredTo(gameObject));
                        }
                    }
                }

                return null;
            }

            for (int i = 0; i < this.m_enemyList.Size(); i++)
            {
                LogicGameObject gameObject = this.m_enemyList[i];

                if (gameObject.IsHidden() || gameObject.IsInvisible() && !this.ShouldTargetFriendlyUnits() || !this.CanAttackHeightCheck(gameObject))
                {
                    continue;
                }

                if (!wallBreaker && gameObject.IsWall() &&
                    (this.m_master == null || this.m_master.GetCombatComponent().m_targets[0] != gameObject || this.ShouldTargetFriendlyUnits()))
                {
                    continue;
                }

                if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacter character = (LogicCharacter) gameObject;
                    LogicCombatComponent combatComponent = character.GetCombatComponent();

                    if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 ||
                        combatComponent != null && (combatComponent.m_undergroundTime > 0 || combatComponent.m_value1288 != null) || !this.IsReachable(character))
                    {
                        continue;
                    }

                    if (this.IsMovingObject() && character.GetMovementComponent() != null && character.GetMovementComponent().IsInNotPassablePosition() &&
                        !movementComponent.IsFlying() && !movementComponent.IsUnderground() && !movementComponent.GetValue410() && !this.IsInRange(character, 100) &&
                        !(character.IsHero() && this.m_attackerData.GetPreferHeroes()))
                    {
                        continue;
                    }
                }

                bool targeted = false;

                for (int j = 0; j < this.m_targetCount; j++)
                {
                    if (j != idx && this.m_targets[j] == gameObject)
                    {
                        targeted = true;
                        break;
                    }
                }

                if (targeted)
                {
                    continue;
                }

                int cost;

                if (simpleSelect)
                {
                    int distanceX = (gameObject.GetMidX() - this.m_parent.GetMidX()) >> 9;
                    int distanceY = (gameObject.GetMidY() - this.m_parent.GetMidY()) >> 9;

                    cost = distanceX * distanceX + distanceY * distanceY;
                }
                else if (globals.ConstantHitBoxRadiusForFlyingUnits() || !this.m_parent.IsFlying() || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
                {
                    cost = this.GetDistanceSquaredTo(gameObject);
                }
                else
                {
                    int distance = LogicMath.Max(LogicMath.GetRadius(this.m_parent.GetMidX() - gameObject.GetMidX(), this.m_parent.GetMidY() - gameObject.GetMidY()) +
                                                 ((gameObject.PassableSubtilesAtEdge() - gameObject.GetWidthInTiles()) << 8), 0);
                    cost = distance * distance;
                }

                int minerTargetRandomPercentage = globals.GetMinerTargetRandomPercentage();

                if (minerTargetRandomPercentage >= 1 && this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
                    ((LogicCharacter) this.m_parent).GetCharacterData().IsUnderground() && this.m_hitCount >= 1)
                {
                    cost += this.m_random.Rand(minerTargetRandomPercentage) * (cost / -100);
                }

                if (this.m_searchRadius >= 1 && movementComponent != null)
                {
                    LogicGameObject baseBuilding = movementComponent.GetBaseBuilding();

                    if (baseBuilding != null)
                    {
                        this.m_rangePosition.m_x = gameObject.GetMidX() - baseBuilding.GetMidX();
                        this.m_rangePosition.m_y = gameObject.GetMidY() - baseBuilding.GetMidY();

                        if (this.m_rangePosition.GetLengthSquared() > (this.m_searchRadius << 9) * (this.m_searchRadius << 9))
                        {
                            continue;
                        }
                    }

                    if (!this.m_parent.IsHero())
                    {
                        this.m_rangePosition.m_x = gameObject.GetMidX() - this.m_parent.GetMidX();
                        this.m_rangePosition.m_y = gameObject.GetMidY() - this.m_parent.GetMidY();

                        int searchRadius = globals.GetClanDefenderSearchRadius() << 9;

                        if (this.m_rangePosition.GetLengthSquared() > searchRadius * searchRadius)
                        {
                            continue;
                        }
                    }
                }

                if ((this.GetMinAttackRange() > 0 || this.m_attackerData.GetTargetingConeAngle() >= 1) && !this.IsInRange(gameObject, 100))
                {
                    continue;
                }

                if (!this.ShouldTargetFriendlyUnits())
                {
                    if (gameObject == prevTarget && stickToPrevTarget && gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
                    {
                        return gameObject;
                    }

                    this.UpdateTargetLists(gameObject, cost);
                }
                else if (gameObject != this.m_parent && gameObject.IsAlive())
                {
                    LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                    if (hitpointComponent != null && (hitpointComponent.GetHitpoints() != hitpointComponent.GetMaxHitpoints() || hitpointComponent.IsDamagedRecently(30)))
                    {
                        this.m_targetList.AddCandidate(gameObject, cost);
                    }
                    else
                    {
                        this.m_value288.AddCandidate(gameObject, cost);
                    }
                }
            }

            return null;
        }

        public bool IsReachable(LogicGameObject gameObject)
        {
            if (gameObject.IsFlying() && this.IsMovingObject() && !this.m_parent.IsFlying())
            {
                LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

                int x = gameObject.GetX();
                int y = gameObject.GetY();

                int distanceX = x < 0 ? x : LogicMath.Max(x - 25600, 0);
                int distanceY = y < 0 ? y : LogicMath.Max(y - 25600, 0);

                if ((distanceX | distanceY) != 0)
                {
                    int attackDistance = movementComponent.GetAttackDist(gameObject);

                    if (attackDistance * attackDistance < distanceX * distanceX + distanceY * distanceY)
                    {
                        return false;
                    }
                }

                return movementComponent.IsReachable(gameObject);
            }

            return true;
        }

        public int GetDamageRadius()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(18))
            {
                return specialAbilityComponent.GetDamageRadius(0);
            }

            return this.m_attackerData.GetDamageRadius();
        }

        public void SearchTarget(int idx, LogicGameObject prevTarget, bool forced)
        {
            if (this.m_targetOverride != null && this.m_targetOverride.IsAlive())
            {
                this.SelectTarget(this.m_targetOverride, idx);
                return;
            }

            if (this.m_value1312 || this.m_value1316 > 0)
            {
                return;
            }

            if (this.m_value1320 != null)
            {
                this.SetMovementOverride(this.m_value1320.m_x, this.m_value1320.m_y);
                return;
            }

            if (this.GetFightWithGroups() && this.SearchFightWithGroupsTarget(idx, prevTarget))
            {
                return;
            }

            if (this.HasFixedTargeting())
            {
                return;
            }

            if (this.m_value1288 != null)
            {
                if (this.m_value710)
                {
                    return;
                }

                LogicLevel level = this.m_parent.GetLevel();

                if (level.GetGameMode().IsInAttackPreparationMode())
                {
                    LogicWorkerManager workerManager = level.GetWorkerManagerById(0);
                    LogicGameObject workerTarget = workerManager != null ? workerManager.GetWorkerTarget(this.m_value1288) : null;

                    if (workerTarget != null && workerTarget.GetGameObjectType() != LogicGameObjectType.VILLAGE_OBJECT)
                    {
                        this.SelectTarget(workerTarget, idx);
                        return;
                    }
                }
            }
            else if (this.ShouldTargetFriendlyUnits())
            {
                if (this.m_master != null && this.m_master.IsValidTarget272())
                {
                    if (this.CanAttackHeightCheck(this.m_master))
                    {
                        this.SelectTarget(this.m_master, idx);
                        return;
                    }

                    this.m_master = null;
                }

                if (LogicDataTables.GetGlobals().UseSmarterHealer())
                {
                    LogicGameObject healTarget = this.SelectHealTarget();

                    if (healTarget != null && this.IsTargetValid(healTarget))
                    {
                        this.SelectTarget(healTarget, idx);
                    }

                    return;
                }
            }

            if (this.m_attackerData.GetPreferredTargetNoTargeting() && this.m_master == null)
            {
                LogicGameObject closestTarget = this.SelectClosestTargetGO();

                if (closestTarget != null && this.IsTargetValid(closestTarget))
                {
                    this.SelectTarget(closestTarget, idx);
                    return;
                }
            }

            if (this.IsWallBreaker())
            {
                LogicGameObject wall = this.SelectWall();

                if (wall != null && this.IsTargetValid(wall))
                {
                    this.SelectTarget(wall, idx);
                    return;
                }
            }

            LogicGameObject target = this.PopulateTargetLists(idx, prevTarget, LogicDataTables.GetGlobals().StickToTargetedBuildingWhenForcingRetarget() && forced);

            if (target == null)
            {
                target = this.m_preferredTargetList.EvaluateTargets(this);

                if (target == null || !this.IsMovingObject() && !this.IsInRange(target, 100))
                {
                    target = this.m_targetList.EvaluateTargets(this);

                    if (target == null || !this.IsMovingObject() && !this.IsInRange(target, 100))
                    {
                        target = this.m_value288.EvaluateTargets(this);
                    }
                }
            }

            this.SelectTarget(target, idx);
        }

        public int GetTotalAttackTimer(int idx)
        {
            if (this.m_attackCooldownOverride[idx] >= 1)
            {
                return this.GetTotalAttackTime() - this.m_attackCooldownOverride[idx];
            }

            if (!this.m_readyForAttack)
            {
                return 0;
            }

            return this.HasFixedTargeting() ? this.m_value464 : this.m_hitTime[idx];
        }

        public int GetTotalAttackTime()
        {
            return this.HasFixedTargeting() ? this.GetBurstDelay() * this.GetBurstCount() : this.GetTotalAttackSpeed();
        }

        public bool HasFixedTargeting()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            return specialAbilityComponent != null && specialAbilityComponent.HasFixedTargeting();
        }

        public int GetBurstCount()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(57))
            {
                return specialAbilityComponent.GetBurstCount(0);
            }

            return this.m_attackerData.GetBurstCount();
        }

        public int GetBurstDelay()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(58))
            {
                return specialAbilityComponent.GetBurstDelay();
            }

            return this.m_attackerData.GetBurstDelay();
        }

        public int GetFiringSpeed()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(3))
            {
                return specialAbilityComponent.GetFiringSpeed();
            }

            return this.m_useAltAttackMode[this.m_parent.GetLevel().GetLayoutIndex()] ? this.m_attackerData.GetAltAttackSpeed() : this.m_attackerData.GetAttackSpeed();
        }

        public void UpdateChainedAttack(int ms)
        {
            if (this.m_value1176.Size() == 0)
            {
                return;
            }

            this.m_value1224 -= ms;

            if (this.m_value1224 > 0)
            {
                return;
            }

            bool active;

            do
            {
                active = false;

                this.m_value1212 = (100 - this.m_value1216) * this.m_value1212 / 100;

                if (this.m_value1212 > 0 ? this.m_value1208 < 0 : this.m_value1208 > 0)
                {
                    break;
                }

                for (int size = this.m_value1176.Size(); this.m_value1200 < size;)
                {
                    LogicGameObject previousTarget = this.m_value1176[this.m_value1200++];

                    if (previousTarget == null)
                    {
                        continue;
                    }

                    for (int i = 0; i < this.m_value1196; i++)
                    {
                        LogicGameObject target = this.FindNewChainedTargetCloseBy(previousTarget, this.m_value1204);

                        if (target == null)
                        {
                            break;
                        }

                        target.GetHitpointComponent().CauseDamage(this.ApplyDamageMultipliers(this.m_value1212, this.m_value1248, this.m_value1256, target),
                                                                  this.m_parent.GetGlobalID(), this.m_parent);

                        if (this.m_value1228)
                        {
                            this.ApplyFrostOrStunOnHit(target, this.m_value1232, this.m_value1236, this.m_value1240);
                        }

                        this.m_value1176.Add(target);
                        active = true;
                    }
                }

                if (this.m_value1192-- <= 2)
                {
                    active = false;
                    break;
                }

                this.m_value1224 += this.m_value1220;
            } while (this.m_value1224 <= 0);

            if (!active)
            {
                this.m_value1176.Clear();
                this.m_value1192 = 0;
                this.m_value1196 = 0;
                this.m_value1200 = 0;
                this.m_value1204 = 0;
                this.m_value1208 = 0;
                this.m_value1212 = 0;
                this.m_value1216 = 0;
                this.m_value1220 = 0;
                this.m_value1224 = 0;
                this.m_value1228 = false;
            }
        }

        public void RefreshCharacterTargets()
        {
            int attackRange = this.GetAttackRange(0, false);
            int attackRangeSquared = attackRange * attackRange;

            LogicArrayList<LogicGameObject> characters = this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
            LogicVector2 position = new LogicVector2(this.m_parent.GetMidX(), this.m_parent.GetMidY());

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicGameObject character = characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || combatComponent == null)
                {
                    continue;
                }

                bool preferredTarget = combatComponent.IsPreferredTarget(this.m_parent);
                int distanceSquared = position.GetDistanceSquared(character.GetPosition());

                if (!preferredTarget && distanceSquared >= attackRangeSquared)
                {
                    continue;
                }

                LogicGameObject target = combatComponent.m_targets[0];

                if (target != null)
                {
                    if (combatComponent.m_targetOverride != null || combatComponent.m_value1312 || combatComponent.m_value1320 != null)
                    {
                        continue;
                    }

                    bool currentTargetPreferred = combatComponent.IsPreferredTarget(target);

                    if (!preferredTarget || currentTargetPreferred)
                    {
                        if (preferredTarget != currentTargetPreferred || combatComponent.m_readyForAttack)
                        {
                            continue;
                        }

                        if (character.IsFlying() && distanceSquared >= new LogicVector2(target.GetMidX(), target.GetMidY()).GetDistanceSquared(character.GetPosition()))
                        {
                            continue;
                        }
                    }
                }
                else if (!character.IsValidTarget272())
                {
                    continue;
                }

                combatComponent.ForceNewTarget(LogicDataTables.GetGlobals().GetForceNewTargetTeslaMaxNoise(), false);
            }
        }

        public bool IsAlternativeAttackModeActive(bool draft)
        {
            int layout = this.m_parent.GetLevel().GetLayoutIndex();

            return draft ? this.m_draftUseAltAttackMode[layout] : this.m_useAltAttackMode[layout];
        }

        public bool UsesAmmo()
        {
            return this.m_attackerData.GetAmmoCount() > 0;
        }

        public void BoostTick()
        {
            for (int i = 0; i < 3; i++)
            {
                if (this.m_boostTime[i] >= 1 && --this.m_boostTime[i] == 0)
                {
                    this.m_boostDamage[i] = 0;
                }
            }

            if (this.m_slowTime >= 1 && --this.m_slowTime == 0)
            {
                this.m_slowDamage = 0;
            }

            if (this.m_value1028 >= 1 && --this.m_value1028 == 0)
            {
                this.m_value1024 = 0;
            }

            if (this.m_attackSpeedBoostTime >= 1 && --this.m_attackSpeedBoostTime == 0)
            {
                this.m_attackSpeedBoost = 0;
            }
        }

        public bool CanTrackMultipleTargets()
        {
            return this.m_attackerData.GetMultiTargets(this.m_useAltAttackMode[this.m_parent.GetLevel().GetLayoutIndex()]);
        }

        public bool CanHitTarget(LogicGameObject gameObject)
        {
            if (!this.IsInRange(gameObject, 100) && !this.AttacksTowardsTarget())
            {
                return false;
            }

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING && !((LogicBuilding) this.m_parent).IsFacingTowards(gameObject))
            {
                return false;
            }

            if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter character = (LogicCharacter) gameObject;

                if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
                {
                    return false;
                }
            }

            if (!this.m_attackMultipleBuildings || gameObject.IsWall() || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return true;
            }

            LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

            return movementComponent == null || movementComponent.GetMovementSystem().NotMoving();
        }

        public void Hit(int idx, bool newTarget)
        {
            if (this.m_value706)
            {
                this.m_forceNewTarget[0] = true;
                this.m_value706 = false;
                this.m_value716 = LogicDataTables.GetGlobals().GetForceNewTargetDefaultMaxNoise();
            }

            if (newTarget)
            {
                this.m_value324 = 0;
            }

            if (this.m_attackerData.GetAmmoCount() >= 1 && this.m_ammo < 1)
            {
                return;
            }

            LogicGameObject target = this.m_targets[idx];

            if (this.m_attackerData.GetTargetGroups() && !this.IsMovingObject() && this.m_targetGroup != null)
            {
                target = this.m_targetGroup;
            }

            // LogicCombatComponent::hit (0x100B46C40). Stop the old beam before changing damage stages.
            int damageLevel = this.GetDamageLevel();

            if (damageLevel != this.m_damageLevelEffect)
            {
                this.m_damageLevelEffect = damageLevel;

                this.StopLoopingAttackEffect(target);

                LogicEffectData transition = this.m_damageLevelEffect == 2 ? this.m_attackerData.GetTransitionEffectLv3() :
                                             this.m_damageLevelEffect == 1 ? this.m_attackerData.GetTransitionEffectLv2() : null;

                if (transition != null)
                {
                    this.m_parent.GetListener()?.PlayEffect(transition, 0);
                }
            }

            this.m_value200 = this.GetAttackEffect();
            this.UpdateAttackEffect(this.m_value200, idx);
            this.UpdateAttackEffect(this.m_attackerData.GetAttackEffect2(), idx);
            this.m_parent.GetListener()?.OnAttack(idx);

            LogicHitpointComponent parentHitpointComponent = this.m_parent.GetHitpointComponent();
            LogicHitpointComponent targetHitpointComponent = target?.GetHitpointComponent();

            if (this.m_attackerData.IsMeteoriteGolemSmall() && targetHitpointComponent != null && target.IsAlive() && target.GetData() == this.m_parent.GetData() &&
                targetHitpointComponent.GetTeam() == parentHitpointComponent.GetTeam() && !((LogicCharacter) this.m_parent).GetIsClonedUnit() &&
                !((LogicCharacter) target).GetIsClonedUnit())
            {
                int parentHitpointPercentage = 100 * parentHitpointComponent.GetHitpoints() / parentHitpointComponent.GetMaxHitpoints();
                int targetHitpointPercentage = 100 * targetHitpointComponent.GetHitpoints() / targetHitpointComponent.GetMaxHitpoints();

                parentHitpointComponent.ForceKill();
                targetHitpointComponent.ForceKill();

                SpawnEventParams spawnEventParams = new SpawnEventParams(LogicDataTables.GetCharacterByName("MeteoriteGolem", null), 1,
                                                                         (((LogicCharacter) target).GetUpgradeLevel() + ((LogicCharacter) this.m_parent).GetUpgradeLevel()) / 2);

                spawnEventParams.SetShieldTime(1000);
                spawnEventParams.SetPosition((target.GetX() + this.m_parent.GetX()) / 2, (target.GetY() + this.m_parent.GetY()) / 2);
                spawnEventParams.SetValue48(parentHitpointComponent.GetTeam() == 0);

                LogicCharacter spawnedCharacter = this.m_parent.SpawnEvent(spawnEventParams);

                if (spawnedCharacter != null)
                {
                    spawnedCharacter.GetHitpointComponent()
                                    .SetHitpoints(LogicMath.Max(spawnedCharacter.GetMaxHitpoints() * (parentHitpointPercentage + targetHitpointPercentage) / 20000, 1));
                }

                return;
            }

            if (this.m_spawnOnAttack && this.GetProjectile(null, out _) == null)
            {
                SpawnEventParams spawnEventParams = new SpawnEventParams(null, 0, 0);
                spawnEventParams.SetPosition(this.m_parent.GetMidX(), this.m_parent.GetMidY());

                this.m_parent.SpawnEvent(spawnEventParams);
                this.IncreaseAttackCount();

                return;
            }

            bool flyingTarget = target != null && target.IsFlying();
            int targetOffset = flyingTarget ? 2 * target.GetTargetedEffectOffset() : 0;
            int damage = this.GetDamage(0);

            if (this.m_attackerData.GetDamagePermilHp() >= 1 && targetHitpointComponent != null)
            {
                damage += (int) ((long) targetHitpointComponent.GetMaxHitpoints() * this.m_attackerData.GetDamagePermilHp() / 1000);
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();
            LogicProjectileData activationProjectileData = null;

            int projectileBounces = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(21)
                ? specialAbilityComponent.GetProjectileBounces()
                : this.m_attackerData.GetProjectileBounces();
            int bounceCount = projectileBounces;

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;

                if (character.IsHero())
                {
                    if (specialAbilityComponent != null)
                    {
                        activationProjectileData = specialAbilityComponent.GetActivationProjectile();
                    }
                    else if (character.GetValue391() && character.GetAbilityTime() >= 1)
                    {
                        LogicHeroData heroData = (LogicHeroData) character.GetData();

                        activationProjectileData = heroData.GetAbilityProjectile(character.GetUpgradeLevel());

                        if (activationProjectileData != null)
                        {
                            bounceCount = heroData.GetAbilityProjectileBounces();

                            if (heroData.GetAbilityDamage(character.GetUpgradeLevel()) > 0)
                            {
                                damage = heroData.GetAbilityDamage(character.GetUpgradeLevel());
                            }
                        }
                    }
                }

                if (character.GetValue344() == 1)
                {
                    bounceCount = 1;
                }
                else if (character.GetValue344() == 2)
                {
                    bounceCount = 3;
                }
            }

            int chainShootingDistance = this.GetChainShootingDistance();

            if (chainShootingDistance > 0)
            {
                bounceCount = 0;
            }

            int projectileSpellDamageBoost = 0;

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
            {
                LogicBuilding building = (LogicBuilding) this.m_parent;

                if (building.GetMiniLevel() >= 0)
                {
                    projectileSpellDamageBoost = building.GetBuildingData().GetMiniLevelData().GetProjectileSpellDamageBoost(building.GetMiniLevel());
                }
            }

            LogicData damageMultiplierTarget = this.GetDamageMultiplierTarget();
            int damageMultiplierPercent = this.GetDamageMultiplierPercent();
            LogicProjectileData projectileData = this.GetProjectile(target, out _);

            if (projectileData == null)
            {
                // A healer without a projectile has nothing to do at a target that is full or cannot be healed.
                if (target == null || damage >= 0 || targetHitpointComponent != null && !targetHitpointComponent.IsImmuneToHealing() &&
                    targetHitpointComponent.GetHitpoints() != targetHitpointComponent.GetMaxHitpoints())
                {
                    if (target != null && this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
                    {
                        LogicVector2 shieldInfo = new LogicVector2();

                        if (this.m_parent.GetLevel().GetProjectileShieldInfo(target.GetMidX(), target.GetMidY(), shieldInfo))
                        {
                            damage = shieldInfo.m_y * damage / 100;
                        }
                    }

                    int damageRadius = this.GetDamageRadius();

                    if (damageRadius >= 1)
                    {
                        LogicGameObject center = this.m_attackerData.IsSelfAsAoeCenter() ? this.m_parent : target;

                        if (center != null)
                        {
                            this.m_parent.GetLevel().AreaDamage(this.m_parent.GetGlobalID(), center.GetMidX(), center.GetMidY(), damageRadius, damage, damageMultiplierTarget,
                                                                damageMultiplierPercent, null, parentHitpointComponent.GetTeam(), null, flyingTarget ? 0 : 1, damage < 0 ? 60 : 0,
                                                                this.m_attackerData.GetPushback(), this.m_attackerData.GetPushbackTime(),
                                                                this.m_attackerData.GetPushbackHousingLimit(), false, this.m_attackerData.GetHeroDamageMultiplier(), 0,
                                                                this.m_parent, 100, 0, 0, 0, false);
                        }
                    }
                    else if (target != null)
                    {
                        int targetDamage = this.ApplyDamageReductionToStorages(damage, target);

                        targetHitpointComponent.CauseDamage(this.ApplyDamageMultipliers(targetDamage, damageMultiplierTarget, damageMultiplierPercent, target),
                                                            this.m_parent.GetGlobalID(), this.m_parent);
                        target.GetCombatComponent()?.ReflectionHit(this.m_parent);

                        if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                        {
                            LogicCharacter character = (LogicCharacter) this.m_parent;
                            LogicCharacterData characterData = character.GetCharacterData();
                            LogicSpellData spellData = characterData.GetSpecialAbilitySpell();

                            if (characterData.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_POISON_TARGET &&
                                target.GetGameObjectType() == LogicGameObjectType.CHARACTER && targetHitpointComponent.GetHitpoints() >= 1 && spellData != null &&
                                (spellData.GetAffectsSiegeMachines() || !target.IsSiegeMachine()))
                            {
                                int spellLevel = characterData.GetSpecialAbilityAttribute(character.GetUpgradeLevel()) - 1;
                                int poisonDamage = spellData.GetPoisonDamage(spellLevel);

                                if (poisonDamage != 0)
                                {
                                    if (target.IsHero())
                                    {
                                        poisonDamage = spellData.GetHeroDamageMultiplier() * poisonDamage / 100;
                                    }

                                    targetHitpointComponent.ApplyPoison(poisonDamage, spellData.GetPoisonIncreaseSlowly());
                                }

                                int boostTime = characterData.GetSpecialAbilityAttribute2(character.GetUpgradeLevel());

                                if ((spellData.GetSpeedBoost(spellLevel) != 0 || spellData.GetAttackSpeedBoost(spellLevel) != 0) && boostTime >= 1)
                                {
                                    this.m_parent.GetLevel().BoostCharacter(target, spellData.GetSpeedBoost(spellLevel), spellData.GetSpeedBoost2(spellLevel),
                                                                            spellData.GetDamageBoostPercent(spellLevel), spellData.GetAttackSpeedBoost(spellLevel),
                                                                            boostTime / 16, true, 3, -1);
                                }
                            }
                        }

                        this.ApplyFrostOrStunOnHit(target, this.GetStunOnHitTime(0), this.GetFrostOnHitTime(), this.GetFrostOnHitPercent());

                        if (targetHitpointComponent.GetHitpoints() == 0)
                        {
                            if (this.m_attackerData.GetMultiTargets(this.m_useAltAttackMode[this.m_parent.GetLevel().GetLayoutIndex()]))
                            {
                                this.m_hideTime[idx] = this.m_attackerData.GetAlternatePickNewTargetDelay();
                            }

                            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                            {
                                if (((LogicCharacter) this.m_parent).GetCharacterData().IsUnderground())
                                {
                                    this.m_hideTime[idx] = LogicDataTables.GetGlobals().GetMinerHideTime() +
                                                           this.m_parent.Rand(0) % LogicDataTables.GetGlobals().GetMinerHideTimeRandom();
                                }
                                else if (this.GetIsIncreasingDamage())
                                {
                                    this.m_hideTime[idx] = LogicDataTables.GetGlobals().GetInfernoDragonBeamCooldownTime();
                                }
                            }
                        }

                        if (this.m_attackerData.GetPreventsHealing() && !targetHitpointComponent.HasShield())
                        {
                            targetHitpointComponent.SetValue276(60 * this.GetFiringSpeed() / 1000);
                        }

                        if (this.GetChainAttackDistance() >= 1)
                        {
                            this.AddChainedAttack(target, targetDamage);
                            this.UpdateChainedAttack(64);
                        }

                        if (this.m_attackerData.GetPushback() >= 1 && target.GetMovementComponent() != null)
                        {
                            target.GetMovementComponent().GetMovementSystem()
                                  .PushbackFromPoint(target, this.m_parent.GetMidX(), this.m_parent.GetMidY(), this.m_parent.GetGlobalID(), this.m_attackerData.GetPushback(),
                                                     this.m_attackerData.GetPushbackTime(), this.m_attackerData.GetPushbackHousingLimit(), false);
                        }
                    }
                }
            }
            else
            {
                if (activationProjectileData != null)
                {
                    projectileData = activationProjectileData;
                }

                if (this.m_attackerData.GetRageProjectile() != null &&
                    (this.m_parent.IsHero() ? ((LogicCharacter) this.m_parent).GetAbilityTime() >= 1 : this.IsBoostedPositively()))
                {
                    projectileData = this.m_attackerData.GetRageProjectile();
                }

                int projectileCount = this.GetBurstCount() >= 1 && this.GetBurstDelay() == 0 ? this.GetBurstCount() : 1;

                if (this.m_useAltAttackMode[this.m_parent.GetLevel().GetLayoutIndex()])
                {
                    projectileCount = this.m_attackerData.GetAltBurstCount() < 1 || this.m_attackerData.GetAltBurstDelay() != 0 ? 1 : this.m_attackerData.GetAltBurstCount();
                }

                bool penetratingOverride = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(41);
                int team = parentHitpointComponent != null ? parentHitpointComponent.GetTeam() : -1;

                for (int i = 0; i < projectileCount; i++)
                {
                    LogicProjectile projectile = (LogicProjectile) LogicGameObjectFactory.CreateGameObject(projectileData, this.m_parent.GetLevel(),
                                                                                                          this.m_parent.GetVillageType(), this.m_parent.GetStage());

                    if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && projectileData.HasBunkerTroops() &&
                        ((LogicCharacter) this.m_parent).GetCharacterData().GetProjetileConsumesBunkerTroops())
                    {
                        projectile.SetValue616(this.m_parent.GetBunkerComponent().ConsumeBunkerUnitForAttack(out int bunkerUnitLevel), bunkerUnitLevel);
                    }

                    projectile.SetInitialPosition(this.m_parent, this.m_parent.GetMidX(), this.m_parent.GetMidY());
                    projectile.SetBounceCount(bounceCount);

                    if (i >= projectileCount - this.m_attackerData.GetDummyProjectileCount())
                    {
                        projectile.SetDummyProjectile(true);
                    }

                    if (target == null && (this.m_targetGroups.Size() > 0 || this.m_burstTime[0] >= 1))
                    {
                        projectile.SetTargetPos(this.m_unk604.m_x, this.m_unk604.m_y, targetOffset, team, flyingTarget);
                    }
                    else if (this.m_attackerData.IsSelfAsAoeCenter() && this.m_attackerData.CanAttackWhileMoving())
                    {
                        projectile.SetTargetPos(this.m_parent.GetMidX(), this.m_parent.GetMidY(), targetOffset, team, flyingTarget);
                    }
                    else if (target != null || this.HasFixedTargeting())
                    {
                        int randomRadius = projectileData.GetTargetPosRandomRadius();

                        if (this.m_attackerData.GetShockwavePushStrength() == 0 && !penetratingOverride && !this.m_attackerData.IsPenetratingProjectile())
                        {
                            if (this.m_attackerData.IsSelfAsAoeCenter())
                            {
                                projectile.SetTargetPos(this.m_parent.GetMidX(), this.m_parent.GetMidY(), targetOffset, team, flyingTarget);
                            }
                            else if (projectileData.GetTrackTarget())
                            {
                                projectile.SetTarget(this.m_parent.GetMidX(), this.m_parent.GetMidY(), this.m_hitCount, target, projectileData.GetRandomHitPositionOnCharacters());
                            }
                            else if (randomRadius != 0)
                            {
                                if (this.m_attackerData.GetDummyProjectileCount() > 0 && i == 0)
                                {
                                    randomRadius = 0;
                                }

                                int offsetX = this.m_random.Rand(2 * randomRadius) - randomRadius;
                                int offsetY = this.m_random.Rand(2 * randomRadius) - randomRadius;

                                projectile.SetTargetPos(target.GetMidX() + offsetX, target.GetMidY() + offsetY, targetOffset, team, flyingTarget);
                            }
                            else
                            {
                                int targetX = target.GetMidX();
                                int targetY = target.GetMidY();

                                if (target.GetGameObjectType() == LogicGameObjectType.BUILDING)
                                {
                                    // The projectile lands at the side of the building that the attacker sees.
                                    LogicVector2 offset = new LogicVector2(this.m_parent.GetMidX() - targetX, this.m_parent.GetMidY() - targetY);
                                    int maxOffset = ((target.GetWidthInTiles() - target.PassableSubtilesAtEdge()) << 8) - 256;

                                    if (offset.GetLengthSquared() > maxOffset * maxOffset)
                                    {
                                        offset.Normalize(maxOffset);
                                    }

                                    targetX += offset.m_x;
                                    targetY += offset.m_y;
                                }

                                projectile.SetTargetPos(targetX, targetY, targetOffset, team, flyingTarget);
                            }
                        }
                        else
                        {
                            int penetratingExtraRange = penetratingOverride
                                ? specialAbilityComponent.GetPenetratingExtraRange()
                                : this.m_attackerData.GetPenetratingExtraRange();
                            int range = this.GetAttackRange(this.m_parent.GetLevel().GetLayoutIndex(), false) + 256 + penetratingExtraRange;

                            LogicVector2 direction = new LogicVector2(range, 0);

                            if (this.m_parent.GetGameObjectType() != LogicGameObjectType.BUILDING && targetHitpointComponent != null && targetHitpointComponent.GetHitpoints() > 0)
                            {
                                direction.Set(target.GetMidX() - this.m_parent.GetMidX(), target.GetMidY() - this.m_parent.GetMidY());
                                direction.Normalize(range);
                            }
                            else
                            {
                                direction.Rotate(this.m_parent.GetDirection());
                            }

                            if (randomRadius != 0 && (i != 0 || this.m_attackerData.GetDummyProjectileCount() == 0))
                            {
                                int offsetX = this.m_random.Rand(2 * randomRadius) - randomRadius;
                                int offsetY = this.m_random.Rand(2 * randomRadius) - randomRadius;

                                direction.Set(direction.m_x + offsetX, direction.m_y + offsetY);
                                direction.Normalize(range);
                            }

                            if (this.m_attackerData.GetShockwavePushStrength() != 0)
                            {
                                projectile.SetShockwave(this.m_parent.GetMidX(), this.m_parent.GetMidY(), this.m_parent.GetMidX() + direction.m_x,
                                                        this.m_parent.GetMidY() + direction.m_y, targetOffset, this.GetMinAttackRange(), range + 256,
                                                        this.m_parent.GetDirection(), this.m_attackerData.GetShockwavePushStrength(), this.m_attackerData.GetShockwaveArcLength(),
                                                        this.m_attackerData.GetShockwaveExpandRadius(), team, flyingTarget, this.m_attackerData.GetDamage(0));
                            }
                            else
                            {
                                if (projectileData.GetTrackTarget())
                                {
                                    projectile.SetTarget(this.m_parent.GetMidX(), this.m_parent.GetMidY(), this.m_hitCount, target, projectileData.GetRandomHitPositionOnCharacters());
                                }
                                else
                                {
                                    projectile.SetTargetPos(this.m_parent.GetMidX() + direction.m_x, this.m_parent.GetMidY() + direction.m_y, targetOffset, team, flyingTarget);
                                }

                                projectile.SetPenetratingInfo(penetratingOverride ? specialAbilityComponent.GetPenetratingRadius() : this.m_attackerData.GetPenetratingRadius(),
                                                              penetratingExtraRange);
                            }
                        }
                    }

                    projectile.SetInitialPosition(this.m_parent, this.m_parent.GetMidX(), this.m_parent.GetMidY());

                    if (damage < 0 && targetHitpointComponent != null && targetHitpointComponent.IsImmuneToHealing())
                    {
                        damage = 0;
                    }

                    bool hasHitEffect = false;

                    if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        LogicCharacter character = (LogicCharacter) this.m_parent;
                        LogicCharacterData characterData = character.GetCharacterData();

                        if (characterData.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE && character.GetIsOldSpecialAbilityActive())
                        {
                            projectile.SetHitEffect(characterData.GetSpecialAbilityEffect(character.GetUpgradeLevel()), null);
                            hasHitEffect = true;
                        }
                    }

                    projectile.SetDamage(damage);
                    projectile.SetPreferredTargetDamageMod(this.GetPreferredTarget(), damageMultiplierTarget, damageMultiplierPercent);
                    projectile.SetValue596(this.GetDamageBoostPercentTotal());
                    projectile.SetValue600(projectileSpellDamageBoost);
                    projectile.SetValue572(this.m_attackerData.GetHeroDamageMultiplier());
                    projectile.SetDamageRadius(this.GetDamageRadius());
                    projectile.SetPushback(this.m_attackerData.GetPushback(), this.m_attackerData.GetPushbackTime(), this.m_attackerData.GetPushbackHousingLimit());

                    if (this.GetFrostOnHitTime() >= 1)
                    {
                        projectile.SetFrostOnHit(this.GetFrostOnHitTime() / 64, this.GetFrostOnHitPercent());
                    }

                    if (this.GetStunOnHitTime(0) >= 1)
                    {
                        projectile.SetStunTime(this.GetStunOnHitTime(0) / 64);
                    }

                    if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(17))
                    {
                        projectile.SetHitEffect(specialAbilityComponent.GetHitEffect(), null);
                        hasHitEffect = true;
                    }

                    if (!hasHitEffect || projectile.GetHitEffect() == null)
                    {
                        projectile.SetHitEffect(this.GetHitEffect(), this.GetHitEffect2());
                    }

                    projectile.SetSpeedMod(this.m_attackerData.GetSpeedMod());
                    projectile.SetStatusEffectTime(this.m_attackerData.GetStatusEffectTime());
                    projectile.SetMyTeam(team);

                    this.m_parent.GetGameObjectManager().AddGameObject(projectile, -1);

                    if (target != null && chainShootingDistance >= 1)
                    {
                        int distanceX = target.GetMidX() - this.m_parent.GetMidX();
                        int distanceY = target.GetMidY() - this.m_parent.GetMidY();
                        int distance = LogicMath.Sqrt(distanceX * distanceX + distanceY * distanceY);

                        if (distance >= 1)
                        {
                            int stepLength = (chainShootingDistance << 9) / 100;
                            int stepX = 255 * distanceX / distance * stepLength / 255;
                            int stepY = 255 * distanceY / distance * stepLength / 255;

                            for (int j = 1; j < projectileBounces; j++)
                            {
                                projectile.AddNewTargetPosToList(new LogicVector2(target.GetMidX() + j * stepX, target.GetMidY() + j * stepY));
                            }
                        }
                    }
                }
            }

            if (target != null)
            {
                if (this.m_attackerData.GetDamage2() != 0)
                {
                    LogicGameObject center = this.GetProjectile(null, out _) != null ? this.m_parent : target;

                    this.m_damage2Time[idx] = this.m_attackerData.GetDamage2Delay();
                    this.m_damage2X[idx] = center.GetMidX();
                    this.m_damage2Y[idx] = center.GetMidY();
                }

                if (this.m_attackerData.GetHitSpell() != null)
                {
                    LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(this.m_attackerData.GetHitSpell(), this.m_parent.GetLevel(),
                                                                                           this.m_parent.GetVillageType(), this.m_parent.GetStage());

                    spell.SetUpgradeLevel(this.m_attackerData.GetHitSpellLevel());
                    spell.SetInitialPosition(target.GetMidX(), target.GetMidY());
                    spell.SetTeam(parentHitpointComponent.GetTeam());

                    this.m_parent.GetGameObjectManager().AddGameObject(spell, -1);
                }
            }

            if (this.m_attackerData.GetAmmoCount() >= 1 && this.m_ammoReloadingTime <= 0)
            {
                this.m_ammoReloadingTime = this.m_ammoReloadingTotalTime;
                this.m_ammo -= 1;

                if (this.m_ammo == 0)
                {
                    this.m_parent.GetListener()?.PlayEffect(this.m_attackerData.GetNoAmmoEffect(), 0);
                    this.StopLoopingAttackEffect(target);
                    this.GetParentListener()?.RefreshState();
                }
            }

            if (target != null)
            {
                if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacterData characterData = ((LogicCharacter) this.m_parent).GetCharacterData();
                    int pushback = characterData.GetPushbackAfterHit();

                    if (pushback >= 1 && this.m_parent.GetMovementComponent() != null)
                    {
                        LogicMovementSystem movementSystem = this.m_parent.GetMovementComponent().GetMovementSystem();

                        int direction = movementSystem.GetDirection();
                        int time = 2 * pushback / (3 * LogicMath.Max(characterData.GetPushbackSpeed(), 1));

                        this.m_rangePosition.Set(-(pushback * LogicMath.Sin(direction + 90)) / 1024, -(pushback * LogicMath.Sin(direction)) / 1024);
                        movementSystem.ManualPushBack(this.m_rangePosition, time, this.m_parent.GetGlobalID(), false, false);
                    }
                }

                target.GetCombatComponent()?.AttackedBy(this.m_parent);
            }

            if (specialAbilityComponent != null)
            {
                int selfDamage = specialAbilityComponent.GetSelfDamagePerHit();

                if (selfDamage != 0 && parentHitpointComponent != null && parentHitpointComponent.GetHitpoints() >= 1 && !parentHitpointComponent.GetValue49() &&
                    parentHitpointComponent.GetImmortality() <= 0)
                {
                    parentHitpointComponent.CauseDamage(selfDamage, 0, this.m_parent);
                }
            }

            this.IncreaseAttackCount();

            bool retargetAfterHit = this.m_attackerData.GetRetargetAfterHit();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(56))
            {
                retargetAfterHit = specialAbilityComponent.GetRetargetAfterHit();
            }

            if (retargetAfterHit)
            {
                this.ForceNewTarget(-1, false);
            }
        }

        public LogicData GetDamageMultiplierTarget()
        {
            LogicData preferredTarget = this.GetPreferredTarget();

            if (preferredTarget != null && this.m_preferredTargetDamageMod != 100)
            {
                return preferredTarget;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(39))
            {
                return specialAbilityComponent.GetExtraDamageTarget();
            }

            return this.m_attackerData.GetDamageMultiplierPercent() != 100 ? this.m_attackerData.GetDamageMultiplierTarget() : null;
        }

        public int GetDamageMultiplierPercent()
        {
            if (this.GetPreferredTarget() != null && this.m_preferredTargetDamageMod != 100)
            {
                return this.m_preferredTargetDamageMod;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(39))
            {
                return specialAbilityComponent.GetExtraDamagePercentageAgainstTarget();
            }

            return this.m_attackerData.GetDamageMultiplierTarget() != null ? this.m_attackerData.GetDamageMultiplierPercent() : 100;
        }

        public void UpdateGroupTarget()
        {
            if (this.IsMovingObject())
            {
                if (this.m_unk660.m_x == -1 && this.m_unk660.m_y == -1)
                {
                    this.m_unk660.Set(this.m_parent.GetX(), this.m_parent.GetY());
                }

                long totalX = 0;
                long totalY = 0;
                long totalWeight = 0;

                for (int i = 0; i < this.m_targetGroups.Size(); i++)
                {
                    LogicGameObject gameObject = this.m_targetGroups[i];
                    int weight = 1;

                    if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        LogicCharacterData data = ((LogicCharacter) gameObject).GetCharacterData();
                        weight = this.GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
                    }

                    totalX += gameObject.GetMidX() * weight;
                    totalY += gameObject.GetMidY() * weight;
                    totalWeight += weight;
                }

                if (totalWeight <= 0)
                {
                    return;
                }

                this.m_unk604.Set((int) (totalX / totalWeight), (int) (totalY / totalWeight));

                LogicVector2 offset = new LogicVector2(this.m_unk660.m_x - this.m_unk604.m_x, this.m_unk660.m_y - this.m_unk604.m_y);

                offset.Normalize(3072);

                this.m_targetGroupPosition.Set((this.m_parent.GetMidX() + this.m_unk604.m_x + offset.m_x) / 2, (this.m_parent.GetMidY() + this.m_unk604.m_y + offset.m_y) / 2);

                if (!this.m_unk596)
                {
                    return;
                }

                totalX = 0;
                totalY = 0;
                totalWeight = 0;

                for (int i = 0; i < this.m_targetGroups.Size(); i++)
                {
                    LogicGameObject gameObject = this.m_targetGroups[i];
                    LogicCombatComponent combatComponent = gameObject.GetCombatComponent();
                    int weight = 1;

                    if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        LogicCharacterData data = ((LogicCharacter) gameObject).GetCharacterData();
                        weight = this.GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
                    }

                    if (combatComponent != null && combatComponent.m_targets[0] != null)
                    {
                        offset.Set(combatComponent.m_targets[0].GetMidX() - gameObject.GetMidX(), combatComponent.m_targets[0].GetMidY() - gameObject.GetMidY());
                        offset.Normalize(512);

                        totalX += (long) offset.m_x * weight;
                        totalY += (long) offset.m_y * weight;
                        totalWeight += weight;
                    }
                }

                if (totalWeight > 0)
                {
                    offset.Set((int) (totalX / totalWeight), (int) (totalY / totalWeight));
                    offset.Normalize(512);

                    this.m_unk604.Substract(offset);
                }
            }
            else if (this.m_hitTime[0] <= this.GetFiringSpeed())
            {
                int midX = this.m_parent.GetMidX();
                int midY = this.m_parent.GetMidY();
                int maxWeight = 0;
                int minDistance = 0;

                LogicGameObject bestTarget = null;

                for (int i = 0; i < this.m_targetGroups.Size(); i++)
                {
                    LogicGameObject gameObject = this.m_targetGroups[i];

                    if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        LogicCharacterData data = ((LogicCharacter) gameObject).GetCharacterData();

                        int weight = this.GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
                        int distanceX = gameObject.GetMidX() - midX;
                        int distanceY = gameObject.GetMidY() - midY;
                        int distanceSquared = distanceX * distanceX + distanceY * distanceY;

                        if (weight > maxWeight || weight == maxWeight && distanceSquared < minDistance)
                        {
                            bestTarget = gameObject;
                            maxWeight = weight;
                            minDistance = distanceSquared;
                        }
                    }
                }

                if (bestTarget != null)
                {
                    this.m_targetGroup = bestTarget;
                    this.m_unk604.Set(bestTarget.GetX() + (bestTarget.GetWidthInTiles() << 8), bestTarget.GetY() + (bestTarget.GetWidthInTiles() << 8));
                    this.m_targetGroupPosition.Set(midX, midY);
                }
            }
            else if (this.m_targetGroup != null)
            {
                this.m_unk604.Set(this.m_targetGroup.GetX() + (this.m_targetGroup.GetWidthInTiles() << 8), this.m_targetGroup.GetY() + (this.m_targetGroup.GetWidthInTiles() << 8));
            }
        }

        public void AddChainedAttack(LogicGameObject target, int damage)
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();
            bool chainAttackOverride = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(31);

            this.m_value1192 = chainAttackOverride ? specialAbilityComponent.GetChainAttackDepth() : this.m_attackerData.GetChainAttackDepth();
            this.m_value1196 = chainAttackOverride ? specialAbilityComponent.GetChainAttackFactor() : this.m_attackerData.GetChainAttackFactor();

            this.m_value1176.Clear();
            this.m_value1176.Add(target);

            this.m_value1200 = 0;
            this.m_value1204 = this.GetChainAttackDistance();
            this.m_value1208 = damage;
            this.m_value1212 = damage;
            this.m_value1216 = chainAttackOverride
                ? specialAbilityComponent.GetChainAttackDamageReductionPercent()
                : this.m_attackerData.GetChainAttackDamageReductionPercent();
            this.m_value1220 = chainAttackOverride ? specialAbilityComponent.GetChainAttackDelay() : this.m_attackerData.GetChainAttackDelay();
            this.m_value1224 = this.m_value1220 + 64;
            this.m_value1228 = chainAttackOverride && specialAbilityComponent.IsChainAttackFrostOrStunEnabled();
            this.m_value1232 = this.GetStunOnHitTime(0);
            this.m_value1236 = this.GetFrostOnHitTime();
            this.m_value1240 = this.GetFrostOnHitPercent();
            this.m_value1248 = this.GetDamageMultiplierTarget();
            this.m_value1256 = this.GetDamageMultiplierPercent();
        }

        public int GetChainAttackDistance()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(31))
            {
                return specialAbilityComponent.GetChainAttackDistance();
            }

            return this.m_attackerData.GetChainAttackDistance();
        }

        public int GetStunOnHitTime(int statGetType)
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(54))
            {
                return specialAbilityComponent.GetStunOnHitTime(statGetType);
            }

            return 0;
        }

        public int GetFrostOnHitTime()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(13))
            {
                return specialAbilityComponent.GetFrostOnHitTime();
            }

            return this.m_attackerData.GetFrostOnHitTime();
        }

        public int GetFrostOnHitPercent()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(13))
            {
                return specialAbilityComponent.GetFrostOnHitPercent();
            }

            return this.m_attackerData.GetFrostOnHitPercent();
        }

        public LogicGameObject FindNewChainedTargetCloseBy(LogicGameObject gameObject, int distance)
        {
            this.m_enemyList.Clear();
            this.m_parent.GetGameObjectManager().GetGameObjects(this.m_enemyList, this.m_enemyFilter);

            LogicGameObject closestTarget = null;

            int minDistance = 0x7FFFFFFF;
            int maxHitpoints = 0;

            for (int i = 0, size = this.m_enemyList.Size(); i < size; i++)
            {
                LogicGameObject target = this.m_enemyList[i];

                if (target.IsHidden() || target.IsWall() || !this.CanAttackHeightCheck(target))
                {
                    continue;
                }

                if (target.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacter character = (LogicCharacter) target;
                    LogicCombatComponent combatComponent = character.GetCombatComponent();

                    if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 ||
                        combatComponent != null && (combatComponent.m_undergroundTime > 0 || combatComponent.m_value1288 != null))
                    {
                        continue;
                    }
                }

                if (this.m_value1176.IndexOf(target) != -1)
                {
                    continue;
                }

                int targetDistance = LogicGamePlayUtil.GetMinDistanceSq(gameObject, target);
                int targetMaxHitpoints = target.GetHitpointComponent().GetMaxHitpoints();

                if (targetDistance < minDistance || targetDistance == minDistance && maxHitpoints < targetMaxHitpoints)
                {
                    closestTarget = target;
                    minDistance = targetDistance;
                    maxHitpoints = targetMaxHitpoints;
                }
            }

            return minDistance < distance * distance ? closestTarget : null;
        }

        public LogicEffectData GetPreAttackEffect()
        {
            LogicSpecialAbilityComponent abilities = this.m_parent.GetSpecialAbilityComponent();

            return abilities != null && abilities.HasOverrideActive(32) ? abilities.GetPreAttackEffect() : this.m_attackerData.GetPreAttackEffect();
        }

        /// <summary>0x100B4A048. The hero's mode, damage stage and shared building effect take precedence in that order.</summary>
        public LogicEffectData GetAttackEffect()
        {
            int damageLevel = this.GetDamageLevel();
            LogicSpecialAbilityComponent abilities = this.m_parent.GetSpecialAbilityComponent();
            LogicEffectData effect = abilities != null && abilities.HasOverrideActive(14) ? abilities.GetAttackEffect() : this.m_attackerData.GetAttackEffect();

            if (this.m_parent.IsHero() && this.m_parent.GetMovementComponent()?.IsFlying() == true)
            {
                effect = this.m_attackerData.GetAltAttackEffect() ?? effect;
            }

            if (damageLevel == 1)
            {
                effect = this.m_attackerData.GetAttackEffectLv2() ?? effect;
            }
            else if (damageLevel == 2)
            {
                effect = this.m_attackerData.GetAttackEffectLv3() ?? effect;
            }

            if (this.m_parent is LogicBuilding building && building.GetBuildingData().GetShareHeroCombatData())
            {
                effect = this.m_attackerData.GetAttackEffectShared() ?? effect;
            }

            return effect;
        }

        // LogicCombatComponent::updateAttackEffect (0x100B4A510).
        public void UpdateAttackEffect(LogicEffectData effect, int idx)
        {
            if (effect == null)
            {
                return;
            }

            if (effect.GetTargeted())
            {
                this.m_parent.GetListener()?.PlayTargetedEffect(effect, this.m_targets[idx], this.m_value324);
                return;
            }

            LogicProjectileData projectile = this.GetProjectile(null, out _);

            if (projectile == null)
            {
                this.m_parent.GetListener()?.PlayEffect(effect, this.m_value324);
                return;
            }

            if (this.m_attackerData.GetTargetGroups())
            {
                this.m_value216.Set(this.m_unk604.m_x - this.m_parent.GetMidX(), this.m_unk604.m_y - this.m_parent.GetMidY());
            }
            else if (this.m_targets[idx] != null)
            {
                this.m_value216.Set(this.m_targets[idx].GetMidX() - this.m_parent.GetMidX(), this.m_targets[idx].GetMidY() - this.m_parent.GetMidY());
            }

            this.m_value216.Normalize((projectile.GetStartOffset() << 9) / 100);
            this.m_parent.GetListener()?.PlayEffect(effect, this.m_value216, this.m_value324);
        }

        // 0x100B3F828 and 0x100B43E9C. Other slots can still be using the same effect.
        private void StopLoopingAttackEffect(LogicGameObject target)
        {
            if (this.m_value200 != null && this.m_value200.GetLooping())
            {
                this.StopAttackEffectWithTarget(target);
            }
        }

        private void StopAttackEffectWithTarget(LogicGameObject target)
        {
            if (target != null && this.m_value200 != null)
            {
                this.m_parent.GetListener()?.StopEffectsWithTarget(this.m_value200, target);
            }

            this.m_parent.GetListener()?.StopEffects(this.GetPreAttackEffect());
        }

        /// <summary>0x100B468BC. The current attack may have started under an override that has since expired.</summary>
        public void StopAttackEffect()
        {
            if (this.m_value200 != null)
            {
                this.m_parent.GetListener()?.StopEffects(this.m_value200);
                this.m_value200 = null;
            }

            this.m_parent.GetListener()?.StopEffects(this.GetPreAttackEffect());
        }

        public LogicEffectData GetHitEffect()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(17))
            {
                return specialAbilityComponent.GetHitEffect();
            }

            return this.m_attackerData.GetHitEffect();
        }

        public LogicEffectData GetHitEffect2()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(17))
            {
                return null;
            }

            return this.m_attackerData.GetHitEffect2();
        }

        public int ApplyDamageMultipliers(int damage, LogicData target, int percent, LogicGameObject gameObject)
        {
            if (LogicCombatComponent.IsPreferredTarget(target, gameObject))
            {
                damage = percent * damage / 100;
            }

            if (damage < 0 && gameObject.IsHero())
            {
                return this.m_attackerData.GetHeroDamageMultiplier() * damage / 100;
            }

            return damage;
        }

        public void ApplyFrostOrStunOnHit(LogicGameObject gameObject, int stunTime, int frostTime, int frostPercent)
        {
            if (stunTime >= 1)
            {
                gameObject.Stun(stunTime >> 6);
            }

            if (frostTime >= 1)
            {
                gameObject.Freeze(frostTime >> 6, 0, frostPercent);
            }
        }

        public LogicProjectileData GetProjectile(LogicGameObject target, out bool specialAbilityProjectile)
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            specialAbilityProjectile = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(10);

            if (specialAbilityProjectile)
            {
                return specialAbilityComponent.GetProjectile();
            }

            bool altProjectile = this.m_useAltAttackMode[this.m_parent.GetLevel().GetLayoutIndex()];

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;

                if (character.GetIsOldSpecialAbilityActive() &&
                    character.GetCharacterData().GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE)
                {
                    altProjectile = true;
                }
            }

            return this.m_attackerData.GetProjectile(altProjectile, this.ChooseProjectileVariant(altProjectile, target));
        }

        public void IncreaseAttackCount()
        {
            this.m_hitCount += 1;
            this.m_value324 += 1;

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
                ((LogicCharacter) this.m_parent).GetCharacterData().GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE &&
                this.m_targets[0] != null && !this.IsInRange(this.m_targets[0], 100))
            {
                for (int i = 0; i < this.m_targetCount; i++)
                {
                    this.m_hitTime[i] = 0;

                    if (this.m_burstTime[i] != 0)
                    {
                        this.m_attackCooldownOverride[i] = this.GetCooldownSpeed();
                    }

                    this.m_burstTime[i] = 0;
                }

                this.m_readyForAttack = false;
                this.m_unk497 = false;

                this.RefreshTarget(true);
            }
        }

        public int GetDamage(int statGetType)
        {
            int damage = this.GetRawDamage();
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(4))
            {
                damage = specialAbilityComponent.GetDamage(statGetType);
            }

            int attackSpeed = this.m_attackerData.GetAttackSpeed() + this.m_attackerData.GetAttackCooldownOverride();

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;
                LogicCharacterData characterData = character.GetCharacterData();

                if (character.GetIsOldSpecialAbilityActive() && characterData.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE)
                {
                    int abilityDamage = characterData.GetSpecialAbilityAttribute3(character.GetUpgradeLevel());

                    if (abilityDamage != 0)
                    {
                        damage = 100 * abilityDamage;
                    }
                }

                if (character.GetHitpointComponent().GetTeam() == 0)
                {
                    for (int i = 0; i < character.GetValue480().Size(); i++)
                    {
                        LogicCharacterItemData itemData = character.GetValue480()[i];

                        if (itemData != null)
                        {
                            damage += LogicGamePlayUtil.DPSToSingleHit(itemData.GetDPS(character.GetValue496()[i]), attackSpeed);
                        }
                    }
                }
            }
            else if (this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
            {
                LogicBuilding building = (LogicBuilding) this.m_parent;
                int miniLevel = building.GetMiniLevel();

                if (miniLevel >= 0)
                {
                    LogicMiniLevelData miniLevelData = building.GetBuildingData().GetMiniLevelData();
                    bool altAttackMode = this.m_useAltAttackMode[this.m_parent.GetLevel().GetLayoutIndex()];

                    int dps = miniLevelData.GetDPS(miniLevel);

                    if (!this.m_attackerData.GetMultiTargets(altAttackMode))
                    {
                        if (altAttackMode)
                        {
                            dps = miniLevelData.GetAltDPS(miniLevel);
                            attackSpeed = this.m_attackerData.GetAltAttackSpeed() + this.m_attackerData.GetAttackCooldownOverride();
                        }
                        else if (this.GetIsIncreasingDamage())
                        {
                            int damageLevel = this.GetDamageLevel();

                            if (damageLevel == 2)
                            {
                                dps = miniLevelData.GetDPSLv3(miniLevel);
                            }
                            else if (damageLevel == 1)
                            {
                                dps = miniLevelData.GetDPSLv2(miniLevel);
                            }
                        }
                    }

                    damage += LogicGamePlayUtil.DPSToSingleHit(dps, attackSpeed);
                }
            }

            int boostDamage = this.GetPositiveBoostPercentage() * damage / 100;
            int slowDamage = this.m_slowTime >= 1 ? this.m_slowDamage * damage / 100 : 0;
            int extraDamage = this.m_damageBoostPercentage * damage / 100;

            if (specialAbilityComponent != null)
            {
                if (specialAbilityComponent.HasOverrideActive(40))
                {
                    damage += specialAbilityComponent.GetExtraDamageFlat();
                }

                if (specialAbilityComponent.HasOverrideActive(39) && this.m_targets[0] != null && this.m_targets[0].GetData() == specialAbilityComponent.GetExtraDamageTarget())
                {
                    damage += specialAbilityComponent.GetExtraDamagePercentageAgainstTarget() * damage / 100;
                }
            }

            damage += boostDamage + slowDamage + extraDamage;

            LogicBattleModifierData battleModifierData = this.m_parent.GetLevel().GetGameMode().GetBattleModifierData();

            return battleModifierData != null ? battleModifierData.ApplyDamage(this.m_parent, damage) : damage;
        }

        public int GetChainShootingDistance()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(22))
            {
                return specialAbilityComponent.GetChainShootingDistance();
            }

            return this.m_attackerData.GetChainShootingDistance();
        }

        public bool IsBoostedPositively()
        {
            return this.m_boostTime[0] > 0 || this.m_boostTime[1] > 0 || this.m_boostTime[2] > 0;
        }

        public bool IsPenetratingProjectile()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(41) || this.m_attackerData.IsPenetratingProjectile();
        }

        public int GetDamageBoostPercentTotal()
        {
            int percentage = this.GetPositiveBoostPercentage();

            if (this.m_slowTime >= 1)
            {
                percentage += this.m_slowDamage;
            }

            return this.m_damageBoostPercentage + percentage;
        }

        public int ApplyDamageReductionToStorages(int damage, LogicGameObject gameObject)
        {
            if (this.m_attackerData.GetDamageReductionToStorages() == 0 || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return damage;
            }

            LogicBuildingData buildingData = (LogicBuildingData) gameObject.GetData();

            if (buildingData.GetMaxStoredDarkElixir(0) <= 0 && buildingData.GetMaxStoredElixir(0) <= 0 && buildingData.GetMaxStoredGold(0) <= 0 &&
                !buildingData.IsTownHall() && !buildingData.IsTownHallVillage2() && !buildingData.IsOutpost())
            {
                return damage;
            }

            return LogicMath.Max(100 - this.m_attackerData.GetDamageReductionToStorages(), 0) * damage / 100;
        }

        public void ReflectionHit(LogicGameObject gameObject)
        {
            if (gameObject == null || this.m_hitTime[0] < this.GetTotalAttackTime() || !gameObject.IsAlive() || !this.m_parent.IsAlive())
            {
                return;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();
            bool reflectsDamage = this.m_attackerData.GetReflectsDamage();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(23))
            {
                reflectsDamage = specialAbilityComponent.GetReflectsDamage();
            }

            if (reflectsDamage && this.CanAttackHeightCheck(gameObject) && this.IsInRange(gameObject, 100) && gameObject.IsValidTarget272())
            {
                this.m_targets[0] = gameObject;
                this.Hit(0, true);
                this.m_targets[0] = null;
                this.m_hitTime[0] = 0;
            }
        }

        public bool SetMovementOverride(int x, int y)
        {
            this.m_value1320 = null;
            this.m_targetOverride = null;
            this.m_targets[0] = null;

            if (this.m_parent.GetMidX() == x && this.m_parent.GetMidY() == y)
            {
                return true;
            }

            this.m_value1312 = true;

            if ((this.m_readyForAttack || this.m_attackCooldownOverride[0] >= 1) && this.m_waitIdleTime <= 0)
            {
                this.StopAttack();
            }

            LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

            movementComponent.MoveTo(x, y, true);

            if (movementComponent.GetMovementSystem().NotMoving())
            {
                return false;
            }

            if (!movementComponent.HasPermanentJumping())
            {
                LogicGameObject obstacle = movementComponent.GetMovementSystem().GetBlockingObstacle();

                if (obstacle != null && obstacle.IsWall() && (!movementComponent.CanJump() || obstacle.GetSpellTimer() <= 0))
                {
                    this.SetTargetOverride(obstacle, 1);
                    this.m_value1320 = new LogicVector2(x, y);
                }
            }

            LogicLevel level = this.m_parent.GetLevel();
            LogicArrayList<LogicGameObject> slaves = this.m_parent.GetSlaves();

            if (slaves != null && level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("MovementOverrideForPets", true))
            {
                for (int i = 0; i < slaves.Size(); i++)
                {
                    LogicGameObject slave = slaves[i];

                    if (!this.m_value1312 || slave == null || slave.GetCombatComponent() == null)
                    {
                        continue;
                    }

                    if (!slave.IsFlying() && !level.GetTileMap(level.GetCurrentStage()).IsPassablePathFinder(slave.GetMidX() >> 8, slave.GetMidY() >> 8))
                    {
                        continue;
                    }

                    LogicCombatComponent combatComponent = slave.GetCombatComponent();

                    if (!combatComponent.m_value1312)
                    {
                        if (combatComponent.m_targets[0] != null)
                        {
                            LogicGameObject target = combatComponent.m_originalTarget != null ? this.m_originalTarget : combatComponent.m_targets[0];
                            int distance = combatComponent.m_value840 + slave.GetMovementComponent().GetAttackDist(target);

                            if (distance * distance >= LogicGamePlayUtil.GetDistSqFromMaster(slave.IsFlying(), combatComponent.m_targets[0], this.m_parent))
                            {
                                continue;
                            }
                        }

                        if (!slave.IsFlying() && !this.m_parent.GetTileMap().IsPassablePathFinder(x >> 8, y >> 8))
                        {
                            continue;
                        }
                    }

                    combatComponent.SetMovementOverride(x, y);
                }
            }

            return true;
        }

        public bool SearchFightWithGroupsTarget(int idx, LogicGameObject prevTarget)
        {
            if (this.m_value836 == 0)
            {
                this.FindGroups(true);
                this.m_value836 = LogicDataTables.GetGlobals().GetForgetTargetTime();
            }

            this.m_targetGroupEnemyList.Clear();
            this.m_groupWeights.Clear();
            this.m_targetGroupEnemyList.EnsureCapacity(this.m_enemyList.Size());
            this.m_groupWeights.EnsureCapacity(this.m_enemyList.Size());

            this.m_value706 = false;

            int attackRange = this.GetAttackRange(this.m_parent.GetLevel().GetLayoutIndex(), false);
            int maxWeight = 0;
            int totalWeight = 0;
            int fightingWeight = 0;
            bool attacksWall = false;

            LogicGameObject bestTarget = null;

            for (int i = 0; i < this.m_targetGroups.Size(); i++)
            {
                LogicGameObject gameObject = this.m_targetGroups[i];
                int weight = 1;

                if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacterData data = ((LogicCharacter) gameObject).GetCharacterData();

                    weight = this.GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
                    totalWeight += weight;
                }

                LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                if (combatComponent == null || combatComponent.m_targets[0] == null)
                {
                    continue;
                }

                LogicGameObject target = combatComponent.m_targets[0];

                attacksWall |= target.IsWall();
                fightingWeight += weight;

                if (target.IsWall())
                {
                    target = combatComponent.m_originalTarget;

                    if (target == null ||
                        target.GetDistanceSquaredTo(combatComponent.m_targets[0]) > (attackRange - 512) * (attackRange - 512) &&
                        target.GetDistanceSquaredTo(this.m_parent) > attackRange * attackRange)
                    {
                        continue;
                    }
                }

                int index = this.m_targetGroupEnemyList.IndexOf(target);

                if (index == -1)
                {
                    this.m_targetGroupEnemyList.Add(target);
                    this.m_groupWeights.Add(weight);
                }
                else
                {
                    weight += this.m_groupWeights[index];
                    this.m_groupWeights[index] = weight;
                }

                if (weight > maxWeight)
                {
                    maxWeight = weight;
                    bestTarget = target;
                }
            }

            if (bestTarget == null && attacksWall)
            {
                for (int i = 0; i < this.m_targetGroups.Size(); i++)
                {
                    LogicGameObject gameObject = this.m_targetGroups[i];
                    int weight = 1;

                    if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        LogicCharacterData data = ((LogicCharacter) gameObject).GetCharacterData();

                        weight = this.GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
                    }

                    LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                    if (combatComponent == null || combatComponent.m_targets[0] == null)
                    {
                        continue;
                    }

                    int index = this.m_targetGroupEnemyList.IndexOf(combatComponent.m_targets[0]);

                    if (index == -1)
                    {
                        this.m_targetGroupEnemyList.Add(combatComponent.m_targets[0]);
                        this.m_groupWeights.Add(weight);
                    }
                    else
                    {
                        weight += this.m_groupWeights[index];
                        this.m_groupWeights[index] = weight;
                    }

                    if (weight > maxWeight)
                    {
                        maxWeight = weight;
                        bestTarget = combatComponent.m_targets[0];
                    }
                }
            }

            if (bestTarget != null)
            {
                int minWeight = this.m_attackerData.GetTargetGroupsMinWeight();

                if (!LogicDataTables.GetGlobals().WardenWaitsForGroupRetargeting() || totalWeight < minWeight || fightingWeight >= minWeight)
                {
                    this.SelectTarget(bestTarget, idx);
                }
                else if (this.IsInRange(bestTarget, 100))
                {
                    this.SelectTarget(bestTarget, idx);
                    this.m_value706 = true;
                }

                return true;
            }

            int groupRefreshInterval = this.m_parent.GetLevel().GetLiveGlobalManager().GetWardenGroupRefreshInterval();

            if (groupRefreshInterval >= 1 && this.m_targetGroups.Size() == 0)
            {
                this.m_value836 = LogicMath.Min(this.m_value836, groupRefreshInterval);
            }

            if (prevTarget != null && this.m_alertTime <= 0 && prevTarget.IsAlive() && this.IsInRange(prevTarget, 100) && (attacksWall || !prevTarget.IsWall()))
            {
                this.SelectTarget(prevTarget, idx);
                return true;
            }

            return false;
        }

        public LogicGameObject SelectHealTarget()
        {
            if (this.m_healerTargetWeights == null)
            {
                this.m_healerTargetWeights = new int[625];
            }

            Array.Clear(this.m_healerTargetWeights, 0, 625);

            this.m_enemyList.Clear();
            this.m_parent.GetGameObjectManager().GetGameObjects(this.m_enemyList, this.m_enemyFilter);

            int cloneWeightPercent = LogicDataTables.GetGlobals().GetCloneHealerWeightPercent();

            for (int i = 0; i < this.m_enemyList.Size(); i++)
            {
                LogicGameObject gameObject = this.m_enemyList[i];
                LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();
                LogicCombatComponent combatComponent = gameObject.GetCombatComponent();
                LogicMovementComponent movementComponent = gameObject.GetMovementComponent();

                if (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER || !gameObject.IsAlive() ||
                    hitpointComponent != null && hitpointComponent.GetImmortality() > 0 || gameObject.IsSiegeMachine() ||
                    gameObject.GetData() == this.m_parent.GetData() || !gameObject.IsValidTarget272() || !this.CanAttackHeightCheck(gameObject) ||
                    combatComponent != null && (combatComponent.m_master != null || combatComponent.GetDamage(0) < 0) ||
                    movementComponent != null && movementComponent.GetMovementSystem().GetValue136() < 1)
                {
                    continue;
                }

                int tileX = gameObject.GetMidX() >> 10;
                int tileY = gameObject.GetMidY() >> 10;

                if ((uint) tileX < 25 && (uint) tileY < 25)
                {
                    LogicCharacter character = (LogicCharacter) gameObject;
                    int weight = character.GetCharacterData().GetHealerWeight();

                    if (character.GetIsClonedUnit())
                    {
                        weight = LogicMath.Max(weight * cloneWeightPercent / 100, 1);
                    }

                    weight = weight / 2 + 1;

                    // The upper half counts everybody on the tile, the lower half only those who need healing.
                    this.m_healerTargetWeights[tileX + 25 * tileY] += weight << 16;

                    if (hitpointComponent != null && (hitpointComponent.GetHitpoints() != hitpointComponent.GetMaxHitpoints() || hitpointComponent.IsDamagedRecently(30)))
                    {
                        this.m_healerTargetWeights[tileX + 25 * tileY] += weight;
                    }
                }
            }

            LogicGameObject currentTarget = this.m_targets[0];
            int currentTile = -1;

            if (currentTarget != null && currentTarget.IsValidTarget272())
            {
                int tileX = currentTarget.GetMidX() >> 10;
                int tileY = currentTarget.GetMidY() >> 10;

                if ((uint) tileX < 25 && (uint) tileY < 25)
                {
                    currentTile = tileX + 25 * tileY;
                }
            }
            else
            {
                currentTarget = null;
            }

            int attackRange = this.m_attackerData.GetAttackRange(false);
            int midX = this.m_parent.GetMidX();
            int midY = this.m_parent.GetMidY();
            int currentDistance = currentTile >= 0
                ? LogicMath.GetRadius((((currentTile % 25) << 10) | 512) - midX, (((currentTile / 25) << 10) | 512) - midY)
                : LogicMath.GetRadius(-7168, 512);

            currentDistance = LogicMath.Max(currentDistance - attackRange, 0) >> 9;

            int bestBenefit = (currentTile >= 0 ? this.GetBenefit(currentTile) : 0) - (currentDistance + ((currentDistance * currentDistance) >> 2));
            int maxDistance = LogicMath.Max(LogicMath.GetRadius(-25088, 512) - attackRange, 0) >> 9;
            int bestTotalBenefit = -(maxDistance + ((maxDistance * maxDistance) >> 2));

            bestBenefit += bestBenefit >= 1 ? (bestBenefit >> 1) + 1 : 1;

            int bestTile = -1;
            int bestTotalTile = -1;

            for (int i = 0; i < 625; i++)
            {
                int distance = LogicMath.GetRadius((((i % 25) << 10) | 512) - midX, (((i / 25) << 10) | 512) - midY);

                distance = LogicMath.Max(distance - attackRange, 0) >> 9;
                distance += (distance * distance) >> 2;

                int totalWeight = this.m_healerTargetWeights[i] >> 16;
                int totalBenefit = LogicMath.Min(totalWeight, 20) - distance;

                if (totalWeight > 1 && totalBenefit > bestTotalBenefit)
                {
                    bestTotalBenefit = totalBenefit;
                    bestTotalTile = i;
                }

                int benefit = this.GetBenefit(i);

                if (benefit > 0 && benefit - distance > bestBenefit)
                {
                    bestBenefit = benefit - distance;
                    bestTile = i;
                }
            }

            if (bestTile < 0)
            {
                if (currentTarget != null)
                {
                    return currentTarget;
                }

                bestTile = bestTotalTile;

                if (bestTile < 0)
                {
                    return null;
                }
            }

            int centerX = ((bestTile % 25) << 10) | 512;
            int centerY = ((bestTile / 25) << 10) | 512;
            int maxWeight = 0;
            int minDistance = 0x7FFFFFFF;

            LogicGameObject bestTarget = null;

            for (int i = 0; i < this.m_enemyList.Size(); i++)
            {
                LogicGameObject gameObject = this.m_enemyList[i];
                LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();
                LogicCombatComponent combatComponent = gameObject.GetCombatComponent();
                LogicMovementComponent movementComponent = gameObject.GetMovementComponent();

                if (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER || !gameObject.IsAlive() || hitpointComponent == null ||
                    hitpointComponent.GetImmortality() > 0 || gameObject.IsSiegeMachine() || !this.CanAttackHeightCheck(gameObject) || !gameObject.IsValidTarget272() ||
                    combatComponent != null && (combatComponent.m_master != null || combatComponent.GetDamage(0) < 0) ||
                    movementComponent != null && movementComponent.GetMovementSystem().GetValue136() < 1)
                {
                    continue;
                }

                LogicCharacter character = (LogicCharacter) gameObject;
                int weight = character.GetCharacterData().GetHealerWeight();

                if (character.GetIsClonedUnit())
                {
                    weight = weight * cloneWeightPercent / 100;
                }

                if (weight == 0)
                {
                    continue;
                }

                int tileX = gameObject.GetMidX() >> 10;
                int tileY = gameObject.GetMidY() >> 10;

                if ((uint) tileX < 25 && (uint) tileY < 25)
                {
                    int distance = LogicMath.Abs((tileX << 10) - centerX + 512) + LogicMath.Abs((tileY << 10) - centerY + 512);

                    if (distance != 0)
                    {
                        weight /= 4 * distance;
                    }

                    if (hitpointComponent.GetHitpoints() == hitpointComponent.GetMaxHitpoints() && !hitpointComponent.IsDamagedRecently(30))
                    {
                        weight >>= 2;
                    }

                    weight = LogicMath.Max(weight, 1);
                }
                else
                {
                    weight = 1;
                }

                if (weight >= maxWeight)
                {
                    this.m_rangePosition.m_x = centerX - gameObject.GetMidX();
                    this.m_rangePosition.m_y = centerY - gameObject.GetMidY();

                    int distanceSquared = this.m_rangePosition.GetLengthSquared();

                    if (weight > maxWeight || distanceSquared < minDistance)
                    {
                        maxWeight = weight;
                        minDistance = distanceSquared;
                        bestTarget = gameObject;
                    }
                }
            }

            return bestTarget;
        }

        public LogicGameObject SelectClosestTargetGO()
        {
            this.m_preferredTargetList.Clear();
            this.m_value288.Clear();
            this.m_targetList.Clear();
            this.m_enemyList.Clear();

            this.m_parent.GetGameObjectManager().GetGameObjects(this.m_enemyList, this.m_enemyFilter);

            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicGameObject closestTarget = null;

            int minDistance = 0x7FFFFFFF;

            for (int i = 0; i < this.m_enemyList.Size(); i++)
            {
                LogicGameObject gameObject = this.m_enemyList[i];

                if (gameObject.IsHidden() || gameObject.IsInvisible() && !this.ShouldTargetFriendlyUnits() || !this.CanAttackHeightCheck(gameObject) ||
                    !gameObject.IsValidTarget272() || gameObject.IsWall() && !((LogicBuilding) gameObject).IsConnectedWall())
                {
                    continue;
                }

                int distance;

                if (!globals.MorePreciseTargetSelection() || globals.MovingUnitsUseSimpleSelect() && this.m_parent.GetMovementComponent() != null)
                {
                    int distanceX = (gameObject.GetMidX() - this.m_parent.GetMidX()) >> 9;
                    int distanceY = (gameObject.GetMidY() - this.m_parent.GetMidY()) >> 9;

                    distance = distanceX * distanceX + distanceY * distanceY;
                }
                else
                {
                    distance = this.GetDistanceSquaredTo(gameObject);
                }

                if (distance < minDistance || closestTarget == null)
                {
                    closestTarget = gameObject;
                    minDistance = distance;
                }
            }

            return closestTarget;
        }

        public void UpdateTargetLists(LogicGameObject gameObject, int cost)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicData preferredTarget = this.GetPreferredTarget();
            LogicTargetList targetList;

            int charVersusCharRadius = globals.GetCharVersusCharRadiusForAttacker();

            if (!globals.MorePreciseTargetSelection() || globals.MovingUnitsUseSimpleSelect() && this.m_parent.GetMovementComponent() != null)
            {
                charVersusCharRadius /= 512;
            }

            bool closeCharacter = gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER && charVersusCharRadius * charVersusCharRadius > cost;

            if (this.m_master == null)
            {
                LogicProjectileData projectileData = this.GetProjectile(null, out _);

                if (projectileData != null && projectileData.GetPullTarget())
                {
                    targetList = gameObject.IsSiegeMachine() ? this.m_value288 : this.m_targetList;
                }
                else
                {
                    bool forceRetaliation = false;

                    if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        LogicCharacter character = (LogicCharacter) this.m_parent;

                        forceRetaliation = character.GetCharacterData().GetForceRetaliation() && (!character.GetValue391() || character.GetAbilityTime() < 1);
                    }

                    if (!forceRetaliation && (preferredTarget != null || this.m_attackerData.GetPreferHeroes()))
                    {
                        targetList = this.GetTargetList(gameObject);
                    }
                    else if ((forceRetaliation || this.m_alertTime > 0) && closeCharacter && gameObject.GetMovementComponent() != null &&
                             !gameObject.GetMovementComponent().GetPatrolEnabled())
                    {
                        targetList = this.m_alertTime >= 1 ? this.m_preferredTargetList : this.m_targetList;
                    }
                    else
                    {
                        targetList = forceRetaliation ? this.GetTargetList(gameObject) : this.m_value288;
                    }
                }
            }
            else if (!this.m_master.IsValidTarget272())
            {
                targetList = this.GetTargetList(gameObject);
            }
            else
            {
                bool preferMasterTarget = this.m_attackerData.GetPreferMasterTarget() || this.m_value1296;

                if (preferredTarget != null || this.m_attackerData.GetPreferHeroes() || preferMasterTarget)
                {
                    targetList = this.GetTargetList(gameObject);

                    if (!preferMasterTarget || !this.m_attackerData.GetPreferHeroes())
                    {
                        targetList = targetList == this.m_targetList ? this.m_preferredTargetList : this.m_targetList;
                    }
                }
                else if (this.m_alertTime >= 1 && closeCharacter && gameObject.GetMovementComponent() != null && !gameObject.GetMovementComponent().GetPatrolEnabled())
                {
                    targetList = this.m_preferredTargetList;
                }
                else
                {
                    targetList = this.m_targetList;
                }

                if (this.m_master.GetCombatComponent().m_targets[0] == gameObject)
                {
                    cost = 0;
                }
                else
                {
                    int distance = this.m_value840 + this.m_parent.GetMovementComponent().GetAttackDist(gameObject);

                    cost = LogicGamePlayUtil.GetDistSqFromMaster(this.m_parent.IsFlying(), gameObject, this.m_master);

                    if (distance * distance < cost)
                    {
                        targetList = this.m_value288;
                    }
                }
            }

            targetList.AddCandidate(gameObject, cost);
        }

        public bool IsPreferredTarget(LogicGameObject gameObject)
        {
            if (LogicCombatComponent.IsPreferredTarget(this.GetPreferredTarget(), gameObject))
            {
                return true;
            }

            if (this.m_attackerData.GetPreferHeroes() &&
                (gameObject.IsHero() || this.m_master != null && gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER))
            {
                return true;
            }

            if (this.m_attackerData.GetPreferMasterTarget() || this.m_value1296)
            {
                return this.m_master != null && this.m_master.GetCombatComponent().m_targets[0] == gameObject;
            }

            return false;
        }

        public void SetData(LogicAttackerItemData data, int damagePercentage)
        {
            this.m_attackerData = data;
            this.m_prepareSpeed = data.GetPrepareSpeed();
            this.m_damage = data.GetDamage(0) * damagePercentage / 100;
            this.m_preferredTarget = data.GetPreferredTargetData();
            this.m_preferredTargetDamageMod = 100 * data.GetPreferredTargetDamageMod();
            this.m_preferredTargetNotTargeting = data.GetPreferredTargetNoTargeting();
            this.m_unk502 = true;
            this.m_summonCooldownTime = data.GetSummonCooldown() / 8;
            this.m_wakeUpTime = data.GetWakeUpSpeed();
            this.m_spawnOnAttack = data.GetSpawnOnAttack();

            if (data.GetFightWithGroups() && this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                this.m_groupNoDamageMod = true;
                this.m_attackWithGroups = true;
                this.m_targetGroupsRadius = data.GetTargetGroupsRadius();
            }

            if (data.HasAlternativeAttackMode())
            {
                this.m_hasAltAttackMode = true;
            }

            this.m_targetCount = data.GetNumMultiTargets(this.m_useAltAttackMode[this.m_parent.GetLevel().GetLayoutIndex()]);

            if (data.GetAmmoCount() >= 1)
            {
                int time = LogicMath.Max(this.GetFiringSpeed() / 64, 1);

                this.m_ammoReloadingTotalTime = time;
                this.m_ammoReloadingTime = time;
            }

            if (this.GetDamage(0) > 0 || data.GetShockwavePushStrength() != 0 || data.GetDamage2() >= 1)
            {
                this.m_enemyFilter.PassEnemyOnly(this.m_parent);
            }
            else
            {
                this.m_enemyFilter.PassFriendlyOnly(this.m_parent);
            }

            this.m_value685 = data.GetActivateCombatOnDamageTaken() <= 0 && data.GetActivateAfterSeconds() < 1;
            this.m_value1164 = 0;

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && this.m_parent.GetHitpointComponent().GetTeam() == 0)
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;

                for (int i = 0; i < character.GetValue480().Size(); i++)
                {
                    LogicCharacterItemData itemData = character.GetValue480()[i];

                    if (itemData != null)
                    {
                        this.m_value1164 += itemData.GetAttackSpeedPercentage(character.GetValue496()[i]);
                    }
                }
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();
            bool retargetAfterHit = data.GetRetargetAfterHit();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(56))
            {
                retargetAfterHit = specialAbilityComponent.GetRetargetAfterHit();
            }

            if (retargetAfterHit && this.m_parent.IsSiegeMachine())
            {
                this.m_value690 = true;
            }
        }

        public void RotateAimAngle(int count, int layout, bool draft)
        {
            if (this.m_attackerData.GetTargetingConeAngle() != 0)
            {
                int[] aimAngle = draft ? this.m_draftAimAngle : this.m_aimAngle;
                int angle = aimAngle[layout] + count;

                if (angle > 359)
                {
                    angle -= 360;
                }

                if (angle < 0)
                {
                    angle += 360;
                }

                aimAngle[layout] = angle;
            }
        }

        public void ClearTarget()
        {
            for (int i = 0; i < this.m_targetCount; i++)
            {
                this.m_targets[i] = null;
            }

            this.m_originalTarget = null;
        }

        public void ClearBoosts()
        {
            for (int i = 0; i < 3; i++)
            {
                this.m_boostTime[i] = 0;
                this.m_boostDamage[i] = 0;
            }

            this.m_slowTime = 0;
            this.m_slowDamage = 0;
            this.m_attackSpeedBoost = 0;
            this.m_attackSpeedBoostTime = 0;
            this.m_value1024 = 0;
            this.m_value1028 = 0;
        }

        /// <summary>Boosts one of three slots, or slows down when the slot is -1. Slots do not add up: the biggest counts.</summary>
        public void Boost(int damage, int attackSpeedBoost, int time, int slot)
        {
            if (slot == -1)
            {
                if (damage < 0)
                {
                    int slowDamage = LogicMath.Max(damage, -100);

                    if (slowDamage < this.m_slowDamage || slowDamage == this.m_slowDamage && this.m_slowTime < time)
                    {
                        this.m_slowDamage = slowDamage;
                        this.m_slowTime = time;
                    }
                }

                if (attackSpeedBoost < 0)
                {
                    int slowAttackSpeed = LogicMath.Max(attackSpeedBoost, -100);

                    if (slowAttackSpeed < this.m_value1024 || slowAttackSpeed == this.m_value1024 && this.m_value1028 < time)
                    {
                        this.m_value1024 = slowAttackSpeed;
                        this.m_value1028 = time;
                    }
                }
            }
            else
            {
                if (damage >= 1 && (this.m_boostDamage[slot] < damage || this.m_boostDamage[slot] == damage && this.m_boostTime[slot] < time))
                {
                    this.m_boostDamage[slot] = damage;
                    this.m_boostTime[slot] = time;
                }

                if (attackSpeedBoost >= 1 &&
                    (this.m_attackSpeedBoost < attackSpeedBoost || this.m_attackSpeedBoost == attackSpeedBoost && this.m_attackSpeedBoostTime < time))
                {
                    this.m_attackSpeedBoost = attackSpeedBoost;
                    this.m_attackSpeedBoostTime = time;
                }
            }
        }

        public int GetPositiveBoostPercentage()
        {
            return LogicMath.Max(LogicMath.Max(LogicMath.Max(this.m_boostDamage[0], this.m_boostDamage[1]), this.m_boostDamage[2]), 0);
        }

        public int GetPositiveBoostPercentage(int slot)
        {
            return this.m_boostTime[slot] < 1 ? 0 : this.m_boostDamage[slot];
        }

        public int GetRawDamage()
        {
            bool altAttackMode = this.m_useAltAttackMode[this.m_parent.GetLevel().GetLayoutIndex()];

            if (this.m_attackerData.GetMultiTargets(altAttackMode))
            {
                return this.m_attackerData.GetDamage(0);
            }

            if (altAttackMode)
            {
                return this.m_attackerData.GetAltDamage(0);
            }

            if (this.GetIsIncreasingDamage())
            {
                int damageLevel = this.GetDamageLevel();

                if (damageLevel != 0)
                {
                    return this.m_attackerData.GetDamage(damageLevel);
                }
            }

            return this.m_damage;
        }

        public int GetDPS(int statGetType)
        {
            return LogicGamePlayUtil.SingleHitToDPS(this.GetDamage(statGetType), this.GetTotalAttackSpeed());
        }

        public int GetTotalAttackSpeed()
        {
            return this.GetFiringSpeed() + this.GetCooldownSpeed();
        }

        public void UnLoadAmmo()
        {
            this.m_ammo = 0;
            this.GetParentListener()?.RefreshState();
        }

        public int ChooseProjectileVariant(bool alt, LogicGameObject target)
        {
            if (target == null || target.GetHitpointComponent() == null)
            {
                return 0;
            }

            LogicArrayList<int> variantByTargetMaxHP = this.m_attackerData.GetProjectileVariantByTargetMaxHP();

            int targetMaxHP = target.GetHitpointComponent().GetMaxHitpoints();
            int count = LogicMath.Min(variantByTargetMaxHP.Size(), this.m_attackerData.GetNumProjectileVariants(alt));

            for (int i = 0; i < count; i++)
            {
                if (targetMaxHP < 100 * variantByTargetMaxHP[i])
                {
                    return i;
                }
            }

            return variantByTargetMaxHP.Size();
        }

        public void SetRefreshTargetDelay(int idx, int delay)
        {
            this.m_attackDelay[idx] = delay;
            this.m_targets[idx] = null;
            this.m_originalTarget = null;
        }

        public int GetBenefit(int idx)
        {
            int x = idx % 25;
            int y = idx / 25;
            int benefit = (ushort) this.m_healerTargetWeights[idx];

            if (y > 0)
            {
                benefit += (ushort) this.m_healerTargetWeights[idx - 25] >> 2;
            }

            if (y < 24)
            {
                benefit += (ushort) this.m_healerTargetWeights[idx + 25] >> 2;
            }

            if (x > 0)
            {
                benefit += (ushort) this.m_healerTargetWeights[idx - 1] >> 2;
            }

            if (x < 24)
            {
                benefit += (ushort) this.m_healerTargetWeights[idx + 1] >> 2;
            }

            return LogicMath.Min(benefit >> 1, 20);
        }

        public void SetUntargettable(int ms)
        {
            this.m_undergroundTime = ms;
        }

        public LogicVector2 GetCustomTargetSelectionPosition()
        {
            return this.m_targetGroups.Size() <= 0 && this.m_burstTime[0] < 1 ? null : this.m_targetGroupPosition;
        }

        public void SetDamageBoostPercentage(int percentage)
        {
            this.m_damageBoostPercentage = percentage;
        }

        public void SetWaitIdleTime(int time)
        {
            this.m_waitIdleTime = time;
        }

        public LogicGameObject ActivateHeroDeathAbility()
        {
            LogicCharacter pet = (LogicCharacter) this.m_parent;
            LogicPetData petData = (LogicPetData) pet.GetData();
            LogicSpecialAbilityComponent specialAbilityComponent = pet.GetSpecialAbilityComponent();

            int upgradeLevel = pet.GetUpgradeLevel();

            if (specialAbilityComponent != null)
            {
                specialAbilityComponent.ProcessMasterDeath();
            }

            int heroDeathAbilityLevel = petData.GetHeroDeathAbilityLevel(upgradeLevel);

            if (heroDeathAbilityLevel < 1)
            {
                return null;
            }

            LogicSpellData spellData = petData.GetHeroDeathAbilitySpell();

            if (petData.GetHeroDeathAbilityType() == 0)
            {
                if (spellData != null)
                {
                    int spellLevel = heroDeathAbilityLevel != 1 ? LogicMath.Min(heroDeathAbilityLevel - 1, spellData.GetUpgradeLevelCount() - 1) : 0;

                    if (spellData.GetRadius(spellLevel) == 0)
                    {
                        pet.GetLevel().BoostCharacter(pet, spellData.GetSpeedBoost(spellLevel), spellData.GetSpeedBoost2(spellLevel), spellData.GetDamageBoostPercent(spellLevel),
                                                      spellData.GetAttackSpeedBoost(spellLevel), spellData.GetBoostTimeMS(spellLevel) / 16, spellData.GetBoostLinkedToPoison(), 2, 2);
                    }
                }

                return null;
            }

            if (petData.GetHeroDeathAbilityType() == 1)
            {
                LogicProjectileData projectileData = spellData != null ? petData.GetAttackerItemData(upgradeLevel).GetProjectile(true, 0) : null;

                if (projectileData != null && this.m_master != null)
                {
                    int midX = pet.GetMidX();
                    int midY = pet.GetMidY();

                    LogicProjectile projectile = (LogicProjectile) LogicGameObjectFactory.CreateGameObject(projectileData, pet.GetLevel(), pet.GetVillageType(), pet.GetStage());

                    projectile.SetInitialPosition(pet, midX, midY);
                    projectile.SetTarget(midX, midY, this.m_hitCount, this.m_master, false);

                    pet.GetGameObjectManager().AddGameObject(projectile, -1);

                    this.IncreaseAttackCount();

                    LogicCharacter hero = pet.GetValue472();

                    if (hero != null && (hero.GetSpawnDelay() > 0 || hero.GetSpawnIdleTime() >= 1))
                    {
                        hero.SetInitialPosition(midX, midY);
                        hero.SetSpawnDelay(1);
                        hero.ActivateSpecialAbility(false, false);

                        if (hero.GetSpecialAbilityComponent() != null)
                        {
                            hero.GetSpecialAbilityComponent().ProcessMasterDeath();
                        }

                        if (hero.GetCombatComponent().m_master != null)
                        {
                            hero.GetCombatComponent().m_master.AddSlave(hero);
                        }

                        hero.GetMovementComponent().GetMovementSystem().SetDirection(pet.GetDirection());

                        LogicSpell.ApplyActiveSpells(hero);
                    }

                    pet.GetHitpointComponent().ForceKill();
                    pet.SetSpawnDelay(3600000);
                }

                return null;
            }

            if (petData.GetHeroDeathAbilityType() != 2)
            {
                return null;
            }

            LogicArrayList<LogicGameObject> characters = pet.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
            LogicGameObject closestHero = null;

            int minDistance = 0x7FFFFFFF;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];

                if (character.IsHero() && character.IsAlive() && character.IsValidTarget272() &&
                    character.GetHitpointComponent().GetTeam() == pet.GetHitpointComponent().GetTeam() && character.GetIsClonedUnit())
                {
                    int distanceX = character.GetMidX() - pet.GetMidX();
                    int distanceY = character.GetMidY() - pet.GetMidY();
                    int distanceSquared = distanceX * distanceX + distanceY * distanceY;

                    if (distanceSquared < minDistance)
                    {
                        closestHero = character;
                        minDistance = distanceSquared;
                    }
                }
            }

            return closestHero;
        }

        public void HitTrigger(LogicGameObject gameObject)
        {
            if (this.m_attackerData.GetCustomTargetHitBuildingInRange() && this.m_targets[0] == null)
            {
                this.m_targets[0] = gameObject;
            }
        }

        public void ForceHitSelf()
        {
            if (this.m_attackCooldownOverride[0] <= 0)
            {
                this.m_targets[0] = this.m_parent;
                this.Hit(0, false);
            }
        }

        public void SetTargetOverride(LogicGameObject gameObject, int maxNoise)
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicArrayList<LogicGameObject> slaves = this.m_parent.GetSlaves();

            this.m_value1320 = null;

            if (this.m_value1312)
            {
                this.m_parent.GetMovementComponent().Stop();

                this.m_value1312 = false;
                this.m_value1316 = LogicDataTables.GetGlobals().GetMovementOverrideCooldownMS() / 64;

                if (slaves != null && level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("MovementOverrideForPets", true))
                {
                    for (int i = 0; i < slaves.Size(); i++)
                    {
                        LogicGameObject slave = slaves[i];

                        if (slave.IsFlying() || level.GetTileMap(level.GetCurrentStage()).IsPassablePathFinder(slave.GetMidX() >> 8, slave.GetMidY() >> 8))
                        {
                            slave.GetCombatComponent().SetTargetOverride(null, maxNoise);
                        }
                    }
                }
            }

            if (this.m_targetOverride != gameObject)
            {
                this.m_targetOverride = gameObject;
                this.ForceNewTarget(maxNoise, false);

                if (gameObject != null)
                {
                    this.m_value1316 = 0;

                    if (slaves != null && level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("MovementOverrideForPets", true))
                    {
                        for (int i = 0; i < slaves.Size(); i++)
                        {
                            slaves[i].GetCombatComponent().m_value1316 = 0;
                        }
                    }
                }
            }
        }

        public bool HasBurstAttack(bool alt)
        {
            return !alt && this.GetBurstCount() > 1;
        }

        public int GetDPSFromBurstAttack(bool alt, int extraDamage, int statGetType)
        {
            if (alt)
            {
                return this.m_attackerData.GetDPSFromBurstAttack(true, extraDamage);
            }

            return LogicGamePlayUtil.GetDPSFromBurstAttack(this.GetDamage(statGetType) + extraDamage, this.GetBurstCount(), this.GetBurstDelay(), this.GetTotalAttackSpeed(),
                                                           this.m_attackerData.GetTargetGroups());
        }
    }
}
