namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicMovementComponent : LogicComponent
    {
        private readonly LogicMovementSystem m_movementSystem = new LogicMovementSystem();
        private readonly LogicVector2 m_attackPosition = new LogicVector2();

        private int m_targetStartX = -1;
        private int m_targetStartY = -1;
        private long m_closerDistance;
        private int m_pathLifetime;
        private int m_wallCount;
        private int m_patrolPathTime;
        private int m_attackPositionRandom;
        private int m_jumpTime;
        private int m_patrolPoint;
        private int m_alertPositionX;
        private int m_alertPositionY;
        private int m_value424;

        private bool m_underground;
        private bool m_flying;
        private bool m_noClipping;
        private bool m_moving;
        private bool m_notPassablePos;
        private bool m_patrolEnabled;
        private bool m_alerted;
        private bool m_hasAlerted;
        private bool m_preferredTargetMovementStarted;
        private bool m_movingToPreferredTarget;
        private bool m_avoidNoise;
        private bool m_clearTargetOverride;
        private bool m_ignorePath;
        private bool m_value421;

        private LogicRandom m_random;
        private LogicGameObject m_baseBuilding;
        private LogicArrayList<LogicGameObject> m_nearestBuildings;
        private LogicData m_preferredMovementTarget;
        private LogicGameObject m_closestPreferredTarget;

        public LogicMovementComponent(LogicGameObject gameObject, int speed, bool flying, bool underground, bool avoidNoise) : base(gameObject)
        {
            if (underground)
            {
                int minerSpeedRandomPercentage = LogicDataTables.GetGlobals().GetMinerSpeedRandomPercentage();

                if (minerSpeedRandomPercentage >= 1)
                {
                    speed = (gameObject.Rand(100) % minerSpeedRandomPercentage + 100) * speed / 100;
                }
            }

            this.m_movementSystem.Init(speed, this, null);
            this.m_flying = flying;
            this.m_underground = underground;
            this.m_avoidNoise = avoidNoise;
        }

        public LogicData GetPreferredMovementTarget()
        {
            return this.m_preferredMovementTarget;
        }

        public void SetPreferredMovementTarget(LogicData data)
        {
            this.m_preferredMovementTarget = data;
        }

        public bool IsNoClipping()
        {
            return this.m_noClipping;
        }

        public void SetNoClipping(bool value)
        {
            this.m_noClipping = value;
        }

        public bool IsMovingToPreferredTarget()
        {
            return this.m_movingToPreferredTarget;
        }

        public void SetSpeed(int speed)
        {
            this.m_movementSystem.SetSpeed(speed);
        }

        public void SetAbilitySpeedBoost(int speed)
        {
            this.m_movementSystem.SetAbilitySpeedBoost(speed);
        }

        public void SetAvoidNoise(bool value)
        {
            this.m_avoidNoise = value;
        }

        public void SetUnderground(bool value)
        {
            this.m_underground = value;
        }

        public override void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            base.RemoveGameObjectReferences(gameObject);

            if (this.m_baseBuilding == gameObject)
            {
                this.m_baseBuilding = null;
            }

            if (this.m_closestPreferredTarget == gameObject)
            {
                this.m_closestPreferredTarget = null;
            }

            this.m_movementSystem.RemoveGameObjectReferences(gameObject);
        }

        public LogicGameObject GetBaseBuilding()
        {
            return this.m_baseBuilding;
        }

        public void SetBaseBuilding(LogicGameObject gameObject)
        {
            this.m_baseBuilding = gameObject;
        }

        public int GetClosestPatrolPoint(int x, int y, LogicArrayList<LogicVector2> patrolPath)
        {
            int closestDistance = -1;
            int closestIdx = 0;

            for (int i = 0; i < patrolPath.Size(); i++)
            {
                int distanceSquared = patrolPath[i].GetDistanceSquaredTo(x, y);

                if (distanceSquared < closestDistance || closestDistance < 0)
                {
                    closestIdx = i;
                    closestDistance = distanceSquared;
                }
            }

            return closestIdx;
        }

        public int EvaluateTargetCost(LogicGameObject target)
        {
            LogicMovementComponent movementComponent = target.GetMovementComponent();

            if (!this.m_flying && !this.m_underground && !this.m_noClipping && movementComponent != null && movementComponent.m_notPassablePos &&
                (!target.IsHero() || !this.m_parent.GetCombatComponent().GetPreferHeroes()))
            {
                return 0x7FFFFFFF;
            }

            this.MoveTo(target, true);

            if (this.m_jumpTime >= 1 && !this.m_noClipping && movementComponent == null &&
                !this.m_parent.GetTileMap().IsPassablePathFinder(this.m_targetStartX >> 8, this.m_targetStartY >> 8))
            {
                return 0x7FFFFFFF;
            }

            if (LogicDataTables.GetGlobals().PruneAttackPositionEvaluationPaths() && !this.m_noClipping)
            {
                LogicArrayList<LogicVector2> path = this.m_movementSystem.GetPath();
                LogicTileMap tileMap = this.m_parent.GetTileMap();

                int attackDistance = this.GetAttackDist(null);

                for (int i = path.Size() - 1; i >= 1; i--)
                {
                    LogicVector2 point = path[i];

                    if (tileMap.IsPassablePathFinder(point.m_x >> 8, point.m_y >> 8))
                    {
                        LogicGamePlayUtil.GetClosestPointInObject(point.m_x, point.m_y, target, this.m_attackPosition);

                        if (this.m_attackPosition.GetDistanceSquared(point) <= attackDistance * attackDistance)
                        {
                            this.m_movementSystem.SkipPathPoints(i);
                            break;
                        }
                    }
                }
            }

            int pathLength = this.m_movementSystem.GetPathLength() - this.m_movementSystem.GetSegmentDistance();

            if (this.m_movementSystem.IsAttackPositionUnavailable())
            {
                pathLength += 358400;
            }

            this.m_wallCount = this.m_movementSystem.GetWallCountInPath();

            if (this.m_parent.GetHitpointComponent().GetTeam() == 1 && this.m_wallCount >= 1 && this.m_jumpTime < 1)
            {
                return 0x7FFFFFFF;
            }

            if (this.HasPermanentJumping())
            {
                return pathLength;
            }

            int wallCost = 3584 * this.m_wallCount;

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                int wallMovementCost = ((LogicCharacter) this.m_parent).GetCharacterData().GetWallMovementCost();

                if (wallMovementCost >= 1)
                {
                    wallCost = (wallMovementCost * wallCost) >> 8;
                }
            }

            return pathLength + wallCost;
        }

        // Underground units dig in before they start to move.
        public void StartsMove()
        {
            if (!this.m_underground || this.m_value421 || this.m_parent.GetCombatComponent().IsUnderground())
            {
                return;
            }

            int threshold = ((LogicCharacter) this.m_parent).GetCharacterData().GetUndergroundThreshold();
            LogicVector2 end = this.m_movementSystem.GetPathEndPosition();

            if (this.m_movementSystem.GetDistSqToEnd() < threshold * threshold &&
                this.m_parent.GetTileMap().GetPathFinder().IsLineOfSightClearAccurate(this.m_parent.GetMidX(), this.m_parent.GetMidY(), end.m_x, end.m_y))
            {
                return;
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();

            this.m_value421 = true;
            this.m_value424 = this.m_parent.Rand(0) % globals.GetMinerHideTimeRandom() + globals.GetMinerHideTime();
        }

        public void EnableJump(int ms, bool updateJumping = false)
        {
            if (this.m_underground || this.m_flying || this.m_parent.IsSiegeMachine())
                return;

            if (this.m_jumpTime <= 0)
            {
                this.m_parent.GetCombatComponent().ForceNewTarget(LogicDataTables.GetGlobals().GetForceNewTargetJumpMaxNoise(), false);
                if (updateJumping && !this.m_parent.GetLevel().GetLiveGlobalManager().IsDynamicFeatureFlagOn("DisableUpdateJumpingWhenEnablingJump"))
                {
                    LogicVector2 position = this.m_movementSystem.GetPosition();
                    this.m_notPassablePos = !this.m_noClipping && !this.m_parent.GetTileMap().IsPassablePathFinder(position.m_x >> 8, position.m_y >> 8);
                }
            }

            this.m_jumpTime = ms;
        }

        public bool IsFlying()
        {
            return this.m_flying;
        }

        public void SetFlying(bool value)
        {
            this.m_flying = value;
        }

        public bool IsInNotPassablePosition()
        {
            return this.m_notPassablePos;
        }

        public bool GetPatrolEnabled()
        {
            return this.m_patrolEnabled;
        }

        public bool IsUnderground()
        {
            return this.m_underground;
        }

        public int GetJump()
        {
            return this.m_jumpTime;
        }

        public bool HasPermanentJumping()
        {
            return this.m_jumpTime > (LogicDataTables.GetGlobals().UseWallWeightsForJumpSpell() ? 10000 : 0);
        }

        public bool CanJump()
        {
            return !this.m_parent.IsSiegeMachine();
        }

        public bool IsMoving()
        {
            return !this.m_movementSystem.NotMoving();
        }

        public void Stop()
        {
            this.m_movementSystem.ClearPath();
            this.m_clearTargetOverride = false;
            this.m_moving = false;
        }

        public LogicMovementSystem GetMovementSystem()
        {
            return this.m_movementSystem;
        }

        public void GetAlertTarget(LogicVector2 position)
        {
            if (this.m_alerted)
            {
                position.Set(this.m_alertPositionX, this.m_alertPositionY);
            }
        }

        public bool IsCurrentPathReusable()
        {
            LogicArrayList<LogicVector2> path = this.m_movementSystem.GetPath();

            if (path.Size() == 0 || this.m_movementSystem.IsAttackPositionUnavailable() || this.m_movementSystem.GetBaseSpeed() < 1 || this.m_movementSystem.IsJumpingOverWall() || this.m_ignorePath)
            {
                return false;
            }

            for (int i = 0; i < path.Size(); i++)
            {
                if (!this.m_parent.GetTileMap().IsPassablePathFinder(path[i].m_x >> 8, path[i].m_y >> 8))
                {
                    return false;
                }
            }

            return true;
        }

        public void DoPoisonAvoidance()
        {
            LogicHitpointComponent hitpointComponent = this.m_parent.GetHitpointComponent();

            if (!this.m_movementSystem.NotMoving() || hitpointComponent == null || hitpointComponent.GetPoisonTimeRemaining() < 1)
            {
                return;
            }

            this.InitRandom();

            LogicTileMap tileMap = this.m_parent.GetTileMap();
            LogicArrayList<LogicGameObject> spells = this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.SPELL);

            for (int i = 0; i < 25; i++)
            {
                int distance = this.m_random.Rand(i << 8);
                int angle = this.m_random.Rand(360);
                int x = this.m_parent.GetMidX() + ((LogicMath.Sin(angle) * distance) >> 10);
                int y = this.m_parent.GetMidY() + ((LogicMath.Cos(angle) * distance) >> 10);

                if (tileMap.IsPassablePathFinder(x >> 8, y >> 8))
                {
                    bool noPoison = true;

                    for (int j = 0; j < spells.Size(); j++)
                    {
                        LogicSpell spell = (LogicSpell) spells[j];

                        int radius = spell.GetSpellData().GetRadius(spell.GetUpgradeLevel());
                        int distanceX = x - spell.GetMidX();
                        int distanceY = y - spell.GetMidY();

                        if (distanceX * distanceX + distanceY * distanceY < (uint) (radius * radius))
                        {
                            noPoison &= spell.GetSpellData().GetPoisonDamage(0) < 1;
                        }
                    }

                    if (noPoison)
                    {
                        this.MoveTo(x, y, false);
                        return;
                    }
                }
            }
        }

        public override void Tick()
        {
            LogicCombatComponent combatComponent = this.m_parent.GetCombatComponent();

            if (this.m_clearTargetOverride)
            {
                if (!this.m_movementSystem.NotMoving())
                {
                    return;
                }

                this.m_clearTargetOverride = false;
                combatComponent.SetTargetOverride(null, 200);
            }

            if (this.m_preferredMovementTarget != null)
            {
                bool siegeMachine = this.m_parent.IsSiegeMachine();

                if (this.m_closestPreferredTarget != null)
                {
                    bool targetDestroyed = !siegeMachine && !this.m_closestPreferredTarget.IsAlive();

                    if (!this.m_movementSystem.NotMoving() && !targetDestroyed)
                    {
                        this.m_preferredTargetMovementStarted = true;
                    }
                    else if (this.m_preferredTargetMovementStarted || targetDestroyed)
                    {
                        if (combatComponent.IsInRange(this.m_closestPreferredTarget, 100) || targetDestroyed)
                        {
                            if (siegeMachine && LogicDataTables.GetGlobals().SiegeMachineSelfDestructOnReachingTarget())
                            {
                                LogicHitpointComponent hitpointComponent = this.m_parent.GetHitpointComponent();

                                if (hitpointComponent != null && hitpointComponent.GetHitpoints() >= 1)
                                {
                                    hitpointComponent.SetHitpoints(0);
                                    hitpointComponent.ProcessDeath();
                                }
                            }
                            else
                            {
                                this.m_movingToPreferredTarget = false;
                                this.m_preferredMovementTarget = null;
                                this.m_closestPreferredTarget = null;
                                this.NewTargetFound();
                            }
                        }

                        this.m_preferredTargetMovementStarted = false;
                    }
                    else if (combatComponent.AttacksTowardsTarget())
                    {
                        this.NewTargetFound();
                    }
                }
                else
                {
                    this.m_moving = false;
                    this.m_movingToPreferredTarget = false;
                    this.m_movementSystem.ClearPath();

                    LogicBuildingFilter filter = new LogicBuildingFilter();

                    if (this.m_preferredMovementTarget.GetDataType() == LogicDataType.BUILDING_CLASS)
                    {
                        filter.AddBuildingClass(this.m_preferredMovementTarget);
                    }
                    else
                    {
                        filter.AddObjectData(this.m_preferredMovementTarget);
                    }

                    filter.PassEnemyOnly(this.m_parent);
                    filter.SetAliveOnly(false);

                    LogicGameObject closestGameObject = this.m_parent.GetGameObjectManager().GetClosestGameObject(this.m_parent.GetX(), this.m_parent.GetY(), filter);

                    if (closestGameObject != null && (siegeMachine || closestGameObject.IsAlive()))
                    {
                        this.m_closestPreferredTarget = closestGameObject;
                        this.m_preferredTargetMovementStarted = true;
                        this.m_movingToPreferredTarget = true;
                    }
                    else
                    {
                        this.m_preferredMovementTarget = null;
                    }

                    this.NewTargetFound();
                    filter.Destruct();
                }
            }

            if (!combatComponent.IsTargetGroupsOverride() && this.m_closestPreferredTarget == null && combatComponent.GetTarget(0) == null && !this.m_notPassablePos && !this.m_patrolEnabled &&
                combatComponent.GetUndergroundTime() <= 0 && combatComponent.GetDefenceUnitProductionBuilding() == null)
            {
                LogicHitpointComponent hitpointComponent = this.m_parent.GetHitpointComponent();

                if (LogicDataTables.GetGlobals().UsePoisonAvoidance() && hitpointComponent != null && this.m_parent.IsAlive() &&
                    hitpointComponent.GetPoisonTimeRemaining() >= 1 && hitpointComponent.GetTeam() == 1 && !this.m_parent.IsFrozen())
                {
                    this.DoPoisonAvoidance();
                }
                else
                {
                    this.m_moving = false;
                    this.m_movementSystem.ClearPath();
                }
            }

            if (this.m_moving && this.m_pathLifetime >= 1)
            {
                if (this.m_notPassablePos)
                {
                    this.m_pathLifetime = LogicMath.Max(this.m_pathLifetime - 64, 1);
                }
                else
                {
                    this.m_pathLifetime = LogicMath.Max(this.m_pathLifetime - 64, 0);

                    if (this.m_pathLifetime == 0)
                    {
                        this.NewTargetFound();
                    }
                }
            }

            this.m_movementSystem.RescueStuckOnUnpassable();

            if (!this.m_patrolEnabled || this.m_baseBuilding == null)
            {
                return;
            }

            LogicArrayList<LogicVector2> patrolPath = null;

            if (this.m_baseBuilding.GetGameObjectType() == LogicGameObjectType.HERO_FLAG)
            {
                patrolPath = ((LogicHeroFlag) this.m_baseBuilding).GetPatrolPath();
            }
            else if (this.m_baseBuilding.GetGuardianComponent() != null)
            {
                patrolPath = this.m_baseBuilding.GetGuardianComponent().GetPatrolPath();
            }
            else if (this.m_baseBuilding.GetBunkerComponent() != null)
            {
                patrolPath = this.m_baseBuilding.GetBunkerComponent().GetPatrolPath();
            }
            else if (this.m_baseBuilding.GetHeroBaseComponent() != null)
            {
                patrolPath = this.m_baseBuilding.GetHeroBaseComponent().GetPatrolPath();
            }
            else
            {
                return;
            }

            if (!this.m_notPassablePos && this.m_movementSystem.GetDistSqToEnd() < 0x10000)
            {
                this.m_movementSystem.ClearPath();

                if (this.m_alerted)
                {
                    this.m_movementSystem.SetDirection(LogicMath.GetAngle(this.m_alertPositionX - this.m_parent.GetMidX(), this.m_alertPositionY - this.m_parent.GetMidY()));
                    this.m_hasAlerted = false;
                }

                this.m_patrolPathTime += 64;
            }

            if (this.m_patrolPathTime < 2001)
            {
                return;
            }

            this.m_patrolPathTime = 0;

            if (!this.m_parent.IsHero())
            {
                this.m_patrolPathTime = LogicMath.Clamp(30 * this.m_movementSystem.GetSpeed(), 100, 900) + (byte) combatComponent.Noise(this.m_parent.GetX()) - 100;
            }

            int patrolPointCount = patrolPath.Size();

            if (patrolPointCount == 0)
            {
                return;
            }

            int pointIdx;

            if (this.m_alerted)
            {
                pointIdx = this.GetClosestPatrolPoint(this.m_alertPositionX, this.m_alertPositionY, patrolPath);
            }
            else if (this.m_parent.IsHero())
            {
                pointIdx = this.GetClosestPatrolPoint(this.m_parent.GetX(), this.m_parent.GetY(), patrolPath) + 1;
            }
            else
            {
                if (this.m_random == null)
                {
                    this.m_random = new LogicRandom();
                    this.m_random.SetIteratedRandomSeed(this.m_parent.GetGlobalID());
                }

                pointIdx = this.m_random.Rand(patrolPointCount);
            }

            if (pointIdx < 0)
            {
                pointIdx = patrolPointCount - 1;
            }
            else if (pointIdx >= patrolPointCount)
            {
                pointIdx = 0;
            }

            for (int i = 0; i < patrolPointCount; i++)
            {
                int point = (pointIdx + i) % patrolPointCount;

                if (point != this.m_patrolPoint && patrolPath[point].GetDistanceSquared(this.m_parent.GetPosition()) > 0x10000)
                {
                    this.m_patrolPoint = point;
                    this.MoveToPoint(patrolPath[point]);

                    return;
                }
            }
        }

        public override void SubTick()
        {
            LogicCombatComponent combatComponent = this.m_parent.GetCombatComponent();
            LogicVector2 position = this.m_movementSystem.GetPosition();

            if (this.m_value421)
            {
                if (this.m_parent.IsValidTarget272() && this.m_parent.IsAlive())
                {
                    if (this.m_value424 >= 1)
                    {
                        this.m_value424 -= 16;

                        if (this.m_value424 <= 0)
                        {
                            combatComponent.SetUntargettable(3600000);
                            combatComponent.SetUnderground(true);
                            this.m_value421 = false;
                        }

                        return;
                    }
                }
                else
                {
                    this.m_value421 = false;
                }
            }

            if (combatComponent != null && combatComponent.GetAttackFinished() && this.m_moving && !combatComponent.GetAttackerItemData().CanAttackWhileMoving())
            {
                if (this.m_flying || this.m_parent.GetTileMap().IsPassablePathFinder(position.m_x >> 8, position.m_y >> 8))
                {
                    LogicGameObject target = this.m_closestPreferredTarget ?? combatComponent.GetTarget(0);

                    if (target != null)
                    {
                        this.m_movementSystem.SetDirection(LogicMath.GetAngle(target.GetMidX() - position.m_x, target.GetMidY() - position.m_y));
                    }

                    this.m_movementSystem.ClearPath();

                    if (target != null && target.GetMovementComponent() != null)
                    {
                        this.m_pathLifetime = 100;
                    }
                    else
                    {
                        this.m_moving = false;
                    }
                }
            }

            if (!this.m_parent.IsAlive())
            {
                return;
            }

            this.m_movementSystem.SubTick();

            if (this.m_jumpTime < 1)
            {
                return;
            }

            this.m_jumpTime = LogicMath.Max(this.m_jumpTime - 16, 0);
            this.m_notPassablePos = !this.m_noClipping && !this.m_parent.GetTileMap().IsPassablePathFinder(position.m_x >> 8, position.m_y >> 8);

            if (this.m_jumpTime != 0)
            {
                return;
            }

            if (this.m_notPassablePos)
            {
                this.m_jumpTime = 1;
                return;
            }

            if (LogicDataTables.GetGlobals().RetargetWhenExitingJumpSpell())
            {
                this.m_parent.GetCombatComponent().ForceNewTarget(LogicDataTables.GetGlobals().GetForceNewTargetJumpMaxNoise(), false);
            }
        }

        public void NewTargetFound()
        {
            LogicCombatComponent combatComponent = this.m_parent.GetCombatComponent();
            LogicGameObject target = this.m_closestPreferredTarget ?? combatComponent.GetTarget(0);

            if (target == null || !LogicDataTables.GetGlobals().RepathDuringFly() && this.m_movementSystem.IsPushed() && this.m_movementSystem.IgnorePush())
            {
                return;
            }

            if (this.m_closestPreferredTarget == null && combatComponent.IsInRange(target, 100))
            {
                this.m_moving = true;

                if (this.m_patrolEnabled)
                {
                    this.m_parent.GetListener().SpottedEnemy();
                }

                this.m_patrolEnabled = false;
                this.m_alerted = false;
                this.m_targetStartX = this.m_movementSystem.GetPosition().m_x;
                this.m_targetStartY = this.m_movementSystem.GetPosition().m_y;
                this.m_movementSystem.MoveStraightTo(this.m_targetStartX, this.m_targetStartY);
                this.m_movementSystem.SetDirection(LogicMath.GetAngle(target.GetMidX() - this.m_targetStartX, target.GetMidY() - this.m_targetStartY));
                this.m_pathLifetime = target.GetMovementComponent() != null ? 1 : 0;

                return;
            }

            if (this.m_movementSystem.GetBaseSpeed() >= 1)
            {
                this.MoveTo(target, false);

                if (LogicDataTables.GetGlobals().PruneMovementPaths())
                {
                    LogicArrayList<LogicVector2> path = this.m_movementSystem.GetPath();
                    LogicTileMap tileMap = this.m_parent.GetTileMap();

                    int attackDistance = this.GetAttackDist(null);

                    for (int i = path.Size() - 1; i >= 1; i--)
                    {
                        LogicVector2 point = path[i];

                        if (tileMap.IsPassablePathFinder(point.m_x >> 8, point.m_y >> 8))
                        {
                            LogicGamePlayUtil.GetClosestPointInObject(point.m_x, point.m_y, target, this.m_attackPosition);

                            if (this.m_attackPosition.GetDistanceSquared(point) <= attackDistance * attackDistance)
                            {
                                this.m_movementSystem.SkipPathPoints(i);
                                break;
                            }
                        }
                    }
                }

                LogicGameObject obstacle = this.m_movementSystem.GetBlockingObstacle();

                if (obstacle != null && !this.HasPermanentJumping())
                {
                    bool jumpsOverObstacle = obstacle.IsWall() && !this.m_parent.IsSiegeMachine() && !this.m_movingToPreferredTarget && obstacle.GetSpellTimer() > 0;

                    if (combatComponent != null && !jumpsOverObstacle)
                    {
                        combatComponent.ObstacleToDestroy(obstacle);
                        this.m_pathLifetime = 0;
                    }
                }
            }
        }

        public void NoTargetFound()
        {
            LogicHitpointComponent hitpointComponent = this.m_parent.GetHitpointComponent();

            if (hitpointComponent != null && hitpointComponent.GetTeam() == 0)
            {
                return;
            }

            LogicGameObject patrolPost = this.m_movementSystem.GetPatrolPost();

            if (patrolPost != null)
            {
                if (patrolPost.GetDefenceUnitProduction() != null ||
                    this.m_parent.GetLevel().GetCalendar().GetSpawnUnitFromBuildingConf((LogicBuilding) patrolPost) != null)
                {
                    if (this.m_parent.IsCapitalObject() && !patrolPost.IsAlive())
                    {
                        this.m_movementSystem.ClearPatrolPath();
                        this.m_movementSystem.SetPatrolPost(null);
                        this.m_parent.GetCombatComponent().SetSearchRadius(0);
                        return;
                    }

                    this.m_movementSystem.MoveComplete(this.m_parent.GetLevel());
                    this.m_patrolEnabled = true;
                }
            }

            if (this.m_baseBuilding == null)
            {
                return;
            }

            bool prevPatrolEnabled = this.m_patrolEnabled;
            this.m_patrolEnabled = true;

            LogicCharacter parent = (LogicCharacter) this.m_parent;
            LogicCharacterData characterData = parent.GetCharacterData();
            LogicArrayList<LogicGameObject> characters = this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
            LogicGameObject closestCharacter = null;

            int alertRadius = characterData.GetAlertRadius() >> 9;
            uint minDistance = 0xFFFFFFFF;

            if (alertRadius >= 1 && characters.Size() > 0)
            {
                bool trackAirTargets = characterData.GetAttackerItemData(parent.GetUpgradeLevel()).GetTrackAirTargets(false);

                for (int i = 0; i < characters.Size(); i++)
                {
                    LogicCharacter character = (LogicCharacter) characters[i];
                    LogicHitpointComponent characterHitpointComponent = character.GetHitpointComponent();

                    if (characterHitpointComponent != null && characterHitpointComponent.GetTeam() == 1 ||
                        !trackAirTargets && character.IsFlying() && !character.GetCharacterData().GetTargetableByGroundAndAir() || !character.IsAlive())
                    {
                        continue;
                    }

                    int distanceX = (character.GetMidX() - this.m_baseBuilding.GetMidX()) >> 9;
                    int distanceY = (character.GetMidY() - this.m_baseBuilding.GetMidY()) >> 9;
                    int distanceSquared = distanceX * distanceX + distanceY * distanceY;

                    if (distanceSquared < alertRadius * alertRadius && minDistance > distanceSquared)
                    {
                        minDistance = (uint) distanceSquared;
                        closestCharacter = character;
                    }
                }
            }

            bool prevAlerted = this.m_alerted;
            this.m_alerted = closestCharacter != null;

            if (closestCharacter != null)
            {
                if (prevPatrolEnabled && !prevAlerted)
                {
                    this.m_hasAlerted = true;
                }

                this.m_alertPositionX = closestCharacter.GetMidX();
                this.m_alertPositionY = closestCharacter.GetMidY();
            }

            if (!prevPatrolEnabled)
            {
                this.m_movementSystem.ClearPath();
            }
        }

        public void MoveTo(LogicGameObject gameObject, bool ignorePath)
        {
            if (this.m_parent.GetSpecialAbilityComponent() != null && this.m_parent.GetSpecialAbilityComponent().HasOverrideActive(52))
            {
                return;
            }

            this.m_ignorePath = ignorePath;
            this.m_moving = true;

            if (this.m_patrolEnabled)
            {
                this.m_parent.GetListener().SpottedEnemy();
            }

            this.m_patrolEnabled = false;
            this.m_alerted = false;

            if (!this.FindGoodAttackPosAround(gameObject, this.GetAttackDist(gameObject), false))
            {
                this.m_pathLifetime = 1000;
                this.m_movementSystem.ClearPath();
                this.m_movementSystem.SetAttackPositionUnavailable(true);

                return;
            }

            if (this.m_flying || this.m_underground || this.m_noClipping)
            {
                this.m_movementSystem.MoveStraightTo(this.m_targetStartX, this.m_targetStartY);
            }
            else if (this.m_movingToPreferredTarget)
            {
                this.m_movementSystem.MoveToFirstBuildingOnLine(this.m_targetStartX, this.m_targetStartY, this.m_parent.GetTileMap(), this.GetAttackDist(null));
            }
            else
            {
                this.m_movementSystem.MoveTo(this.m_targetStartX, this.m_targetStartY, this.m_parent.GetTileMap(), true);
            }

            this.StartsMove();
            this.m_pathLifetime = gameObject.GetMovementComponent() != null
                ? LogicMath.Max(250 * (this.m_movementSystem.GetPathLength() - this.m_movementSystem.GetSegmentDistance()) / 512, 1)
                : 0;
        }

        public void MoveTo(int x, int y, bool clearTargetOverride)
        {
            if (this.m_parent.GetSpecialAbilityComponent() != null && this.m_parent.GetSpecialAbilityComponent().HasOverrideActive(52))
            {
                return;
            }

            this.m_moving = true;

            if (this.m_patrolEnabled)
            {
                this.m_parent.GetListener().SpottedEnemy();
            }

            this.m_patrolEnabled = false;
            this.m_alerted = false;
            this.m_clearTargetOverride = clearTargetOverride;

            if (this.m_flying || this.m_underground || this.m_noClipping)
            {
                this.m_movementSystem.MoveStraightTo(x, y);
            }
            else if (this.m_movingToPreferredTarget)
            {
                this.m_movementSystem.MoveToFirstBuildingOnLine(x, y, this.m_parent.GetTileMap(), this.GetAttackDist(null));
            }
            else
            {
                LogicTileMap tileMap = this.m_parent.GetTileMap();

                if (tileMap.IsPassablePathFinder(x >> 8, y >> 8))
                {
                    this.m_movementSystem.MoveTo(x, y, tileMap, true);
                }
                else
                {
                    LogicVector2 nearestPosition = new LogicVector2();

                    if (tileMap.GetNearestPassablePosition(x, y, nearestPosition, 512, null) || tileMap.GetNearestPassablePosition(x, y, nearestPosition, 1536, null))
                    {
                        this.m_movementSystem.MoveTo(nearestPosition.m_x, nearestPosition.m_y, tileMap, true);
                    }
                    else
                    {
                        this.m_movementSystem.ClearPath();
                        this.m_pathLifetime = 0;
                        return;
                    }
                }
            }

            this.StartsMove();
            this.m_pathLifetime = 0;
        }

        public bool FindGoodAttackPosAround(LogicGameObject gameObject, int attackDistance, bool firstOnly)
        {
            LogicCombatComponent combatComponent = this.m_parent.GetCombatComponent();

            if (this.m_closestPreferredTarget == null && combatComponent.IsInRange(gameObject, 100))
            {
                this.m_targetStartX = this.m_parent.GetMidX();
                this.m_targetStartY = this.m_parent.GetMidY();

                return true;
            }

            int midX = gameObject.GetMidX();
            int midY = gameObject.GetMidY();

            if (this.m_flying)
            {
                LogicGameObject master = combatComponent.GetMaster();

                if (this.m_avoidNoise || gameObject.GetMovementComponent() != null)
                {
                    this.m_attackPosition.Set(this.m_parent.GetMidX() - midX, this.m_parent.GetMidY() - midY);
                    this.m_attackPosition.Normalize(attackDistance);
                }
                else if (master != null)
                {
                    this.m_attackPosition.Set(master.GetMidX() - midX, master.GetMidY() - midY);
                    this.m_attackPosition.Normalize(attackDistance);
                }
                else
                {
                    int maxRadius = LogicDataTables.GetGlobals().GetMaxAttackPositionCircleRadius();
                    int radius = maxRadius <= 0 ? attackDistance : LogicMath.Min(maxRadius, attackDistance);
                    int angle = combatComponent.Noise(29) % 360;

                    this.m_attackPosition.Set(LogicMath.Sin(angle, radius), LogicMath.Cos(angle, radius));
                }

                this.m_targetStartX = this.m_attackPosition.m_x + midX;
                this.m_targetStartY = this.m_attackPosition.m_y + midY;

                int levelWidth = gameObject.GetLevel().GetWidth();
                int levelHeight = gameObject.GetLevel().GetHeight();

                if (this.m_parent.GetMidX() >= 0 && this.m_parent.GetMidX() < levelWidth && this.m_parent.GetMidY() >= 0 && this.m_parent.GetMidY() < levelHeight)
                {
                    if (this.m_targetStartX < 0)
                    {
                        this.m_targetStartX = 64;
                    }
                    else if (this.m_targetStartX >= levelWidth)
                    {
                        this.m_targetStartX = levelWidth - 64;
                    }

                    if (this.m_targetStartY < 0)
                    {
                        this.m_targetStartY = 64;
                    }
                    else if (this.m_targetStartY >= levelHeight)
                    {
                        this.m_targetStartY = levelHeight - 64;
                    }
                }

                return true;
            }

            if (this.m_closestPreferredTarget == gameObject)
            {
                this.m_targetStartX = midX;
                this.m_targetStartY = midY;

                return true;
            }

            this.m_attackPositionRandom = 7;

            if (gameObject.IsWall() || this.m_avoidNoise || combatComponent.GetTotalTargets() == 0 && !LogicDataTables.GetGlobals().UseAttackPosRandomOn1stTarget() ||
                combatComponent.GetMaster() != null)
            {
                this.m_attackPositionRandom = 0;
            }

            this.m_closerDistance = 0x7FFFFFFFFFFFFFFF;
            this.m_targetStartX = -1;
            this.m_targetStartY = -1;

            int width = (gameObject.GetWidthInTiles() - gameObject.PassableSubtilesAtEdge()) << 8;
            int height = (gameObject.GetHeightInTiles() - gameObject.PassableSubtilesAtEdge()) << 8;

            if (this.ProcessAttackPositions(attackDistance, width, height, gameObject, firstOnly))
            {
                this.m_targetStartX = -1;
                this.m_targetStartY = -1;

                if (!this.m_parent.GetLevel().GetAllowDirectHeroControls())
                {
                    int x = this.m_parent.GetMidX();
                    int y = this.m_parent.GetMidY();
                    int edgeX = x <= midX - width ? midX - width : LogicMath.Min(x, midY + width);
                    int edgeY = y <= midY - height ? midY - height : LogicMath.Min(y, midY + height);

                    LogicVector2 position = new LogicVector2(x - edgeX, y - edgeY);

                    if (position.GetLengthSquared() > attackDistance * attackDistance)
                    {
                        position.Normalize(attackDistance);
                    }

                    if (gameObject.GetTileMap().FindFirstPassableOnLine(position.m_x + edgeX, position.m_y + edgeY, edgeX, edgeY, attackDistance, position))
                    {
                        this.m_targetStartX = position.m_x;
                        this.m_targetStartY = position.m_y;
                    }
                }
            }

            return this.m_targetStartX != -1;
        }

        public bool ProcessAttackPositions(int attackDistance, int width, int height, LogicGameObject gameObject, bool firstOnly)
        {
            LogicTileMap tileMap = this.m_parent.GetTileMap();
            LogicVector2 position = this.m_parent.GetCombatComponent().GetCustomTargetSelectionPosition() ?? this.m_movementSystem.GetPosition();

            tileMap.UpdateRoomIndices();

            LogicAttackPositionCalculator calculator = new LogicAttackPositionCalculator(this, gameObject, attackDistance, position, width, height, tileMap, firstOnly);

            calculator.ProcessSides();
            calculator.ProcessCorners();
            calculator.ProcessBlockedSegments();

            return calculator.IsNoOpenPosition();
        }

        // 0 open, 1 blocked, 2 pathfinding cost.
        public int CheckIfCloser(LogicGameObject gameObject, int radius, LogicVector2 position, int midX, int midY, int offsetX, int offsetY, LogicTileMap tileMap,
                                 bool corner, LogicAttackPositionCalculator calculator)
        {
            LogicLevel level = gameObject.GetLevel();
            LogicCombatComponent combatComponent = this.m_parent.GetCombatComponent();

            int x = midX + offsetX;
            int y = midY + offsetY;

            if (midX >= 65 && level.GetWidth() - 64 > midX)
            {
                x = x < 0 ? 64 : x >= level.GetWidth() ? level.GetWidth() - 64 : x;
            }

            if (midY >= 65 && level.GetHeight() - 64 > midY)
            {
                y = y < 0 ? 64 : y >= level.GetHeight() ? level.GetHeight() - 64 : y;
            }

            int minRangeForAvoidingWalls = level.GetLiveGlobalManager().GetMinRangeForAvoidingWallsInAttackPositionSelection();
            bool ground = !this.m_flying && !this.m_underground && !this.m_noClipping;
            long penalty = 0;
            int result = 0;

            if (ground)
            {
                int pathFinderCost = tileMap.GetPathFinderCost(x >> 8, y >> 8);

                if (pathFinderCost == 0x7FFFFFFF)
                {
                    return 1;
                }

                if (pathFinderCost >= 1)
                {
                    penalty = 2 * tileMap.GetSizeX();
                    result = 2;
                }

                if (!tileMap.IsPassablePathFinder(x >> 8, y >> 8))
                {
                    if (!tileMap.FindFirstPassableOnLine(x, y, midX, midY, 512, this.m_attackPosition))
                    {
                        return 1;
                    }

                    x = this.m_attackPosition.m_x;
                    y = this.m_attackPosition.m_y;
                    pathFinderCost = tileMap.GetPathFinderCost(x >> 8, y >> 8);

                    if (pathFinderCost == 0x7FFFFFFF)
                    {
                        return 1;
                    }

                    if (pathFinderCost >= 1)
                    {
                        penalty = 2 * tileMap.GetSizeX();
                        result = 2;
                    }
                }

                if (this.m_parent.GetLevel().GetAllowDirectHeroControls())
                {
                    int areaType = this.HasPermanentJumping() ? 1 : 0;

                    if (this.m_parent.GetLevel().GetAreaIndex(areaType, x >> 9, y >> 9) !=
                        this.m_parent.GetLevel().GetAreaIndex(areaType, this.m_parent.GetMidX() >> 9, this.m_parent.GetMidY() >> 9))
                    {
                        return 1;
                    }
                }

                LogicTile parentTile = tileMap.GetTile(this.m_parent.GetTileX(), this.m_parent.GetTileY());
                LogicTile tile = tileMap.GetTile(x >> 9, y >> 9);

                if (parentTile != null && tile != null)
                {
                    if (parentTile.GetValue6() != tile.GetValue6())
                    {
                        return 1;
                    }

                    if (minRangeForAvoidingWalls <= 0 && parentTile.GetRoomIdx() != tile.GetRoomIdx())
                    {
                        penalty += 16;
                    }
                }
            }

            LogicGameObject target = combatComponent.GetTarget(0);

            if (target != null)
            {
                if (combatComponent.GetAttackMultipleBuildings() && target.GetGameObjectType() == LogicGameObjectType.BUILDING)
                {
                    if (LogicDataTables.GetGlobals().ValkyriePrefers4Buildings())
                    {
                        penalty += 15 * LogicMath.Clamp(4 - this.GetBuildingCntInside(x, y, combatComponent.GetAttackRange(0, false), tileMap), 0, 3);
                    }
                    else if (corner || this.GetBuildingCntInside(x, y, combatComponent.GetAttackRange(0, false), tileMap) <= 1)
                    {
                        penalty += 20;
                    }
                }

                LogicGameObject master = combatComponent.GetMaster();

                if (master != null)
                {
                    int masterRadius = LogicMath.Max(combatComponent.GetMasterRange(), 512);
                    int masterDistanceX = x - master.GetMidX();
                    int masterDistanceY = y - master.GetMidY();
                    uint masterRadiusSquared = (uint) (masterRadius * masterRadius);
                    uint masterDistanceSquared = (uint) (masterDistanceX * masterDistanceX + masterDistanceY * masterDistanceY);

                    if (masterRadiusSquared < masterDistanceSquared)
                    {
                        penalty += masterDistanceSquared / (masterRadiusSquared / 20);
                    }
                }
            }

            int distanceX = position.m_x - x;
            int distanceY = position.m_y - y;

            if (this.m_attackPositionRandom >= 1)
            {
                int seed = gameObject.GetMovementComponent() != null ? midX + midY - (x + y) : y + 25600 * x;

                distanceX = LogicMath.Abs(distanceX);
                distanceY = LogicMath.Abs(distanceY);

                int randomX = (this.m_attackPositionRandom & combatComponent.Noise(seed + 1)) << 8;
                int randomY = (this.m_attackPositionRandom & combatComponent.Noise(seed)) << 8;

                if (LogicDataTables.GetGlobals().TighterAttackPosition())
                {
                    if (randomX > distanceX)
                    {
                        randomX = randomX * distanceX / (this.m_attackPositionRandom << 8);
                    }

                    if (randomY > distanceY)
                    {
                        randomY = randomY * distanceY / (this.m_attackPositionRandom << 8);
                    }
                }

                distanceX += randomX;
                distanceY += randomY;
            }

            long distance = (uint) (distanceY * distanceY) + (long) distanceX * distanceX;

            int blockedPenalty = LogicDataTables.GetGlobals().GetBlockedAttackPositionPenalty();

            if (ground && minRangeForAvoidingWalls >= 1 && blockedPenalty >= 1 && !this.HasPermanentJumping())
            {
                LogicTile parentTile = tileMap.GetTile(this.m_parent.GetTileX(), this.m_parent.GetTileY());
                LogicTile tile = tileMap.GetTile(x >> 9, y >> 9);
                int maybeBlockedPenalty = LogicDataTables.GetGlobals().GetMaybeBlockedAttackPositionPenalty();
                int wallPenalty = 0;

                if (parentTile != null && tile != null)
                {
                    if (parentTile.GetRoomIdx() != tile.GetRoomIdx())
                    {
                        wallPenalty = blockedPenalty;
                    }
                    else if (maybeBlockedPenalty >= 1 && minRangeForAvoidingWalls <= radius)
                    {
                        if (distance >= this.m_closerDistance)
                        {
                            return result;
                        }

                        int positionDistanceX = position.m_x - midX;
                        int positionDistanceY = position.m_y - midY;

                        if (this.m_parent.IsHero() && this.m_avoidNoise && LogicDataTables.GetGlobals().UseHeatMapInAttackPositionSelection())
                        {
                            wallPenalty = LogicMath.Max(calculator.GetAttackPositionPenalty(x, y, maybeBlockedPenalty), 0);
                        }
                        else if ((positionDistanceX * positionDistanceX + positionDistanceY * positionDistanceY < 9 * radius * radius || this.m_parent.IsHero()) &&
                                 tileMap.LineBlockedByWall(position.m_x, position.m_y, x, y) && position.m_x != x && position.m_y != y &&
                                 (tileMap.LineBlockedByWall(position.m_x, position.m_y, x, position.m_y) || tileMap.LineBlockedByWall(x, position.m_y, x, y)) &&
                                 (tileMap.LineBlockedByWall(position.m_x, position.m_y, position.m_x, y) || tileMap.LineBlockedByWall(position.m_x, y, x, y)))
                        {
                            wallPenalty = maybeBlockedPenalty;
                        }
                    }
                }

                penalty += 2 * wallPenalty;
                distance += (2L * wallPenalty * LogicMath.GetRadius(distanceX, distanceY)) << 9;
            }

            distance += (penalty << 8) * (penalty << 8);

            if (distance < 0)
            {
                distance = 0x7FFFFFFFFFFFFFFF;
            }

            if (distance < this.m_closerDistance)
            {
                this.m_closerDistance = distance;
                this.m_targetStartX = x;
                this.m_targetStartY = y;
            }

            return result;
        }

        public int GetBuildingCntInside(int x, int y, int radius, LogicTileMap tileMap)
        {
            if (this.m_nearestBuildings == null)
            {
                this.m_nearestBuildings = new LogicArrayList<LogicGameObject>(10);
            }

            int startX = (x - radius) >> 9;
            int endX = (x + radius) >> 9;

            while (startX <= endX)
            {
                int startY = (y - radius) >> 9;
                int endY = (y + radius) >> 9;

                while (startY <= endY)
                {
                    LogicTile tile = tileMap.GetTile(startX, startY);

                    if (tile != null)
                    {
                        for (int i = 0; i < tile.GetGameObjectCount(); i++)
                        {
                            LogicGameObject gameObject = tile.GetGameObject(i);

                            if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING && gameObject.IsAlive() && !gameObject.IsWall())
                            {
                                int idx = this.m_nearestBuildings.IndexOf(gameObject);

                                if (idx == -1 && gameObject.PassableSubtilesAtEdge() <= 1)
                                {
                                    this.m_nearestBuildings.Add(gameObject);
                                }
                            }
                        }
                    }

                    ++startY;
                }

                ++startX;
            }

            int count = this.m_nearestBuildings.Size();
            this.m_nearestBuildings.Clear();
            return count;
        }

        public bool IsReachable(LogicGameObject gameObject)
        {
            if (gameObject.GetMovementComponent() == null)
                return true;

            if (this.m_flying)
            {
                LogicLevel level = this.m_parent.GetLevel();
                int width = level.GetWidth();
                int height = level.GetHeight();
                if ((uint) this.m_parent.GetMidX() >= (uint) width || (uint) this.m_parent.GetMidY() >= (uint) height)
                    return true;

                int x = gameObject.GetMidX();
                int y = gameObject.GetMidY();
                int dx = x < 0 ? 64 - x : x >= width ? width - 64 - x : 0;
                int dy = y < 0 ? 64 - y : y >= height ? height - 64 - y : 0;
                int distance = this.GetAttackDist(gameObject);
                return (uint) (dx * dx + dy * dy) <= (uint) (distance * distance);
            }

            if (!gameObject.IsFlying())
            {
                return true;
            }

            LogicTile tile = this.m_parent.GetTileMap().GetTile(gameObject.GetTileX(), gameObject.GetTileY());

            if (tile == null || !tile.IsFullyNotPassable())
            {
                return true;
            }

            LogicGameObject obstacle = tile.GetGameObject(0);

            int left = obstacle.GetX();
            int top = obstacle.GetY();
            int passable;
            int widthInTiles;
            int heightInTiles;

            if (obstacle is LogicCompoundBuilding ruin)
            {
                LogicCompoundBuildingObject part = ruin.GetCompoundBuildingData().GetObject(gameObject.GetTileX() - ruin.GetTileX(),
                                                                                           gameObject.GetTileY() - ruin.GetTileY());
                if (part == null || part.GetData().GetDataType() != LogicDataType.CAPITAL_DECO)
                    return true;

                LogicDecoData deco = (LogicDecoData) part.GetData();
                left += part.GetX() << 9;
                top += part.GetY() << 9;
                widthInTiles = deco.GetWidth();
                heightInTiles = deco.GetHeight();
                passable = deco.GetPassableSubtilesAtEdge();
            }
            else
            {
                if (obstacle.IsWall())
                    return true;

                widthInTiles = obstacle.GetWidthInTiles();
                heightInTiles = obstacle.GetHeightInTiles();
                passable = obstacle.PassableSubtilesAtEdge();
            }

            int margin = this.GetAttackDist(null) + (passable << 8);
            return left + margin > gameObject.GetX() || top + margin > gameObject.GetY() ||
                   left - margin + (widthInTiles << 9) < gameObject.GetX() || top - margin + (heightInTiles << 9) < gameObject.GetY();
        }

        public int GetAttackDist(LogicGameObject gameObject)
        {
            int attackDistance = this.m_parent.GetCombatComponent().GetAttackRange(0, false) - 32;

            if (this.m_flying)
            {
                if (this.m_closestPreferredTarget != null)
                {
                    attackDistance = LogicMath.Min(attackDistance, this.m_closestPreferredTarget.GetWidthInTiles() << 8);
                }
                else if (gameObject != null && !LogicDataTables.GetGlobals().ConstantHitBoxRadiusForFlyingUnits())
                {
                    attackDistance += LogicMath.Max(gameObject.GetWidthInTiles() - gameObject.PassableSubtilesAtEdge(), 2) << 8;
                }
            }

            return LogicMath.Max(attackDistance, 32);
        }

        public void MoveToPoint(LogicVector2 position)
        {
            if (this.m_flying || this.m_underground || this.m_noClipping)
            {
                this.m_movementSystem.MoveStraightTo(position.m_x, position.m_y);
            }
            else if (this.m_movingToPreferredTarget)
            {
                this.m_movementSystem.MoveToFirstBuildingOnLine(position.m_x, position.m_y, this.m_parent.GetTileMap(), this.GetAttackDist(null));
            }
            else
            {
                this.m_movementSystem.MoveTo(position.m_x, position.m_y, this.m_parent.GetTileMap(), true);
            }

            this.StartsMove();
        }

        private void InitRandom()
        {
            if (this.m_random == null)
            {
                this.m_random = new LogicRandom();
                this.m_random.SetIteratedRandomSeed(this.m_parent.GetGlobalID() + this.m_parent.GetLevel().GetLogicTime().GetTick());
            }
        }

        public void TookDamage()
        {
            if (this.m_patrolEnabled && this.m_movementSystem.GetWaitIdleTime() >= 301)
            {
                this.InitRandom();
                this.m_movementSystem.SetFreezeTime(this.m_random.Rand(100) + 200);
            }
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.MOVEMENT;
        }
    }
}
