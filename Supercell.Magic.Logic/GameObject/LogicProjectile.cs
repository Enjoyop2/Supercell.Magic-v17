using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	public sealed class LogicProjectile : LogicGameObject
	{
		public const int MAX_BOUNCES = 4;

		private int i_minAttackRange;
		private int i_maxAttackRange;
		private int i_bounceCount;
		private int i_damage;
		private int i_damageTime;
		private int i_damageRadius;
		private int i_groupsId;
		private int i_randomHitRange;
		private int i_shockwaveAngle;
		private int i_shockwavePushStrength;
		private int i_shockwaveArcLength;
		private int i_shockwaveExpandRadius;
		private int i_myTeam;
		private int i_value416; // 0 hits air, 1 ground, 2 both.
		private int i_penetratingRadius;
		private int i_penetratingExtraRange;
		private int i_hitBuildingCount;
		private int i_preferredTargetDamageMod;
		private int i_value572;
		private int i_pushBack;
		private int i_pushBackTime;
		private int i_pushBackHousingLimit;
		private int i_frostOnHitTime;
		private int i_frostOnHitPercent;
		private int i_stunTime;
		private int i_speedMod;
		private int i_statusEffectTime;
		private int i_travelTime;
		private int i_stopToTargetTime;
		private int i_retargetTimer;
		private int i_areaShieldSpeed;
		private int i_areaShieldDelay;
		private int i_value596;
		private int i_value600;
		private int i_value624;

		private bool b_bounceProjectile;
		private bool b_targetGroups;
		private bool b_penetrating;
		private bool b_dummy;
		private bool b_targetReached;
		private bool b_value576; // Is pulling its target.
		private bool b_value577; // Will pull its target.

		private LogicGameObject m_groups;
		private LogicGameObject m_target;
		private LogicData m_preferredTarget;
		private LogicData m_value400;
		private LogicData m_secondaryTargetClass;
		private LogicEffectData m_hitEffect;
		private LogicEffectData m_hitEffect2;
		private LogicCombatItemData m_value616;
		private LogicArrayList<LogicGameObject> m_bounceTargets;
		private LogicArrayList<LogicGameObject> m_hitGameObjects;
		private readonly LogicVector2[] m_bouncePositions;

		private readonly LogicVector2 m_targetPosition;
		private readonly LogicVector2 m_unk144;
		private readonly LogicVector2 m_unk152;
		private readonly LogicVector2 m_unk160;
		private readonly LogicVector2 m_unk168;
		private readonly LogicVector2 m_unk248;
		private readonly LogicVector2 m_unk276;

		public LogicProjectile(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
		{
			i_myTeam = -1;
			i_value416 = 1;
			i_value572 = 100;
			i_value624 = -1;
			m_targetPosition = new LogicVector2();
			m_unk144 = new LogicVector2();
			m_unk152 = new LogicVector2();
			m_unk160 = new LogicVector2();
			m_unk168 = new LogicVector2();
			m_unk248 = new LogicVector2();
			m_unk276 = new LogicVector2();

			m_bouncePositions = new LogicVector2[LogicProjectile.MAX_BOUNCES];
		}

		public LogicProjectileData GetProjectileData()
		{
			return (LogicProjectileData)m_data;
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
				m_bouncePositions[i]?.Destruct();
				m_bouncePositions[i] = null;
			}

			m_targetPosition.Destruct();
			m_unk144.Destruct();
			m_unk152.Destruct();
			m_unk160.Destruct();
			m_unk168.Destruct();
			m_unk248.Destruct();
			m_unk276.Destruct();

			m_hitGameObjects = null;
			m_bounceTargets = null;
			m_target = null;
			m_groups = null;
		}

		public override void RemoveGameObjectReferences(LogicGameObject gameObject)
		{
			base.RemoveGameObjectReferences(gameObject);

			if (m_target == gameObject)
			{
				m_target = null;
			}

			if (m_groups == gameObject)
			{
				m_groups = null;

				if (b_targetGroups)
				{
					m_target = null;
					b_targetGroups = false;
				}
			}

			if (m_hitGameObjects != null)
			{
				int idx = m_hitGameObjects.IndexOf(gameObject);

				if (idx != -1)
				{
					m_hitGameObjects[idx] = null;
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
			return b_targetReached && i_damageTime == -0x80000000 && !b_value576;
		}

		public override bool IsUnbuildable()
		{
			return true;
		}

		public void SetDummyProjectile(bool dummy)
		{
			b_dummy = dummy;
		}

		public LogicEffectData GetHitEffect()
		{
			return m_hitEffect;
		}

		public void SetHitEffect(LogicEffectData hitEffect, LogicEffectData hitEffect2)
		{
			m_hitEffect = hitEffect;
			m_hitEffect2 = hitEffect2;
		}

		public void SetDamage(int damage)
		{
			i_damage = damage;
		}

		public void SetSpeedMod(int speed)
		{
			i_speedMod = speed;
		}

		public void SetStatusEffectTime(int time)
		{
			i_statusEffectTime = time;
		}

		/// <summary>The damage against heroes in percent.</summary>
		public void SetValue572(int value)
		{
			i_value572 = value;
		}

		/// <summary>The damage boost of the attacker in percent.</summary>
		public void SetValue596(int value)
		{
			i_value596 = value;
		}

		/// <summary>The boost that the mini level of a building gives the spell of its projectile.</summary>
		public void SetValue600(int value)
		{
			i_value600 = value;
		}

		/// <summary>The bunker unit that the projectile carries, and its level.</summary>
		public void SetValue616(LogicCombatItemData data, int upgLevel)
		{
			m_value616 = data;
			i_value624 = upgLevel;
		}

		public void SetBounceCount(int value)
		{
			i_bounceCount = value;

			if (value > 0 && m_bounceTargets == null)
			{
				m_bounceTargets = new LogicArrayList<LogicGameObject>(value);
			}
		}

		public void SetInitialPosition(LogicGameObject groups, int x, int y)
		{
			m_groups = groups;
			i_groupsId = groups != null ? groups.GetGlobalID() : 0;

			LogicProjectileData data = GetProjectileData();
			LogicCombatComponent combatComponent = groups != null ? groups.GetCombatComponent() : null;

			if (groups != null && m_hitGameObjects == null)
			{
				if (combatComponent != null && combatComponent.GetAttackerItemData() != null &&
					(combatComponent.IsPenetratingProjectile() || combatComponent.GetAttackerItemData().GetShockwavePushStrength() > 0) ||
					groups.GetGameObjectType() == LogicGameObjectType.TRAP && b_penetrating)
				{
					m_hitGameObjects = new LogicArrayList<LogicGameObject>(8);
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

					if ((uint)(distanceX * distanceX + distanceY * distanceY) <= (uint)(startOffset * startOffset))
					{
						closeTarget = target;
					}
				}
			}

			if (closeTarget != null)
			{
				SetInitialPosition(closeTarget.GetMidX(), closeTarget.GetMidY());
			}
			else
			{
				m_unk144.m_x = m_targetPosition.m_x - 8 * x;
				m_unk144.m_y = m_targetPosition.m_y - 8 * y;

				m_unk144.Normalize(startOffset);
				SetInitialPosition(m_unk144.m_x + x, m_unk144.m_y + y);
			}

			m_unk160.m_x = 0;
			m_unk160.m_y = 0;
			m_unk248.m_x = GetX();
			m_unk248.m_y = GetY();
			m_unk276.m_x = GetX() * 8;
			m_unk276.m_y = GetY() * 8;
			m_unk152.m_x = m_targetPosition.m_x - m_unk276.m_x;
			m_unk152.m_y = m_targetPosition.m_y - m_unk276.m_y;

			LogicBuilding building = groups != null && groups.GetGameObjectType() == LogicGameObjectType.BUILDING ? (LogicBuilding)groups : null;

			b_targetGroups = building != null && combatComponent != null && combatComponent.GetAttackerItemData().GetTargetGroups();

			if (building != null && data.GetReturningProjectile())
			{
				building.SetValue350(false);
			}

			if (data.GetPullTarget())
			{
				b_value577 = true;

				if (building != null)
				{
					building.SetValue348(true);
					building.SetValue350(false);
				}
			}
		}

		public void SetTarget(int x, int y, int randomHitRange, LogicGameObject target, bool randomHitPosition)
		{
			m_target = target;
			m_targetPosition.m_x = target.GetMidX() * 8;
			m_targetPosition.m_y = target.GetMidY() * 8;
			i_value416 = 1;

			if (target.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				i_randomHitRange = target.GetTargetedEffectOffset();

				if (target.IsFlying())
				{
					i_randomHitRange *= 2;
					i_value416 = 0;
				}

				if (randomHitPosition)
				{
					LogicVector2 pos = new LogicVector2(m_targetPosition.m_x >> 3, m_targetPosition.m_y >> 3);

					int distance = pos.GetDistance(GetPosition());

					m_unk168.m_x = m_targetPosition.m_x - 8 * GetMidX();
					m_unk168.m_y = m_targetPosition.m_y - 8 * GetMidY();

					m_unk168.Rotate(90);
					m_unk168.Normalize(64);

					int rnd = ((distance / 10) & Rand(randomHitRange)) - distance / 20;

					m_unk168.m_x = m_unk168.m_x * rnd / 64;
					m_unk168.m_y = m_unk168.m_y * rnd / 64;

					pos.Destruct();
				}
			}
			else
			{
				int range = target.IsWall() || GetProjectileData().GetSmallRandomHitPositionOnBuildings() ? 1016 : 2040;
				int randomX = (range & Rand(randomHitRange)) * (2 * (Rand(randomHitRange + 1) & 1) - 1);
				int randomY = (range & Rand(randomHitRange + 2)) * (2 * (Rand(randomHitRange + 3) & 1) - 1);

				m_unk168.m_x = 8 * x - m_targetPosition.m_x;
				m_unk168.m_y = 8 * y - m_targetPosition.m_y;

				int maxOffset = ((target.GetWidthInTiles() - target.PassableSubtilesAtEdge()) << 11) - 2048;

				if (m_unk168.GetLengthSquared() > maxOffset * maxOffset)
				{
					m_unk168.Normalize(maxOffset);
				}

				m_unk168.m_x += randomX;
				m_unk168.m_y += randomY;

				m_targetPosition.Add(m_unk168);

				i_randomHitRange = 150;
			}

			LogicCombatComponent combatComponent = m_groups != null ? m_groups.GetCombatComponent() : null;

			if (combatComponent != null && combatComponent.GetAttackerItemData().GetSplashAirAndGround() || GetProjectileData().GetHitsGroundAndAir())
			{
				i_value416 = 2;
			}
		}

		public void SetTargetPos(int x, int y, int randomHitRange, int team, bool flyingTarget)
		{
			m_targetPosition.m_x = x * 8;
			m_targetPosition.m_y = y * 8;
			i_myTeam = team;
			i_randomHitRange = randomHitRange;

			LogicProjectileData data = GetProjectileData();
			LogicCombatComponent combatComponent = m_groups != null ? m_groups.GetCombatComponent() : null;

			if (combatComponent != null && combatComponent.GetAttackerItemData().GetSplashAirAndGround())
			{
				i_randomHitRange = 500;
				i_value416 = 2;
			}
			else if (data.GetHitsGroundAndAir())
			{
				i_value416 = 2;

				if (data.GetRandomHitPositionOnCharacters())
				{
					int rnd = Rand(x + y);
					int offset = rnd > 0 ? rnd & 0xFF : -(-rnd & 0xFF);

					i_randomHitRange += flyingTarget ? -offset : offset;
				}
			}
			else
			{
				i_value416 = flyingTarget ? 0 : 1;
			}
		}

		public void SetShockwave(int startX, int startY, int x, int y, int randomHitRange, int minAttackRange, int maxAttackRange, int shockwaveAngle,
								 int shockwavePushStrength, int shockwaveArcLength, int shockwaveExpandRadius, int team, bool flyingTarget, int damage)
		{
			m_targetPosition.m_x = x * 8;
			m_targetPosition.m_y = y * 8;
			i_myTeam = team;
			i_randomHitRange = randomHitRange;
			i_value416 = flyingTarget ? 0 : 1;
			m_unk248.m_x = startX;
			m_unk248.m_y = startY;
			i_shockwaveAngle = shockwaveAngle;
			i_shockwaveArcLength = shockwaveArcLength;
			i_shockwaveExpandRadius = shockwaveExpandRadius;
			i_minAttackRange = minAttackRange;
			i_maxAttackRange = maxAttackRange;
			i_shockwavePushStrength = shockwavePushStrength;
			i_damage = damage;
		}

		public void SetPenetratingInfo(int radius, int extraRange)
		{
			b_penetrating = true;
			i_penetratingRadius = radius;
			i_penetratingExtraRange = extraRange;
		}

		public int GetMyTeam()
		{
			return i_myTeam;
		}

		public void SetMyTeam(int team)
		{
			i_myTeam = team;
		}

		public void SetDamageRadius(int radius)
		{
			i_damageRadius = radius;
		}

		/// <param name="preferredTarget">What the bounces of the projectile prefer to hit.</param>
		/// <param name="damageModTarget">What takes the changed damage.</param>
		public void SetPreferredTargetDamageMod(LogicData preferredTarget, LogicData damageModTarget, int preferredTargetDamageMod)
		{
			m_preferredTarget = preferredTarget;
			m_value400 = damageModTarget;
			i_preferredTargetDamageMod = preferredTargetDamageMod;
		}

		public void SetSecondaryTargetClass(LogicData data)
		{
			m_secondaryTargetClass = data;
		}

		public void SetPushback(int force, int time, int housingLimit)
		{
			i_pushBack = force;
			i_pushBackTime = time;
			i_pushBackHousingLimit = housingLimit;
		}

		public void SetFrostOnHit(int time, int percent)
		{
			i_frostOnHitTime = time;
			i_frostOnHitPercent = percent;
		}

		public void SetStunTime(int time)
		{
			i_stunTime = time;
		}

		public int GetTargetX()
		{
			return m_targetPosition.m_x >> 3;
		}

		public int GetTargetY()
		{
			return m_targetPosition.m_y >> 3;
		}

		public int GetDirection()
		{
			return m_unk152.GetAngle();
		}

		public void AddNewTargetPosToList(LogicVector2 pos)
		{
			b_bounceProjectile = true;

			for (int i = 0; i < LogicProjectile.MAX_BOUNCES; i++)
			{
				if (m_bouncePositions[i] == null)
				{
					m_bouncePositions[i] = pos;
					break;
				}
			}
		}

		public int GetShockwaveConeAngle()
		{
			LogicVector2 pos = new LogicVector2(GetMidX() - (m_targetPosition.m_x >> 3), GetMidY() - (m_targetPosition.m_y >> 3));

			int shockwaveLength = i_maxAttackRange - pos.GetLength();

			pos.Destruct();

			if (shockwaveLength < i_minAttackRange || shockwaveLength == 0)
			{
				return 0;
			}

			int arcLength = (i_shockwaveArcLength << 9) / 100;
			int expandRadius = (i_shockwaveExpandRadius << 9) / 100;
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
			LogicVector2 position = new LogicVector2(GetMidX() - m_unk248.m_x, GetMidY() - m_unk248.m_y);
			int maxRadius = position.GetLength();

			position.Destruct();

			if (maxRadius >= i_minAttackRange)
			{
				int minRadius = LogicMath.Max(maxRadius - 512, i_minAttackRange);
				int halfConeAngle = GetShockwaveConeAngle() >> 1;
				int boostSpeed = i_speedMod * (i_maxAttackRange - maxRadius) / i_maxAttackRange;
				int boostTime = i_statusEffectTime * (i_maxAttackRange - maxRadius) / (16 * i_maxAttackRange);

				LogicArrayList<LogicComponent> components = GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);
				LogicVector2 pushBack = new LogicVector2();

				for (int i = 0; i < components.Size(); i++)
				{
					LogicMovementComponent movementComponent = (LogicMovementComponent)components[i];
					LogicGameObject parent = movementComponent.GetParent();
					LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

					if (parent.IsHidden() || !parent.IsValidTarget272())
					{
						continue;
					}

					if (hitpointComponent != null && hitpointComponent.GetTeam() == team)
					{
						continue;
					}

					if (hitpointComponent != null && parent.IsFlying() ? targetType == 1 : targetType == 0)
					{
						continue;
					}

					LogicSpecialAbilityComponent specialAbilityComponent = parent.GetSpecialAbilityComponent();

					if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(52))
					{
						continue;
					}

					int distanceX = parent.GetMidX() - m_unk248.m_x;
					int distanceY = parent.GetMidY() - m_unk248.m_y;

					if (LogicMath.Abs(distanceX) > maxRadius || LogicMath.Abs(distanceY) > maxRadius)
					{
						continue;
					}

					int distanceSquared = distanceX * distanceX + distanceY * distanceY;

					if ((uint)distanceSquared > (uint)(maxRadius * maxRadius) || (uint)distanceSquared < (uint)(minRadius * minRadius))
					{
						continue;
					}

					if (distanceX == 0 && distanceY == 0)
					{
						distanceX = 1;
					}

					pushBack.Set(distanceX, distanceY);

					int distance = pushBack.Normalize(512);
					int angle = LogicMath.NormalizeAngle180(LogicMath.NormalizeAngle180(pushBack.GetAngle()) - LogicMath.NormalizeAngle180(i_shockwaveAngle));

					if (LogicMath.Abs(angle) >= halfConeAngle)
					{
						continue;
					}

					int pushStrength = LogicMath.Min((100 * (i_maxAttackRange - distance) + 25600) / 512, i_shockwavePushStrength);

					movementComponent.GetMovementSystem().PushBackFromShockwave(pushBack, pushStrength, 750, m_globalId);

					if (boostSpeed != 0)
					{
						movementComponent.GetMovementSystem().Boost(boostSpeed, boostTime, 4);
					}

					if (m_hitGameObjects.IndexOf(parent) == -1)
					{
						HitGameObject(parent, i_damage);
						m_hitGameObjects.Add(parent);
					}
				}

				pushBack.Destruct();
			}
		}

		public void HitGameObject(LogicGameObject gameObject, int damage)
		{
			if (gameObject == null || b_dummy || gameObject.GetHitpointComponent() == null)
			{
				return;
			}

			LogicProjectileData data = GetProjectileData();
			LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

			int totalDamage = damage;

			if (LogicCombatComponent.IsPreferredTarget(m_value400, gameObject))
			{
				totalDamage = i_preferredTargetDamageMod * damage / 100;
			}

			if (gameObject.GetData().GetDataType() == LogicDataType.HERO)
			{
				totalDamage = i_value572 * totalDamage / 100;
			}

			if (data.GetScaleDamageByDistance() && data.GetMaxTravelTime() > 0)
			{
				totalDamage -= LogicMath.Min(i_travelTime * totalDamage / data.GetMaxTravelTime(), totalDamage);
			}

			if (totalDamage >= 0 || !hitpointComponent.IsImmuneToHealing())
			{
				if (i_damageRadius > 0)
				{
					int damageFalloffMin = data.GetDamageFalloffMin(i_value596);
					int immunityMask = damage < 0 ? 60 : 0;

					if (damageFalloffMin < 0 || damageFalloffMin >= damage)
					{
						m_level.AreaDamage(i_groupsId, gameObject.GetMidX(), gameObject.GetMidY(), i_damageRadius, damage, m_value400,
												i_preferredTargetDamageMod, m_hitEffect, i_myTeam, m_unk160, i_value416, immunityMask,
												i_pushBack, i_pushBackTime, i_pushBackHousingLimit, false, i_value572, 0, m_groups,
												100, 0, 0, 0, false);
					}
					else
					{
						m_level.AreaDamageFalloff(i_groupsId, gameObject.GetMidX(), gameObject.GetMidY(), i_damageRadius, damage, damageFalloffMin, 0,
													   i_damageRadius, m_value400, i_preferredTargetDamageMod, m_hitEffect, i_myTeam,
													   m_unk160, i_value416, immunityMask, i_pushBack, i_pushBackTime, i_pushBackHousingLimit,
													   false, i_value572, 0, m_groups, 0, 0, false, 0);
					}
				}
				else
				{
					hitpointComponent.CauseDamage(totalDamage, i_groupsId, m_groups);

					LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

					if (combatComponent != null)
					{
						combatComponent.ReflectionHit(m_groups);
					}

					if (b_penetrating && i_frostOnHitTime > 0)
					{
						gameObject.Freeze(i_frostOnHitTime, 0, i_frostOnHitPercent);
					}

					if (m_groups != null && m_groups.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						LogicCharacter attacker = (LogicCharacter)m_groups;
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
								m_level.BoostCharacter(gameObject, spellData.GetSpeedBoost(spellLevel), spellData.GetSpeedBoost2(spellLevel),
															spellData.GetDamageBoostPercent(spellLevel), spellData.GetAttackSpeedBoost(spellLevel),
															attackerData.GetSpecialAbilityAttribute2(upgLevel) / 16, true, 3, -1);
							}
						}

						if (attacker.IsPet())
						{
							LogicPetData petData = (LogicPetData)attackerData;

							if (petData.GetHeroDeathAbilityType() == LogicPetData.HERO_DEATH_ABILITY_TYPE_RESURRECT_HERO && !gameObject.IsAlive() &&
								attacker.GetCombatComponentData() != null && attacker.GetCombatComponentData().GetProjectile(true, 0) == data)
							{
								LogicCharacter hero = (LogicCharacter)gameObject;

								if (!hero.GetValue395())
								{
									LogicSpellData heroDeathAbilitySpellData = petData.GetHeroDeathAbilitySpell();

									int spellLevel = LogicMath.Clamp(petData.GetHeroDeathAbilityLevel(upgLevel) - 1, 0,
																	 heroDeathAbilitySpellData.GetUpgradeLevelCount() - 1);

									hitpointComponent.AddHitpoints(1);
									hitpointComponent.SetImmortality(heroDeathAbilitySpellData.GetImmortalTime(spellLevel));
									hitpointComponent.CauseDamage(100000, attacker.GetGlobalID(), this);

									LogicSpell.ApplyActiveSpells(hero);
								}

								attacker.SetShouldDestruct();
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
			i_damageTime -= 16;

			if (i_damageTime > 0)
			{
				return;
			}

			i_damageTime = -0x80000000;

			LogicProjectileData data = GetProjectileData();

			int damage = i_damage * percentage / 100;
			bool alreadyHit = data.GetTrackTarget() && b_penetrating && m_target != null && m_hitGameObjects != null &&
							  m_hitGameObjects.IndexOf(m_target) != -1;

			if (m_target != null)
			{
				if (m_target.GetHitpointComponent() != null && !alreadyHit)
				{
					HitGameObject(m_target, damage);
				}
			}

			if (m_target == null && !b_penetrating && i_damageRadius > 0 && i_shockwavePushStrength == 0)
			{
				int immunityMask = damage < 0 ? 60 : 0;
				int damageFalloffMin = data.GetDamageFalloffMin(i_value596);
				int x = m_targetPosition.m_x >> 3;
				int y = m_targetPosition.m_y >> 3;

				if (damageFalloffMin < 0 || damage <= damageFalloffMin)
				{
					m_level.AreaDamage(i_groupsId, x, y, i_damageRadius, damage, m_value400, i_preferredTargetDamageMod, m_hitEffect,
											i_myTeam, m_unk160, i_value416, immunityMask, i_pushBack, i_pushBackTime,
											i_pushBackHousingLimit, false, i_value572, 0, m_groups, 100, 0, 0, 0, false);
				}
				else
				{
					m_level.AreaDamageFalloff(i_groupsId, x, y, i_damageRadius, damage, damageFalloffMin, 0, i_damageRadius, m_value400,
												   i_preferredTargetDamageMod, m_hitEffect, i_myTeam, m_unk160, i_value416, immunityMask,
												   i_pushBack, i_pushBackTime, i_pushBackHousingLimit, false, i_value572, 0,
												   m_groups, 0, 0, false, 0);
				}

				if (i_speedMod != 0 && i_statusEffectTime > 0)
				{
					m_level.AreaBoost(x, y, i_damageRadius, i_speedMod, i_speedMod, 0, 0, i_statusEffectTime >> 4, 0, false, false, 4, -1, null);
				}

				if (data.GetSlowdownDefensePercent() > 0)
				{
					m_level.AreaBoostBuildings(x, y, i_damageRadius, 0, -data.GetSlowdownDefensePercent(), 120, 0, -1);
				}
			}
		}

		public void UpdateTarget()
		{
			LogicProjectileData data = GetProjectileData();

			if (m_target != null && m_target.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicCharacter character = (LogicCharacter)m_target;

				if (character.GetRecalled() && !character.GetValue394() || data.GetRetargetRadius() > 0 && !character.IsAlive())
				{
					m_target = null;
					i_retargetTimer = 0;
				}
			}

			if (data.GetMaxTravelTime() > 0 && data.GetMaxTravelTime() < i_travelTime)
			{
				m_targetPosition.Set(GetX() * 8, GetY() * 8);
				m_target = null;
				i_retargetTimer = 0;
			}

			if (m_target == null && data.GetRetargetRadius() > 0)
			{
				if (i_retargetTimer != 0)
				{
					i_retargetTimer -= LogicMath.Min(i_retargetTimer, 16);
				}
				else
				{
					m_target = FindTargetNear(m_targetPosition.m_x >> 3, m_targetPosition.m_y >> 3, data.GetRetargetRadius());
					i_retargetTimer = data.GetRetargetTimer();
				}
			}
		}

		public void UpdatePenetrating(int damageMultiplier)
		{
			LogicProjectileData data = GetProjectileData();
			LogicVector2 direction = new LogicVector2((m_targetPosition.m_x >> 3) - m_unk248.m_x, (m_targetPosition.m_y >> 3) - m_unk248.m_y);

			direction.Normalize(512);

			LogicVector2 side = new LogicVector2(-direction.m_y, direction.m_x);
			LogicVector2 push = new LogicVector2();
			LogicArrayList<LogicComponent> components = GetComponentManager().GetComponents(LogicComponentType.HITPOINT);

			bool parallelToAxis = direction.m_x == 0 || direction.m_y == 0;

			int damage = i_damage * damageMultiplier / 100;
			int hitBoxWidth = data.GetPenetratingHitBoxWidth();
			int halfWidth = hitBoxWidth / 2;
			int midX = GetMidX();
			int midY = GetMidY();

			for (int i = 0, count = components.Size(); i < count; i++)
			{
				LogicHitpointComponent hitpointComponent = (LogicHitpointComponent)components[i];
				LogicGameObject parent = hitpointComponent.GetParent();

				if (parent.IsHidden() || hitpointComponent.GetTeam() == i_myTeam || hitpointComponent.GetHitpoints() <= 0)
				{
					continue;
				}

				LogicCombatComponent combatComponent = parent.GetCombatComponent();

				if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null) || !parent.IsValidTarget272())
				{
					continue;
				}

				LogicMovementComponent movementComponent = parent.GetMovementComponent();

				if (i_value416 == 1 && parent.IsFlying() || i_value416 == 0 && !parent.IsFlying())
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
					distanceX = LogicMath.Clamp(GetX(), parent.GetX(), parent.GetX() + (parent.GetWidthInTiles() << 9) - 1) - midX;
					distanceY = LogicMath.Clamp(GetY(), parent.GetY(), parent.GetY() + (parent.GetHeightInTiles() << 9) - 1) - midY;
				}

				if (LogicMath.Abs(distanceX) > i_penetratingRadius || LogicMath.Abs(distanceY) > i_penetratingRadius)
				{
					continue;
				}

				int distanceSquared = distanceX * distanceX + distanceY * distanceY;

				if (hitBoxWidth < 2)
				{
					if (distanceSquared > i_penetratingRadius * i_penetratingRadius)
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
						int hitBoxX = direction.m_x != 0 ? halfWidth : i_penetratingRadius;
						int hitBoxY = direction.m_x != 0 ? i_penetratingRadius : halfWidth;

						hit = movementComponent != null
							? LogicRect.IsPointInsideRectangle(midX - hitBoxX, midY - hitBoxY, midX + hitBoxX, midY + hitBoxY, parentX, parentY)
							: LogicRect.AreRectanglesIntersecting(midX - hitBoxX, midY - hitBoxY, midX + hitBoxX, midY + hitBoxY,
																  parentX - parentHalfWidth, parentY - parentHalfHeight,
																  parentX + parentHalfWidth, parentY + parentHalfHeight);
					}
					else
					{
						direction.Normalize(halfWidth);
						side.Normalize(i_penetratingRadius);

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

				if (parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && hitpointComponent.GetMaxHitpoints() <= damage && !parent.IsFlying() &&
					!parent.IsHero() && data.GetMaxHitObjects() != 1)
				{
					LogicCharacter character = (LogicCharacter)parent;

					if (hitpointComponent.HasShield() && hitpointComponent.GetShieldPercent() > 99)
					{
						continue;
					}

					if (!character.GetIsOldSpecialAbilityUnlocked() && character.GetCharacterData().GetSecondaryTroop() == null)
					{
						int rnd = Rand(parent.GetGlobalID()) & 0xFF;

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

						character.Eject(push);
						continue;
					}
				}

				if (m_hitGameObjects.IndexOf(parent) != -1)
				{
					continue;
				}

				push.Set(direction.m_x, direction.m_y);

				if (movementComponent != null && i_pushBack > 0)
				{
					ApplyPushback((LogicCharacter)parent, push, false);
				}

				HitGameObject(parent, damage);
				m_hitGameObjects.Add(parent);

				if (data.GetMaxHitObjects() > 0 && m_hitGameObjects.Size() >= data.GetMaxHitObjects())
				{
					m_targetPosition.Set(m_unk276.m_x, m_unk276.m_y);
					break;
				}

				if (data.GetMaxHitBuildings() > 0)
				{
					if (parent.GetGameObjectType() == LogicGameObjectType.BUILDING && !parent.IsWall())
					{
						i_hitBuildingCount += 1;
					}

					if (i_hitBuildingCount >= data.GetMaxHitBuildings())
					{
						m_targetPosition.Set(m_unk276.m_x, m_unk276.m_y);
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

			i_areaShieldSpeed = 0;

			bool isInAreaShield = false;
			int damagePercentage = 100;

			if (i_myTeam == 1)
			{
				LogicVector2 areaShield = new LogicVector2();

				if (m_level.GetProjectileShieldInfo(GetMidX(), GetMidY(), areaShield))
				{
					i_areaShieldSpeed = areaShield.m_x;

					isInAreaShield = true;
					damagePercentage = areaShield.m_y;
				}
			}

			if (b_targetReached)
			{
				if (b_value576)
				{
					LogicMovementComponent movementComponent = null;

					if (m_target != null)
					{
						m_targetPosition.Set(m_target.GetMidX(), m_target.GetMidY());
						m_targetPosition.Add(m_unk168);
						SetPositionXY(m_targetPosition.m_x, m_targetPosition.m_y);

						movementComponent = m_target.GetMovementComponent();
					}

					b_value576 = m_target != null && m_target.IsAlive() && m_groups != null && m_groups.IsAlive() &&
									  movementComponent != null && movementComponent.GetMovementSystem().IsPushed();

					if (!b_value576 && movementComponent != null)
					{
						movementComponent.GetMovementSystem().ClearPushBack();
					}

					if (m_groups != null && m_groups.GetGameObjectType() == LogicGameObjectType.BUILDING)
					{
						LogicBuilding building = (LogicBuilding)m_groups;

						building.SetValue349(b_value576);
						building.SetValue350(!b_value576 && !b_value577);
					}
				}

				if (i_damageTime > 0)
				{
					UpdateDamage(damagePercentage);
				}

				return;
			}

			if (b_targetGroups && m_target != null && m_groups != null)
			{
				LogicCombatComponent combatComponent = m_groups.GetCombatComponent();

				if (combatComponent != null && !combatComponent.IsInRange(m_target, 100))
				{
					m_target = null;
				}
			}

			UpdateTarget();

			if (b_penetrating)
			{
				UpdatePenetrating(damagePercentage);
			}

			if (isInAreaShield)
			{
				i_areaShieldDelay = LogicMath.Min(i_areaShieldDelay, 184) + 16;
			}
			else if (i_areaShieldDelay > 0)
			{
				i_areaShieldDelay = LogicMath.Max(i_areaShieldDelay, 4) - 4;
			}

			if (m_target != null && m_target.GetMovementComponent() != null)
			{
				int x = m_unk168.m_x + m_target.GetMidX() * 8;
				int y = m_unk168.m_y + m_target.GetMidY() * 8;

				if (i_areaShieldDelay == 0)
				{
					m_targetPosition.Set(x, y);
				}
				else
				{
					LogicVector2 newDirection = new LogicVector2(x - m_unk276.m_x, y - m_unk276.m_y);
					LogicVector2 prevDirection = new LogicVector2(m_unk152.m_x, m_unk152.m_y);

					int maxStep = newDirection.Normalize(512) / 500;

					prevDirection.Normalize(512);

					if (LogicMath.Abs(LogicMath.NormalizeAngle180(newDirection.GetAngle() - prevDirection.GetAngle())) > 30)
					{
						m_target = null;
					}
					else
					{
						m_targetPosition.m_x += LogicMath.Clamp(x - m_targetPosition.m_x, -maxStep, maxStep);
						m_targetPosition.m_y += LogicMath.Clamp(y - m_targetPosition.m_y, -maxStep, maxStep);
					}

					newDirection.Destruct();
					prevDirection.Destruct();
				}
			}

			LogicProjectileData data = GetProjectileData();

			m_unk144.m_x = m_targetPosition.m_x - m_unk276.m_x;
			m_unk144.m_y = m_targetPosition.m_y - m_unk276.m_y;

			int distance = (200 - i_areaShieldDelay) * (GetSpeed() - i_areaShieldSpeed) / 25 + 8 * i_areaShieldSpeed;

			if (distance * distance >= m_unk144.GetDistanceSquaredTo(0, 0) && i_travelTime >= data.GetFixedTravelTime())
			{
				TargetReached(damagePercentage);
			}
			else
			{
				m_unk152.m_x = m_unk144.m_x;
				m_unk152.m_y = m_unk144.m_y;

				if (data.GetUseNormalizeLenghtFix())
				{
					int absX = LogicMath.Abs(m_unk144.m_x);
					int absY = LogicMath.Abs(m_unk144.m_y);

					for (int length = LogicMath.Max(absX, absY) + ((53 * LogicMath.Min(absX, absY)) >> 7); length >= 0xFFFF; length >>= 1)
					{
						m_unk144.m_x >>= 1;
						m_unk144.m_y >>= 1;
					}
				}

				m_unk144.Normalize(distance);

				if (i_stopToTargetTime != 0)
				{
					i_stopToTargetTime = LogicMath.Max(i_stopToTargetTime, 16) - 16;
				}
				else
				{
					m_unk276.Add(m_unk144);
				}

				SetPositionXY(m_unk276.m_x >> 3, m_unk276.m_y >> 3);

				m_unk160.m_x = m_unk144.m_x >> 3;
				m_unk160.m_y = m_unk144.m_y >> 3;
			}

			if (i_shockwavePushStrength > 0)
			{
				ApplyShockwaveEffect(i_myTeam, i_value416);
			}

			i_travelTime += 16;
		}

		public void TargetReached(int damagePercent)
		{
			LogicProjectileData data = GetProjectileData();
			LogicBuilding building = m_groups != null && m_groups.GetGameObjectType() == LogicGameObjectType.BUILDING ? (LogicBuilding)m_groups : null;

			if (b_penetrating && data.GetReturningProjectile())
			{
				int startX = m_unk248.m_x * 8;
				int startY = m_unk248.m_y * 8;

				if (startX != m_targetPosition.m_x || startY != m_targetPosition.m_y)
				{
					m_targetPosition.Set(startX, startY);

					if (m_hitGameObjects != null)
					{
						m_hitGameObjects.Clear();
					}

					return;
				}

				if (building != null)
				{
					building.SetValue350(true);
				}
			}

			i_damageTime = data.GetDamageDelay();
			UpdateDamage(damagePercent);

			bool extended = data.GetTrackTarget() && b_penetrating && m_target != null;

			if (extended)
			{
				LogicVector2 extraRange = new LogicVector2(m_target.GetMidX() - m_groups.GetMidX(), m_target.GetMidY() - m_groups.GetMidY());

				extraRange.Normalize(i_penetratingExtraRange);

				m_targetPosition.Set((extraRange.m_x * 8 + m_unk276.m_x) & ~7, (extraRange.m_y * 8 + m_unk276.m_y) & ~7);

				extraRange.Destruct();
			}
			else
			{
				b_targetReached = true;
			}

			if (b_dummy)
			{
				return;
			}

			if (m_target != null)
			{
				if (i_frostOnHitTime > 0)
				{
					m_target.Freeze(i_frostOnHitTime, 0, i_frostOnHitPercent);
				}

				if (i_stunTime > 0)
				{
					m_target.Stun(i_stunTime);
				}

				if (i_bounceCount > 0)
				{
					m_bounceTargets.Add(m_target);
					Retarget(false);
					i_stopToTargetTime = data.GetStopToTargetTime();
				}
			}

			LogicSpellData hitSpell = data.GetHitSpell();

			if (hitSpell != null)
			{
				LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(hitSpell, m_level, m_villageType);

				spell.SetUpgradeLevel(data.GetHitSpellLevel());

				if (!data.GetTrackTarget())
				{
					spell.SetInitialPosition(GetMidX(), GetMidY());
				}
				else if (m_target != null)
				{
					spell.SetInitialPosition(m_target.GetMidX(), m_target.GetMidY());
				}
				else
				{
					spell.SetInitialPosition(m_targetPosition.m_x >> 3, m_targetPosition.m_y >> 3);
				}

				spell.SetTeam(i_myTeam);

				int directionX = GetX() - m_unk248.m_x;
				int directionY = GetY() - m_unk248.m_y;

				if (directionX == 0 && directionY == 0 && m_groups != null)
				{
					directionX = GetX() - m_groups.GetMidX();
					directionY = GetY() - m_groups.GetMidY();
				}

				spell.SetDirection(directionX, directionY);

				if (data.GetHitSpellInheritAffectType())
				{
					spell.SetValue404(i_value416);
					spell.SetValue408(-7 * i_randomHitRange / 10);
				}

				if (i_value596 + i_value600 != 0)
				{
					spell.SetTotalDamageBoostPercent(i_value596 + i_value600);
				}

				if (m_groups != null && m_groups.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacter character = (LogicCharacter)m_groups;

					if (character.GetIsClonedUnit())
					{
						spell.SetValue396(LogicMath.Max(character.GetDuplicateLifeTime(), 0));
					}
				}

				if (m_value616 != null && i_value624 >= 0)
				{
					spell.SetValue456(m_value616, i_value624, 1);
				}

				GetGameObjectManager().AddGameObject(spell, -1);
			}

			if (m_groups != null && m_groups.GetCombatComponent() != null && m_groups.GetCombatComponent().GetSpawnOnAttack())
			{
				SpawnEventParams spawnEventParams = new SpawnEventParams(null, 0, 0);

				spawnEventParams.SetPosition(GetMidX(), GetMidY());

				LogicCharacter character = m_groups.SpawnEvent(spawnEventParams);

				if (character != null && character.GetCharacterData().IsMeteoriteGolemSmall())
				{
					character.GetHitpointComponent().SetHitpoints(LogicMath.Max(character.GetMaxHitpoints() * ((LogicCharacter)m_groups).GetValue516() / 10000, 1));
				}
			}

			if (data.GetTrackTarget() && m_target != null && m_target.GetMovementComponent() != null)
			{
				LogicCharacter character = (LogicCharacter)m_target;

				if (data.GetPullTarget())
				{
					PullTarget(character);
				}
				else if (i_pushBack > 0)
				{
					LogicVector2 push = new LogicVector2((m_targetPosition.m_x >> 3) - m_unk248.m_x, (m_targetPosition.m_y >> 3) - m_unk248.m_y);

					ApplyPushback(character, push, true);

					push.Destruct();
				}
			}

			b_value577 = false;

			if (building != null)
			{
				building.SetValue348(false);
				building.SetValue350(!b_value576);
			}

			if (b_bounceProjectile)
			{
				int idx = -1;

				for (int i = 0; i < LogicProjectile.MAX_BOUNCES; i++)
				{
					if (m_bouncePositions[i] != null)
					{
						idx = i;
						break;
					}
				}

				m_target = null;

				if (idx != -1)
				{
					LogicVector2 bouncePosition = m_bouncePositions[idx];

					m_bouncePositions[idx] = null;

					LogicEffectData bounceEffect = data.GetBounceEffect();

					if (bounceEffect != null)
					{
						m_listener.PlayEffect(bounceEffect);
					}

					bool flyingTarget = i_value416 == 0;

					m_targetPosition.Set(8 * bouncePosition.m_x, 8 * bouncePosition.m_y);
					i_randomHitRange = flyingTarget ? 1000 : 0;

					LogicCombatComponent combatComponent = m_groups != null ? m_groups.GetCombatComponent() : null;

					if (combatComponent != null && combatComponent.GetAttackerItemData().GetSplashAirAndGround())
					{
						i_randomHitRange = 500;
						i_value416 = 2;
					}
					else if (data.GetHitsGroundAndAir())
					{
						i_value416 = 2;

						if (data.GetRandomHitPositionOnCharacters())
						{
							int rnd = Rand(bouncePosition.m_x + bouncePosition.m_y);
							int offset = rnd > 0 ? rnd & 0xFF : -(-rnd & 0xFF);

							i_randomHitRange += flyingTarget ? -offset : offset;
						}
					}
					else
					{
						i_value416 = flyingTarget ? 0 : 1;
					}

					b_targetReached = false;
					i_travelTime = 0;

					bouncePosition.Destruct();
				}
			}

			if (extended)
			{
				m_target = null;
			}
		}

		/// <param name="anyDistance">False for a target within the bounce distance of the projectile.</param>
		public bool Retarget(bool anyDistance)
		{
			LogicProjectileData data = GetProjectileData();
			LogicVector2 closestPoint = new LogicVector2();

			int closestDistance = 0x7FFFFFFF;
			int closestPreferredDistance = 0x7FFFFFFF;

			LogicGameObject closestTarget = null;
			LogicGameObject closestPreferredTarget = null;

			for (int i = 0; i < 2; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = GetGameObjectManager().GetGameObjects(i == 0 ? LogicGameObjectType.BUILDING : LogicGameObjectType.CHARACTER);

				for (int j = 0; j < gameObjects.Size(); j++)
				{
					LogicGameObject gameObject = gameObjects[j];

					if (!CheckTarget(gameObject))
					{
						continue;
					}

					int distance;

					if (m_bounceTargets != null && m_bounceTargets.Size() != 0 || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
					{
						distance = GetDistanceSquaredTo(gameObject);
					}
					else
					{
						LogicGamePlayUtil.GetClosestPointInObject(GetMidX(), GetMidY(), gameObject, closestPoint);

						int distanceX = closestPoint.m_x - GetMidX();
						int distanceY = closestPoint.m_y - GetMidY();

						distance = distanceX * distanceX + distanceY * distanceY;
					}

					if (!anyDistance && distance > data.GetMaxBounceDistance())
					{
						continue;
					}

					LogicData preferredTarget = m_secondaryTargetClass != null && m_bounceTargets != null && m_bounceTargets.Size() != 0 &&
												m_bounceTargets[0] != null
						? m_secondaryTargetClass
						: m_preferredTarget;

					// The original passes no object for characters, so they are never preferred.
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
				i_bounceCount -= 1;
				b_targetReached = false;

				SetTarget(GetMidX(), GetMidY(), i_bounceCount, target, false);
				SetInitialPosition(m_groups, GetMidX(), GetMidY());
			}

			return target != null;
		}

		public void PullTarget(LogicCharacter character)
		{
			if (m_groups != null && m_groups.IsAlive())
			{
				LogicVector2 pull = new LogicVector2(m_groups.GetMidX() - character.GetMidX(), m_groups.GetMidY() - character.GetMidY());

				int distance = LogicMath.Sqrt(pull.m_x * pull.m_x + pull.m_y * pull.m_y) - 512;

				pull.Normalize(distance);

				LogicMovementSystem movementSystem = character.GetMovementComponent().GetMovementSystem();

				movementSystem.ManualPushBack(pull, 500 * LogicMath.Min(distance, 20480) / GetProjectileData().GetSpeed(), m_groups.GetGlobalID(), true,
											  !character.IsFlying());
				movementSystem.SetValue77(true);

				b_value576 = true;

				if (m_groups.GetGameObjectType() == LogicGameObjectType.BUILDING)
				{
					LogicBuilding building = (LogicBuilding)m_groups;

					building.SetValue349(true);
					building.SetValue350(false);
				}

				pull.Destruct();
			}
		}

		public void ApplyPushback(LogicCharacter character, LogicVector2 direction, bool a3)
		{
			if (i_pushBackHousingLimit == 0 || character.GetCharacterData().GetHousingSpace() <= i_pushBackHousingLimit)
			{
				direction.Normalize(i_pushBack);

				character.GetMovementComponent().GetMovementSystem().ManualPushBack(direction, i_pushBackTime != 0 ? i_pushBackTime : i_pushBack,
																					m_groups != null ? m_groups.GetGlobalID() : 0, a3, false);
			}
		}

		public bool CheckTarget(LogicGameObject gameObject)
		{
			if (m_groups == null || m_target == gameObject || !gameObject.IsAlive() || gameObject.GetHitpointComponent() == null)
			{
				return false;
			}

			LogicCombatComponent attackerCombatComponent = m_groups.GetCombatComponent();

			bool targetsFriends = attackerCombatComponent != null && attackerCombatComponent.ShouldTargetFriendlyUnits();

			if (gameObject.GetHitpointComponent().IsEnemyForTeam(i_myTeam) == targetsFriends || m_groups == gameObject || gameObject.IsInvisible())
			{
				return false;
			}

			LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

			if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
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

				if (gameObject.IsFlying()
					? !attackerCombatComponent.GetAttackerItemData().GetTrackAirTargets(altAttackMode)
					: !attackerCombatComponent.GetAttackerItemData().GetTrackGroundTargets(altAttackMode))
				{
					return false;
				}
			}
			else if (gameObject.IsFlying() ? i_value416 == 1 : i_value416 == 0)
			{
				return false;
			}

			if (m_bounceTargets != null && m_bounceTargets.IndexOf(gameObject) != -1)
			{
				return false;
			}

			return i_damage >= 0 || !isBuilding && !gameObject.IsSiegeMachine();
		}

		public LogicGameObject FindTargetNear(int x, int y, int radius)
		{
			LogicArrayList<LogicGameObject> characters = m_level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

			for (int i = 0; i < characters.Size(); i++)
			{
				LogicGameObject character = characters[i];
				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
				LogicCombatComponent combatComponent = character.GetCombatComponent();

				if (hitpointComponent == null || hitpointComponent.GetTeam() == i_myTeam || !character.IsAlive() || !character.IsValidTarget272() ||
					character.IsInvisible() || combatComponent == null || combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null)
				{
					continue;
				}

				if (character.IsFlying() ? i_value416 == 1 : i_value416 == 0)
				{
					continue;
				}

				int distanceX = character.GetMidX() - x;
				int distanceY = character.GetMidY() - y;

				if (distanceX * distanceX + distanceY * distanceY < radius * radius)
				{
					return character;
				}
			}

			return null;
		}

		public int GetSpeed()
		{
			LogicProjectileData projectileData = GetProjectileData();

			if (projectileData.GetFixedTravelTime() > i_travelTime)
			{
				LogicVector2 position = new LogicVector2((m_targetPosition.m_x - m_unk276.m_x) >> 3, (m_targetPosition.m_y - m_unk276.m_y) >> 3);

				int speed = 16 * position.GetLength() / (projectileData.GetFixedTravelTime() - i_travelTime);

				position.Destruct();

				return speed;
			}

			return 16 * projectileData.GetSpeed() / 1000;
		}

		public int GetTimeToTarget()
		{
			LogicProjectileData projectileData = GetProjectileData();

			if (projectileData.GetFixedTravelTime() != 0)
			{
				return LogicMath.Max(projectileData.GetFixedTravelTime() - i_travelTime, 1);
			}

			LogicVector2 position = new LogicVector2((m_targetPosition.m_x - m_unk276.m_x) >> 3, (m_targetPosition.m_y - m_unk276.m_y) >> 3);

			int time = position.GetLength() / projectileData.GetSpeed();

			position.Destruct();

			return LogicMath.Max(time, 1);
		}
	}
}