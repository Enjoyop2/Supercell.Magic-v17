namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicMovementSystem
    {
        private const int BOOST_SLOTS = 6;
        private const int SLOW_SLOTS_START = 3;

        private LogicMovementComponent m_parent;
        private LogicPathFinder m_pathFinder;

        private readonly LogicVector2 m_pushBackStartPosition = new LogicVector2();
        private readonly LogicVector2 m_pushBackEndPosition = new LogicVector2();
        private readonly LogicVector2 m_position = new LogicVector2();
        private readonly LogicVector2 m_moveDistance = new LogicVector2();
        private readonly LogicVector2 m_pathStartPosition = new LogicVector2();
        private readonly LogicVector2 m_pathEndPosition = new LogicVector2();
        private readonly LogicVector2 m_segmentStart = new LogicVector2();
        private readonly LogicVector2 m_force = new LogicVector2();
        private readonly LogicArrayList<LogicVector2> m_path = new LogicArrayList<LogicVector2>(); // Destination first.
        private readonly LogicArrayList<LogicGameObject> m_blockingObstacles = new LogicArrayList<LogicGameObject>();
        private readonly LogicArrayList<int> m_obstacleDistances = new LogicArrayList<int>();
        private LogicArrayList<LogicVector2> m_wayPoints;
        private LogicGameObject m_patrolPost;

        private bool m_ignorePush;
        private bool m_retargetAfterPushback;
        private bool m_attackPositionUnavailable;
        private bool m_jumpingOverWall;
        private bool m_removeInvalidBlockingObstacles;
        private bool m_useAccurateRoundingForMovement;
        private bool m_value280;

        private int m_speed;
        private int m_abilitySpeedBoost;
        private int m_direction;
        private int m_pathLength;
        private int m_segmentLength;
        private int m_segmentDistance;
        private int m_initialPathLength;
        private int m_forceDuration;
        private int m_forcePercent;
        private int m_waitIdleTime;
        private int m_pushTime;
        private int m_pushInitTime = 500;
        private int m_patrolAreaCounter;
        private int m_value284;

        private readonly int[] m_boostTime = new int[LogicMovementSystem.BOOST_SLOTS];
        private readonly int[] m_boostSpeed = new int[LogicMovementSystem.BOOST_SLOTS];
        private readonly int[] m_preventsPushId = new int[3];
        private readonly int[] m_preventsPushTime = new int[3];

        public void SetRetargetAfterPushback(bool value)
        {
            this.m_retargetAfterPushback = value;
        }

        public int GetBaseSpeed()
        {
            return this.m_speed;
        }

        public void Init(int speed, LogicMovementComponent parent, LogicPathFinder pathFinder)
        {
            this.m_parent = parent;
            this.m_pathFinder = pathFinder;

            if (parent != null && pathFinder != null)
            {
                Debugger.Error("LogicMovementSystem: both m_pParent and m_pPathFinder cant be used");
            }

            this.SetSpeed(speed);

            if (parent != null && parent.GetParent() != null)
            {
                this.m_removeInvalidBlockingObstacles = parent.GetParent().GetLevel().GetLiveGlobalManager().RemoveInvalidBlockingObstacles();
            }

            this.m_useAccurateRoundingForMovement = LogicDataTables.GetGlobals().UseAccurateRoundingForMovement();
        }

        public void Destruct()
        {
            this.ClearPath();
            this.ClearPatrolPath();
        }

        public void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            for (int i = 0; i < this.m_blockingObstacles.Size(); i++)
            {
                if (this.m_blockingObstacles[i] == gameObject)
                {
                    this.m_blockingObstacles[i] = null;
                }
            }

            if (this.m_patrolPost == gameObject)
            {
                this.m_patrolPost = null;
            }
        }

        public int GetSpeed()
        {
            if (this.m_speed == 0)
            {
                return 0;
            }

            int speed = LogicMath.Max(LogicMath.Max(this.m_boostSpeed[0], this.m_boostSpeed[1]), LogicMath.Max(this.m_boostSpeed[2], 0)) + this.m_speed;

            speed = LogicMath.Max(speed, this.m_abilitySpeedBoost + this.m_speed);

            for (int i = LogicMovementSystem.SLOW_SLOTS_START; i < LogicMovementSystem.BOOST_SLOTS; i++)
            {
                if (this.m_boostSpeed[i] < 0)
                {
                    speed = (this.m_boostSpeed[i] + 100) * speed / 100;
                }
            }

            if (this.m_parent != null)
            {
                LogicGameObject parent = this.m_parent.GetParent();

                speed = parent.ScaleValueWithFreeze(speed);

                if (parent.GetHitpointComponent() != null && parent.GetHitpointComponent().GetTeam() == 1 && parent.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
                    ((LogicCharacter) parent).GetCharacterData().IsUnderground())
                {
                    speed = LogicDataTables.GetGlobals().GetUndergroundUnitGroundSpeedPercentage() * speed / 100;
                }
            }

            return LogicMath.Max(speed, 0);
        }

        public void SetSpeed(int speed)
        {
            this.m_speed = 16 * speed / 1000;
        }

        public void SetAbilitySpeedBoost(int speed)
        {
            this.m_abilitySpeedBoost = 16 * speed / 1000;
        }

        public int GetDirection()
        {
            return this.m_direction;
        }

        public void SetDirection(int angle)
        {
            this.m_direction = angle;
        }

        public bool IgnorePush()
        {
            return this.m_ignorePush;
        }

        public LogicVector2 GetPosition()
        {
            return this.m_position;
        }

        public LogicVector2 GetPathEndPosition()
        {
            return this.m_pathEndPosition;
        }

        public LogicArrayList<LogicVector2> GetPath()
        {
            return this.m_path;
        }

        public int GetPathLength()
        {
            return this.m_pathLength;
        }

        public int GetSegmentDistance()
        {
            return this.m_segmentDistance;
        }

        public bool IsAttackPositionUnavailable()
        {
            return this.m_attackPositionUnavailable;
        }

        public void SetAttackPositionUnavailable(bool value)
        {
            this.m_attackPositionUnavailable = value;
        }

        public bool IsJumpingOverWall()
        {
            return this.m_jumpingOverWall;
        }

        public void ClearPath()
        {
            this.m_blockingObstacles.Clear();
            this.m_obstacleDistances.Clear();
            this.m_attackPositionUnavailable = false;
            this.m_path.Clear();
            this.m_pathLength = 0;
            this.m_initialPathLength = 0;
            this.m_segmentLength = 0;
            this.m_segmentDistance = 0;
            this.m_jumpingOverWall = false;
        }

        public bool NotMoving()
        {
            return this.m_path.Size() == 0;
        }

        public void Reset(int x, int y, int z)
        {
            this.m_position.Set(x, y);
        }

        private void CalculatePathLength()
        {
            this.m_pathLength = 0;
            this.m_segmentLength = 0;
            this.m_segmentDistance = 0;

            if (this.m_path.Size() > 0)
            {
                int length = this.m_position.GetDistance(this.m_path[this.m_path.Size() - 1]);

                this.m_pathLength = length;
                this.m_segmentLength = length;
                this.m_segmentStart.Set(this.m_position.m_x, this.m_position.m_y);

                for (int i = 0; i < this.m_path.Size() - 1; i++)
                {
                    this.m_pathLength += this.m_path[i].GetDistance(this.m_path[i + 1]);
                }
            }
        }

        private void CalculateDirection()
        {
            LogicVector2 nextPoint = this.m_path[this.m_path.Size() - 1];

            this.m_moveDistance.Set(nextPoint.m_x - this.m_position.m_x, nextPoint.m_y - this.m_position.m_y);

            if (this.m_moveDistance.m_x != 0 || this.m_moveDistance.m_y != 0)
            {
                this.m_direction = this.m_moveDistance.GetAngle();
            }
        }

        public void ClearPatrolPath()
        {
            this.m_wayPoints = null;
        }

        public int GetDistSqToEnd()
        {
            if (this.m_path.Size() > 0)
            {
                return this.m_position.GetDistanceSquared(this.m_path[0]);
            }

            return 0;
        }

        public void AddPoint(int x, int y)
        {
            this.MoveStraightTo(x, y);
        }

        public void MoveStraightTo(int x, int y)
        {
            this.ClearPath();

            if (this.m_position.m_x != x || this.m_position.m_y != y)
            {
                this.m_path.Add(new LogicVector2(x, y));
                this.m_pathEndPosition.Set(x, y);
                this.CalculatePathLength();
                this.m_initialPathLength = this.m_pathLength;
                this.CalculateDirection();
            }
        }

        public void MoveToFirstBuildingOnLine(int x, int y, LogicTileMap tileMap, int attackDistance)
        {
            this.ClearPath();

            LogicGameObject building = tileMap.FindFirstBuildingOnLine(this.m_position.m_x, this.m_position.m_y, x, y, this.m_moveDistance, this.m_parent.CanJump());

            this.MoveTo(this.m_moveDistance.m_x, this.m_moveDistance.m_y, tileMap, true);

            if (this.m_blockingObstacles.Size() == 0)
            {
                this.m_blockingObstacles.Add(building);
                this.m_obstacleDistances.Add(0);
            }
        }

        public void SubTick()
        {
            this.SubTickHelper(this.m_parent.GetParent().GetLevel());
        }

        public LogicGameObject GetBlockingObstacle()
        {
            return this.m_blockingObstacles.Size() > 0 ? this.m_blockingObstacles[this.m_blockingObstacles.Size() - 1] : null;
        }

        public int GetWallCountInPath()
        {
            return this.m_blockingObstacles.Size();
        }

        public void SubTickHelper(LogicLevel level)
        {
            for (int i = 0; i < LogicMovementSystem.BOOST_SLOTS; i++)
            {
                if (this.m_boostTime[i] >= 1)
                {
                    this.m_boostTime[i] -= 1;

                    if (this.m_boostTime[i] == 0)
                    {
                        this.m_boostSpeed[i] = 0;
                    }
                }
            }

            if (this.m_waitIdleTime >= 1)
            {
                this.m_waitIdleTime -= 16;
                return;
            }

            if (this.m_pushTime >= 1)
            {
                this.UpdatePushBack();
            }
            else if ((this.m_forceDuration > 0 || this.m_forcePercent >= 1) && (!this.m_parent.IsInNotPassablePosition() || this.m_value280))
            {
                this.UpdateForce();
            }
            else if (this.m_path.Size() != 0)
            {
                int remaining = this.GetSpeed();

                while (remaining > 0 && this.m_path.Size() != 0)
                {
                    LogicVector2 nextPoint = this.m_path[this.m_path.Size() - 1];

                    this.m_segmentDistance += remaining;
                    remaining = this.m_segmentDistance - this.m_segmentLength;

                    if (remaining < 0)
                    {
                        this.m_moveDistance.Set(nextPoint.m_x - this.m_segmentStart.m_x, nextPoint.m_y - this.m_segmentStart.m_y);
                        this.m_moveDistance.Normalize(this.m_segmentDistance);

                        int x = this.m_moveDistance.m_x + this.m_segmentStart.m_x;
                        int y = this.m_moveDistance.m_y + this.m_segmentStart.m_y;

                        if (this.m_useAccurateRoundingForMovement && this.m_parent == null && (x & 0x1FF) == 0 && (y & 0x1FF) == 0)
                        {
                            x = LogicMath.Clamp(x, this.m_position.m_x & ~0xFF, this.m_position.m_x | 0xFF);
                            y = LogicMath.Clamp(y, this.m_position.m_y & ~0xFF, this.m_position.m_y | 0xFF);
                        }

                        this.SetPosition(x, y);
                        break;
                    }

                    this.SetPosition(nextPoint.m_x, nextPoint.m_y);
                    this.m_pathLength -= this.m_segmentLength;
                    this.m_path.Remove(this.m_path.Size() - 1);
                    this.m_segmentDistance = 0;

                    if (this.m_path.Size() == 0)
                    {
                        this.m_pathLength = 0;
                        this.m_segmentLength = 0;
                        this.MoveComplete(level);

                        break;
                    }

                    nextPoint = this.m_path[this.m_path.Size() - 1];

                    this.m_segmentStart.Set(this.m_position.m_x, this.m_position.m_y);
                    this.m_moveDistance.Set(nextPoint.m_x - this.m_position.m_x, nextPoint.m_y - this.m_position.m_y);
                    this.m_direction = this.m_moveDistance.GetAngle();
                    this.m_segmentLength = this.m_moveDistance.GetLength();
                }
            }

            if (this.m_parent != null && this.m_parent.GetParent().IsFullyFrozen() && this.m_path.Size() != 0)
            {
                this.ClearPath();
            }

            for (int i = 0; i < 3; i++)
            {
                if (this.m_preventsPushTime[i] >= 1)
                {
                    this.m_preventsPushTime[i] -= 16;

                    if (this.m_preventsPushTime[i] <= 0)
                    {
                        this.m_preventsPushTime[i] = 0;
                        this.m_preventsPushId[i] = 0;
                    }
                }
            }
        }

        public void UpdatePushBack()
        {
            this.m_pushTime -= 16;

            int startSpeed = this.m_pushTime * this.m_pushTime / this.m_pushInitTime;
            int endSpeed = this.m_pushInitTime - startSpeed;
            int pushBackX = (startSpeed * this.m_pushBackStartPosition.m_x + endSpeed * this.m_pushBackEndPosition.m_x) / this.m_pushInitTime;
            int pushBackY = (startSpeed * this.m_pushBackStartPosition.m_y + endSpeed * this.m_pushBackEndPosition.m_y) / this.m_pushInitTime;

            LogicTileMap tileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();

            if (this.m_parent == null || this.m_parent.IsFlying() || this.m_ignorePush || tileMap.IsPassablePathFinder(pushBackX >> 8, pushBackY >> 8))
            {
                this.SetPosition(pushBackX, pushBackY);
            }
            else
            {
                this.m_pushBackStartPosition.Set(this.m_position.m_x, this.m_position.m_y);
                this.m_pushBackEndPosition.Set(this.m_position.m_x, this.m_position.m_y);
            }

            LogicGameObject parent = this.m_parent.GetParent();
            LogicCombatComponent combatComponent = parent.GetCombatComponent();

            if (combatComponent != null)
            {
                LogicGameObject target = combatComponent.GetTarget(0);
                bool targetInRange = target == null || combatComponent.IsInRange(target, 100);

                if (this.m_pushTime >= 1)
                {
                    return;
                }

                this.m_pushTime = 0;

                if (parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    if (combatComponent.IsMovementOverrideActive() && this.m_path.Size() >= 1)
                    {
                        LogicVector2 pathPoint = this.m_path[this.m_path.Size() - 1];
                        this.m_parent.MoveTo(pathPoint.m_x, pathPoint.m_y, true);
                    }
                    else if (((LogicCharacter) parent).GetCharacterData().GetPickNewTargetAfterPushback() || this.m_retargetAfterPushback || this.m_speed <= 0 && !targetInRange)
                    {
                        combatComponent.ForceNewTarget(-1, false);
                    }
                }

                this.m_parent.NewTargetFound();
                combatComponent.StopAttack();
                this.m_ignorePush = false;
                this.m_retargetAfterPushback = false;
            }
            else if (this.m_pushTime <= 0)
            {
                this.m_pushTime = 0;
                this.m_parent.NewTargetFound();
                this.m_ignorePush = false;
                this.m_retargetAfterPushback = false;
            }
        }

        public void UpdateForce()
        {
            this.m_forceDuration -= 16;
            this.m_moveDistance.Set(this.m_forcePercent * this.m_force.m_x / 100 + this.m_position.m_x, this.m_forcePercent * this.m_force.m_y / 100 + this.m_position.m_y);

            if (!this.m_parent.IsFlying() && !this.m_parent.IsNoClipping())
            {
                LogicTileMap tileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();

                int endX = this.m_moveDistance.m_x;
                int endY = this.m_moveDistance.m_y;

                tileMap.FindLastPassableOnLine(this.m_position.m_x, this.m_position.m_y, endX, endY, this.m_value280, this.m_moveDistance);

                int x = this.m_moveDistance.m_x;
                int y = this.m_moveDistance.m_y;

                if (x != endX || y != endY)
                {
                    tileMap.FindLastPassableOnLine(x, y, endX, y, this.m_value280, this.m_moveDistance);
                    int slideX = this.m_moveDistance.m_x;
                    tileMap.FindLastPassableOnLine(x, y, x, endY, this.m_value280, this.m_moveDistance);
                    int slideY = this.m_moveDistance.m_y;

                    if (LogicMath.Abs(slideX - x) >= LogicMath.Abs(slideY - y))
                    {
                        this.m_moveDistance.Set(slideX, y);
                    }
                    else
                    {
                        this.m_moveDistance.Set(x, slideY);
                    }
                }
            }

            this.SetPosition(this.m_moveDistance.m_x, this.m_moveDistance.m_y);

            if (this.m_forceDuration <= 0)
            {
                this.m_forceDuration = 0;
                this.m_forcePercent -= 5;

                if (this.m_forcePercent <= 0)
                {
                    this.m_forcePercent = 0;

                    if (this.m_value280)
                    {
                        LogicTileMap tileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();

                        if (!tileMap.IsPassablePathFinder(this.m_position.m_x >> 8, this.m_position.m_y >> 8) &&
                            tileMap.GetNearestPassablePosition(this.m_position.m_x, this.m_position.m_y, this.m_moveDistance, 512, null))
                        {
                            this.SetPosition(this.m_moveDistance.m_x, this.m_moveDistance.m_y);
                        }
                    }

                    LogicCombatComponent combatComponent = this.m_parent.GetParent().GetCombatComponent();

                    if (combatComponent != null)
                    {
                        combatComponent.ForceNewTarget(-1, false);
                        this.m_parent.NewTargetFound();
                        combatComponent.StopAttack();
                    }
                }
            }
        }

        public void SetPosition(int x, int y)
        {
            if (this.m_parent == null || this.m_parent.IsFlying() || this.m_parent.GetJump() > 0 || this.m_parent.IsUnderground() || this.m_ignorePush ||
                this.m_parent.IsNoClipping() || this.m_position.m_x >> 8 == x >> 8 && this.m_position.m_y >> 8 == y >> 8)
            {
                this.m_position.Set(x, y);
                return;
            }

            LogicTileMap tileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();

            int subTileX = x >> 8;
            int subTileY = y >> 8;

            if (tileMap.IsPassablePathFinder(subTileX, subTileY))
            {
                this.m_position.Set(x, y);
                return;
            }

            if (LogicDataTables.GetGlobals().JumpWhenHitJumpable() && this.m_parent.CanJump())
            {
                LogicTile tile = tileMap.GetTile(subTileX / 2, subTileY / 2);
                bool jump = false;

                if (tile != null)
                {
                    for (int i = 0; i < tile.GetGameObjectCount(); i++)
                    {
                        jump |= tile.GetGameObject(i).GetSpellTimer() > 0;
                    }
                }

                if (jump)
                {
                    this.m_position.Set(x, y);
                    this.m_parent.EnableJump(128, true);

                    return;
                }
            }

            if (LogicDataTables.GetGlobals().SlideAlongObstacles())
            {
                int startX = x & ~0xFF;
                int startY = y & ~0xFF;
                int endX = startX + 256;
                int endY = startY + 256;
                int positionX = this.m_position.m_x;
                int positionY = this.m_position.m_y;
                int distanceX = x - positionX;
                int distanceY = y - positionY;

                int edgeX = positionX >= endX ? endX : positionX >= startX ? x : startX - 1;
                int edgeY = positionY >= endY ? endY : positionY >= startY ? y : startY - 1;

                bool hitsEdgeX = false;
                int timeX = 0x7FFFFFFF;

                if (edgeX != x)
                {
                    int time = 1000 * (edgeX - positionX) / distanceX;
                    int edgePointY = time * distanceY / 1000 + positionY;

                    if (edgePointY >= startY && edgePointY < endY)
                    {
                        hitsEdgeX = true;
                        timeX = time;
                    }
                }

                if (edgeY != y)
                {
                    int time = 1000 * (edgeY - positionY) / distanceY;
                    int edgePointX = time * distanceX / 1000 + positionX;

                    if (time <= timeX && edgePointX >= startX && edgePointX < endX)
                    {
                        if (time < timeX || !hitsEdgeX)
                        {
                            this.m_position.Set(x, edgeY);
                        }
                        else
                        {
                            this.m_position.Set(edgePointX, edgeY);
                        }

                        return;
                    }
                }

                this.m_position.Set(hitsEdgeX ? edgeX : x, y);
            }
            else
            {
                this.m_position.Set(LogicMath.Clamp(x, this.m_position.m_x & ~0xFF, this.m_position.m_x | 0xFF),
                                    LogicMath.Clamp(y, this.m_position.m_y & ~0xFF, this.m_position.m_y | 0xFF));
            }
        }

        public int GetPushTime() => this.m_pushTime;

        public bool IsPushed()
        {
            return this.m_pushTime > 0;
        }

        public void MoveComplete(LogicLevel level)
        {
            if (this.m_wayPoints != null && this.m_wayPoints.Size() >= 1 && this.m_pathLength == this.m_segmentDistance)
            {
                for (int i = this.m_wayPoints.Size(); i > 0; i--)
                {
                    this.m_patrolAreaCounter = (this.m_patrolAreaCounter + 1) % this.m_wayPoints.Size();

                    LogicVector2 wayPoint = this.m_wayPoints[this.m_patrolAreaCounter];

                    if (this.m_parent != null && this.m_parent.IsFlying())
                    {
                        this.MoveStraightTo(wayPoint.m_x, wayPoint.m_y);
                        break;
                    }

                    LogicTileMap tileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();

                    if (this.MoveTo(wayPoint.m_x, wayPoint.m_y, tileMap, true))
                    {
                        break;
                    }
                }

                if (this.m_patrolPost != null && this.m_patrolPost.GetDefenceUnitProduction() != null)
                {
                    bool combatState = level.IsInCombatState();
                    this.m_waitIdleTime = level.GetLogicTime().GetTick() % (combatState ? 200 : 3000) + (combatState ? 100 : 5000);
                }
            }
        }

        public void SkipPathPoints(int count)
        {
            int prevPathLength = this.m_pathLength;
            int pathSize = this.m_path.Size() - count;

            for (int i = 0; i < pathSize; i++)
            {
                this.m_path[i] = this.m_path[i + count];
            }

            while (this.m_path.Size() > LogicMath.Max(pathSize, 0))
            {
                this.m_path.Remove(this.m_path.Size() - 1);
            }

            this.CalculatePathLength();

            if (LogicDataTables.GetGlobals().PruneMovementPaths())
            {
                int distance = prevPathLength - this.m_pathLength;
                int obstacleCount = this.m_obstacleDistances.Size();
                int skippedObstacles = 0;

                while (skippedObstacles < obstacleCount && this.m_obstacleDistances[skippedObstacles] < distance)
                {
                    skippedObstacles += 1;
                }

                for (int i = 0; i < skippedObstacles; i++)
                {
                    this.m_blockingObstacles.Remove(0);
                    this.m_obstacleDistances.Remove(0);
                }

                for (int i = 0; i < this.m_obstacleDistances.Size(); i++)
                {
                    this.m_obstacleDistances[i] -= distance;
                }
            }
        }

        public bool MoveTo(int x, int y, LogicTileMap tileMap, bool defaultEndPoint)
        {
            this.ClearPath();

            LogicGameObject parent = this.m_parent?.GetParent();

            if (parent != null && parent.IsFullyFrozen() || this.m_speed == 0)
            {
                return false;
            }

            int startX = LogicMath.Clamp(this.m_position.m_x, 0, 25599);
            int startY = LogicMath.Clamp(this.m_position.m_y, 0, 25599);

            int endX = LogicMath.Clamp(x, 0, 25599);
            int endY = LogicMath.Clamp(y, 0, 25599);

            this.m_pathStartPosition.Set(startX >> 8, startY >> 8);
            this.m_pathEndPosition.Set(endX >> 8, endY >> 8);

            LogicPathFinder pathFinder = this.m_pathFinder;

            if (parent != null)
            {
                LogicCharacterData characterData = parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? ((LogicCharacter) parent).GetCharacterData() : null;

                pathFinder = tileMap.GetPathFinder();

                LogicSpecialAbilityComponent specialAbilityComponent = parent.GetSpecialAbilityComponent();

                if (characterData != null && characterData.IsJumper() || specialAbilityComponent != null && specialAbilityComponent.IsJumper())
                {
                    pathFinder.SetCostStrategy(true, 16);
                }
                else if (parent.GetHitpointComponent() != null && parent.GetHitpointComponent().GetTeam() == 1)
                {
                    pathFinder.SetCostStrategy(true, parent.GetLevel().GetCapitalDistrict() != null ? 18 : 17);
                }
                else if (!this.m_parent.IsNoClipping() && characterData != null && characterData.GetConsumeDebrisOnSummon())
                {
                    pathFinder.SetCostStrategy(true, 19);
                }
                else if (characterData != null && characterData.GetWallMovementCost() >= 1)
                {
                    pathFinder.SetCostStrategy(true, characterData.GetWallMovementCost());
                }
                else
                {
                    pathFinder.ResetCostStrategyToDefault();
                }
            }

            pathFinder.FindPath(this.m_pathStartPosition, this.m_pathEndPosition, startX & 0xFF, startY & 0xFF, endX & 0xFF, endY & 0xFF, true);

            int pathLength = pathFinder.GetPathLength();

            if (pathLength == 0 && parent != null && !this.m_parent.IsFlying() && !this.m_parent.IsUnderground() && !this.m_parent.IsNoClipping() &&
                this.m_pushTime <= 0 && (this.m_forceDuration <= 0 && this.m_forcePercent < 1 || this.m_parent.IsInNotPassablePosition() && !this.m_value280) &&
                LogicDataTables.GetGlobals().RescueStuckOnUnpassable() && parent.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
                parent.IsAlive() && parent.IsValidTarget272() &&
                !(this.m_pathFinder?.GetTileMap() ?? parent.GetTileMap()).IsPassablePathFinder(this.m_pathStartPosition.m_x, this.m_pathStartPosition.m_y))
            {
                ((LogicCharacter) parent).SetNoClipping(2);
            }

            this.m_path.EnsureCapacity(pathLength + 1);

            if (pathLength != 0 && defaultEndPoint)
            {
                LogicVector2 endPoint = new LogicVector2(x, y);

                this.CheckWall(endPoint);
                this.m_path.Add(endPoint);
            }

            LogicTileMap pathTileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();

            int width = 2 * pathTileMap.GetSizeX();
            int height = 2 * pathTileMap.GetSizeY();
            int startTileIdx = this.m_pathStartPosition.m_x + width * this.m_pathStartPosition.m_y;
            int endTileIdx = this.m_pathEndPosition.m_x + width * this.m_pathEndPosition.m_y;

            if (!defaultEndPoint)
            {
                LogicVector2 endPoint = new LogicVector2((endTileIdx % width) << 8, (endTileIdx / height) << 8);

                this.CheckWall(endPoint);
                this.m_path.Add(endPoint);
            }

            if (pathLength >= 1 && !pathFinder.IsLineOfSightClear())
            {
                bool siegeMachine = parent != null && parent.IsSiegeMachine();

                if (defaultEndPoint)
                {
                    int parentIdx = pathFinder.GetParent(endTileIdx);

                    if (parentIdx != startTileIdx && parentIdx != -1 &&
                        !pathFinder.IsLineOfSightClearAccurate(((parentIdx % width) << 8) | 0x80, ((parentIdx / height) << 8) | 0x80, this.m_path[0].m_x, this.m_path[0].m_y))
                    {
                        this.m_path.Add(new LogicVector2(((endTileIdx % width) << 8) | 0x80, ((endTileIdx / height) << 8) | 0x80));
                    }
                }

                for (int i = 0; endTileIdx != startTileIdx && endTileIdx != -1; i++)
                {
                    endTileIdx = pathFinder.GetParent(endTileIdx);

                    if (endTileIdx != startTileIdx && endTileIdx != -1)
                    {
                        LogicVector2 pathPoint = new LogicVector2(((endTileIdx % width) << 8) | 0x80, ((endTileIdx / height) << 8) | 0x80);

                        this.CheckWall(pathPoint);
                        this.m_path.Add(pathPoint);

                        if (siegeMachine && (startX != pathPoint.m_x || startY != pathPoint.m_y) &&
                            pathFinder.IsLineOfSightClearAccurate(startX, startY, pathPoint.m_x, pathPoint.m_y))
                        {
                            this.m_path.Add(new LogicVector2(startX, startY));
                            break;
                        }

                        if (i >= 1000000)
                        {
                            Debugger.Warning("LMSystem: iteration count > 100000");
                            break;
                        }
                    }
                }
            }

            this.CalculatePathLength();
            this.m_initialPathLength = this.m_pathLength;

            if (this.m_path.Size() >= 1)
            {
                this.CalculateDirection();

                if (this.m_removeInvalidBlockingObstacles)
                {
                    this.RemoveInvalidBlockingObstacles();
                }

                return true;
            }

            return false;
        }

        public void CheckWall(LogicVector2 position)
        {
            if (this.m_parent != null)
            {
                LogicTileMap tileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();
                LogicTile tile = tileMap.GetTile(position.m_x >> 9, position.m_y >> 9);

                if (tile != null)
                {
                    bool canJump = this.m_parent.CanJump();

                    for (int i = 0; i < tile.GetGameObjectCount(); i++)
                    {
                        LogicGameObject gameObject = tile.GetGameObject(i);

                        if (gameObject.IsWall() && gameObject.IsAlive())
                        {
                            if (canJump && gameObject.GetSpellTimer() > 0)
                            {
                                this.m_jumpingOverWall = true;
                                continue;
                            }

                            int distance = 0;

                            for (int j = 0; j < this.m_path.Size() - 1; j++)
                            {
                                distance += this.m_path[j].GetDistance(this.m_path[j + 1]);
                            }

                            this.m_blockingObstacles.Add(gameObject);
                            this.m_obstacleDistances.Add(distance);
                        }
                    }
                }
            }
        }

        public void RemoveInvalidBlockingObstacles()
        {
            if (this.m_blockingObstacles.Size() != 0 && this.m_parent.CanJump() && !this.m_parent.HasPermanentJumping())
            {
                LogicTileMap tileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();

                int obstacleIdx = this.m_blockingObstacles.Size() - 1;
                bool otherWall = false;

                for (int i = this.m_path.Size() - 1; i >= 1; i--)
                {
                    LogicTile tile = tileMap.GetTile(this.m_path[i].m_x >> 9, this.m_path[i].m_y >> 9);

                    if (tile == null)
                    {
                        continue;
                    }

                    LogicGameObject wall = tile.GetWall();

                    if (wall == null || !wall.IsAlive())
                    {
                        otherWall = false;
                    }
                    else if (wall != this.m_blockingObstacles[obstacleIdx])
                    {
                        otherWall = true;
                    }
                    else
                    {
                        if (otherWall)
                        {
                            this.m_blockingObstacles.Remove(obstacleIdx);
                            this.m_obstacleDistances.Remove(obstacleIdx);
                        }

                        if (obstacleIdx == 0)
                        {
                            return;
                        }

                        obstacleIdx -= 1;
                    }
                }
            }
        }

        public bool PushBackFromShockwave(LogicVector2 vector, int strength, int time, int id)
        {
            if (strength < 1 || this.m_parent == null || this.m_parent.GetJump() > 0 || this.m_parent.IsNoClipping() ||
                this.m_parent.GetParent() is LogicCharacter character && character.GetCharacterData().IsTotem() || this.m_parent.GetParent().HasMovementOverrideAbility())
            {
                return false;
            }

            if (id != 0)
            {
                int idx = -1;

                for (int i = 0; i < 3; i++)
                {
                    if (this.m_preventsPushId[i] == id)
                    {
                        return false;
                    }

                    if (this.m_preventsPushTime[i] == 0)
                    {
                        idx = i;
                    }
                }

                if (idx == -1)
                {
                    return false;
                }

                this.m_preventsPushId[idx] = id;
                this.m_preventsPushTime[idx] = 1500;
            }

            LogicGameObject parent = this.m_parent.GetParent();

            int pushBackX = (2 * strength * ((parent.Rand(100) & 0x7F) + vector.m_x - 63)) >> 8;
            int pushBackY = (2 * strength * ((parent.Rand(200) & 0x7F) + vector.m_y - 63)) >> 8;

            if (this.m_pushTime <= 0)
            {
                this.m_pushTime = time - 16;
                this.m_pushInitTime = time;
                this.m_pushBackEndPosition.Set(this.m_position.m_x + pushBackX, this.m_position.m_y + pushBackY);
            }
            else
            {
                this.m_pushInitTime = this.m_pushTime + time;
                this.m_pushTime = this.m_pushInitTime - 16;
                this.m_pushBackEndPosition.Set(this.m_pushBackEndPosition.m_x + pushBackX, this.m_pushBackEndPosition.m_y + pushBackY);
            }

            this.m_ignorePush = false;
            this.m_pushBackStartPosition.Set(this.m_position.m_x, this.m_position.m_y);

            return true;
        }

        public bool PushbackFromPoint(LogicGameObject gameObject, int x, int y, int a4, int distance, int time, int maxHousingSpace, bool ignorePrevPush)
        {
            if (gameObject?.GetMovementComponent() == null)
            {
                return false;
            }

            if (maxHousingSpace != 0 && LogicGamePlayUtil.GetHousingSpace(((LogicCharacter) gameObject).GetCharacterData(), ((LogicCharacter) gameObject).GetUpgradeLevel()) > maxHousingSpace)
            {
                return false;
            }

            int midX = gameObject.GetMidX();
            int midY = gameObject.GetMidY();

            if (midX == x && midY == y)
            {
                return false;
            }

            LogicVector2 pushBack = new LogicVector2(midX - x, midY - y);

            pushBack.Normalize(distance);

            return gameObject.GetMovementComponent().GetMovementSystem().ManualPushBack(pushBack, time != 0 ? time : distance, 0, ignorePrevPush, false);
        }

        public bool ManualPushBack(LogicVector2 vector, int time, int id, bool ignorePrevPush, bool verifyPushPosition)
        {
            if (this.m_ignorePush || this.m_pushTime >= 1 && !ignorePrevPush || this.m_parent == null ||
                !verifyPushPosition && this.m_parent.IsInNotPassablePosition() && this.m_parent.GetJump() > 0 || this.m_parent.GetParent().IsSiegeMachine())
            {
                return false;
            }

            LogicGameObject gameObject = this.m_parent.GetParent();

            if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter) gameObject).GetCharacterData().IsTotem() ||
                gameObject.HasMovementOverrideAbility())
            {
                return false;
            }

            this.m_pushTime = time;
            this.m_pushInitTime = time;
            this.m_pushBackStartPosition.Set(this.m_position.m_x, this.m_position.m_y);
            this.m_pushBackEndPosition.Set(this.m_position.m_x + vector.m_x, this.m_position.m_y + vector.m_y);

            if (verifyPushPosition)
            {
                int endX = this.m_pushBackEndPosition.m_x;
                int endY = this.m_pushBackEndPosition.m_y;

                if (vector.m_x != 0 || vector.m_y != 0 || LogicDataTables.GetGlobals().AlwaysSearchPassablePushEnd())
                {
                    LogicTileMap tileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();

                    if (!tileMap.IsPassablePathFinder(endX >> 8, endY >> 8))
                    {
                        LogicRandom random = new LogicRandom(endX + endY);

                        int randomX = endX + random.Rand(512) - 256;
                        int randomY = endY + random.Rand(512) - 256;

                        LogicVector2 position = tileMap.GetNearestPassablePosition(randomX, randomY, this.m_moveDistance, 2048, null) ? this.m_moveDistance : this.m_position;

                        endX = position.m_x;
                        endY = position.m_y;
                    }

                    if (!tileMap.IsPassablePathFinder(endX >> 8, endY >> 8))
                    {
                        Debugger.Warning("PushTrap->ended on inmovable");
                    }
                }

                this.m_pushBackEndPosition.Set(endX, endY);
                this.ClearPath();
            }

            this.m_ignorePush = verifyPushPosition;

            if (vector.GetLength() >= 1)
            {
                int angle = vector.GetAngle();
                this.m_direction = angle + (angle > 180 ? -180 : 180);
            }

            return true;
        }

        public void Leap(LogicVector2 vector, int time)
        {
            LogicGameObject parent = this.m_parent.GetParent();

            this.m_position.Set(parent.GetMidX(), parent.GetMidY());
            this.ManualPushBack(vector, 2 * time, 0, true, true);
            this.m_pushTime = time;
            this.m_pushInitTime = time;
            this.m_direction += this.m_direction > 180 ? -180 : 180;
        }

        public void PushTrap(LogicVector2 position, int time, int id, bool ignorePrevPush, bool verifyPushPosition)
        {
            this.ManualPushBack(position, time, id, ignorePrevPush, verifyPushPosition);
        }

        public void ClearBoosts()
        {
            for (int i = 0; i < LogicMovementSystem.BOOST_SLOTS; i++)
            {
                this.m_boostTime[i] = 0;
                this.m_boostSpeed[i] = 0;
            }
        }

        public void ClearPushBack()
        {
            this.m_pushTime = 0;
            this.m_ignorePush = false;
            this.m_retargetAfterPushback = false;
        }

        // Slots 0-2 boost, 3-5 slow.
        public void Boost(int speed, int time, int slot)
        {
            if (slot < LogicMovementSystem.SLOW_SLOTS_START)
            {
                if (speed < 1)
                {
                    return;
                }

                if (this.m_boostSpeed[slot] < speed)
                {
                    this.m_boostSpeed[slot] = speed;
                    this.m_boostTime[slot] = time;
                }
                else if (this.m_boostSpeed[slot] == speed && this.m_boostTime[slot] < time)
                {
                    this.m_boostTime[slot] = time;
                }
            }
            else
            {
                if (speed >= 0)
                {
                    return;
                }

                speed = LogicMath.Max(speed, -100);

                if (this.m_boostSpeed[slot] > speed)
                {
                    this.m_boostSpeed[slot] = speed;
                    this.m_boostTime[slot] = time;
                }
                else if (this.m_boostSpeed[slot] == speed && this.m_boostTime[slot] < time)
                {
                    this.m_boostTime[slot] = time;
                }
            }
        }

        public bool IsBoostedPositively()
        {
            return this.m_abilitySpeedBoost > 0 || this.m_boostTime[0] > 0 || this.m_boostTime[1] > 0 || this.m_boostTime[2] > 0;
        }

        public void PushCharacterOutFromCollision()
        {
            LogicTileMap tileMap = this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap();

            if (!tileMap.IsPassablePathFinder(this.m_position.m_x >> 8, this.m_position.m_y >> 8))
            {
                LogicVector2 position = new LogicVector2();

                if (tileMap.GetNearestPassablePosition(this.m_position.m_x, this.m_position.m_y, position, 2560, null))
                {
                    this.m_position.Set(position.m_x, position.m_y);
                }
            }
        }

        public void RescueStuckOnUnpassable()
        {
            LogicGameObject parent = this.m_parent.GetParent();

            if (!this.m_parent.IsInNotPassablePosition() || this.m_pathLength > this.m_segmentDistance || this.m_parent.IsFlying() || this.m_parent.IsUnderground() ||
                this.m_parent.IsNoClipping() || this.m_pushTime > 0 || (this.m_forceDuration > 0 || this.m_forcePercent >= 1) && this.m_value280 ||
                !LogicDataTables.GetGlobals().RescueStuckOnUnpassable() || parent.GetGameObjectType() != LogicGameObjectType.CHARACTER || !parent.IsAlive() ||
                !parent.IsValidTarget272())
            {
                this.m_value284 = 0;
                return;
            }

            if (this.m_value284++ >= 14)
            {
                this.m_value284 = 0;
                ((LogicCharacter) parent).SetNoClipping(2);
            }
        }

        public void SetForce(LogicVector2 vector, int time, int percentage, bool value280)
        {
            if (this.m_parent.GetParent().HasMovementOverrideAbility())
            {
                this.m_forceDuration = 0;
                this.m_forcePercent = 0;
                return;
            }

            this.m_force.Set(16 * vector.m_x / 1000, 16 * vector.m_y / 1000);
            this.m_forceDuration = time;
            this.m_forcePercent = LogicMath.Clamp(this.m_forcePercent + percentage, 0, 100);
            this.m_value280 = value280;
        }

        public LogicGameObject GetPatrolPost()
        {
            return this.m_patrolPost;
        }

        public void SetPatrolPost(LogicGameObject value)
        {
            this.m_patrolPost = value;
        }

        public int GetWaitIdleTime()
        {
            return this.m_waitIdleTime;
        }

        public void SetFreezeTime(int value)
        {
            this.m_waitIdleTime = value;
        }

        public bool CalculatePatrolArea(LogicBuilding building, LogicLevel level, bool move, int idx)
        {
            LogicArrayList<LogicVector2> wayPoints = new LogicArrayList<LogicVector2>(8);

            if (this.m_patrolPost == null)
            {
                this.m_patrolPost = building;
            }

            int width = building.GetWidthInTiles() << 8;
            int height = building.GetHeightInTiles() << 8;
            int radius = LogicMath.Max(building.GetWidthInTiles(), 3) << 9;

            if (building.IsCapitalObject())
            {
                int startX = building.GetX() + 128;
                int startY = building.GetY() + 128;
                int endX = building.GetX() + (building.GetWidthInTiles() << 9) - 128;
                int endY = building.GetY() + (building.GetHeightInTiles() << 9) - 128;

                LogicVector2[] corners = { new LogicVector2(startX, startY), new LogicVector2(endX, startY), new LogicVector2(endX, endY), new LogicVector2(startX, endY) };

                for (int i = 0; i < 4; i++)
                {
                    wayPoints.Add(corners[(idx + i) % 4]);
                }
            }
            else if (width * width + height * height > radius * radius)
            {
                int startX = building.GetX() - 128;
                int startY = building.GetY() - 128;
                int endX = building.GetX() + (building.GetWidthInTiles() << 9) + 128;
                int endY = building.GetY() + (building.GetHeightInTiles() << 9) + 128;

                wayPoints.Add(new LogicVector2(endX, endY));
                wayPoints.Add(new LogicVector2(startX, endY));
                wayPoints.Add(new LogicVector2(startX, startY));
                wayPoints.Add(new LogicVector2(endX, startY));
            }
            else
            {
                LogicVector2 mid = new LogicVector2(building.GetMidX(), building.GetMidY());
                LogicVector2 point = new LogicVector2();
                LogicVector2 direction = new LogicVector2();

                int random = building.GetLevel().GetLogicTime().GetTick() + idx;
                int midX = mid.m_x + 127 * random % 1024 - 512;
                int midY = mid.m_y + 271 * random % 1024 - 512;

                for (int i = 0, angle = 45; i < 4; i++, angle += 90)
                {
                    LogicVector2 wayPoint = new LogicVector2();

                    point.Set(midX + LogicMath.Cos(angle, radius), midY + LogicMath.Sin(angle, radius));

                    if (this.m_parent != null && this.m_parent.IsFlying())
                    {
                        wayPoint.Set(point.m_x, point.m_y);
                    }
                    else
                    {
                        LogicHeroBaseComponent.FindPoint(building.GetTileMap(), direction, mid, point, wayPoint);
                    }

                    wayPoints.Add(wayPoint);
                }
            }

            this.ClearPatrolPath();
            this.m_wayPoints = wayPoints;
            this.m_patrolAreaCounter = 0;

            if (!move)
            {
                return false;
            }

            int closestLength = 0x7FFFFFFF;

            for (int i = 1; i < this.m_wayPoints.Size(); i++)
            {
                int distanceX = this.m_wayPoints[i].m_x - (this.m_position.m_x >> 16);
                int distanceY = this.m_wayPoints[i].m_y - (this.m_position.m_y >> 16);
                int length = distanceX * distanceX + distanceY * distanceY;

                if (length < closestLength)
                {
                    this.m_patrolAreaCounter = i;
                    closestLength = length;
                }
            }

            LogicVector2 closestPoint = this.m_wayPoints[this.m_patrolAreaCounter];

            if (this.m_parent != null && this.m_parent.IsFlying())
            {
                this.MoveStraightTo(closestPoint.m_x, closestPoint.m_y);
                return true;
            }

            return this.MoveTo(closestPoint.m_x, closestPoint.m_y, this.m_pathFinder != null ? this.m_pathFinder.GetTileMap() : this.m_parent.GetParent().GetTileMap(), true);
        }
    }
}
