using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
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
		private readonly LogicVector2 m_value148 = new LogicVector2(); // where the current part of the path starts
		private readonly LogicVector2 m_force = new LogicVector2();
		private readonly LogicArrayList<LogicVector2> m_path = new LogicArrayList<LogicVector2>(); // the first point is the end of the path
		private readonly LogicArrayList<LogicGameObject> m_blockingObstacles = new LogicArrayList<LogicGameObject>();
		private readonly LogicArrayList<int> m_value184 = new LogicArrayList<int>(); // per blocking obstacle: its distance to the end of the path
		private LogicArrayList<LogicVector2> m_wayPoints;
		private LogicGameObject m_patrolPost;

		private bool b_ignorePush;
		private bool b_value77;
		private bool b_value80;
		private bool b_value280; // the path leads over a wall that is jumped over
		private bool b_removeInvalidBlockingObstacles;
		private bool b_useAccurateRoundingForMovement;

		private int i_speed;
		private int i_abilitySpeedBoost;
		private int i_direction;
		private int i_pathLength;
		private int i_value156; // the length of the current part of the path
		private int i_value160; // what is walked of the current part of the path
		private int i_value252; // the length of the path when it was made
		private int i_value272; // the time in ms that the force lasts
		private int i_value276; // the percentage of the force
		private int i_waitIdleTime;
		private int i_pushTime;
		private int m_pushInitTime = 500;
		private int i_patrolAreaCounter;

		private readonly int[] m_boostTime = new int[LogicMovementSystem.BOOST_SLOTS];
		private readonly int[] m_boostSpeed = new int[LogicMovementSystem.BOOST_SLOTS];
		private readonly int[] m_preventsPushId = new int[3];
		private readonly int[] m_preventsPushTime = new int[3];

		public void SetValue77(bool value)
		{
			b_value77 = value;
		}

		/// <summary>The speed without boosts, slowdowns and frost.</summary>
		public int GetValue136()
		{
			return i_speed;
		}

		public void Init(int speed, LogicMovementComponent parent, LogicPathFinder pathFinder)
		{
			m_parent = parent;
			m_pathFinder = pathFinder;

			if (parent != null && pathFinder != null)
			{
				Debugger.Error("LogicMovementSystem: both m_pParent and m_pPathFinder cant be used");
			}

			SetSpeed(speed);

			if (parent != null && parent.GetParent() != null)
			{
				b_removeInvalidBlockingObstacles = parent.GetParent().GetLevel().GetLiveGlobalManager().RemoveInvalidBlockingObstacles();
			}

			b_useAccurateRoundingForMovement = LogicDataTables.GetGlobals().UseAccurateRoundingForMovement();
		}

		public void Destruct()
		{
			ClearPath();
			ClearPatrolPath();
		}

		public void RemoveGameObjectReferences(LogicGameObject gameObject)
		{
			for (int i = 0; i < m_blockingObstacles.Size(); i++)
			{
				if (m_blockingObstacles[i] == gameObject)
				{
					m_blockingObstacles[i] = null;
				}
			}

			if (m_patrolPost == gameObject)
			{
				m_patrolPost = null;
			}
		}

		public int GetSpeed()
		{
			int speed = LogicMath.Max(LogicMath.Max(m_boostSpeed[0], m_boostSpeed[1]), LogicMath.Max(m_boostSpeed[2], 0)) + i_speed;

			speed = LogicMath.Max(speed, i_abilitySpeedBoost + i_speed);

			for (int i = LogicMovementSystem.SLOW_SLOTS_START; i < LogicMovementSystem.BOOST_SLOTS; i++)
			{
				if (m_boostSpeed[i] < 0)
				{
					speed = (m_boostSpeed[i] + 100) * speed / 100;
				}
			}

			if (m_parent != null)
			{
				LogicGameObject parent = m_parent.GetParent();

				speed = parent.ScaleValueWithFreeze(speed);

				if (parent.GetHitpointComponent() != null && parent.GetHitpointComponent().GetTeam() == 1 && parent.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
					((LogicCharacter)parent).GetCharacterData().IsUnderground())
				{
					speed = LogicDataTables.GetGlobals().GetUndergroundUnitGroundSpeedPercentage() * speed / 100;
				}
			}

			return LogicMath.Max(speed, 0);
		}

		public void SetSpeed(int speed)
		{
			i_speed = 16 * speed / 1000;
		}

		public void SetAbilitySpeedBoost(int speed)
		{
			i_abilitySpeedBoost = 16 * speed / 1000;
		}

		public int GetDirection()
		{
			return i_direction;
		}

		public void SetDirection(int angle)
		{
			i_direction = angle;
		}

		public bool IgnorePush()
		{
			return b_ignorePush;
		}

		public LogicVector2 GetPosition()
		{
			return m_position;
		}

		public LogicVector2 GetPathEndPosition()
		{
			return m_pathEndPosition;
		}

		public LogicArrayList<LogicVector2> GetPath()
		{
			return m_path;
		}

		public int GetPathLength()
		{
			return i_pathLength;
		}

		public int GetValue160()
		{
			return i_value160;
		}

		public bool GetValue80()
		{
			return b_value80;
		}

		public void SetValue80(bool value)
		{
			b_value80 = value;
		}

		public bool GetValue280()
		{
			return b_value280;
		}

		public void ClearPath()
		{
			m_blockingObstacles.Clear();
			m_value184.Clear();
			b_value80 = false;
			m_path.Clear();
			i_pathLength = 0;
			i_value252 = 0;
			i_value156 = 0;
			i_value160 = 0;
			b_value280 = false;
		}

		public bool NotMoving()
		{
			return m_path.Size() == 0;
		}

		public void Reset(int x, int y, int z)
		{
			m_position.Set(x, y);
		}

		private void CalculatePathLength()
		{
			i_pathLength = 0;
			i_value156 = 0;
			i_value160 = 0;

			if (m_path.Size() > 0)
			{
				int length = m_position.GetDistance(m_path[m_path.Size() - 1]);

				i_pathLength = length;
				i_value156 = length;
				m_value148.Set(m_position.m_x, m_position.m_y);

				for (int i = 0; i < m_path.Size() - 1; i++)
				{
					i_pathLength += m_path[i].GetDistance(m_path[i + 1]);
				}
			}
		}

		private void CalculateDirection()
		{
			LogicVector2 nextPoint = m_path[m_path.Size() - 1];

			m_moveDistance.Set(nextPoint.m_x - m_position.m_x, nextPoint.m_y - m_position.m_y);

			if (m_moveDistance.m_x != 0 || m_moveDistance.m_y != 0)
			{
				i_direction = m_moveDistance.GetAngle();
			}
		}

		public void ClearPatrolPath()
		{
			m_wayPoints = null;
		}

		public int GetDistSqToEnd()
		{
			if (m_path.Size() > 0)
			{
				return m_position.GetDistanceSquared(m_path[0]);
			}

			return 0;
		}

		public void AddPoint(int x, int y)
		{
			MoveStraightTo(x, y);
		}

		public void MoveStraightTo(int x, int y)
		{
			ClearPath();

			if (m_position.m_x != x || m_position.m_y != y)
			{
				m_path.Add(new LogicVector2(x, y));
				CalculatePathLength();
				i_value252 = i_pathLength;
				CalculateDirection();
			}
		}

		public void MoveToFirstBuildingOnLine(int x, int y, LogicTileMap tileMap, int attackDistance)
		{
			ClearPath();

			LogicGameObject building = tileMap.FindFirstBuildingOnLine(m_position.m_x, m_position.m_y, x, y, m_moveDistance, m_parent.CanJump());

			MoveTo(m_moveDistance.m_x, m_moveDistance.m_y, tileMap, true);

			if (m_blockingObstacles.Size() == 0)
			{
				m_blockingObstacles.Add(building);
				m_value184.Add(0);
			}
		}

		public void SubTick()
		{
			SubTickHelper(m_parent.GetParent().GetLevel());
		}

		public LogicGameObject GetBlockingObstacle()
		{
			return m_blockingObstacles.Size() > 0 ? m_blockingObstacles[m_blockingObstacles.Size() - 1] : null;
		}

		public int GetWallCountInPath()
		{
			return m_blockingObstacles.Size();
		}

		public void SubTickHelper(LogicLevel level)
		{
			for (int i = 0; i < LogicMovementSystem.BOOST_SLOTS; i++)
			{
				if (m_boostTime[i] >= 1)
				{
					m_boostTime[i] -= 1;

					if (m_boostTime[i] == 0)
					{
						m_boostSpeed[i] = 0;
					}
				}
			}

			if (i_waitIdleTime >= 1)
			{
				i_waitIdleTime -= 16;
				return;
			}

			if (i_pushTime >= 1)
			{
				UpdatePushBack();
			}
			else if ((i_value272 > 0 || i_value276 >= 1) && !m_parent.IsInNotPassablePosition())
			{
				UpdateForce();
			}
			else if (m_path.Size() != 0)
			{
				int remaining = GetSpeed();

				while (remaining > 0 && m_path.Size() != 0)
				{
					LogicVector2 nextPoint = m_path[m_path.Size() - 1];

					i_value160 += remaining;
					remaining = i_value160 - i_value156;

					if (remaining < 0)
					{
						m_moveDistance.Set(nextPoint.m_x - m_value148.m_x, nextPoint.m_y - m_value148.m_y);
						m_moveDistance.Normalize(i_value160);

						int x = m_moveDistance.m_x + m_value148.m_x;
						int y = m_moveDistance.m_y + m_value148.m_y;

						if (b_useAccurateRoundingForMovement && m_parent == null && (x & 0x1FF) == 0 && (y & 0x1FF) == 0)
						{
							x = LogicMath.Clamp(x, m_position.m_x & ~0xFF, m_position.m_x | 0xFF);
							y = LogicMath.Clamp(y, m_position.m_y & ~0xFF, m_position.m_y | 0xFF);
						}

						SetPosition(x, y);
						break;
					}

					SetPosition(nextPoint.m_x, nextPoint.m_y);
					i_pathLength -= i_value156;
					m_path.Remove(m_path.Size() - 1);
					i_value160 = 0;

					if (m_path.Size() == 0)
					{
						i_pathLength = 0;
						i_value156 = 0;
						MoveComplete(level);

						break;
					}

					nextPoint = m_path[m_path.Size() - 1];

					m_value148.Set(m_position.m_x, m_position.m_y);
					m_moveDistance.Set(nextPoint.m_x - m_position.m_x, nextPoint.m_y - m_position.m_y);
					i_direction = m_moveDistance.GetAngle();
					i_value156 = m_moveDistance.GetLength();
				}
			}

			if (m_parent != null && m_parent.GetParent().IsFullyFrozen() && m_path.Size() != 0)
			{
				ClearPath();
			}

			for (int i = 0; i < 3; i++)
			{
				if (m_preventsPushTime[i] >= 1)
				{
					m_preventsPushTime[i] -= 16;

					if (m_preventsPushTime[i] <= 0)
					{
						m_preventsPushTime[i] = 0;
						m_preventsPushId[i] = 0;
					}
				}
			}
		}

		public void UpdatePushBack()
		{
			int startSpeed = i_pushTime * i_pushTime / m_pushInitTime;
			int endSpeed = m_pushInitTime - startSpeed;
			int pushBackX = (startSpeed * m_pushBackStartPosition.m_x + endSpeed * m_pushBackEndPosition.m_x) / m_pushInitTime;
			int pushBackY = (startSpeed * m_pushBackStartPosition.m_y + endSpeed * m_pushBackEndPosition.m_y) / m_pushInitTime;

			LogicTileMap tileMap = m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap();

			if (m_parent == null || m_parent.IsFlying() || b_ignorePush || tileMap.IsPassablePathFinder(pushBackX >> 8, pushBackY >> 8))
			{
				SetPosition(pushBackX, pushBackY);
			}
			else
			{
				m_pushBackStartPosition.Set(m_position.m_x, m_position.m_y);
				m_pushBackEndPosition.Set(m_position.m_x, m_position.m_y);
			}

			i_pushTime -= 16;

			LogicGameObject parent = m_parent.GetParent();
			LogicCombatComponent combatComponent = parent.GetCombatComponent();

			if (combatComponent != null)
			{
				LogicGameObject target = combatComponent.GetTarget(0);
				bool targetInRange = target == null || combatComponent.IsInRange(target, 100);

				if (i_pushTime >= 1)
				{
					return;
				}

				i_pushTime = 0;

				if (parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					if (((LogicCharacter)parent).GetCharacterData().GetPickNewTargetAfterPushback() || b_value77 || i_speed <= 0 && !targetInRange)
					{
						combatComponent.ForceNewTarget(-1, false);
					}
				}

				m_parent.NewTargetFound();
				combatComponent.StopAttack();
				b_ignorePush = false;
				b_value77 = false;
			}
			else if (i_pushTime <= 0)
			{
				i_pushTime = 0;
				m_parent.NewTargetFound();
				b_ignorePush = false;
				b_value77 = false;
			}
		}

		public void UpdateForce()
		{
			i_value272 -= 16;
			m_moveDistance.Set(i_value276 * m_force.m_x / 100 + m_position.m_x, i_value276 * m_force.m_y / 100 + m_position.m_y);

			if (!m_parent.IsFlying() && !m_parent.GetValue410())
			{
				LogicTileMap tileMap = m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap();
				tileMap.FindLastPassableOnLine(m_position.m_x, m_position.m_y, m_moveDistance.m_x, m_moveDistance.m_y, m_moveDistance);
			}

			SetPosition(m_moveDistance.m_x, m_moveDistance.m_y);

			if (i_value272 <= 0)
			{
				i_value272 = 0;
				i_value276 -= 5;

				if (i_value276 <= 0)
				{
					i_value276 = 0;

					LogicCombatComponent combatComponent = m_parent.GetParent().GetCombatComponent();

					if (combatComponent != null)
					{
						combatComponent.ForceNewTarget(-1, false);
						m_parent.NewTargetFound();
						combatComponent.StopAttack();
					}
				}
			}
		}

		public void SetPosition(int x, int y)
		{
			if (m_parent == null || m_parent.IsFlying() || m_parent.GetJump() > 0 || m_parent.IsUnderground() || b_ignorePush ||
				m_parent.GetValue410() || m_position.m_x >> 8 == x >> 8 && m_position.m_y >> 8 == y >> 8)
			{
				m_position.Set(x, y);
				return;
			}

			LogicTileMap tileMap = m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap();

			int subTileX = x >> 8;
			int subTileY = y >> 8;

			if (tileMap.IsPassablePathFinder(subTileX, subTileY))
			{
				m_position.Set(x, y);
				return;
			}

			if (LogicDataTables.GetGlobals().JumpWhenHitJumpable() && m_parent.CanJump())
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
					m_position.Set(x, y);
					m_parent.EnableJump(128);

					return;
				}
			}

			if (LogicDataTables.GetGlobals().SlideAlongObstacles())
			{
				int startX = x & ~0xFF;
				int startY = y & ~0xFF;
				int endX = startX + 256;
				int endY = startY + 256;
				int positionX = m_position.m_x;
				int positionY = m_position.m_y;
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
							m_position.Set(x, edgeY);
						}
						else
						{
							m_position.Set(edgePointX, edgeY);
						}

						return;
					}
				}

				m_position.Set(hitsEdgeX ? edgeX : x, y);
			}
			else
			{
				m_position.Set(LogicMath.Clamp(x, m_position.m_x & ~0xFF, m_position.m_x | 0xFF),
									LogicMath.Clamp(y, m_position.m_y & ~0xFF, m_position.m_y | 0xFF));
			}
		}

		public bool IsPushed()
		{
			return i_pushTime > 0;
		}

		public void MoveComplete(LogicLevel level)
		{
			if (m_wayPoints != null && m_wayPoints.Size() >= 1 && i_pathLength == i_value160)
			{
				for (int i = m_wayPoints.Size(); i > 0; i--)
				{
					i_patrolAreaCounter = (i_patrolAreaCounter + 1) % m_wayPoints.Size();

					LogicVector2 wayPoint = m_wayPoints[i_patrolAreaCounter];

					if (m_parent != null && m_parent.IsFlying())
					{
						MoveStraightTo(wayPoint.m_x, wayPoint.m_y);
						break;
					}

					LogicTileMap tileMap = m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap();

					if (MoveTo(wayPoint.m_x, wayPoint.m_y, tileMap, true))
					{
						break;
					}
				}

				if (m_patrolPost != null && m_patrolPost.GetDefenceUnitProduction() != null)
				{
					bool combatState = level.IsInCombatState();
					i_waitIdleTime = level.GetLogicTime().GetTick() % (combatState ? 200 : 3000) + (combatState ? 100 : 5000);
				}
			}
		}

		public void SkipPathPoints(int count)
		{
			int prevPathLength = i_pathLength;
			int pathSize = m_path.Size() - count;

			for (int i = 0; i < pathSize; i++)
			{
				m_path[i] = m_path[i + count];
			}

			while (m_path.Size() > LogicMath.Max(pathSize, 0))
			{
				m_path.Remove(m_path.Size() - 1);
			}

			CalculatePathLength();

			if (LogicDataTables.GetGlobals().PruneMovementPaths())
			{
				int distance = prevPathLength - i_pathLength;
				int obstacleCount = m_value184.Size();
				int skippedObstacles = 0;

				while (skippedObstacles < obstacleCount && m_value184[skippedObstacles] < distance)
				{
					skippedObstacles += 1;
				}

				for (int i = 0; i < skippedObstacles; i++)
				{
					m_blockingObstacles.Remove(0);
					m_value184.Remove(0);
				}

				for (int i = 0; i < m_value184.Size(); i++)
				{
					m_value184[i] -= distance;
				}
			}
		}

		public bool MoveTo(int x, int y, LogicTileMap tileMap, bool defaultEndPoint)
		{
			ClearPath();

			LogicGameObject parent = m_parent?.GetParent();

			if (parent != null && parent.IsFullyFrozen() || i_speed == 0)
			{
				return false;
			}

			int startX = LogicMath.Clamp(m_position.m_x, 0, 25599);
			int startY = LogicMath.Clamp(m_position.m_y, 0, 25599);

			int endX = LogicMath.Clamp(x, 0, 25599);
			int endY = LogicMath.Clamp(y, 0, 25599);

			m_pathStartPosition.Set(startX >> 8, startY >> 8);
			m_pathEndPosition.Set(endX >> 8, endY >> 8);

			LogicPathFinder pathFinder = m_pathFinder;

			if (parent != null)
			{
				LogicCharacterData characterData = parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? ((LogicCharacter)parent).GetCharacterData() : null;

				pathFinder = tileMap.GetPathFinder();

				if (characterData != null && characterData.IsJumper())
				{
					pathFinder.SetCostStrategy(true, 16);
				}
				else if (parent.GetHitpointComponent() != null && parent.GetHitpointComponent().GetTeam() == 1)
				{
					pathFinder.SetCostStrategy(true, parent.GetLevel().GetValue1296() != null ? 18 : 17);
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

			pathFinder.FindPath(m_pathStartPosition, m_pathEndPosition, startX & 0xFF, startY & 0xFF, endX & 0xFF, endY & 0xFF, true);

			int pathLength = pathFinder.GetPathLength();

			m_path.EnsureCapacity(pathLength + 1);

			if (pathLength != 0 && defaultEndPoint)
			{
				LogicVector2 endPoint = new LogicVector2(x, y);

				CheckWall(endPoint);
				m_path.Add(endPoint);
			}

			LogicTileMap pathTileMap = m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap();

			int width = 2 * pathTileMap.GetSizeX();
			int height = 2 * pathTileMap.GetSizeY();
			int startTileIdx = m_pathStartPosition.m_x + width * m_pathStartPosition.m_y;
			int endTileIdx = m_pathEndPosition.m_x + width * m_pathEndPosition.m_y;

			if (!defaultEndPoint)
			{
				LogicVector2 endPoint = new LogicVector2((endTileIdx % width) << 8, (endTileIdx / height) << 8);

				CheckWall(endPoint);
				m_path.Add(endPoint);
			}

			if (pathLength >= 1 && !pathFinder.IsLineOfSightClear())
			{
				bool siegeMachine = parent != null && parent.IsSiegeMachine();

				for (int i = 0; endTileIdx != startTileIdx && endTileIdx != -1; i++)
				{
					endTileIdx = pathFinder.GetParent(endTileIdx);

					if (endTileIdx != startTileIdx && endTileIdx != -1)
					{
						LogicVector2 pathPoint = new LogicVector2(((endTileIdx % width) << 8) | 0x80, ((endTileIdx / height) << 8) | 0x80);

						CheckWall(pathPoint);
						m_path.Add(pathPoint);

						if (siegeMachine && (startX != pathPoint.m_x || startY != pathPoint.m_y) &&
							pathFinder.IsLineOfSightClearAccurate(startX, startY, pathPoint.m_x, pathPoint.m_y))
						{
							m_path.Add(new LogicVector2(startX, startY));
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

			CalculatePathLength();
			i_value252 = i_pathLength;

			if (m_path.Size() >= 1)
			{
				CalculateDirection();

				if (b_removeInvalidBlockingObstacles)
				{
					RemoveInvalidBlockingObstacles();
				}

				return true;
			}

			return false;
		}

		public void CheckWall(LogicVector2 position)
		{
			if (m_parent != null)
			{
				LogicTileMap tileMap = m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap();
				LogicTile tile = tileMap.GetTile(position.m_x >> 9, position.m_y >> 9);

				if (tile != null)
				{
					bool canJump = m_parent.CanJump();

					for (int i = 0; i < tile.GetGameObjectCount(); i++)
					{
						LogicGameObject gameObject = tile.GetGameObject(i);

						if (gameObject.IsWall() && gameObject.IsAlive())
						{
							if (canJump && gameObject.GetSpellTimer() > 0)
							{
								b_value280 = true;
								continue;
							}

							int distance = 0;

							for (int j = 0; j < m_path.Size() - 1; j++)
							{
								distance += m_path[j].GetDistance(m_path[j + 1]);
							}

							m_blockingObstacles.Add(gameObject);
							m_value184.Add(distance);
						}
					}
				}
			}
		}

		public void RemoveInvalidBlockingObstacles()
		{
			if (m_blockingObstacles.Size() != 0 && m_parent.CanJump() && !m_parent.HasPermanentJumping())
			{
				LogicTileMap tileMap = m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap();

				int obstacleIdx = m_blockingObstacles.Size() - 1;
				bool otherWall = false;

				for (int i = m_path.Size() - 1; i >= 1; i--)
				{
					LogicTile tile = tileMap.GetTile(m_path[i].m_x >> 9, m_path[i].m_y >> 9);

					if (tile == null)
					{
						continue;
					}

					LogicGameObject wall = tile.GetWall();

					if (wall == null || !wall.IsAlive())
					{
						otherWall = false;
					}
					else if (wall != m_blockingObstacles[obstacleIdx])
					{
						otherWall = true;
					}
					else
					{
						if (otherWall)
						{
							m_blockingObstacles.Remove(obstacleIdx);
							m_value184.Remove(obstacleIdx);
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
			if (strength < 1 || m_parent == null || m_parent.GetJump() > 0 || m_parent.GetValue410())
			{
				return false;
			}

			if (id != 0)
			{
				int idx = -1;

				for (int i = 0; i < 3; i++)
				{
					if (m_preventsPushId[i] == id)
					{
						return false;
					}

					if (m_preventsPushTime[i] == 0)
					{
						idx = i;
					}
				}

				if (idx == -1)
				{
					return false;
				}

				m_preventsPushId[idx] = id;
				m_preventsPushTime[idx] = 1500;
			}

			LogicGameObject parent = m_parent.GetParent();

			int pushBackX = (2 * strength * ((parent.Rand(100) & 0x7F) + vector.m_x - 63)) >> 8;
			int pushBackY = (2 * strength * ((parent.Rand(200) & 0x7F) + vector.m_y - 63)) >> 8;

			if (i_pushTime <= 0)
			{
				i_pushTime = time - 16;
				m_pushInitTime = time;
				m_pushBackEndPosition.Set(m_position.m_x + pushBackX, m_position.m_y + pushBackY);
			}
			else
			{
				m_pushInitTime = i_pushTime + time;
				i_pushTime = m_pushInitTime - 16;
				m_pushBackEndPosition.Set(m_pushBackEndPosition.m_x + pushBackX, m_pushBackEndPosition.m_y + pushBackY);
			}

			b_ignorePush = false;
			m_pushBackStartPosition.Set(m_position.m_x, m_position.m_y);

			return true;
		}

		public bool PushbackFromPoint(LogicGameObject gameObject, int x, int y, int a4, int distance, int time, int maxHousingSpace, bool ignorePrevPush)
		{
			if (maxHousingSpace != 0 && ((LogicCombatItemData)gameObject.GetData()).GetHousingSpace() > maxHousingSpace)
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

			LogicMovementSystem movementSystem = gameObject.GetMovementComponent().GetMovementSystem();

			if (movementSystem.b_ignorePush || movementSystem.i_pushTime >= 1 && !ignorePrevPush || movementSystem.m_parent == null ||
				movementSystem.m_parent.IsInNotPassablePosition() && movementSystem.m_parent.GetJump() > 0 || movementSystem.m_parent.GetParent().IsSiegeMachine())
			{
				return false;
			}

			if (time == 0)
			{
				time = distance;
			}

			movementSystem.i_pushTime = time;
			movementSystem.m_pushInitTime = time;
			movementSystem.m_pushBackStartPosition.Set(movementSystem.m_position.m_x, movementSystem.m_position.m_y);
			movementSystem.m_pushBackEndPosition.Set(movementSystem.m_position.m_x + pushBack.m_x, movementSystem.m_position.m_y + pushBack.m_y);

			int angle = pushBack.GetAngle();
			movementSystem.i_direction = angle + (angle > 180 ? -180 : 180);

			return true;
		}

		public bool ManualPushBack(LogicVector2 vector, int time, int id, bool ignorePrevPush, bool verifyPushPosition)
		{
			if (b_ignorePush || i_pushTime >= 1 && !ignorePrevPush || m_parent == null ||
				m_parent.IsInNotPassablePosition() && m_parent.GetJump() > 0 || m_parent.GetParent().IsSiegeMachine())
			{
				return false;
			}

			i_pushTime = time;
			m_pushInitTime = time;
			m_pushBackStartPosition.Set(m_position.m_x, m_position.m_y);
			m_pushBackEndPosition.Set(m_position.m_x + vector.m_x, m_position.m_y + vector.m_y);

			if (verifyPushPosition)
			{
				int endX = m_pushBackEndPosition.m_x;
				int endY = m_pushBackEndPosition.m_y;

				if (vector.m_x != 0 || vector.m_y != 0)
				{
					LogicTileMap tileMap = m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap();

					if (!tileMap.IsPassablePathFinder(endX >> 8, endY >> 8))
					{
						LogicRandom random = new LogicRandom(endX + endY);

						int randomX = endX + random.Rand(512) - 256;
						int randomY = endY + random.Rand(512) - 256;

						LogicVector2 position = tileMap.GetNearestPassablePosition(randomX, randomY, m_moveDistance, 2048, null) ? m_moveDistance : m_position;

						endX = position.m_x;
						endY = position.m_y;
					}

					if (!tileMap.IsPassablePathFinder(endX >> 8, endY >> 8))
					{
						Debugger.Warning("PushTrap->ended on inmovable");
					}
				}

				m_pushBackEndPosition.Set(endX, endY);
				ClearPath();
			}

			b_ignorePush = verifyPushPosition;

			int angle = vector.GetAngle();
			i_direction = angle + (angle > 180 ? -180 : 180);

			return true;
		}

		public void PushTrap(LogicVector2 position, int time, int id, bool ignorePrevPush, bool verifyPushPosition)
		{
			ManualPushBack(position, time, id, ignorePrevPush, verifyPushPosition);
		}

		public void ClearPushBack()
		{
			i_pushTime = 0;
		}

		/// <param name="slot">0 to 2 for a boost, 3 to 5 for a slowdown</param>
		public void Boost(int speed, int time, int slot)
		{
			if (slot < LogicMovementSystem.SLOW_SLOTS_START)
			{
				if (speed < 1)
				{
					return;
				}

				if (m_boostSpeed[slot] < speed)
				{
					m_boostSpeed[slot] = speed;
					m_boostTime[slot] = time;
				}
				else if (m_boostSpeed[slot] == speed && m_boostTime[slot] < time)
				{
					m_boostTime[slot] = time;
				}
			}
			else
			{
				if (speed >= 0)
				{
					return;
				}

				speed = LogicMath.Max(speed, -100);

				if (m_boostSpeed[slot] > speed)
				{
					m_boostSpeed[slot] = speed;
					m_boostTime[slot] = time;
				}
				else if (m_boostSpeed[slot] == speed && m_boostTime[slot] < time)
				{
					m_boostTime[slot] = time;
				}
			}
		}

		public bool IsBoostedPositively()
		{
			return i_abilitySpeedBoost > 0 || m_boostTime[0] > 0 || m_boostTime[1] > 0 || m_boostTime[2] > 0;
		}

		public void PushCharacterOutFromCollision()
		{
			LogicTileMap tileMap = m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap();

			if (!tileMap.IsPassablePathFinder(m_position.m_x >> 8, m_position.m_y >> 8))
			{
				LogicVector2 position = new LogicVector2();

				if (tileMap.GetNearestPassablePosition(m_position.m_x, m_position.m_y, position, 2560, null))
				{
					m_position.Set(position.m_x, position.m_y);
				}
			}
		}

		public void SetForce(LogicVector2 vector, int time, int percentage)
		{
			m_force.Set(16 * vector.m_x / 1000, 16 * vector.m_y / 1000);
			i_value272 = time;
			i_value276 = LogicMath.Clamp(i_value276 + percentage, 0, 100);
		}

		public LogicGameObject GetPatrolPost()
		{
			return m_patrolPost;
		}

		public void SetPatrolPost(LogicGameObject value)
		{
			m_patrolPost = value;
		}

		public int GetWaitIdleTime()
		{
			return i_waitIdleTime;
		}

		public void SetFreezeTime(int value)
		{
			i_waitIdleTime = value;
		}

		public bool CalculatePatrolArea(LogicBuilding building, LogicLevel level, bool move, int idx)
		{
			LogicArrayList<LogicVector2> wayPoints = new LogicArrayList<LogicVector2>(8);

			if (m_patrolPost == null)
			{
				m_patrolPost = building;
			}

			int width = building.GetWidthInTiles() << 8;
			int height = building.GetHeightInTiles() << 8;

			if (building.IsCapitalObject())
			{
				// v17.360.13 LogicMovementSystem::calculatePatrolArea (0x100B910C4): the corners inside of the post, every defender begins at another one.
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
			else if (width * width + height * height > 1536 * 1536)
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

					point.Set(midX + LogicMath.Cos(angle, 1536), midY + LogicMath.Sin(angle, 1536));

					if (m_parent != null && m_parent.IsFlying())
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

			ClearPatrolPath();
			m_wayPoints = wayPoints;
			i_patrolAreaCounter = 0;

			if (!move)
			{
				return false;
			}

			int closestLength = 0x7FFFFFFF;

			for (int i = 1; i < m_wayPoints.Size(); i++)
			{
				int distanceX = m_wayPoints[i].m_x - (m_position.m_x >> 16);
				int distanceY = m_wayPoints[i].m_y - (m_position.m_y >> 16);
				int length = distanceX * distanceX + distanceY * distanceY;

				if (length < closestLength)
				{
					i_patrolAreaCounter = i;
					closestLength = length;
				}
			}

			LogicVector2 closestPoint = m_wayPoints[i_patrolAreaCounter];

			if (m_parent != null && m_parent.IsFlying())
			{
				MoveStraightTo(closestPoint.m_x, closestPoint.m_y);
				return true;
			}

			return MoveTo(closestPoint.m_x, closestPoint.m_y, m_pathFinder != null ? m_pathFinder.GetTileMap() : m_parent.GetParent().GetTileMap(), true);
		}
	}
}