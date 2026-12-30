using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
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

		private bool m_underground;
		private bool m_flying;
		private bool m_value410;
		private bool m_moving;
		private bool m_notPassablePos;
		private bool m_patrolEnabled;
		private bool m_alerted;
		private bool m_hasAlerted;
		private bool m_value416;
		private bool m_value417;
		private bool m_avoidNoise;
		private bool m_value419;
		private bool m_value420;

		private LogicRandom m_random;
		private LogicGameObject m_baseBuilding;
		private LogicArrayList<LogicGameObject> m_nearestBuildings;
		private LogicData m_preferredMovementTarget;
		private LogicGameObject m_value376; // the closest object of the preferred movement target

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

			m_movementSystem.Init(speed, this, null);
			m_flying = flying;
			m_underground = underground;
			m_avoidNoise = avoidNoise;
		}

		public LogicData GetPreferredMovementTarget()
		{
			return m_preferredMovementTarget;
		}

		public void SetPreferredMovementTarget(LogicData data)
		{
			m_preferredMovementTarget = data;
		}

		public bool GetValue410()
		{
			return m_value410;
		}

		public void SetValue410(bool value)
		{
			m_value410 = value;
		}

		public bool GetValue417()
		{
			return m_value417;
		}

		public void SetSpeed(int speed)
		{
			m_movementSystem.SetSpeed(speed);
		}

		public void SetAbilitySpeedBoost(int speed)
		{
			m_movementSystem.SetAbilitySpeedBoost(speed);
		}

		public void SetAvoidNoise(bool value)
		{
			m_avoidNoise = value;
		}

		public void SetUnderground(bool value)
		{
			m_underground = value;
		}

		public override void RemoveGameObjectReferences(LogicGameObject gameObject)
		{
			base.RemoveGameObjectReferences(gameObject);

			if (m_baseBuilding == gameObject)
			{
				m_baseBuilding = null;
			}

			if (m_value376 == gameObject)
			{
				m_value376 = null;
			}

			m_movementSystem.RemoveGameObjectReferences(gameObject);
		}

		public LogicGameObject GetBaseBuilding()
		{
			return m_baseBuilding;
		}

		public void SetBaseBuilding(LogicGameObject gameObject)
		{
			m_baseBuilding = gameObject;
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

			if (!m_flying && !m_underground && !m_value410 && movementComponent != null && movementComponent.m_notPassablePos &&
				(!target.IsHero() || !m_parent.GetCombatComponent().GetAttackerItemData().GetPreferHeroes()))
			{
				return 0x7FFFFFFF;
			}

			MoveTo(target, true);

			if (m_jumpTime >= 1 && !m_value410 && movementComponent == null &&
				!m_parent.GetTileMap().IsPassablePathFinder(m_targetStartX >> 8, m_targetStartY >> 8))
			{
				return 0x7FFFFFFF;
			}

			if (LogicDataTables.GetGlobals().PruneAttackPositionEvaluationPaths() && !m_value410)
			{
				LogicArrayList<LogicVector2> path = m_movementSystem.GetPath();
				LogicTileMap tileMap = m_parent.GetTileMap();

				int attackDistance = GetAttackDist(null);

				for (int i = path.Size() - 1; i >= 1; i--)
				{
					LogicVector2 point = path[i];

					if (tileMap.IsPassablePathFinder(point.m_x >> 8, point.m_y >> 8))
					{
						LogicGamePlayUtil.GetClosestPointInObject(point.m_x, point.m_y, target, m_attackPosition);

						if (m_attackPosition.GetDistanceSquared(point) <= attackDistance * attackDistance)
						{
							m_movementSystem.SkipPathPoints(i);
							break;
						}
					}
				}
			}

			int pathLength = m_movementSystem.GetPathLength() - m_movementSystem.GetValue160();

			if (m_movementSystem.GetValue80())
			{
				pathLength += 358400;
			}

			m_wallCount = m_movementSystem.GetWallCountInPath();

			if (m_parent.GetHitpointComponent().GetTeam() == 1 && m_wallCount >= 1 && m_jumpTime < 1)
			{
				return 0x7FFFFFFF;
			}

			return HasPermanentJumping() ? pathLength : pathLength + 3584 * m_wallCount;
		}

		public bool StartsMove()
		{
			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter)m_parent).GetCharacterData().IsUnderground() &&
				m_parent.GetHitpointComponent().GetTeam() == 0)
			{
				m_parent.GetCombatComponent().SetUntargettable(3600000);
				return true;
			}

			return false;
		}

		public void EnableJump(int ms)
		{
			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter)m_parent).GetCharacterData().IsUnderground() &&
				m_parent.GetHitpointComponent().GetTeam() == 0)
			{
				return;
			}

			if (!m_flying && !m_parent.IsSiegeMachine())
			{
				if (m_jumpTime <= 0)
				{
					m_parent.GetCombatComponent().ForceNewTarget(LogicDataTables.GetGlobals().GetForceNewTargetJumpMaxNoise(), false);
				}

				m_jumpTime = ms;
			}
		}

		public bool IsFlying()
		{
			return m_flying;
		}

		public void SetFlying(bool value)
		{
			m_flying = value;
		}

		public bool IsInNotPassablePosition()
		{
			return m_notPassablePos;
		}

		public bool GetPatrolEnabled()
		{
			return m_patrolEnabled;
		}

		public bool IsUnderground()
		{
			return m_underground;
		}

		public int GetJump()
		{
			return m_jumpTime;
		}

		public bool HasPermanentJumping()
		{
			return m_jumpTime > (LogicDataTables.GetGlobals().UseWallWeightsForJumpSpell() ? 10000 : 0);
		}

		public bool CanJump()
		{
			return !m_parent.IsSiegeMachine();
		}

		public bool IsMoving()
		{
			return !m_movementSystem.NotMoving();
		}

		public void Stop()
		{
			m_movementSystem.ClearPath();
			m_value419 = false;
			m_moving = false;
		}

		public LogicMovementSystem GetMovementSystem()
		{
			return m_movementSystem;
		}

		public void GetAlertTarget(LogicVector2 position)
		{
			if (m_alerted)
			{
				position.Set(m_alertPositionX, m_alertPositionY);
			}
		}

		public bool IsCurrentPathReusable()
		{
			LogicArrayList<LogicVector2> path = m_movementSystem.GetPath();

			if (path.Size() == 0 || m_movementSystem.GetValue80() || m_movementSystem.GetValue136() < 1 || m_movementSystem.GetValue280() || m_value420)
			{
				return false;
			}

			for (int i = 0; i < path.Size(); i++)
			{
				if (!m_parent.GetTileMap().IsPassablePathFinder(path[i].m_x >> 8, path[i].m_y >> 8))
				{
					return false;
				}
			}

			return true;
		}

		public void DoPoisonAvoidance()
		{
			LogicHitpointComponent hitpointComponent = m_parent.GetHitpointComponent();

			if (!m_movementSystem.NotMoving() || hitpointComponent == null || hitpointComponent.GetPoisonTimeRemaining() < 1)
			{
				return;
			}

			InitRandom();

			LogicTileMap tileMap = m_parent.GetTileMap();
			LogicArrayList<LogicGameObject> spells = m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.SPELL);

			for (int i = 0; i < 25; i++)
			{
				int distance = m_random.Rand(i << 8);
				int angle = m_random.Rand(360);
				int x = m_parent.GetMidX() + ((LogicMath.Sin(angle) * distance) >> 10);
				int y = m_parent.GetMidY() + ((LogicMath.Cos(angle) * distance) >> 10);

				if (tileMap.IsPassablePathFinder(x >> 8, y >> 8))
				{
					bool noPoison = true;

					for (int j = 0; j < spells.Size(); j++)
					{
						LogicSpell spell = (LogicSpell)spells[j];

						int radius = spell.GetSpellData().GetRadius(spell.GetUpgradeLevel());
						int distanceX = x - spell.GetMidX();
						int distanceY = y - spell.GetMidY();

						if (distanceX * distanceX + distanceY * distanceY < (uint)(radius * radius))
						{
							noPoison &= spell.GetSpellData().GetPoisonDamage(0) < 1;
						}
					}

					if (noPoison)
					{
						MoveTo(x, y, false);
						return;
					}
				}
			}
		}

		public override void Tick()
		{
			LogicCombatComponent combatComponent = m_parent.GetCombatComponent();

			if (m_value419)
			{
				if (!m_movementSystem.NotMoving())
				{
					return;
				}

				m_value419 = false;
				combatComponent.SetTargetOverride(null, 200);
			}

			if (m_preferredMovementTarget != null)
			{
				bool siegeMachine = m_parent.IsSiegeMachine();

				if (m_value376 != null)
				{
					bool targetDestroyed = !siegeMachine && !m_value376.IsAlive();

					if (!m_movementSystem.NotMoving() && !targetDestroyed)
					{
						m_value416 = true;
					}
					else if (m_value416 || targetDestroyed)
					{
						if (combatComponent.IsInRange(m_value376, 100) || targetDestroyed)
						{
							if (siegeMachine && LogicDataTables.GetGlobals().SiegeMachineSelfDestructOnReachingTarget())
							{
								LogicHitpointComponent hitpointComponent = m_parent.GetHitpointComponent();

								if (hitpointComponent != null && hitpointComponent.GetHitpoints() >= 1)
								{
									hitpointComponent.SetHitpoints(0);
									hitpointComponent.ProcessDeath();
								}
							}
							else
							{
								m_value417 = false;
								m_preferredMovementTarget = null;
								m_value376 = null;
								NewTargetFound();
							}
						}

						m_value416 = false;
					}
					else if (combatComponent.AttacksTowardsTarget())
					{
						NewTargetFound();
					}
				}
				else
				{
					m_moving = false;
					m_value417 = false;
					m_movementSystem.ClearPath();

					LogicBuildingFilter filter = new LogicBuildingFilter();

					if (m_preferredMovementTarget.GetDataType() == LogicDataType.BUILDING_CLASS)
					{
						filter.AddBuildingClass(m_preferredMovementTarget);
					}
					else
					{
						filter.AddObjectData(m_preferredMovementTarget);
					}

					filter.PassEnemyOnly(m_parent);
					filter.SetAliveOnly(false);

					LogicGameObject closestGameObject = m_parent.GetGameObjectManager().GetClosestGameObject(m_parent.GetX(), m_parent.GetY(), filter);

					if (closestGameObject != null && (siegeMachine || closestGameObject.IsAlive()))
					{
						m_value376 = closestGameObject;
						m_value416 = true;
						m_value417 = true;
					}
					else
					{
						m_preferredMovementTarget = null;
					}

					NewTargetFound();
					filter.Destruct();
				}
			}

			if (!combatComponent.GetUnk596() && m_value376 == null && combatComponent.GetTarget(0) == null && !m_notPassablePos && !m_patrolEnabled &&
				combatComponent.GetUndergroundTime() <= 0 && combatComponent.GetValue1288() == null)
			{
				LogicHitpointComponent hitpointComponent = m_parent.GetHitpointComponent();

				if (LogicDataTables.GetGlobals().UsePoisonAvoidance() && hitpointComponent != null && m_parent.IsAlive() &&
					hitpointComponent.GetPoisonTimeRemaining() >= 1 && hitpointComponent.GetTeam() == 1 && !m_parent.IsFrozen())
				{
					DoPoisonAvoidance();
				}
				else
				{
					m_moving = false;
					m_movementSystem.ClearPath();
				}
			}

			if (m_moving && m_pathLifetime >= 1)
			{
				if (m_notPassablePos)
				{
					m_pathLifetime = LogicMath.Max(m_pathLifetime - 64, 1);
				}
				else
				{
					m_pathLifetime = LogicMath.Max(m_pathLifetime - 64, 0);

					if (m_pathLifetime == 0)
					{
						NewTargetFound();
					}
				}
			}

			if (!m_patrolEnabled || m_baseBuilding == null)
			{
				return;
			}

			LogicArrayList<LogicVector2> patrolPath = null;

			if (m_baseBuilding.GetGameObjectType() == LogicGameObjectType.HERO_FLAG)
			{
				patrolPath = ((LogicHeroFlag)m_baseBuilding).GetPatrolPath();
			}
			else if (m_baseBuilding.GetBunkerComponent() != null)
			{
				patrolPath = m_baseBuilding.GetBunkerComponent().GetPatrolPath();
			}
			else if (m_baseBuilding.GetHeroBaseComponent() != null)
			{
				patrolPath = m_baseBuilding.GetHeroBaseComponent().GetPatrolPath();
			}
			else
			{
				return;
			}

			if (!m_notPassablePos && m_movementSystem.GetDistSqToEnd() < 0x10000)
			{
				m_movementSystem.ClearPath();

				if (m_alerted)
				{
					m_movementSystem.SetDirection(LogicMath.GetAngle(m_alertPositionX - m_parent.GetMidX(), m_alertPositionY - m_parent.GetMidY()));
					m_hasAlerted = false;
				}

				m_patrolPathTime += 64;
			}

			if (m_patrolPathTime < 2001)
			{
				return;
			}

			m_patrolPathTime = 0;

			if (!m_parent.IsHero())
			{
				m_patrolPathTime = LogicMath.Clamp(30 * m_movementSystem.GetSpeed(), 100, 900) + (byte)combatComponent.Noise(m_parent.GetX()) - 100;
			}

			int patrolPointCount = patrolPath.Size();

			if (patrolPointCount == 0)
			{
				return;
			}

			int pointIdx;

			if (m_alerted)
			{
				pointIdx = GetClosestPatrolPoint(m_alertPositionX, m_alertPositionY, patrolPath);
			}
			else if (m_parent.IsHero())
			{
				pointIdx = GetClosestPatrolPoint(m_parent.GetX(), m_parent.GetY(), patrolPath) + 1;
			}
			else
			{
				if (m_random == null)
				{
					m_random = new LogicRandom();
					m_random.SetIteratedRandomSeed(m_parent.GetGlobalID());
				}

				pointIdx = m_random.Rand(patrolPointCount);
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

				if (point != m_patrolPoint && patrolPath[point].GetDistanceSquared(m_parent.GetPosition()) > 0x10000)
				{
					m_patrolPoint = point;
					MoveToPoint(patrolPath[point]);

					return;
				}
			}
		}

		public override void SubTick()
		{
			LogicCombatComponent combatComponent = m_parent.GetCombatComponent();
			LogicVector2 position = m_movementSystem.GetPosition();

			if (combatComponent != null && combatComponent.GetAttackFinished() && m_moving && !combatComponent.GetAttackerItemData().CanAttackWhileMoving())
			{
				if (m_flying || m_parent.GetTileMap().IsPassablePathFinder(position.m_x >> 8, position.m_y >> 8))
				{
					LogicGameObject target = m_value376 ?? combatComponent.GetTarget(0);

					if (target != null)
					{
						m_movementSystem.SetDirection(LogicMath.GetAngle(target.GetMidX() - position.m_x, target.GetMidY() - position.m_y));
					}

					m_movementSystem.ClearPath();

					if (target != null && target.GetMovementComponent() != null)
					{
						m_pathLifetime = 100;
					}
					else
					{
						m_moving = false;
					}
				}
			}

			if (!m_parent.IsAlive())
			{
				return;
			}

			m_movementSystem.SubTick();

			if (m_jumpTime < 1)
			{
				return;
			}

			m_jumpTime = LogicMath.Max(m_jumpTime - 16, 0);
			m_notPassablePos = !m_value410 && !m_parent.GetTileMap().IsPassablePathFinder(position.m_x >> 8, position.m_y >> 8);

			if (m_jumpTime != 0)
			{
				return;
			}

			if (m_notPassablePos)
			{
				m_jumpTime = 1;
				return;
			}

			if (LogicDataTables.GetGlobals().RetargetWhenExitingJumpSpell())
			{
				m_parent.GetCombatComponent().ForceNewTarget(LogicDataTables.GetGlobals().GetForceNewTargetJumpMaxNoise(), false);
			}
		}

		public void NewTargetFound()
		{
			LogicCombatComponent combatComponent = m_parent.GetCombatComponent();
			LogicGameObject target = m_value376 ?? combatComponent.GetTarget(0);

			if (target == null || !LogicDataTables.GetGlobals().RepathDuringFly() && m_movementSystem.IsPushed() && m_movementSystem.IgnorePush())
			{
				return;
			}

			if (m_value376 == null && combatComponent.IsInRange(target, 100))
			{
				m_moving = true;

				if (m_patrolEnabled)
				{
					m_parent.GetListener().SpottedEnemy();
				}

				m_patrolEnabled = false;
				m_alerted = false;
				m_targetStartX = m_movementSystem.GetPosition().m_x;
				m_targetStartY = m_movementSystem.GetPosition().m_y;
				m_movementSystem.MoveStraightTo(m_targetStartX, m_targetStartY);
				m_movementSystem.SetDirection(LogicMath.GetAngle(target.GetMidX() - m_targetStartX, target.GetMidY() - m_targetStartY));
				m_pathLifetime = target.GetMovementComponent() != null ? 1 : 0;

				return;
			}

			if (m_movementSystem.GetValue136() >= 1)
			{
				MoveTo(target, false);

				if (LogicDataTables.GetGlobals().PruneMovementPaths())
				{
					LogicArrayList<LogicVector2> path = m_movementSystem.GetPath();
					LogicTileMap tileMap = m_parent.GetTileMap();

					int attackDistance = GetAttackDist(null);

					for (int i = path.Size() - 1; i >= 1; i--)
					{
						LogicVector2 point = path[i];

						if (tileMap.IsPassablePathFinder(point.m_x >> 8, point.m_y >> 8))
						{
							LogicGamePlayUtil.GetClosestPointInObject(point.m_x, point.m_y, target, m_attackPosition);

							if (m_attackPosition.GetDistanceSquared(point) <= attackDistance * attackDistance)
							{
								m_movementSystem.SkipPathPoints(i);
								break;
							}
						}
					}
				}

				LogicGameObject obstacle = m_movementSystem.GetBlockingObstacle();

				if (obstacle != null && !HasPermanentJumping())
				{
					bool jumpsOverObstacle = obstacle.IsWall() && !m_parent.IsSiegeMachine() && !m_value417 && obstacle.GetSpellTimer() > 0;

					if (combatComponent != null && !jumpsOverObstacle)
					{
						combatComponent.ObstacleToDestroy(obstacle);
						m_pathLifetime = 0;
					}
				}
			}
		}

		public void NoTargetFound()
		{
			LogicHitpointComponent hitpointComponent = m_parent.GetHitpointComponent();

			if (hitpointComponent != null && hitpointComponent.GetTeam() == 0)
			{
				return;
			}

			LogicGameObject patrolPost = m_movementSystem.GetPatrolPost();

			if (patrolPost != null)
			{
				if (patrolPost.GetDefenceUnitProduction() != null ||
					m_parent.GetLevel().GetCalendar().GetSpawnUnitFromBuildingConf((LogicBuilding)patrolPost) != null)
				{
					if (m_parent.IsCapitalObject() && !patrolPost.IsAlive())
					{
						m_movementSystem.ClearPatrolPath();
						m_movementSystem.SetPatrolPost(null);
						m_parent.GetCombatComponent().SetSearchRadius(0);
						return;
					}

					m_movementSystem.MoveComplete(m_parent.GetLevel());
					m_patrolEnabled = true;
				}
			}

			if (!LogicDataTables.GetGlobals().AllianceTroopsPatrol() && !m_parent.IsHero())
			{
				return;
			}

			bool prevPatrolEnabled = m_patrolEnabled;
			m_patrolEnabled = true;

			LogicHeroBaseComponent heroBaseComponent = m_baseBuilding?.GetHeroBaseComponent();

			if (heroBaseComponent == null)
			{
				return;
			}

			LogicHeroData heroData = heroBaseComponent.GetHeroData();
			LogicArrayList<LogicGameObject> characters = m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
			LogicGameObject closestCharacter = null;

			int alertRadius = heroData.GetAlertRadius() >> 9;
			uint minDistance = 0xFFFFFFFF;

			if (alertRadius >= 1 && characters.Size() > 0)
			{
				bool trackAirTargets = heroData.GetAttackerItemData(((LogicCharacter)m_parent).GetUpgradeLevel()).GetTrackAirTargets(false);

				for (int i = 0; i < characters.Size(); i++)
				{
					LogicGameObject character = characters[i];
					LogicHitpointComponent characterHitpointComponent = character.GetHitpointComponent();

					if (characterHitpointComponent != null && characterHitpointComponent.GetTeam() == 1 || !trackAirTargets && character.IsFlying() || !character.IsAlive())
					{
						continue;
					}

					int distanceX = (character.GetMidX() - m_baseBuilding.GetMidX()) >> 9;
					int distanceY = (character.GetMidY() - m_baseBuilding.GetMidY()) >> 9;
					int distanceSquared = distanceX * distanceX + distanceY * distanceY;

					if (distanceSquared < alertRadius * alertRadius && minDistance > distanceSquared)
					{
						minDistance = (uint)distanceSquared;
						closestCharacter = character;
					}
				}
			}

			bool prevAlerted = m_alerted;
			m_alerted = closestCharacter != null;

			if (closestCharacter != null)
			{
				if (prevPatrolEnabled && !prevAlerted)
				{
					m_hasAlerted = true;
				}

				m_alertPositionX = closestCharacter.GetMidX();
				m_alertPositionY = closestCharacter.GetMidY();
			}

			if (!prevPatrolEnabled)
			{
				m_movementSystem.ClearPath();
			}
		}

		public void MoveTo(LogicGameObject gameObject, bool value420)
		{
			if (m_parent.GetSpecialAbilityComponent() != null && m_parent.GetSpecialAbilityComponent().HasOverrideActive(52))
			{
				return;
			}

			StartsMove();
			m_value420 = value420;
			m_moving = true;

			if (m_patrolEnabled)
			{
				m_parent.GetListener().SpottedEnemy();
			}

			m_patrolEnabled = false;
			m_alerted = false;

			if (!FindGoodAttackPosAround(gameObject, GetAttackDist(gameObject), false))
			{
				m_pathLifetime = 1000;
				m_movementSystem.ClearPath();
				m_movementSystem.SetValue80(true);

				return;
			}

			if (m_flying || m_underground || m_value410)
			{
				m_movementSystem.MoveStraightTo(m_targetStartX, m_targetStartY);
			}
			else if (m_value417)
			{
				m_movementSystem.MoveToFirstBuildingOnLine(m_targetStartX, m_targetStartY, m_parent.GetTileMap(), GetAttackDist(null));
			}
			else
			{
				m_movementSystem.MoveTo(m_targetStartX, m_targetStartY, m_parent.GetTileMap(), true);
			}

			m_pathLifetime = gameObject.GetMovementComponent() != null
				? LogicMath.Max(250 * (m_movementSystem.GetPathLength() - m_movementSystem.GetValue160()) / 512, 1)
				: 0;
		}

		public void MoveTo(int x, int y, bool value419)
		{
			if (m_parent.GetSpecialAbilityComponent() != null && m_parent.GetSpecialAbilityComponent().HasOverrideActive(52))
			{
				return;
			}

			StartsMove();
			m_moving = true;

			if (m_patrolEnabled)
			{
				m_parent.GetListener().SpottedEnemy();
			}

			m_patrolEnabled = false;
			m_alerted = false;
			m_value419 = value419;

			if (m_flying || m_underground || m_value410)
			{
				m_movementSystem.MoveStraightTo(x, y);
			}
			else if (m_value417)
			{
				m_movementSystem.MoveToFirstBuildingOnLine(x, y, m_parent.GetTileMap(), GetAttackDist(null));
			}
			else
			{
				LogicTileMap tileMap = m_parent.GetTileMap();

				if (tileMap.IsPassablePathFinder(x >> 8, y >> 8))
				{
					m_movementSystem.MoveTo(x, y, tileMap, true);
				}
				else
				{
					LogicVector2 nearestPosition = new LogicVector2();

					if (tileMap.GetNearestPassablePosition(x, y, nearestPosition, 512, null) || tileMap.GetNearestPassablePosition(x, y, nearestPosition, 1536, null))
					{
						m_movementSystem.MoveTo(nearestPosition.m_x, nearestPosition.m_y, tileMap, true);
					}
					else
					{
						m_movementSystem.ClearPath();
					}
				}
			}

			m_pathLifetime = 0;
		}

		public bool FindGoodAttackPosAround(LogicGameObject gameObject, int attackDistance, bool firstOnly)
		{
			LogicCombatComponent combatComponent = m_parent.GetCombatComponent();

			if (m_value376 == null && combatComponent.IsInRange(gameObject, 100))
			{
				m_targetStartX = m_parent.GetMidX();
				m_targetStartY = m_parent.GetMidY();

				return true;
			}

			int midX = gameObject.GetMidX();
			int midY = gameObject.GetMidY();

			if (m_flying)
			{
				LogicGameObject master = combatComponent.GetMaster();

				if (m_avoidNoise || gameObject.GetMovementComponent() != null)
				{
					m_attackPosition.Set(m_parent.GetMidX() - midX, m_parent.GetMidY() - midY);
					m_attackPosition.Normalize(attackDistance);
				}
				else if (master != null)
				{
					m_attackPosition.Set(master.GetMidX() - midX, master.GetMidY() - midY);
					m_attackPosition.Normalize(attackDistance);
				}
				else
				{
					int maxRadius = LogicDataTables.GetGlobals().GetMaxAttackPositionCircleRadius();
					int radius = maxRadius <= 0 ? attackDistance : LogicMath.Min(maxRadius, attackDistance);
					int angle = combatComponent.Noise(29) % 360;

					m_attackPosition.Set(LogicMath.Sin(angle, radius), LogicMath.Cos(angle, radius));
				}

				m_targetStartX = m_attackPosition.m_x + midX;
				m_targetStartY = m_attackPosition.m_y + midY;

				int levelWidth = gameObject.GetLevel().GetWidth();
				int levelHeight = gameObject.GetLevel().GetHeight();

				if (m_parent.GetMidX() >= 0 && m_parent.GetMidX() < levelWidth && m_parent.GetMidY() >= 0 && m_parent.GetMidY() < levelHeight)
				{
					if (m_targetStartX < 0)
					{
						m_targetStartX = 64;
					}
					else if (m_targetStartX >= levelWidth)
					{
						m_targetStartX = levelWidth - 64;
					}

					if (m_targetStartY < 0)
					{
						m_targetStartY = 64;
					}
					else if (m_targetStartY >= levelHeight)
					{
						m_targetStartY = levelHeight - 64;
					}
				}

				return true;
			}

			if (m_value376 == gameObject)
			{
				m_targetStartX = midX;
				m_targetStartY = midY;

				return true;
			}

			m_attackPositionRandom = 7;

			if (gameObject.IsWall() || m_avoidNoise || combatComponent.GetTotalTargets() == 0 && !LogicDataTables.GetGlobals().UseAttackPosRandomOn1stTarget() ||
				combatComponent.GetMaster() != null)
			{
				m_attackPositionRandom = 0;
			}

			m_closerDistance = 0x7FFFFFFFFFFFFFFF;
			m_targetStartX = -1;
			m_targetStartY = -1;

			int width = (gameObject.GetWidthInTiles() - gameObject.PassableSubtilesAtEdge()) << 8;
			int height = (gameObject.GetHeightInTiles() - gameObject.PassableSubtilesAtEdge()) << 8;

			if (ProcessAttackPositions(attackDistance, width, height, gameObject, firstOnly))
			{
				m_targetStartX = -1;
				m_targetStartY = -1;

				if (!m_parent.GetLevel().GetAllowDirectHeroControls())
				{
					int x = m_parent.GetMidX();
					int y = m_parent.GetMidY();
					int edgeX = x <= midX - width ? midX - width : LogicMath.Min(x, midY + width); // the client takes the y of the target here
					int edgeY = y <= midY - height ? midY - height : LogicMath.Min(y, midY + height);

					LogicVector2 position = new LogicVector2(x - edgeX, y - edgeY);

					if (position.GetLengthSquared() > attackDistance * attackDistance)
					{
						position.Normalize(attackDistance);
					}

					if (gameObject.GetTileMap().FindFirstPassableOnLine(position.m_x + edgeX, position.m_y + edgeY, edgeX, edgeY, attackDistance, position))
					{
						m_targetStartX = position.m_x;
						m_targetStartY = position.m_y;
					}
				}
			}

			return m_targetStartX != -1;
		}

		/// <returns>True if no position around the object can be used.</returns>
		public bool ProcessAttackPositions(int attackDistance, int width, int height, LogicGameObject gameObject, bool firstOnly)
		{
			LogicTileMap tileMap = m_parent.GetTileMap();
			LogicVector2 position = m_parent.GetCombatComponent().GetCustomTargetSelectionPosition() ?? m_movementSystem.GetPosition();

			tileMap.UpdateRoomIndices();

			LogicAttackPositionCalculator calculator = new LogicAttackPositionCalculator(this, gameObject, attackDistance, position, width, height, tileMap, firstOnly);

			calculator.ProcessSides();
			calculator.ProcessCorners();
			calculator.ProcessBlockedSegments();

			return calculator.GetValue69();
		}

		/// <returns>0 if the position is open, 1 if it cannot be used and 2 if it has a path finder cost.</returns>
		public int CheckIfCloser(LogicGameObject gameObject, int radius, LogicVector2 position, int midX, int midY, int offsetX, int offsetY, LogicTileMap tileMap,
								 bool corner, LogicAttackPositionCalculator calculator)
		{
			LogicLevel level = gameObject.GetLevel();
			LogicCombatComponent combatComponent = m_parent.GetCombatComponent();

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
			bool ground = !m_flying && !m_underground && !m_value410;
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
					if (!tileMap.FindFirstPassableOnLine(x, y, midX, midY, 512, m_attackPosition))
					{
						return 1;
					}

					x = m_attackPosition.m_x;
					y = m_attackPosition.m_y;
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

				if (m_parent.GetLevel().GetAllowDirectHeroControls())
				{
					int areaType = HasPermanentJumping() ? 1 : 0;

					if (m_parent.GetLevel().GetAreaIndex(areaType, x >> 9, y >> 9) !=
						m_parent.GetLevel().GetAreaIndex(areaType, m_parent.GetMidX() >> 9, m_parent.GetMidY() >> 9))
					{
						return 1;
					}
				}

				if (minRangeForAvoidingWalls <= 0)
				{
					LogicTile parentTile = tileMap.GetTile(m_parent.GetTileX(), m_parent.GetTileY());
					LogicTile tile = tileMap.GetTile(x >> 9, y >> 9);

					if (parentTile != null && tile != null && parentTile.GetRoomIdx() != tile.GetRoomIdx())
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
						penalty += 15 * LogicMath.Clamp(4 - GetBuildingCntInside(x, y, combatComponent.GetAttackRange(0, false), tileMap), 0, 3);
					}
					else if (corner || GetBuildingCntInside(x, y, combatComponent.GetAttackRange(0, false), tileMap) <= 1)
					{
						penalty += 20;
					}
				}

				LogicGameObject master = combatComponent.GetMaster();

				if (master != null)
				{
					int masterRadius = LogicMath.Max(combatComponent.GetValue840(), 512);
					int masterDistanceX = x - master.GetMidX();
					int masterDistanceY = y - master.GetMidY();
					uint masterRadiusSquared = (uint)(masterRadius * masterRadius);
					uint masterDistanceSquared = (uint)(masterDistanceX * masterDistanceX + masterDistanceY * masterDistanceY);

					if (masterRadiusSquared < masterDistanceSquared)
					{
						penalty += masterDistanceSquared / (masterRadiusSquared / 20);
					}
				}
			}

			int distanceX = position.m_x - x;
			int distanceY = position.m_y - y;

			if (m_attackPositionRandom >= 1)
			{
				int seed = gameObject.GetMovementComponent() != null ? midX + midY - (x + y) : y + 25600 * x;

				distanceX = LogicMath.Abs(distanceX);
				distanceY = LogicMath.Abs(distanceY);

				int randomX = (m_attackPositionRandom & combatComponent.Noise(seed + 1)) << 8;
				int randomY = (m_attackPositionRandom & combatComponent.Noise(seed)) << 8;

				if (LogicDataTables.GetGlobals().TighterAttackPosition())
				{
					if (randomX > distanceX)
					{
						randomX = randomX * distanceX / (m_attackPositionRandom << 8);
					}

					if (randomY > distanceY)
					{
						randomY = randomY * distanceY / (m_attackPositionRandom << 8);
					}
				}

				distanceX += randomX;
				distanceY += randomY;
			}

			long distance = (uint)(distanceY * distanceY) + (long)distanceX * distanceX;

			int blockedPenalty = LogicDataTables.GetGlobals().GetBlockedAttackPositionPenalty();

			if (ground && minRangeForAvoidingWalls >= 1 && blockedPenalty >= 1 && !HasPermanentJumping())
			{
				LogicTile parentTile = tileMap.GetTile(m_parent.GetTileX(), m_parent.GetTileY());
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
						if (distance >= m_closerDistance)
						{
							return result;
						}

						int positionDistanceX = position.m_x - midX;
						int positionDistanceY = position.m_y - midY;

						if (m_parent.IsHero() && m_avoidNoise && LogicDataTables.GetGlobals().UseHeatMapInAttackPositionSelection())
						{
							wallPenalty = LogicMath.Max(calculator.GetAttackPositionPenalty(x, y, maybeBlockedPenalty), 0);
						}
						else if ((positionDistanceX * positionDistanceX + positionDistanceY * positionDistanceY < 9 * radius * radius || m_parent.IsHero()) &&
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

			if (distance < m_closerDistance)
			{
				m_closerDistance = distance;
				m_targetStartX = x;
				m_targetStartY = y;
			}

			return result;
		}

		public int GetBuildingCntInside(int x, int y, int radius, LogicTileMap tileMap)
		{
			if (m_nearestBuildings == null)
			{
				m_nearestBuildings = new LogicArrayList<LogicGameObject>(10);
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
								int idx = m_nearestBuildings.IndexOf(gameObject);

								if (idx == -1 && gameObject.PassableSubtilesAtEdge() <= 1)
								{
									m_nearestBuildings.Add(gameObject);
								}
							}
						}
					}

					++startY;
				}

				++startX;
			}

			int count = m_nearestBuildings.Size();
			m_nearestBuildings.Clear();
			return count;
		}

		public bool IsReachable(LogicGameObject gameObject)
		{
			if (m_flying || gameObject.GetMovementComponent() == null || !gameObject.IsFlying())
			{
				return true;
			}

			LogicTile tile = m_parent.GetTileMap().GetTile(gameObject.GetTileX(), gameObject.GetTileY());

			if (tile == null || !tile.IsFullyNotPassable())
			{
				return true;
			}

			LogicGameObject obstacle = tile.GetGameObject(0);

			if (obstacle.IsWall())
			{
				return true;
			}

			int margin = GetAttackDist(null) + (obstacle.PassableSubtilesAtEdge() << 8);

			return obstacle.GetX() + margin > gameObject.GetX() || obstacle.GetY() + margin > gameObject.GetY() ||
				   obstacle.GetX() - margin + (obstacle.GetWidthInTiles() << 9) < gameObject.GetX() ||
				   obstacle.GetY() - margin + (obstacle.GetHeightInTiles() << 9) < gameObject.GetY();
		}

		public int GetAttackDist(LogicGameObject gameObject)
		{
			int attackDistance = m_parent.GetCombatComponent().GetAttackRange(0, false) - 32;

			if (m_flying)
			{
				if (m_value376 != null)
				{
					attackDistance = LogicMath.Min(attackDistance, m_value376.GetWidthInTiles() << 8);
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
			StartsMove();

			if (m_flying || m_underground || m_value410)
			{
				m_movementSystem.MoveStraightTo(position.m_x, position.m_y);
			}
			else if (m_value417)
			{
				m_movementSystem.MoveToFirstBuildingOnLine(position.m_x, position.m_y, m_parent.GetTileMap(), GetAttackDist(null));
			}
			else
			{
				m_movementSystem.MoveTo(position.m_x, position.m_y, m_parent.GetTileMap(), true);
			}
		}

		private void InitRandom()
		{
			if (m_random == null)
			{
				m_random = new LogicRandom();
				m_random.SetIteratedRandomSeed(m_parent.GetGlobalID() + m_parent.GetLevel().GetLogicTime().GetTick());
			}
		}

		public void TookDamage()
		{
			if (m_patrolEnabled && m_movementSystem.GetWaitIdleTime() >= 301)
			{
				InitRandom();
				m_movementSystem.SetFreezeTime(m_random.Rand(100) + 200);
			}
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.MOVEMENT;
		}
	}
}