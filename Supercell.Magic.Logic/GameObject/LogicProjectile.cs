namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicProjectile : LogicGameObject
    {
        public const int MAX_BOUNCES = 4;

        private int m_minAttackRange;
        private int m_maxAttackRange;
        private int m_bounceCount;
        private int m_damage;
        private int m_damageTime;
        private int m_damageRadius;
        private int m_groupsId;
        private int m_randomHitRange;
        private int m_shockwaveAngle;
        private int m_shockwavePushStrength;
        private int m_shockwaveArcLength;
        private int m_shockwaveExpandRadius;
        private int m_myTeam;
        private int m_targetType; // 0 air, 1 ground, 2 both.
        private int m_penetratingRadius;
        private int m_penetratingExtraRange;
        private int m_hitBuildingCount;
        private int m_preferredTargetDamageMod;
        private int m_heroDamageMultiplier;
        private int m_pushBack;
        private int m_pushBackTime;
        private int m_pushBackHousingLimit;
        private int m_frostOnHitTime;
        private int m_frostOnHitPercent;
        private int m_stunTime;
        private int m_speedMod;
        private int m_statusEffectTime;
        private int m_travelTime;
        private int m_stopToTargetTime;
        private int m_retargetTimer;
        private int m_areaShieldSpeed;
        private int m_areaShieldDelay;
        private int m_damageBoostPercent;
        private int m_spellDamageBoost;
        private int m_spellSpawnLevel;
        private int m_hitSpellLevel;

        private bool m_bounceProjectile;
        private bool m_targetGroups;
        private bool m_penetrating;
        private bool m_dummy;
        private bool m_value644;
        private bool m_targetReached;
        private bool m_pullingTarget;
        private bool m_pullPending;

        private LogicGameObject m_groups;
        private LogicGameObject m_target;
        private LogicData m_preferredTarget;
        private LogicData m_damageModTarget;
        private LogicData m_secondaryTargetClass;
        private LogicEffectData m_hitEffect;
        private LogicEffectData m_hitEffect2;
        private LogicCombatItemData m_spellSpawnData;
        private LogicSpellData m_hitSpell;
        private LogicArrayList<LogicGameObject> m_bounceTargets;
        private LogicArrayList<LogicGameObject> m_hitGameObjects;
        private readonly LogicArrayList<int> m_value304;
        private readonly LogicArrayList<int> m_value320;
        private readonly LogicVector2[] m_bouncePositions;

        private readonly LogicVector2 m_targetPosition;
        private readonly LogicVector2 m_movementStep;
        private readonly LogicVector2 m_flightDirection;
        private readonly LogicVector2 m_impactDirection;
        private readonly LogicVector2 m_targetOffset;
        private readonly LogicVector2 m_startPosition;
        private readonly LogicVector2 m_scaledPosition;

        public LogicProjectile(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            this.m_myTeam = -1;
            this.m_targetType = 1;
            this.m_heroDamageMultiplier = 100;
            this.m_spellSpawnLevel = -1;
            this.m_value644 = true;
            this.m_targetPosition = new LogicVector2();
            this.m_movementStep = new LogicVector2();
            this.m_flightDirection = new LogicVector2();
            this.m_impactDirection = new LogicVector2();
            this.m_targetOffset = new LogicVector2();
            this.m_startPosition = new LogicVector2();
            this.m_scaledPosition = new LogicVector2();
            this.m_value304 = new LogicArrayList<int>();
            this.m_value320 = new LogicArrayList<int>();

            this.m_hitSpell = this.GetProjectileData().GetHitSpell();
            this.m_hitSpellLevel = this.GetProjectileData().GetHitSpellLevel();
            this.m_bouncePositions = new LogicVector2[LogicProjectile.MAX_BOUNCES];
        }

        public void SetHitSpell(LogicSpellData data)
        {
            this.m_hitSpell = data;
        }

        public void SetHitSpellLevel(int level)
        {
            this.m_hitSpellLevel = level;
        }

        public LogicProjectileData GetProjectileData()
        {
            return (LogicProjectileData) this.m_data;
        }

        public override LogicGameObjectType GetGameObjectType()
        {
            return LogicGameObjectType.PROJECTILE;
        }

        public override void Destruct()
        {
            base.Destruct();

            for (int i = 0; i < LogicProjectile.MAX_BOUNCES; i++)
            {
                this.m_bouncePositions[i]?.Destruct();
                this.m_bouncePositions[i] = null;
            }

            this.m_targetPosition.Destruct();
            this.m_movementStep.Destruct();
            this.m_flightDirection.Destruct();
            this.m_impactDirection.Destruct();
            this.m_targetOffset.Destruct();
            this.m_startPosition.Destruct();
            this.m_scaledPosition.Destruct();

            this.m_hitGameObjects = null;
            this.m_bounceTargets = null;
            this.m_target = null;
            this.m_groups = null;
        }

        public override void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            base.RemoveGameObjectReferences(gameObject);

            if (this.m_target == gameObject)
            {
                this.m_target = null;
            }

            if (this.m_groups == gameObject)
            {
                this.m_groups = null;

                if (this.m_targetGroups)
                {
                    this.m_target = null;
                    this.m_targetGroups = false;
                }
            }

            if (this.m_hitGameObjects != null)
            {
                int idx = this.m_hitGameObjects.IndexOf(gameObject);

                if (idx != -1)
                {
                    this.m_hitGameObjects[idx] = null;
                }
            }
        }

        public override int GetWidthInTiles()
        {
            return 0;
        }

        public override int GetHeightInTiles()
        {
            return 0;
        }

        public override bool ShouldDestruct()
        {
            return this.m_targetReached && this.m_damageTime == -0x80000000 && !this.m_pullingTarget;
        }

        public override bool IsUnbuildable()
        {
            return true;
        }

        public void SetDummyProjectile(bool dummy)
        {
            this.m_dummy = dummy;
        }

        public LogicEffectData GetHitEffect()
        {
            return this.m_hitEffect;
        }

        public void SetHitEffect(LogicEffectData hitEffect, LogicEffectData hitEffect2)
        {
            this.m_hitEffect = hitEffect;
            this.m_hitEffect2 = hitEffect2;
        }

        public void SetValue644(bool value)
        {
            this.m_value644 = value;
        }

        public void SetDamage(int damage)
        {
            this.m_damage = damage;
        }

        public void SetSpeedMod(int speed)
        {
            this.m_speedMod = speed;
        }

        public void SetStatusEffectTime(int time)
        {
            this.m_statusEffectTime = time;
        }

        public void SetHeroDamageMultiplier(int value)
        {
            this.m_heroDamageMultiplier = value;
        }

        public void SetDamageBoostPercent(int value)
        {
            this.m_damageBoostPercent = value;
        }

        public void SetSpellDamageBoost(int value)
        {
            this.m_spellDamageBoost = value;
        }

        public void SetSpellSpawnData(LogicCombatItemData data, int upgLevel)
        {
            this.m_spellSpawnData = data;
            this.m_spellSpawnLevel = upgLevel;
        }

        public void SetBounceCount(int value)
        {
            this.m_bounceCount = value;

            if (value > 0 && this.m_bounceTargets == null)
            {
                this.m_bounceTargets = new LogicArrayList<LogicGameObject>(value);
            }
        }

        public void SetInitialPosition(LogicGameObject groups, int x, int y)
        {
            this.m_groups = groups;
            this.m_groupsId = groups != null ? groups.GetGlobalID() : 0;

            LogicProjectileData data = this.GetProjectileData();
            LogicCombatComponent combatComponent = groups != null ? groups.GetCombatComponent() : null;

            if (groups != null && this.m_hitGameObjects == null)
            {
                if (combatComponent != null && combatComponent.GetAttackerItemData() != null &&
                    (combatComponent.IsPenetratingProjectile() || combatComponent.GetAttackerItemData().GetShockwavePushStrength() > 0) ||
                    groups.GetGameObjectType() == LogicGameObjectType.TRAP && this.m_penetrating || groups.GetGameObjectType() == LogicGameObjectType.SPELL)
                {
                    this.m_hitGameObjects = new LogicArrayList<LogicGameObject>(8);
                }
            }

            int startOffset = (data.GetStartOffset() << 9) / 100;

            LogicGameObject closeTarget = null;

            if (combatComponent != null)
            {
                LogicGameObject target = combatComponent.GetTarget(0);

                if (target != null && target.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    int distanceX = target.GetMidX() - x;
                    int distanceY = target.GetMidY() - y;

                    if ((uint) (distanceX * distanceX + distanceY * distanceY) <= (uint) (startOffset * startOffset))
                    {
                        closeTarget = target;
                    }
                }
            }

            if (closeTarget != null)
            {
                this.SetInitialPosition(closeTarget.GetMidX(), closeTarget.GetMidY());
            }
            else
            {
                this.m_movementStep.m_x = this.m_targetPosition.m_x - 8 * x;
                this.m_movementStep.m_y = this.m_targetPosition.m_y - 8 * y;

                this.m_movementStep.Normalize(startOffset);
                this.SetInitialPosition(this.m_movementStep.m_x + x, this.m_movementStep.m_y + y);
            }

            this.m_impactDirection.m_x = 0;
            this.m_impactDirection.m_y = 0;
            this.m_startPosition.m_x = this.GetX();
            this.m_startPosition.m_y = this.GetY();
            this.m_scaledPosition.m_x = this.GetX() * 8;
            this.m_scaledPosition.m_y = this.GetY() * 8;
            this.m_flightDirection.m_x = this.m_targetPosition.m_x - this.m_scaledPosition.m_x;
            this.m_flightDirection.m_y = this.m_targetPosition.m_y - this.m_scaledPosition.m_y;

            LogicBuilding building = groups != null && groups.GetGameObjectType() == LogicGameObjectType.BUILDING ? (LogicBuilding) groups : null;

            this.m_targetGroups = building != null && combatComponent != null && combatComponent.GetAttackerItemData().GetTargetGroups();

            if (building != null && data.GetReturningProjectile())
            {
                building.SetUpdateCombatTarget(false);
            }

            if (data.GetPullTarget())
            {
                this.m_pullPending = true;

                if (building != null)
                {
                    building.SetPullProjectileInFlight(true);
                    building.SetUpdateCombatTarget(false);
                }
            }
        }

        public void SetTarget(int x, int y, int randomHitRange, LogicGameObject target, bool randomHitPosition)
        {
            this.m_target = target;
            this.m_targetPosition.m_x = target.GetMidX() * 8;
            this.m_targetPosition.m_y = target.GetMidY() * 8;
            this.m_targetType = 1;

            if (target.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                this.m_randomHitRange = this.GetProjectileData().GetProjectileEffectOffset() + target.GetTargetedEffectOffset();

                if (target.IsFlying())
                {
                    this.m_randomHitRange *= 2;
                    this.m_targetType = 0;
                }
                else if (this.m_randomHitRange < 0 && this.GetProjectileData().GetClampNegativeGroundTargetZ())
                {
                    this.m_randomHitRange = 0;
                }

                if (randomHitPosition)
                {
                    LogicVector2 pos = new LogicVector2(this.m_targetPosition.m_x >> 3, this.m_targetPosition.m_y >> 3);

                    int distance = pos.GetDistance(this.GetPosition());

                    this.m_targetOffset.m_x = this.m_targetPosition.m_x - 8 * this.GetMidX();
                    this.m_targetOffset.m_y = this.m_targetPosition.m_y - 8 * this.GetMidY();

                    this.m_targetOffset.Rotate(90);
                    this.m_targetOffset.Normalize(64);

                    int rnd = ((distance / 10) & this.Rand(randomHitRange)) - distance / 20;

                    this.m_targetOffset.m_x = this.m_targetOffset.m_x * rnd / 64;
                    this.m_targetOffset.m_y = this.m_targetOffset.m_y * rnd / 64;

                    pos.Destruct();
                }
            }
            else
            {
                int range = target.IsWall() || this.GetProjectileData().GetSmallRandomHitPositionOnBuildings() ? 1016 : 2040;
                int randomX = (range & this.Rand(randomHitRange)) * (2 * (this.Rand(randomHitRange + 1) & 1) - 1);
                int randomY = (range & this.Rand(randomHitRange + 2)) * (2 * (this.Rand(randomHitRange + 3) & 1) - 1);

                this.m_targetOffset.m_x = 8 * x - this.m_targetPosition.m_x;
                this.m_targetOffset.m_y = 8 * y - this.m_targetPosition.m_y;

                int maxOffset = ((target.GetWidthInTiles() - target.PassableSubtilesAtEdge()) << 11) - 2048;

                if (this.m_targetOffset.GetLengthSquared() > maxOffset * maxOffset)
                {
                    this.m_targetOffset.Normalize(maxOffset);
                }

                this.m_targetOffset.m_x += randomX;
                this.m_targetOffset.m_y += randomY;

                this.m_targetPosition.Add(this.m_targetOffset);

                this.m_randomHitRange = this.GetProjectileData().GetProjectileEffectOffset() + 150;
            }

            LogicCombatComponent combatComponent = this.m_groups != null ? this.m_groups.GetCombatComponent() : null;

            if (combatComponent != null && target.IsTargetableByGroundAndAir())
            {
                this.m_targetType = combatComponent.GetDamageTargetType(this.m_level.GetLayoutIndex(), false);
            }

            if (combatComponent != null && combatComponent.GetAttackerItemData().GetSplashAirAndGround() || this.GetProjectileData().GetHitsGroundAndAir())
            {
                this.m_targetType = 2;
            }

            if (this.GetProjectileData().GetSnapTargetToPassable())
            {
                LogicVector2 position = new LogicVector2();

                if (this.GetTileMap().GetNearestPassablePosition(this.m_targetPosition.m_x >> 3, this.m_targetPosition.m_y >> 3, position, 1536))
                {
                    this.m_targetPosition.Set(8 * position.m_x, 8 * position.m_y);
                    this.m_targetOffset.Set(this.m_targetPosition.m_x - 8 * target.GetMidX(), this.m_targetPosition.m_y - 8 * target.GetMidY());
                }

                position.Destruct();
            }
        }

        public void SetTargetPos(int x, int y, int randomHitRange, int team, bool flyingTarget)
        {
            this.m_targetPosition.m_x = x * 8;
            this.m_targetPosition.m_y = y * 8;
            this.m_myTeam = team;
            this.m_randomHitRange = randomHitRange;

            LogicProjectileData data = this.GetProjectileData();
            LogicCombatComponent combatComponent = this.m_groups != null ? this.m_groups.GetCombatComponent() : null;

            if (combatComponent != null && combatComponent.GetAttackerItemData().GetSplashAirAndGround())
            {
                this.m_randomHitRange = 500;
                this.m_targetType = 2;
            }
            else if (data.GetHitsGroundAndAir())
            {
                this.m_targetType = 2;

                if (data.GetRandomHitPositionOnCharacters())
                {
                    int rnd = this.Rand(x + y);
                    int offset = rnd > 0 ? rnd & 0xFF : -(-rnd & 0xFF);

                    this.m_randomHitRange += flyingTarget ? -offset : offset;
                }
            }
            else if (combatComponent != null && this.m_target != null && this.m_target.IsTargetableByGroundAndAir())
            {
                this.m_targetType = combatComponent.GetDamageTargetType(this.m_level.GetLayoutIndex(), false);
            }
            else
            {
                this.m_targetType = flyingTarget ? 0 : 1;
            }
        }

        public void SetShockwave(int startX, int startY, int x, int y, int randomHitRange, int minAttackRange, int maxAttackRange, int shockwaveAngle,
                                 int shockwavePushStrength, int shockwaveArcLength, int shockwaveExpandRadius, int team, int targetType, int damage)
        {
            this.m_targetPosition.m_x = x * 8;
            this.m_targetPosition.m_y = y * 8;
            this.m_myTeam = team;
            this.m_randomHitRange = randomHitRange;
            this.m_targetType = targetType;
            this.m_startPosition.m_x = startX;
            this.m_startPosition.m_y = startY;
            this.m_shockwaveAngle = shockwaveAngle;
            this.m_shockwaveArcLength = shockwaveArcLength;
            this.m_shockwaveExpandRadius = shockwaveExpandRadius;
            this.m_minAttackRange = minAttackRange;
            this.m_maxAttackRange = maxAttackRange;
            this.m_shockwavePushStrength = shockwavePushStrength;
            this.m_damage = damage;
        }

        public void SetPenetratingInfo(int radius, int extraRange)
        {
            this.m_penetrating = true;
            this.m_penetratingRadius = radius;
            this.m_penetratingExtraRange = extraRange;
        }

        public int GetMyTeam()
        {
            return this.m_myTeam;
        }

        public void SetMyTeam(int team)
        {
            this.m_myTeam = team;
        }

        public void SetDamageRadius(int radius)
        {
            this.m_damageRadius = radius;
        }

        public void SetPreferredTargetDamageMod(LogicData preferredTarget, LogicData damageModTarget, int preferredTargetDamageMod)
        {
            this.m_preferredTarget = preferredTarget;
            this.m_damageModTarget = damageModTarget;
            this.m_preferredTargetDamageMod = preferredTargetDamageMod;
        }

        public void SetSecondaryTargetClass(LogicData data)
        {
            this.m_secondaryTargetClass = data;
        }

        public void SetPushback(int force, int time, int housingLimit)
        {
            this.m_pushBack = force;
            this.m_pushBackTime = time;
            this.m_pushBackHousingLimit = housingLimit;
        }

        public void SetFrostOnHit(int time, int percent)
        {
            this.m_frostOnHitTime = time;
            this.m_frostOnHitPercent = percent;
        }

        public void SetStunTime(int time)
        {
            this.m_stunTime = time;
        }

        public int GetTargetX()
        {
            return this.m_targetPosition.m_x >> 3;
        }

        public int GetTargetY()
        {
            return this.m_targetPosition.m_y >> 3;
        }

        public int GetDirection()
        {
            return this.m_flightDirection.GetAngle();
        }

        public void AddNewTargetPosToList(LogicVector2 pos)
        {
            this.m_bounceProjectile = true;

            for (int i = 0; i < LogicProjectile.MAX_BOUNCES; i++)
            {
                if (this.m_bouncePositions[i] == null)
                {
                    this.m_bouncePositions[i] = pos;
                    break;
                }
            }
        }

        public int GetShockwaveConeAngle()
        {
            LogicVector2 pos = new LogicVector2(this.GetMidX() - (this.m_targetPosition.m_x >> 3), this.GetMidY() - (this.m_targetPosition.m_y >> 3));

            int shockwaveLength = this.m_maxAttackRange - pos.GetLength();

            pos.Destruct();

            if (shockwaveLength < this.m_minAttackRange || shockwaveLength == 0)
            {
                return 0;
            }

            int arcLength = (this.m_shockwaveArcLength << 9) / 100;
            int expandRadius = (this.m_shockwaveExpandRadius << 9) / 100;
            int expandedArcLength = expandRadius != 0 ? arcLength * shockwaveLength / expandRadius : 0;

            if (expandedArcLength >= 0)
            {
                arcLength = LogicMath.Min(expandedArcLength, arcLength);
            }

            int angle = 18000 * arcLength / (314 * shockwaveLength);

            return angle < 0 || angle > 180 ? 180 : angle;
        }

        public void ApplyShockwaveEffect(int team, int targetType)
        {
            LogicVector2 position = new LogicVector2(this.GetMidX() - this.m_startPosition.m_x, this.GetMidY() - this.m_startPosition.m_y);
            int maxRadius = position.GetLength();

            position.Destruct();

            if (maxRadius >= this.m_minAttackRange)
            {
                int minRadius = LogicMath.Max(maxRadius - 512, this.m_minAttackRange);
                int halfConeAngle = this.GetShockwaveConeAngle() >> 1;
                int boostSpeed = this.m_speedMod * (this.m_maxAttackRange - maxRadius) / this.m_maxAttackRange;
                int boostTime = this.m_statusEffectTime * (this.m_maxAttackRange - maxRadius) / (16 * this.m_maxAttackRange);

                LogicArrayList<LogicCharacter> characters = this.m_level.GetBattleGrid().GetCharactersInRadius(this.m_startPosition.m_x, this.m_startPosition.m_y, maxRadius + 1, 0);
                LogicVector2 pushBack = new LogicVector2();

                for (int i = 0; i < characters.Size(); i++)
                {
                    LogicCharacter parent = characters[i];
                    LogicMovementComponent movementComponent = parent.GetMovementComponent();
                    LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                    if (movementComponent == null || parent.IsHidden() || !parent.IsValidTarget272())
                    {
                        continue;
                    }

                    if (hitpointComponent != null && hitpointComponent.GetTeam() == team)
                    {
                        continue;
                    }

                    if ((parent.IsFlying() ? targetType == 1 : targetType == 0) && !parent.IsTargetableByGroundAndAir())
                    {
                        continue;
                    }

                    LogicSpecialAbilityComponent specialAbilityComponent = parent.GetSpecialAbilityComponent();

                    if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(52))
                    {
                        continue;
                    }

                    int distanceX = parent.GetMidX() - this.m_startPosition.m_x;
                    int distanceY = parent.GetMidY() - this.m_startPosition.m_y;

                    int distanceSquared = distanceX * distanceX + distanceY * distanceY;

                    if ((uint) distanceSquared > (uint) (maxRadius * maxRadius) || (uint) distanceSquared < (uint) (minRadius * minRadius))
                    {
                        continue;
                    }

                    if (distanceX == 0 && distanceY == 0)
                    {
                        distanceX = 1;
                    }

                    pushBack.Set(distanceX, distanceY);

                    int distance = pushBack.Normalize(512);
                    int angle = LogicMath.NormalizeAngle180(LogicMath.NormalizeAngle180(pushBack.GetAngle()) - LogicMath.NormalizeAngle180(this.m_shockwaveAngle));

                    if (LogicMath.Abs(angle) >= halfConeAngle)
                    {
                        continue;
                    }

                    int pushStrength = LogicMath.Min((100 * (this.m_maxAttackRange - distance) + 25600) / 512, this.m_shockwavePushStrength);

                    movementComponent.GetMovementSystem().PushBackFromShockwave(pushBack, pushStrength, 750, this.m_globalId);

                    if (boostSpeed != 0)
                    {
                        movementComponent.GetMovementSystem().Boost(boostSpeed, boostTime, 4);
                    }

                    if (this.m_hitGameObjects.IndexOf(parent) == -1)
                    {
                        this.HitGameObject(parent, this.m_damage);
                        this.m_hitGameObjects.Add(parent);
                    }
                }

                pushBack.Destruct();
            }
        }

        private static int GetDistanceDamagePercent(int travelTime, int maxTravelTime, string timeValues, string scaleValues)
        {
            int[] times = System.Array.ConvertAll(timeValues.Split(';', System.StringSplitOptions.RemoveEmptyEntries), int.Parse);
            int[] scales = System.Array.ConvertAll(scaleValues.Split(';', System.StringSplitOptions.RemoveEmptyEntries), int.Parse);
            if (times.Length != scales.Length)
                return 100;

            int time = LogicMath.Clamp(100 * travelTime / maxTravelTime, 0, 100);
            int end = -1;
            for (int i = 1; i < times.Length; i++)
            {
                if (time <= times[i] && (end < 0 || times[i] < times[end]))
                    end = i;
            }

            if (end < 0)
                return 100;

            int startTime = times[end - 1];
            int startScale = scales[end - 1];
            int duration = LogicMath.Max(1, times[end] - startTime);
            int scale = startScale + (scales[end] - startScale) * (time - startTime) / duration;
            return LogicMath.Clamp(scale, 0, 100);
        }

        public void HitGameObject(LogicGameObject gameObject, int damage)
        {
            if (gameObject == null || this.m_dummy || gameObject.GetHitpointComponent() == null)
            {
                return;
            }

            LogicProjectileData data = this.GetProjectileData();
            LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

            int totalDamage = damage;

            if (LogicCombatComponent.IsPreferredTarget(this.m_damageModTarget, gameObject))
            {
                totalDamage = this.m_preferredTargetDamageMod * damage / 100;
            }

            if (gameObject.GetData().GetDataType() == LogicDataType.HERO)
            {
                totalDamage = this.m_heroDamageMultiplier * totalDamage / 100;
            }

            if (data.GetScaleDamageByDistance() && data.GetMaxTravelTime() > 0)
            {
                totalDamage = LogicProjectile.GetDistanceDamagePercent(this.m_travelTime, data.GetMaxTravelTime(),
                    data.GetScaleDamageByDistanceTimePercents(), data.GetScaleDamageByDistanceScalePercents()) * totalDamage / 100;
            }

            if (this.m_groups != null && this.m_groups.GetGameObjectType() == LogicGameObjectType.TRAP)
            {
                totalDamage = ((LogicTrap) this.m_groups).GetTrapData().GetDamageAgainst(gameObject, totalDamage);
            }

            if (totalDamage >= 0 || !hitpointComponent.IsImmuneToHealing())
            {
                if (this.m_damageRadius > 0)
                {
                    int damageFalloffMin = data.GetDamageFalloffMin(this.m_damageBoostPercent);
                    int immunityMask = damage < 0 ? 60 : 0;

                    if (damageFalloffMin < 0 || damageFalloffMin >= damage)
                    {
                        this.m_level.AreaDamage(this.m_groupsId, gameObject.GetMidX(), gameObject.GetMidY(), this.m_damageRadius, damage, this.m_damageModTarget,
                                                this.m_preferredTargetDamageMod, this.m_hitEffect, this.m_myTeam, this.m_impactDirection, this.m_targetType, immunityMask,
                                                this.m_pushBack, this.m_pushBackTime, this.m_pushBackHousingLimit, false, this.m_heroDamageMultiplier, 0, this.m_groups,
                                                100, 0, 0, 0, false, this.m_value644);
                    }
                    else
                    {
                        this.m_level.AreaDamageFalloff(this.m_groupsId, gameObject.GetMidX(), gameObject.GetMidY(), this.m_damageRadius, damage, damageFalloffMin, 0,
                                                       this.m_damageRadius, this.m_damageModTarget, this.m_preferredTargetDamageMod, this.m_hitEffect, this.m_myTeam,
                                                       this.m_impactDirection, this.m_targetType, immunityMask, this.m_pushBack, this.m_pushBackTime, this.m_pushBackHousingLimit,
                                                       false, this.m_heroDamageMultiplier, 0, this.m_groups, 0, 0, false, 0, this.m_value644);
                    }
                }
                else
                {
                    hitpointComponent.CauseDamage(totalDamage, this.m_groupsId, this.m_groups);

                    LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                    if (combatComponent != null && this.m_value644)
                    {
                        combatComponent.ReflectionHit(this.m_groups, totalDamage);
                    }

                    if (this.m_penetrating && this.m_frostOnHitTime > 0)
                    {
                        gameObject.Freeze(this.m_frostOnHitTime, 0, this.m_frostOnHitPercent);
                    }

                    this.m_groups?.GetSpecialAbilityComponent()?.ApplyPoisonOnHit(gameObject);

                    if (this.m_groups != null && this.m_groups.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        LogicCharacter attacker = (LogicCharacter) this.m_groups;
                        LogicCharacterData attackerData = attacker.GetCharacterData();
                        LogicSpellData spellData = attackerData.GetSpecialAbilitySpell();

                        int upgLevel = attacker.GetUpgradeLevel();

                        if (attackerData.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_POISON_TARGET &&
                            gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER && hitpointComponent.GetHitpoints() > 0 && spellData != null &&
                            (spellData.GetAffectsSiegeMachines() || !gameObject.IsSiegeMachine()))
                        {
                            int spellLevel = attackerData.GetSpecialAbilityAttribute(upgLevel) - 1;
                            int poisonDamage = spellData.GetPoisonDamage(spellLevel);

                            if (poisonDamage != 0)
                            {
                                if (gameObject.IsHero())
                                {
                                    poisonDamage = spellData.GetHeroDamageMultiplier() * poisonDamage / 100;
                                }

                                hitpointComponent.ApplyPoison(poisonDamage, spellData.GetPoisonIncreaseSlowly());
                            }

                            if ((spellData.GetSpeedBoost(spellLevel) != 0 || spellData.GetAttackSpeedBoost(spellLevel) != 0) &&
                                attackerData.GetSpecialAbilityAttribute2(upgLevel) > 0)
                            {
                                this.m_level.BoostCharacter(gameObject, spellData.GetSpeedBoost(spellLevel), spellData.GetSpeedBoost2(spellLevel),
                                                            spellData.GetDamageBoostPercent(spellLevel), spellData.GetAttackSpeedBoost(spellLevel),
                                                            attackerData.GetSpecialAbilityAttribute2(upgLevel) / 16, true, 3, -1);
                            }
                        }
                    }
                }
            }

            int slowdownDefensePercent = data.GetSlowdownDefensePercent();

            if (slowdownDefensePercent > 0 && gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
            {
                LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                if (combatComponent != null)
                {
                    combatComponent.Boost(100, -slowdownDefensePercent, 120, -1);
                }
            }
        }

        public void UpdateDamage(int percentage)
        {
            this.m_damageTime -= 16;

            if (this.m_damageTime > 0)
            {
                return;
            }

            this.m_damageTime = -0x80000000;

            LogicProjectileData data = this.GetProjectileData();

            int damage = this.m_damage * percentage / 100;
            bool alreadyHit = data.GetTrackTarget() && this.m_penetrating && this.m_target != null && this.m_hitGameObjects != null &&
                              this.m_hitGameObjects.IndexOf(this.m_target) != -1;

            if (this.m_target != null)
            {
                if (this.m_target.GetHitpointComponent() != null && !alreadyHit)
                {
                    this.HitGameObject(this.m_target, damage);
                }
            }

            if (this.m_target == null && !this.m_penetrating && this.m_damageRadius > 0 && this.m_shockwavePushStrength == 0)
            {
                int immunityMask = damage < 0 ? 60 : 0;
                int damageFalloffMin = data.GetDamageFalloffMin(this.m_damageBoostPercent);
                int x = this.m_targetPosition.m_x >> 3;
                int y = this.m_targetPosition.m_y >> 3;

                if (damageFalloffMin < 0 || damage <= damageFalloffMin)
                {
                    this.m_level.AreaDamage(this.m_groupsId, x, y, this.m_damageRadius, damage, this.m_damageModTarget, this.m_preferredTargetDamageMod, this.m_hitEffect,
                                            this.m_myTeam, this.m_impactDirection, this.m_targetType, immunityMask, this.m_pushBack, this.m_pushBackTime,
                                            this.m_pushBackHousingLimit, false, this.m_heroDamageMultiplier, 0, this.m_groups, 100, 0, 0, 0, false, this.m_value644);
                }
                else
                {
                    this.m_level.AreaDamageFalloff(this.m_groupsId, x, y, this.m_damageRadius, damage, damageFalloffMin, 0, this.m_damageRadius, this.m_damageModTarget,
                                                   this.m_preferredTargetDamageMod, this.m_hitEffect, this.m_myTeam, this.m_impactDirection, this.m_targetType, immunityMask,
                                                   this.m_pushBack, this.m_pushBackTime, this.m_pushBackHousingLimit, false, this.m_heroDamageMultiplier, 0,
                                                   this.m_groups, 0, 0, false, 0, this.m_value644);
                }

                if (this.m_speedMod != 0 && this.m_statusEffectTime > 0)
                {
                    this.m_level.AreaBoost(null, x, y, this.m_damageRadius, this.m_speedMod, this.m_speedMod, 0, 0, this.m_statusEffectTime >> 4, 0, false, 4, -1, null, 0, 0);
                }

                if (data.GetSlowdownDefensePercent() > 0)
                {
                    this.m_level.AreaBoostBuildings(x, y, this.m_damageRadius, 0, -data.GetSlowdownDefensePercent(), 120, 0, -1);
                }
            }
        }

        public void UpdateTarget()
        {
            LogicProjectileData data = this.GetProjectileData();

            if (this.m_target != null && this.m_target.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter character = (LogicCharacter) this.m_target;

                if (character.GetRecalled() && !character.IsRedeploying() || data.GetRetargetRadius() > 0 && !character.IsAlive())
                {
                    this.m_target = null;
                    this.m_retargetTimer = 0;
                }
            }

            if (data.GetMaxTravelTime() > 0 && data.GetMaxTravelTime() < this.m_travelTime)
            {
                this.m_targetPosition.Set(this.GetX() * 8, this.GetY() * 8);
                this.m_target = null;
                this.m_retargetTimer = 0;
            }

            if (this.m_target == null && data.GetRetargetRadius() > 0)
            {
                if (this.m_retargetTimer != 0)
                {
                    this.m_retargetTimer -= LogicMath.Min(this.m_retargetTimer, 16);
                }
                else
                {
                    this.m_target = this.FindTargetNear(this.m_targetPosition.m_x >> 3, this.m_targetPosition.m_y >> 3, data.GetRetargetRadius());
                    this.m_retargetTimer = data.GetRetargetTimer();
                }
            }
        }

        public void UpdatePenetrating(int damageMultiplier)
        {
            LogicProjectileData data = this.GetProjectileData();
            LogicVector2 direction = new LogicVector2((this.m_targetPosition.m_x >> 3) - this.m_startPosition.m_x, (this.m_targetPosition.m_y >> 3) - this.m_startPosition.m_y);

            direction.Normalize(512);

            LogicVector2 side = new LogicVector2(-direction.m_y, direction.m_x);
            LogicVector2 push = new LogicVector2();
            bool parallelToAxis = direction.m_x == 0 || direction.m_y == 0;

            int damage = this.m_damage * damageMultiplier / 100;
            int hitBoxWidth = data.GetPenetratingHitBoxWidth();
            int halfWidth = hitBoxWidth / 2;
            int midX = this.GetMidX();
            int midY = this.GetMidY();
            int radius = hitBoxWidth >= 2
                ? LogicMath.Sqrt(this.m_penetratingRadius * this.m_penetratingRadius + halfWidth * halfWidth)
                : this.m_penetratingRadius;

            LogicArrayList<LogicGameObject> targets = this.m_level.GetBattleGrid().GetCombatObjectsInRadius(midX, midY, radius + 1, this.m_myTeam != 1, true);

            for (int i = 0; i < targets.Size(); i++)
            {
                LogicGameObject parent = targets[i];
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (hitpointComponent == null || parent.IsHidden() || hitpointComponent.GetTeam() == this.m_myTeam || hitpointComponent.GetHitpoints() <= 0)
                {
                    continue;
                }

                LogicCombatComponent combatComponent = parent.GetCombatComponent();

                if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null) || !parent.IsValidTarget272())
                {
                    continue;
                }

                LogicMovementComponent movementComponent = parent.GetMovementComponent();

                if ((parent.IsFlying() ? this.m_targetType == 1 : this.m_targetType == 0) && !parent.IsTargetableByGroundAndAir())
                {
                    continue;
                }

                int distanceX;
                int distanceY;

                if (movementComponent != null)
                {
                    distanceX = parent.GetMidX() - midX;
                    distanceY = parent.GetMidY() - midY;
                }
                else
                {
                    distanceX = LogicMath.Clamp(this.GetX(), parent.GetX(), parent.GetX() + (parent.GetWidthInTiles() << 9) - 1) - midX;
                    distanceY = LogicMath.Clamp(this.GetY(), parent.GetY(), parent.GetY() + (parent.GetHeightInTiles() << 9) - 1) - midY;
                }

                int distanceSquared = distanceX * distanceX + distanceY * distanceY;

                if (hitBoxWidth < 2)
                {
                    if (distanceSquared > this.m_penetratingRadius * this.m_penetratingRadius)
                    {
                        continue;
                    }
                }
                else if (distanceSquared > halfWidth * halfWidth)
                {
                    int parentX = parent.GetMidX();
                    int parentY = parent.GetMidY();
                    int parentHalfWidth = parent.GetWidthInTiles() << 8;
                    int parentHalfHeight = parent.GetHeightInTiles() << 8;

                    bool hit;

                    if (parallelToAxis)
                    {
                        int hitBoxX = direction.m_x != 0 ? halfWidth : this.m_penetratingRadius;
                        int hitBoxY = direction.m_x != 0 ? this.m_penetratingRadius : halfWidth;

                        hit = movementComponent != null
                            ? LogicRect.IsPointInsideRectangle(midX - hitBoxX, midY - hitBoxY, midX + hitBoxX, midY + hitBoxY, parentX, parentY)
                            : LogicRect.AreRectanglesIntersecting(midX - hitBoxX, midY - hitBoxY, midX + hitBoxX, midY + hitBoxY,
                                                                  parentX - parentHalfWidth, parentY - parentHalfHeight,
                                                                  parentX + parentHalfWidth, parentY + parentHalfHeight);
                    }
                    else
                    {
                        direction.Normalize(halfWidth);
                        side.Normalize(this.m_penetratingRadius);

                        int x1 = midX - direction.m_x - side.m_x;
                        int y1 = midY - direction.m_y - side.m_y;
                        int x2 = midX + direction.m_x - side.m_x;
                        int y2 = midY + direction.m_y - side.m_y;
                        int x3 = midX - direction.m_x + side.m_x;
                        int y3 = midY - direction.m_y + side.m_y;

                        hit = movementComponent != null
                            ? LogicRect.IsPointInsideRectangle(x1, y1, x2, y2, x3, y3, parentX, parentY)
                            : LogicRect.AreRectanglesIntersecting(x1, y1, x2, y2, x3, y3, midX + direction.m_x + side.m_x, midY + direction.m_y + side.m_y,
                                                                  parentX - parentHalfWidth, parentY - parentHalfHeight,
                                                                  parentX + parentHalfWidth, parentY + parentHalfHeight);
                    }

                    if (!hit)
                    {
                        continue;
                    }
                }

                int squad = -1;
                int squadIndex = -1;

                if (parent is LogicCharacter squadMember && squadMember.GetSquadSplashDamageCap() >= 1)
                {
                    squad = squadMember.m_deploymentGroup;
                    squadIndex = this.m_value304.IndexOf(squad);

                    if (squadIndex != -1 && this.m_value320[squadIndex] >= squadMember.GetSquadSplashDamageCap())
                    {
                        continue;
                    }
                }

                if (parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && hitpointComponent.GetMaxHitpoints() <= damage && !parent.IsFlying() &&
                    !parent.IsHero() && data.GetMaxHitObjects() != 1)
                {
                    LogicCharacter character = (LogicCharacter) parent;

                    if (hitpointComponent.HasShield())
                    {
                        if (hitpointComponent.GetShieldPercent() > 99)
                        {
                            continue;
                        }
                    }
                    else if (character.GetCharacterData().GetSecondaryTroop() == null)
                    {
                        int rnd = this.Rand(parent.GetGlobalID()) & 0xFF;

                        if (rnd > 170)
                        {
                            push.Set((direction.m_x >> 2) + side.m_x, (direction.m_y >> 2) + side.m_y);
                        }
                        else if (rnd > 85)
                        {
                            push.Set(direction.m_x, direction.m_y);
                        }
                        else
                        {
                            push.Set((direction.m_x >> 2) - side.m_x, (direction.m_y >> 2) - side.m_y);
                        }

                        if (character.Eject(push) && squad != -1)
                        {
                            this.AddSquadHit(squad);
                        }

                        continue;
                    }
                }

                if (this.m_hitGameObjects.IndexOf(parent) != -1)
                {
                    continue;
                }

                push.Set(direction.m_x, direction.m_y);

                if (movementComponent != null && this.m_pushBack > 0)
                {
                    this.ApplyPushback((LogicCharacter) parent, push, false);
                }

                this.HitGameObject(parent, damage);
                this.m_hitGameObjects.Add(parent);

                if (squad != -1)
                {
                    this.AddSquadHit(squad);
                }

                if (data.GetMaxHitObjects() > 0 && this.m_hitGameObjects.Size() >= data.GetMaxHitObjects())
                {
                    this.m_targetPosition.Set(this.m_scaledPosition.m_x, this.m_scaledPosition.m_y);
                    break;
                }

                if (data.GetMaxHitBuildings() > 0)
                {
                    if (parent.GetGameObjectType() == LogicGameObjectType.BUILDING && !parent.IsWall())
                    {
                        this.m_hitBuildingCount += 1;
                    }

                    if (this.m_hitBuildingCount >= data.GetMaxHitBuildings())
                    {
                        this.m_targetPosition.Set(this.m_scaledPosition.m_x, this.m_scaledPosition.m_y);
                    }
                }
            }

            direction.Destruct();
            side.Destruct();
            push.Destruct();
        }

        public override void SubTick()
        {
            base.SubTick();

            this.m_areaShieldSpeed = 0;

            bool isInAreaShield = false;
            int damagePercentage = 100;

            if (this.m_myTeam == 1)
            {
                LogicVector2 areaShield = new LogicVector2();

                if (this.m_level.GetProjectileShieldInfo(this.GetMidX(), this.GetMidY(), areaShield))
                {
                    this.m_areaShieldSpeed = areaShield.m_x;

                    isInAreaShield = true;
                    damagePercentage = areaShield.m_y;
                }
            }

            if (this.m_targetReached)
            {
                if (this.m_pullingTarget)
                {
                    LogicMovementComponent movementComponent = null;

                    if (this.m_target != null)
                    {
                        this.m_targetPosition.Set(this.m_target.GetMidX(), this.m_target.GetMidY());
                        this.m_targetPosition.Add(this.m_targetOffset);
                        this.SetPositionXY(this.m_targetPosition.m_x, this.m_targetPosition.m_y);

                        movementComponent = this.m_target.GetMovementComponent();
                    }

                    // The pull ends with its shooter, but not over a wall or a building.
                    this.m_pullingTarget = movementComponent != null && this.m_target.IsAlive() &&
                                           (this.m_groups != null && this.m_groups.IsAlive() || !this.IsOverPassableTile(this.m_target)) &&
                                           movementComponent.GetMovementSystem().IsPushed();

                    if (!this.m_pullingTarget && movementComponent != null)
                    {
                        movementComponent.GetMovementSystem().ClearPushBack();
                    }

                    if (this.m_groups != null && this.m_groups.GetGameObjectType() == LogicGameObjectType.BUILDING)
                    {
                        LogicBuilding building = (LogicBuilding) this.m_groups;

                        building.SetPullingTarget(this.m_pullingTarget);
                        building.SetUpdateCombatTarget(!this.m_pullingTarget && !this.m_pullPending);
                    }
                }

                if (this.m_damageTime > 0)
                {
                    this.UpdateDamage(damagePercentage);
                }

                return;
            }

            if (this.m_targetGroups && this.m_target != null && this.m_groups != null)
            {
                LogicCombatComponent combatComponent = this.m_groups.GetCombatComponent();

                if (combatComponent != null && !combatComponent.IsInRange(this.m_target, 100))
                {
                    this.m_target = null;
                }
            }

            this.UpdateTarget();

            if (this.m_penetrating)
            {
                this.UpdatePenetrating(damagePercentage);
            }

            if (isInAreaShield)
            {
                this.m_areaShieldDelay = LogicMath.Min(this.m_areaShieldDelay, 184) + 16;
            }
            else if (this.m_areaShieldDelay > 0)
            {
                this.m_areaShieldDelay = LogicMath.Max(this.m_areaShieldDelay, 4) - 4;
            }

            if (this.m_target != null && this.m_target.GetMovementComponent() != null)
            {
                int x = this.m_targetOffset.m_x + this.m_target.GetMidX() * 8;
                int y = this.m_targetOffset.m_y + this.m_target.GetMidY() * 8;

                if (this.m_areaShieldDelay == 0)
                {
                    this.m_targetPosition.Set(x, y);
                }
                else
                {
                    LogicVector2 newDirection = new LogicVector2(x - this.m_scaledPosition.m_x, y - this.m_scaledPosition.m_y);
                    LogicVector2 prevDirection = new LogicVector2(this.m_flightDirection.m_x, this.m_flightDirection.m_y);

                    int maxStep = newDirection.Normalize(512) / 500;

                    prevDirection.Normalize(512);

                    if (LogicMath.Abs(LogicMath.NormalizeAngle180(newDirection.GetAngle() - prevDirection.GetAngle())) > 30)
                    {
                        this.m_target = null;
                    }
                    else
                    {
                        this.m_targetPosition.m_x += LogicMath.Clamp(x - this.m_targetPosition.m_x, -maxStep, maxStep);
                        this.m_targetPosition.m_y += LogicMath.Clamp(y - this.m_targetPosition.m_y, -maxStep, maxStep);
                    }

                    newDirection.Destruct();
                    prevDirection.Destruct();
                }
            }

            LogicProjectileData data = this.GetProjectileData();

            this.m_movementStep.m_x = this.m_targetPosition.m_x - this.m_scaledPosition.m_x;
            this.m_movementStep.m_y = this.m_targetPosition.m_y - this.m_scaledPosition.m_y;

            int distance = (200 - this.m_areaShieldDelay) * (this.GetSpeed() - this.m_areaShieldSpeed) / 25 + 8 * this.m_areaShieldSpeed;

            // Check barriers before arrival.
            bool intercepted = this.HitBarrier(distance);
            if (intercepted || distance * distance >= this.m_movementStep.GetDistanceSquaredTo(0, 0) && this.m_travelTime >= data.GetFixedTravelTime())
            {
                this.TargetReached(damagePercentage, intercepted);
            }
            else
            {
                this.m_flightDirection.m_x = this.m_movementStep.m_x;
                this.m_flightDirection.m_y = this.m_movementStep.m_y;

                if (data.GetUseNormalizeLenghtFix())
                {
                    int absX = LogicMath.Abs(this.m_movementStep.m_x);
                    int absY = LogicMath.Abs(this.m_movementStep.m_y);

                    for (int length = LogicMath.Max(absX, absY) + ((53 * LogicMath.Min(absX, absY)) >> 7); length >= 0xFFFF; length >>= 1)
                    {
                        this.m_movementStep.m_x >>= 1;
                        this.m_movementStep.m_y >>= 1;
                    }
                }

                this.m_movementStep.Normalize(distance);

                if (this.m_stopToTargetTime != 0)
                {
                    this.m_stopToTargetTime = LogicMath.Max(this.m_stopToTargetTime, 16) - 16;
                }
                else
                {
                    this.m_scaledPosition.Add(this.m_movementStep);
                }

                this.SetPositionXY(this.m_scaledPosition.m_x >> 3, this.m_scaledPosition.m_y >> 3);

                this.m_impactDirection.m_x = this.m_movementStep.m_x >> 3;
                this.m_impactDirection.m_y = this.m_movementStep.m_y >> 3;
            }

            if (this.m_shockwavePushStrength > 0)
            {
                this.ApplyShockwaveEffect(this.m_myTeam, this.m_targetType);
            }

            this.m_travelTime += 16;
        }

        private bool IsOverPassableTile(LogicGameObject gameObject)
        {
            LogicVector2 position = gameObject.GetMovementComponent().GetMovementSystem().GetPosition();

            return gameObject.GetTileMap().IsPassablePathFinder(position.m_x >> 8, position.m_y >> 8);
        }

        private bool HitBarrier(int distance)
        {
            if (this.m_target == null || this.m_damage <= 0 || this.m_damageRadius > 0 || this.m_penetrating || this.m_shockwavePushStrength > 0)
                return false;

            int radius = this.m_target.GetBarrierRadius();
            if (radius <= 0 || this.m_target.GetHitpointComponent()?.IsEnemyForTeam(this.m_myTeam) != true)
                return false;

            int reach = radius + (distance >> 3);
            int dx = this.GetMidX() - this.m_target.GetMidX();
            int dy = this.GetMidY() - this.m_target.GetMidY();
            if (LogicMath.Abs(dx) > reach || LogicMath.Abs(dy) > reach)
                return false;

            int squared = dx * dx + dy * dy;
            if (squared > reach * reach)
                return false;

            if (squared > radius * radius)
            {
                this.m_movementStep.Set(dx, dy);
                this.m_movementStep.Normalize(radius);
                this.m_scaledPosition.Set(8 * (this.m_target.GetMidX() + this.m_movementStep.m_x), 8 * (this.m_target.GetMidY() + this.m_movementStep.m_y));
                this.SetPositionXY(this.m_scaledPosition.m_x >> 3, this.m_scaledPosition.m_y >> 3);
            }

            return true;
        }

        public void TargetReached(int damagePercent, bool intercepted = false)
        {
            LogicProjectileData data = this.GetProjectileData();
            LogicBuilding building = this.m_groups != null && this.m_groups.GetGameObjectType() == LogicGameObjectType.BUILDING ? (LogicBuilding) this.m_groups : null;

            if (this.m_penetrating && data.GetReturningProjectile())
            {
                int startX = this.m_startPosition.m_x * 8;
                int startY = this.m_startPosition.m_y * 8;

                if (startX != this.m_targetPosition.m_x || startY != this.m_targetPosition.m_y)
                {
                    this.m_targetPosition.Set(startX, startY);

                    if (this.m_hitGameObjects != null)
                    {
                        this.m_hitGameObjects.Clear();
                    }

                    return;
                }

                if (building != null)
                {
                    building.SetUpdateCombatTarget(true);
                }
            }

            this.m_damageTime = data.GetDamageDelay();
            this.UpdateDamage(damagePercent);

            bool extended = data.GetTrackTarget() && this.m_penetrating && this.m_target != null;

            if (extended)
            {
                LogicVector2 extraRange = new LogicVector2(this.m_target.GetMidX() - this.m_groups.GetMidX(), this.m_target.GetMidY() - this.m_groups.GetMidY());

                extraRange.Normalize(this.m_penetratingExtraRange);

                this.m_targetPosition.Set((extraRange.m_x * 8 + this.m_scaledPosition.m_x) & ~7, (extraRange.m_y * 8 + this.m_scaledPosition.m_y) & ~7);

                extraRange.Destruct();
            }
            else
            {
                this.m_targetReached = true;
            }

            if (this.m_dummy)
            {
                return;
            }

            if (this.m_target != null)
            {
                if (this.m_frostOnHitTime > 0)
                {
                    this.m_target.Freeze(this.m_frostOnHitTime, 0, this.m_frostOnHitPercent);
                }

                if (this.m_stunTime > 0)
                {
                    this.m_target.Stun(this.m_stunTime);
                }

                if (!intercepted && this.m_bounceCount > 0)
                {
                    this.m_bounceTargets.Add(this.m_target);
                    this.m_damage = (100 - data.GetBounceDamageReductionPercent()) * this.m_damage / 100;
                    this.Retarget(false);
                    this.m_stopToTargetTime = data.GetStopToTargetTime();
                }
            }

            if (this.m_hitSpell != null)
            {
                LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(this.m_hitSpell, this.m_level, this.m_villageType);

                spell.SetUpgradeLevel(this.m_hitSpellLevel);

                if (intercepted || data.GetSnapTargetToPassable() || !data.GetTrackTarget())
                {
                    spell.SetInitialPosition(this.GetMidX(), this.GetMidY());
                }
                else if (this.m_target != null)
                {
                    spell.SetInitialPosition(this.m_target.GetMidX(), this.m_target.GetMidY());
                }
                else
                {
                    spell.SetInitialPosition(this.m_targetPosition.m_x >> 3, this.m_targetPosition.m_y >> 3);
                }

                spell.SetTeam(this.m_myTeam);

                int directionX = this.GetX() - this.m_startPosition.m_x;
                int directionY = this.GetY() - this.m_startPosition.m_y;

                if (directionX == 0 && directionY == 0 && this.m_groups != null)
                {
                    directionX = this.GetX() - this.m_groups.GetMidX();
                    directionY = this.GetY() - this.m_groups.GetMidY();
                }

                spell.SetDirection(directionX, directionY);

                if (data.GetHitSpellInheritAffectType())
                {
                    spell.SetTargetType(this.m_targetType);
                    spell.SetHitOffset(-7 * this.m_randomHitRange / 10);
                }
                else if (data.GetHitSpellEffectAtAirTargetHeight() && this.m_targetType == 0)
                {
                    spell.SetHitHeight(this.m_randomHitRange);
                }

                int spellBoost = this.m_spellDamageBoost;
                if (data.GetSpellsBoostedByParent())
                    spellBoost += this.m_damageBoostPercent;

                if (spellBoost != 0)
                    spell.SetTotalDamageBoostPercent(spellBoost);

                if (this.m_groups != null && this.m_groups.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacter character = (LogicCharacter) this.m_groups;

                    if (character.GetIsClonedUnit())
                    {
                        spell.SetDuplicateLifeTime(LogicMath.Max(character.GetDuplicateLifeTime(), 0));
                    }
                }

                if (this.m_spellSpawnData != null && this.m_spellSpawnLevel >= 0)
                {
                    spell.SetSpawnUnit(this.m_spellSpawnData, this.m_spellSpawnLevel, 1);
                }

                this.GetGameObjectManager().AddGameObject(spell, -1);
            }

            if (this.m_groups != null && this.m_groups.GetCombatComponent() != null && this.m_groups.GetCombatComponent().GetSpawnOnAttack())
            {
                SpawnEventParams spawnEventParams = new SpawnEventParams(null, 0, 0);

                spawnEventParams.SetPosition(this.GetMidX(), this.GetMidY());

                LogicCharacter character = this.m_groups.SpawnEvent(spawnEventParams);

                if (character != null && character.GetCharacterData().GetInheritHealthPercentage())
                {
                    LogicCharacter shooter = (LogicCharacter) this.m_groups;

                    character.GetHitpointComponent().SetHitpoints(LogicMath.Max(character.GetMaxHitpoints() * shooter.GetRemainingHitpointPercent() / 10000, 1));
                    character.SetIsClonedUnit(shooter.GetIsClonedUnit(), shooter.GetDuplicateLifeTime());
                }
            }

            if (data.GetTrackTarget() && this.m_target != null && this.m_target.GetMovementComponent() != null)
            {
                LogicCharacter character = (LogicCharacter) this.m_target;

                if (data.GetPullTarget())
                {
                    this.PullTarget(character);
                }
                else if (this.m_pushBack > 0)
                {
                    LogicVector2 push = new LogicVector2((this.m_targetPosition.m_x >> 3) - this.m_startPosition.m_x, (this.m_targetPosition.m_y >> 3) - this.m_startPosition.m_y);

                    this.ApplyPushback(character, push, true);

                    push.Destruct();
                }
            }

            this.m_pullPending = false;

            if (building != null)
            {
                building.SetPullProjectileInFlight(false);
                building.SetUpdateCombatTarget(!this.m_pullingTarget);
            }

            if (!intercepted && this.m_bounceProjectile)
            {
                int idx = -1;

                for (int i = 0; i < LogicProjectile.MAX_BOUNCES; i++)
                {
                    if (this.m_bouncePositions[i] != null)
                    {
                        idx = i;
                        break;
                    }
                }

                this.m_target = null;

                if (idx != -1)
                {
                    LogicVector2 bouncePosition = this.m_bouncePositions[idx];

                    this.m_bouncePositions[idx] = null;

                    LogicEffectData bounceEffect = data.GetBounceEffect();

                    if (bounceEffect != null)
                    {
                        this.m_listener.PlayEffect(bounceEffect);
                    }

                    bool flyingTarget = this.m_targetType == 0;

                    this.SetTargetPos(bouncePosition.m_x, bouncePosition.m_y, flyingTarget ? 1000 : 0, this.m_myTeam, flyingTarget);

                    this.m_targetReached = false;
                    this.m_travelTime = 0;

                    bouncePosition.Destruct();
                }
            }

            if (extended)
            {
                this.m_target = null;
            }
        }

        public bool Retarget(bool anyDistance, LogicArrayList<LogicGameObject> ignoreTargets = null)
        {
            LogicProjectileData data = this.GetProjectileData();
            LogicVector2 closestPoint = new LogicVector2();

            int closestDistance = 0x7FFFFFFF;
            int closestPreferredDistance = 0x7FFFFFFF;

            LogicGameObject closestTarget = null;
            LogicGameObject closestPreferredTarget = null;

            for (int i = 0; i < 2; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.GetGameObjectManager().GetGameObjects(i == 0 ? LogicGameObjectType.BUILDING : LogicGameObjectType.CHARACTER);

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    LogicGameObject gameObject = gameObjects[j];

                    if (ignoreTargets != null && ignoreTargets.IndexOf(gameObject) != -1 || !this.CheckTarget(gameObject))
                    {
                        continue;
                    }

                    int distance;

                    if (this.m_bounceTargets != null && this.m_bounceTargets.Size() != 0 || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
                    {
                        distance = this.GetDistanceSquaredTo(gameObject);
                    }
                    else
                    {
                        LogicGamePlayUtil.GetClosestPointInObject(this.GetMidX(), this.GetMidY(), gameObject, closestPoint);

                        int distanceX = closestPoint.m_x - this.GetMidX();
                        int distanceY = closestPoint.m_y - this.GetMidY();

                        distance = distanceX * distanceX + distanceY * distanceY;
                    }

                    if (!anyDistance && distance > data.GetMaxBounceDistance())
                    {
                        continue;
                    }

                    LogicData preferredTarget = this.m_secondaryTargetClass != null && this.m_bounceTargets != null && this.m_bounceTargets.Size() != 0 &&
                                                this.m_bounceTargets[0] != null
                        ? this.m_secondaryTargetClass
                        : this.m_preferredTarget;

                    bool preferred = i == 0 && LogicCombatComponent.IsPreferredTarget(preferredTarget, gameObject);

                    if ((distance <= closestDistance || preferred) && distance <= closestPreferredDistance)
                    {
                        if (preferred)
                        {
                            closestPreferredDistance = distance;
                            closestPreferredTarget = gameObject;
                        }

                        closestDistance = distance;
                        closestTarget = gameObject;
                    }
                }
            }

            closestPoint.Destruct();

            LogicGameObject target = closestPreferredTarget ?? closestTarget;

            if (target != null)
            {
                if (this.m_bounceCount >= 1)
                {
                    this.m_bounceCount -= 1;
                }

                this.m_targetReached = false;

                this.SetTarget(this.GetMidX(), this.GetMidY(), this.m_bounceCount, target, false);
                this.SetInitialPosition(this.m_groups, this.GetMidX(), this.GetMidY());
            }

            return target != null;
        }

        public LogicGameObject GetTarget()
        {
            return this.m_target;
        }

        public void PullTarget(LogicCharacter character)
        {
            if (this.m_groups != null && this.m_groups.IsAlive())
            {
                LogicVector2 pull = new LogicVector2(this.m_groups.GetMidX() - character.GetMidX(), this.m_groups.GetMidY() - character.GetMidY());

                int distance = LogicMath.Sqrt(pull.m_x * pull.m_x + pull.m_y * pull.m_y) - 512;

                pull.Normalize(distance);

                LogicMovementSystem movementSystem = character.GetMovementComponent().GetMovementSystem();

                movementSystem.ManualPushBack(pull, 500 * LogicMath.Min(distance, 20480) / this.GetProjectileData().GetSpeed(), this.m_groups.GetGlobalID(), true,
                                              !character.IsFlying());
                movementSystem.SetRetargetAfterPushback(true);

                this.m_pullingTarget = true;

                if (this.m_groups.GetGameObjectType() == LogicGameObjectType.BUILDING)
                {
                    LogicBuilding building = (LogicBuilding) this.m_groups;

                    building.SetPullingTarget(true);
                    building.SetUpdateCombatTarget(false);
                }

                pull.Destruct();
            }
        }

        public void ApplyPushback(LogicCharacter character, LogicVector2 direction, bool a3)
        {
            if (this.m_pushBackHousingLimit == 0 || LogicGamePlayUtil.GetHousingSpace(character.GetCharacterData(), character.GetUpgradeLevel()) <= this.m_pushBackHousingLimit)
            {
                direction.Normalize(this.m_pushBack);

                character.GetMovementComponent().GetMovementSystem().ManualPushBack(direction, this.m_pushBackTime != 0 ? this.m_pushBackTime : this.m_pushBack,
                                                                                    this.m_groups != null ? this.m_groups.GetGlobalID() : 0, a3, false);
            }
        }

        public bool CheckTarget(LogicGameObject gameObject)
        {
            if (this.m_groups == null || this.m_target == gameObject || !gameObject.IsAlive() || gameObject.GetHitpointComponent() == null)
            {
                return false;
            }

            LogicCombatComponent attackerCombatComponent = this.m_groups.GetCombatComponent();

            bool targetsFriends = attackerCombatComponent != null && attackerCombatComponent.ShouldTargetFriendlyUnits();

            if (gameObject.GetHitpointComponent().IsEnemyForTeam(this.m_myTeam) == targetsFriends || this.m_groups == gameObject ||
                gameObject.IsInvisible() && (attackerCombatComponent == null || attackerCombatComponent.GetDamage(0) >= 0))
            {
                return false;
            }

            LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

            if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null))
            {
                return false;
            }

            bool isBuilding = gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING;

            if (isBuilding && (gameObject.IsHidden() || gameObject.IsWall()))
            {
                return false;
            }

            if (attackerCombatComponent != null)
            {
                bool altAttackMode = attackerCombatComponent.IsAlternativeAttackModeActive(false);

                if (!gameObject.IsTargetableByGroundAndAir() && (gameObject.IsFlying()
                    ? !attackerCombatComponent.GetAttackerItemData().GetTrackAirTargets(altAttackMode)
                    : !attackerCombatComponent.GetAttackerItemData().GetTrackGroundTargets(altAttackMode)))
                {
                    return false;
                }
            }
            else if ((gameObject.IsFlying() ? this.m_targetType == 1 : this.m_targetType == 0) && !gameObject.IsTargetableByGroundAndAir())
            {
                return false;
            }

            if (this.m_bounceTargets != null && this.m_bounceTargets.IndexOf(gameObject) != -1)
            {
                return false;
            }

            return this.m_damage >= 0 || !isBuilding && !gameObject.IsSiegeMachine();
        }

        private void AddSquadHit(int squad)
        {
            int index = this.m_value304.IndexOf(squad);

            if (index != -1)
            {
                this.m_value320[index] += 1;
            }
            else
            {
                this.m_value304.Add(squad);
                this.m_value320.Add(1);
            }
        }

        public LogicGameObject FindTargetNear(int x, int y, int radius)
        {
            LogicArrayList<LogicCharacter> characters = this.m_level.GetBattleGrid().GetCharactersInRadius(x, y, radius, 0);
            LogicCharacter target = null;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (hitpointComponent == null || hitpointComponent.GetTeam() == this.m_myTeam || !character.IsAlive() || !character.IsValidTarget272() ||
                    character.IsInvisible() || combatComponent == null || combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null)
                {
                    continue;
                }

                if ((character.IsFlying() ? this.m_targetType == 1 : this.m_targetType == 0) && !character.IsTargetableByGroundAndAir())
                {
                    continue;
                }

                if (target == null || character.GetGlobalID() < target.GetGlobalID())
                {
                    target = character;
                }
            }

            return target;
        }

        public int GetSpeed()
        {
            LogicProjectileData projectileData = this.GetProjectileData();

            if (projectileData.GetFixedTravelTime() > this.m_travelTime)
            {
                LogicVector2 position = new LogicVector2((this.m_targetPosition.m_x - this.m_scaledPosition.m_x) >> 3, (this.m_targetPosition.m_y - this.m_scaledPosition.m_y) >> 3);

                int speed = 16 * position.GetLength() / (projectileData.GetFixedTravelTime() - this.m_travelTime);

                position.Destruct();

                return speed;
            }

            return 16 * projectileData.GetSpeed() / 1000;
        }

        public int GetTimeToTarget()
        {
            LogicProjectileData projectileData = this.GetProjectileData();

            if (projectileData.GetFixedTravelTime() != 0)
            {
                return LogicMath.Max(projectileData.GetFixedTravelTime() - this.m_travelTime, 1);
            }

            LogicVector2 position = new LogicVector2((this.m_targetPosition.m_x - this.m_scaledPosition.m_x) >> 3, (this.m_targetPosition.m_y - this.m_scaledPosition.m_y) >> 3);

            int time = position.GetLength() / projectileData.GetSpeed();

            position.Destruct();

            return LogicMath.Max(time, 1);
        }
    }
}
