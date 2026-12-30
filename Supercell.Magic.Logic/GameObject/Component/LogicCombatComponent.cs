using System;

using Supercell.Magic.Logic.Battle;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Logic.Worker;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

using Debugger = Supercell.Magic.Titan.Debug.Debugger;

namespace Supercell.Magic.Logic.GameObject.Component
{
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

		private int[] ai_healerTargetWeights; // 488

		private bool b_readyForAttack; // 496
		private readonly bool m_attackMultipleBuildings; // 500
		private bool b_hasAltAttackMode; // 498
		private bool b_attackWithGroups; // 598
		private bool b_groupNoDamageMod; // 597
		private bool b_preferredTargetNotTargeting; // 436
		private bool b_spawnOnAttack; // 503
		private bool b_alerted; // 438
		private bool b_unk497; // 688
		private bool b_unk502; // 694
		private bool b_unk596; // 707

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

		private int i_ammo;
		private int i_damage;
		private int i_targetGroupsRadius; // 592
		private int i_prepareSpeed; // 344
		private int i_preferredTargetDamageMod;
		private int i_wakeUpTime;
		private int i_undergroundTime; // 492
		private int i_hitCount; // 280
		private int i_targetCount; // 20
		private int i_searchRadius; // 72
		private int i_damageTime; // 16
		private int i_damageLevelEffect; // 192
		private int i_summonCooldownTime; // 352
		private int i_totalTargets; // 444
		private int i_ammoReloadingTotalTime; // 476
		private int i_ammoReloadingTime; // 480
		private int i_deployedHousingSpace; // 788
		private int i_slowTime; // 464
		private int i_slowDamage; // 468
		private int i_attackSpeedBoost; // 716
		private int i_attackSpeedBoostTime; // 720
		private int i_alertTime; // 440
		private int i_value324;
		private int i_value456;
		private int i_value460;
		private int i_value464;
		private int i_value716;
		private int i_value836;
		private int i_value840;
		private int i_value1024;
		private int i_value1028;
		private int i_damageBoostPercentage; // 1160
		private int i_value1164;
		private int i_waitIdleTime; // 1168
		private int i_value1192;
		private int i_value1196;
		private int i_value1200;
		private int i_value1204;
		private int i_value1208;
		private int i_value1212;
		private int i_value1216;
		private int i_value1220;
		private int i_value1224;
		private int i_value1232;
		private int i_value1236;
		private int i_value1240;
		private int i_value1256;
		private int i_value1272; // Number of targeted deployments with a TargetedAgainEffect.
		private int i_value1316;
		private int i_value1328;
		private bool b_value685;
		private bool b_value690;
		private bool b_value691;
		private bool b_value706;
		private bool b_value710;
		private bool b_value711;
		private bool b_value1228;
		private bool b_value1296;
		private bool b_value1312;
		private readonly LogicArrayList<LogicGameObject> m_value1176 = new LogicArrayList<LogicGameObject>();
		private LogicVector2 m_value1320;

		public LogicCombatComponent(LogicGameObject gameObject) : base(gameObject)
		{
			i_targetCount = 1;

			m_targets = new LogicGameObject[10];

			m_boostTime = new int[3];
			m_boostDamage = new int[3];

			m_forceNewTarget = new bool[10];
			m_attackDelay = new int[10];
			m_hitTime = new int[10];
			m_burstTime = new int[10];
			m_forgetTargetTime = new int[10];
			m_attackCooldownOverride = new int[10];
			m_hideTime = new int[10];
			m_damage2Time = new int[10];
			m_damage2X = new int[10];
			m_damage2Y = new int[10];

			for (int i = 0; i < 10; i++)
			{
				m_damage2X[i] = -1;
				m_damage2Y[i] = -1;
			}

			m_aimAngle = new int[LogicLevel.LAYOUT_COUNT];
			m_draftAimAngle = new int[LogicLevel.LAYOUT_COUNT];
			m_useAltAttackMode = new bool[LogicLevel.LAYOUT_COUNT];
			m_draftUseAltAttackMode = new bool[LogicLevel.LAYOUT_COUNT];

			b_unk502 = true;
			b_value685 = true;
			b_value691 = true;

			m_rangePosition = new LogicVector2();
			m_unk604 = new LogicVector2(-1, -1);
			m_targetGroupPosition = new LogicVector2(-1, -1);
			m_unk660 = new LogicVector2(-1, -1);
			m_preferredTargetList = new LogicTargetList();
			m_targetList = new LogicTargetList();
			m_value288 = new LogicTargetList();
			m_enemyFilter = new LogicComponentFilter();
			m_groupEnemyFilter = new LogicComponentFilter();
			m_random = new LogicRandom();

			m_targetGroups = new LogicArrayList<LogicGameObject>();
			m_targetGroupEnemyList = new LogicArrayList<LogicGameObject>();
			m_targetGroupWeights = new LogicArrayList<int>();
			m_groupWeights = new LogicArrayList<int>();
			m_targetGroupWeightMultiplier = new LogicArrayList<int>();

			m_enemyFilter.SetComponentType(LogicComponentType.HITPOINT);
			m_groupEnemyFilter.SetComponentType(LogicComponentType.HITPOINT);

			if (gameObject.GetHitpointComponent() == null)
			{
				Debugger.Error("LogicCombatComponent::constructor - Enemy filter works only if Hitpoint component is initialized!");
			}

			m_enemyFilter.PassEnemyOnly(gameObject);
			m_enemyList = new LogicArrayList<LogicGameObject>(20);

			if (m_parent.GetData().GetDataType() == LogicDataType.CHARACTER)
			{
				LogicCharacterData characterData = (LogicCharacterData)m_parent.GetData();

				if (characterData.IsSecondaryTroop() || gameObject.IsSiegeMachine())
				{
					i_totalTargets = 1;
				}

				m_attackMultipleBuildings = characterData.GetAttackMultipleBuildings();
			}

			i_preferredTargetDamageMod = 100;
			m_random.SetIteratedRandomSeed(5512);
		}

		public override void Destruct()
		{
			for (int i = 0; i < m_targets.Length; i++)
			{
				m_targets[i] = null;
			}

			m_preferredTargetList.Destruct();
			m_targetList.Destruct();
			m_value288.Destruct();
			m_enemyFilter.Destruct();
			m_groupEnemyFilter.Destruct();

			m_enemyList.Clear();
			m_targetGroups.Clear();
			m_targetGroupEnemyList.Clear();
			m_targetGroupWeights.Clear();
			m_groupWeights.Clear();
			m_targetGroupWeightMultiplier.Clear();

			m_attackerData = null;
			ai_healerTargetWeights = null;
			m_originalTarget = null;
			m_preferredTarget = null;
			m_targetGroup = null;
			m_value1320 = null;

			base.Destruct();
		}

		/// <summary>How long the player keeps control of the hero.</summary>
		public void SetValue1316(int value)
		{
			i_value1316 = value;
		}

		public bool GetValue685()
		{
			return b_value685;
		}

		public int GetDamageTime()
		{
			return i_damageTime;
		}

		public void SetTotalTargets(int value)
		{
			i_totalTargets = value;
		}

		public void SetAttackCooldownOverride(int idx, int time)
		{
			m_attackCooldownOverride[idx] = time;
		}

		public int GetAttackCooldownOverride(int idx)
		{
			return m_attackCooldownOverride[idx];
		}

		public bool GetSpawnOnAttack()
		{
			return b_spawnOnAttack;
		}

		public int GetWaitIdleTime()
		{
			return i_waitIdleTime;
		}

		public void SetValue836(int value)
		{
			i_value836 = value;
		}

		public int GetValue840()
		{
			return i_value840;
		}

		public bool GetValue706()
		{
			return b_value706;
		}

		public override void RemoveGameObjectReferences(LogicGameObject gameObject)
		{
			base.RemoveGameObjectReferences(gameObject);

			for (int i = 0; i < i_targetCount; i++)
			{
				if (m_targets[i] == gameObject || m_originalTarget == gameObject)
				{
					StopLoopingAttackEffect(m_targets[i]);
					m_targets[i] = null;
					m_hitTime[i] = 0;

					if (m_burstTime[i] != 0)
					{
						m_attackCooldownOverride[i] = m_attackerData.GetAttackCooldownOverride();
					}

					m_burstTime[i] = 0;
					m_originalTarget = null;

					if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						if (((LogicCharacter)m_parent).GetCharacterData().IsUnderground())
						{
							m_hideTime[0] = LogicDataTables.GetGlobals().GetMinerHideTime() + m_parent.Rand(0) % LogicDataTables.GetGlobals().GetMinerHideTimeRandom();
						}
						else if (GetIsIncreasingDamage())
						{
							m_hideTime[0] = LogicDataTables.GetGlobals().GetInfernoDragonBeamCooldownTime();
						}
					}
				}
			}

			for (int i = 0; i < m_enemyList.Size(); i++)
			{
				if (m_enemyList[i] == gameObject)
				{
					m_enemyList.Remove(i);
				}
			}

			for (int i = 0; i < m_targetGroups.Size(); i++)
			{
				if (m_targetGroups[i] == gameObject)
				{
					m_targetGroups.Remove(i);
				}
			}

			if (m_targetGroup == gameObject)
			{
				m_targetGroup = null;
			}

			for (int i = 0; i < m_value1176.Size(); i++)
			{
				if (m_value1176[i] == gameObject)
				{
					m_value1176[i] = null;
				}
			}

			if (m_master == gameObject)
			{
				m_master = null;
			}

			if (m_targetOverride == gameObject)
			{
				m_targetOverride = null;
			}
		}

		public void SetPreferredTarget(LogicData data, int preferredTargetDamageMod, bool preferredTargetNotTargeting)
		{
			m_preferredTarget = data;
			i_preferredTargetDamageMod = preferredTargetDamageMod;
			b_preferredTargetNotTargeting = preferredTargetNotTargeting;
		}

		public LogicData GetPreferredTarget()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(19))
			{
				return specialAbilityComponent.GetPreferredTarget();
			}

			return m_preferredTarget;
		}

		public void SetSearchRadius(int radius)
		{
			i_searchRadius = radius;
		}

		public int Rand(int rnd)
		{
			return m_parent.Rand(rnd);
		}

		public LogicGameObject GetTarget(int idx)
		{
			return m_targets[idx];
		}

		public bool IsTargetValid(LogicGameObject gameObject)
		{
			if (gameObject == null)
			{
				return false;
			}

			bool friendlyTarget = ShouldTargetFriendlyUnits();
			LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

			if (combatComponent != null && (combatComponent.i_undergroundTime > 0 || combatComponent.m_value1288 != null) && !friendlyTarget)
			{
				return false;
			}

			LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();
			LogicHitpointComponent parentHitpointComponent = m_parent.GetHitpointComponent();

			if (friendlyTarget)
			{
				if (hitpointComponent != null)
				{
					return hitpointComponent.GetTeam() == parentHitpointComponent.GetTeam() && gameObject.IsAlive();
				}

				return m_value1288 != null && m_parent.GetLevel().GetGameMode().IsInAttackPreparationMode();
			}

			if (m_attackerData.IsMeteoriteGolemSmall() && hitpointComponent != null && gameObject.IsAlive() && gameObject.GetData() == m_parent.GetData() &&
				hitpointComponent.GetTeam() == parentHitpointComponent.GetTeam() && !((LogicCharacter)m_parent).GetIsClonedUnit() &&
				!((LogicCharacter)gameObject).GetIsClonedUnit())
			{
				return true;
			}

			if (hitpointComponent == null || !hitpointComponent.IsEnemy(m_parent))
			{
				return false;
			}

			return IsMovingObject() || IsInRange(gameObject, 100);
		}

		public LogicAttackerItemData GetAttackerItemData()
		{
			return m_attackerData;
		}

		public bool HasAltAttackMode()
		{
			return b_hasAltAttackMode;
		}

		public bool UseAltAttackMode(int layoutId, bool draft)
		{
			if (draft)
			{
				return m_draftUseAltAttackMode[layoutId];
			}

			return m_useAltAttackMode[layoutId];
		}

		public int GetAttackRange(int layout, bool draft)
		{
			int attackRange = m_attackerData.GetAttackRange(false);

			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicCharacter character = (LogicCharacter)m_parent;

				if (character.IsHero() && character.IsFlying())
				{
					int altAttackRange = m_attackerData.GetAttackRange(true);

					if (altAttackRange > 0)
					{
						attackRange = altAttackRange;
					}
				}

				if (character.GetIsOldSpecialAbilityActive() &&
					character.GetCharacterData().GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE)
				{
					attackRange += m_attackerData.GetAttackRange(false) *
						character.GetCharacterData().GetSpecialAbilityAttribute2(character.GetUpgradeLevel()) / 100;
				}

				if (character.IsHero() && character.GetValue391() && character.GetAbilityTime() >= 1)
				{
					attackRange = LogicMath.Max(((LogicHeroData)character.GetData()).GetAbilityProjectileRange(), attackRange);
				}
			}

			if (draft ? m_draftUseAltAttackMode[layout] : m_useAltAttackMode[layout])
			{
				attackRange = m_attackerData.GetAttackRange(true);
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(0))
			{
				return specialAbilityComponent.GetAttackRange();
			}

			return attackRange;
		}

		public bool IsWallBreaker()
		{
			if (b_preferredTargetNotTargeting)
			{
				return false;
			}

			LogicData preferredTarget = GetPreferredTarget();

			return preferredTarget != null && preferredTarget.GetDataType() == LogicDataType.BUILDING_CLASS && ((LogicBuildingClassData)preferredTarget).IsWall();
		}

		public void SelectTarget(LogicGameObject gameObject, int idx)
		{
			if (LogicDataTables.GetGlobals().ClearAlertStateIfNoTargetFound() && idx == 0 && i_alertTime >= 1 &&
				(gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER))
			{
				i_alertTime = 0;
			}

			m_targets[idx] = gameObject;
			m_originalTarget = null;
			i_damageTime = 0;

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null)
			{
				specialAbilityComponent.TargetingTimerReset();
			}

			if (b_unk502)
			{
				i_damageLevelEffect = 0;
			}

			m_forgetTargetTime[idx] = LogicDataTables.GetGlobals().GetForgetTargetTime();

			if (CanTrackMultipleTargets() && m_attackerData.GetMultiHitsTarget())
			{
				int attackCooldownOverride = m_attackCooldownOverride[0];
				int hitTime = m_hitTime[0];

				for (int i = 0; i < i_targetCount; i++)
				{
					if (i != idx && m_targets[i] != null)
					{
						attackCooldownOverride = LogicMath.Max(m_attackCooldownOverride[i], attackCooldownOverride);
						hitTime = LogicMath.Min(m_hitTime[i], hitTime);
					}
				}

				m_attackCooldownOverride[idx] = attackCooldownOverride;
				m_hitTime[idx] = hitTime;
			}
		}

		public bool GetTrackAirTargets(int layout, bool draft)
		{
			if (m_attackerData.GetTrackAirTargets(draft ? m_draftUseAltAttackMode[layout] : m_useAltAttackMode[layout]))
			{
				return true;
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(5) && specialAbilityComponent.GetTargetsAir();
		}

		public bool GetTrackGroundTargets(int layout, bool draft)
		{
			if (m_attackerData.GetTrackGroundTargets(draft ? m_draftUseAltAttackMode[layout] : m_useAltAttackMode[layout]))
			{
				return true;
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(6) && specialAbilityComponent.GetTargetsGround();
		}

		public int GetTotalTargets()
		{
			return i_totalTargets;
		}

		public int GetHitCount()
		{
			return i_hitCount;
		}

		public bool GetAttackMultipleBuildings()
		{
			return m_attackMultipleBuildings;
		}

		public int GetMaxAmmo()
		{
			return m_attackerData.GetAmmoCount();
		}

		public int GetUndergroundTime()
		{
			return i_undergroundTime;
		}

		public int GetAmmoCount()
		{
			return i_ammo;
		}

		public bool UseAmmo()
		{
			return UsesAmmo();
		}

		public void LoadAmmo()
		{
			int maxAmmo = m_attackerData.GetAmmoCount();

			if (maxAmmo > 0)
			{
				i_ammo = maxAmmo;
				GetParentListener()?.RefreshState();
			}
		}

		public void RemoveAmmo()
		{
			UnLoadAmmo();
		}

		public void ToggleAttackMode(int layout, bool draft)
		{
			if (b_hasAltAttackMode)
			{
				bool[] array = m_useAltAttackMode;

				if (draft)
				{
					array = m_draftUseAltAttackMode;
				}

				array[layout] ^= true;
			}
		}

		public void ToggleAimAngle(int count, int layout, bool draft)
		{
			RotateAimAngle(count, layout, draft);
		}

		public int GetAimAngle(int layout, bool draft)
		{
			if (m_attackerData.GetTargetingConeAngle() != 0)
			{
				if (draft)
				{
					return m_draftAimAngle[layout];
				}

				return m_aimAngle[layout];
			}

			return 0;
		}

		public bool GetAttackFinished()
		{
			return b_readyForAttack;
		}

		public void StopAttack()
		{
			for (int i = 0; i < i_targetCount; i++)
			{
				m_hitTime[i] = 0;

				if (m_burstTime[i] != 0)
				{
					m_attackCooldownOverride[i] = GetCooldownSpeed();
				}

				m_burstTime[i] = 0;
			}

			b_readyForAttack = false;
			b_unk497 = false;
		}

		public void RefreshTarget(bool forced)
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();
			LogicLevel level = m_parent.GetLevel();

			if (m_attackerData.GetCustomTargetHitBuildingInRange())
			{
				if (!b_value711)
				{
					LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

					int attackRange = m_attackerData.GetAttackRange(false);
					int midX = m_parent.GetMidX();
					int midY = m_parent.GetMidY();

					for (int i = 0; i < buildings.Size(); i++)
					{
						int distanceX = midX - buildings[i].GetMidX();
						int distanceY = midY - buildings[i].GetMidY();

						if (distanceX * distanceX + distanceY * distanceY <= attackRange * attackRange)
						{
							buildings[i].GetHitpointComponent().SetHitByCharacterListener(this);
						}
					}

					b_value711 = true;
				}

				for (int i = 0; i < i_targetCount; i++)
				{
					if (m_targets[i] != null && !m_targets[i].IsAlive() || m_attackCooldownOverride[i] >= 1)
					{
						m_targets[i] = null;
					}
				}

				return;
			}

			LogicMovementComponent movementComponent = m_parent.GetMovementComponent();
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.GetCustomTarget() != null)
			{
				b_readyForAttack = false;

				for (int i = 0; i < i_targetCount; i++)
				{
					m_targets[i] = null;
					m_attackCooldownOverride[i] = 0;
					m_burstTime[i] = 0;
					m_attackDelay[i] = 0;
					m_forceNewTarget[i] = false;
					m_hitTime[i] = 0;
					b_value706 = false;
				}

				m_targets[0] = specialAbilityComponent.GetCustomTarget();
				movementComponent.NewTargetFound();
				return;
			}

			if (!m_attackerData.CanAttackWhileMoving() && movementComponent != null && movementComponent.GetPreferredMovementTarget() != null)
			{
				if (movementComponent.GetValue417() && (!((LogicCharacter)m_parent).GetRecalled() || ((LogicCharacter)m_parent).GetValue394()))
				{
					bool notMoving = movementComponent.GetMovementSystem().NotMoving();

					if (notMoving && m_targets[0] != null && m_targets[0].IsAlive() && IsInRange(m_targets[0], 100))
					{
						return;
					}

					b_readyForAttack = false;

					for (int i = 0; i < i_targetCount; i++)
					{
						if (notMoving)
						{
							m_targets[i] = null;
						}

						m_attackCooldownOverride[i] = 0;
						m_burstTime[i] = 0;
						m_attackDelay[i] = 0;
						m_forceNewTarget[i] = false;
						m_hitTime[i] = 0;
						b_value706 = false;
					}

					if (notMoving)
					{
						if (b_value691)
						{
							movementComponent.NewTargetFound();
						}

						b_value691 = !b_value691;
					}
				}

				return;
			}

			if (m_parent.IsSiegeMachine() && AttacksTowardsTarget())
			{
				m_targets[0] = level.GetGameObjectManager().GetTownHall();
				return;
			}

			if (m_targets[0] != null && b_value690 && !IsInRange(m_targets[0], 100))
			{
				ForceNewTarget(-1, false);
			}

			if (ShouldTargetFriendlyUnits())
			{
				m_enemyFilter.PassFriendlyOnly(m_parent);
			}
			else
			{
				m_enemyFilter.PassEnemyOnly(m_parent);
			}

			if (b_unk596)
			{
				FindGroups(b_groupNoDamageMod);
				return;
			}

			if (m_attackerData.GetTargetGroups())
			{
				if (m_burstTime[0] == 0 &&
					(m_targetGroups.Size() <= 0 && m_attackCooldownOverride[0] <= 0 && m_attackDelay[0] == 0 || m_forceNewTarget[0]))
				{
					FindGroups(ShouldTargetFriendlyUnits());

					m_forceNewTarget[0] = false;
					b_value706 = false;
					m_attackDelay[0] = 500;
					m_hitTime[0] = 0;
					b_readyForAttack = false;
				}

				return;
			}

			if (m_value1288 != null && !m_value1288.IsAlive() && (movementComponent == null || !movementComponent.IsInNotPassablePosition()))
			{
				if (!b_value710)
				{
					b_value710 = true;
					m_targets[0] = null;

					movementComponent.GetMovementSystem().ClearPatrolPath();
					movementComponent.GetMovementSystem().MoveTo(m_value1288.GetMidX(), m_value1288.GetMidY(), m_parent.GetTileMap(), false);
				}
				else if (movementComponent.GetMovementSystem().NotMoving())
				{
					m_value1288 = null;

					m_parent.GetHitpointComponent().SetHitpoints(0);
					m_parent.GetHitpointComponent().ProcessDeath();
				}
			}

			for (int i = 0; i < i_targetCount; i++)
			{
				if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacter character = (LogicCharacter)m_parent;

					if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() >= 1)
					{
						m_targets[i] = null;
						m_originalTarget = null;
						continue;
					}
				}

				bool retarget = m_targets[i] != null && m_forgetTargetTime[i] == 0 && IsMovingObject() && !IsWallBreaker();
				bool blocked = movementComponent != null &&
							   (movementComponent.IsInNotPassablePosition() || !globals.RepathDuringFly() && movementComponent.GetMovementSystem().IgnorePush() &&
								movementComponent.GetMovementSystem().IsPushed());
				int delay = 0;

				LogicGameObject oldTarget = m_targets[i];
				LogicGameObject prevTarget = m_originalTarget ?? m_targets[i];

				if (!blocked && GetFightWithGroups() && m_targetOverride == null && m_hitTime[i] <= 64 && m_targets[i] != null &&
					(i_value836 == 0 || m_targetGroups.Size() != 0))
				{
					bool groupRetarget = true;
					int maxDelay = 0;

					for (int j = 0; j < m_targetGroups.Size() && i_value836 != 0; j++)
					{
						LogicCombatComponent combatComponent = m_targetGroups[j].GetCombatComponent();

						if (combatComponent == null)
						{
							continue;
						}

						if (combatComponent.m_targets[0] == null)
						{
							if (m_targetGroups[j].IsFullyFrozen() || combatComponent.b_unk497)
							{
								groupRetarget = false;
								break;
							}

							maxDelay = LogicMath.Max(combatComponent.m_attackDelay[0], maxDelay);
						}

						if (combatComponent.m_targets[0] == m_targets[i] || combatComponent.m_originalTarget == m_targets[i])
						{
							groupRetarget = false;
							break;
						}
					}

					if (groupRetarget)
					{
						if (maxDelay >= 1 && m_parent.IsFlying())
						{
							delay = LogicMath.Min(level.GetLiveGlobalManager().GetAirWardenRetargetingDelay(), maxDelay + 64);
						}

						retarget = true;
					}
				}

				if (m_master != null && m_master.IsValidTarget272())
				{
					if (!m_master.IsAlive() && m_parent.IsValidTarget272())
					{
						if (m_parent.GetData().GetDataType() == LogicDataType.PET)
						{
							m_master.RemoveSlave(m_parent);
							m_master = ActivateHeroDeathAbility();

							if (m_master != null)
							{
								m_master.AddSlave(m_parent);
							}
						}
						else
						{
							m_master = null;
						}

						i_value840 = 0;
						b_value1296 = false;

						if (m_targets[i] != null && m_targets[i].IsWall() &&
							(m_parent.IsFlying() || movementComponent.HasPermanentJumping() || m_originalTarget == null))
						{
							delay = 64;
							retarget = true;
						}
					}
					else if (!blocked && !ShouldTargetFriendlyUnits())
					{
						LogicGameObject target = m_originalTarget ?? m_targets[i];
						LogicGameObject masterTarget = m_master.GetCombatComponent().m_targets[0];

						bool preferMasterTarget = m_attackerData.GetPreferMasterTarget() || b_value1296;

						if (target != null && (masterTarget != target || GetPreferredTarget() != null || m_attackerData.GetPreferHeroes()) &&
							(m_hitTime[i] < 65 || !IsInRange(target, 100)))
						{
							int distance = i_value840 + movementComponent.GetAttackDist(target);
							bool outOfMasterRange = distance * distance < LogicGamePlayUtil.GetDistSqFromMaster(m_parent.IsFlying(), target, m_master);

							if (GetPreferredTarget() == null && !m_attackerData.GetPreferHeroes() && !preferMasterTarget)
							{
								if (target.IsWall() && (m_parent.IsFlying() || movementComponent.HasPermanentJumping() || m_originalTarget == null))
								{
									delay = 64;
									retarget = true;
								}
								else if (masterTarget != null && outOfMasterRange && CanAttackHeightCheck(masterTarget) && IsTargetValid(masterTarget) &&
										 IsReachable(masterTarget))
								{
									delay = 64;
									retarget = true;
								}
							}
							else
							{
								LogicTargetList targetList = GetTargetList(target);

								outOfMasterRange &= masterTarget != target;

								if (targetList == m_value288 || outOfMasterRange ||
									m_attackerData.GetPreferHeroes() && preferMasterTarget && targetList == m_targetList)
								{
									PopulateTargetLists(i, target, false);

									if (m_preferredTargetList.GetValue20() != 0 || outOfMasterRange && m_targetList.GetValue20() != 0)
									{
										delay = 64;
										retarget = true;
									}
								}
							}
						}
					}
				}

				if (retarget || forced || m_forceNewTarget[i])
				{
					StopLoopingAttackEffect(m_targets[i]);
					m_forceNewTarget[i] = false;
					b_value706 = false;
					m_targets[i] = null;
					m_originalTarget = null;
					m_targetGroup = null;
					m_attackDelay[i] = retarget || forced ? delay : LogicMath.Abs(m_parent.Rand(0)) % i_value716;
				}

				if (m_targets[i] != null)
				{
					LogicGameObject target = m_targets[i];

					int abortRangeMultiplier = level.GetLiveGlobalManager().GetAbortAttackAtRangeMultiplier();
					bool lost = false;

					if (abortRangeMultiplier >= 101 && (b_readyForAttack || m_attackCooldownOverride[0] >= 1) && i_waitIdleTime <= 0 &&
						(target.GetMovementComponent() != null && target.GetMovementComponent().GetMovementSystem().IsPushed() ||
						 movementComponent != null && movementComponent.GetMovementSystem().IsPushed()))
					{
						lost = !IsInRange(target, abortRangeMultiplier);
					}

					if (!IsTargetValid(target) || target.IsInvisible() && !ShouldTargetFriendlyUnits() ||
						m_originalTarget != null && !IsTargetValid(m_originalTarget))
					{
						lost = true;
					}

					if (lost)
					{
						StopLoopingAttackEffect(target);
						m_targets[i] = null;
						m_originalTarget = null;

						if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
						{
							if (((LogicCharacter)m_parent).GetCharacterData().IsUnderground())
							{
								m_hideTime[i] = m_parent.Rand(0) % globals.GetMinerHideTimeRandom() + globals.GetMinerHideTime();
							}
							else if (GetIsIncreasingDamage())
							{
								m_hideTime[i] = globals.GetInfernoDragonBeamCooldownTime();
							}

							if (!ShouldTargetFriendlyUnits() && !m_parent.IsHero())
							{
								m_attackDelay[i] = LogicMath.Abs(m_parent.Rand(0)) % 800 + 200;
							}
						}

						if (m_parent.IsHero() && m_parent.IsFlying() && level.GetLiveGlobalManager().GetAirWardenRetargetingDelay() >= 1)
						{
							int maxDelay = 0;

							for (int j = 0; j < m_targetGroups.Size(); j++)
							{
								LogicCombatComponent combatComponent = m_targetGroups[j].GetCombatComponent();

								if (combatComponent != null && !m_targetGroups[j].IsFullyFrozen() && !combatComponent.b_unk497 && combatComponent.m_targets[0] == null)
								{
									maxDelay = LogicMath.Max(combatComponent.m_attackDelay[0], maxDelay);
								}
							}

							if (maxDelay > 0)
							{
								m_attackDelay[i] = LogicMath.Min(level.GetLiveGlobalManager().GetAirWardenRetargetingDelay(), maxDelay + 64);
							}
						}
					}
				}

				if (m_hideTime[i] != 0 || m_attackDelay[i] != 0 || blocked)
				{
					continue;
				}

				if (m_targets[i] != null && !(ShouldTargetFriendlyUnits() && m_master != m_targets[i]) && !m_attackerData.IsMeteoriteGolemSmall())
				{
					continue;
				}

				if (m_value1288 != null && m_targets[i] != null)
				{
					LogicHitpointComponent hitpointComponent = m_targets[i].GetHitpointComponent();

					if (hitpointComponent != null && hitpointComponent.GetHitpoints() != hitpointComponent.GetMaxHitpoints() && !m_targets[i].IsInvisible())
					{
						return;
					}
				}

				if ((globals.RestartAttackTimerOnAreaDamageTurrets() || GetDamageRadius() == 0 || IsMovingObject()) &&
					(m_targets[i] == null || level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("DisableHealerRetargetingFix")))
				{
					m_hitTime[i] = 0;

					if (m_burstTime[i] != 0)
					{
						m_attackCooldownOverride[i] = GetCooldownSpeed();
					}

					m_burstTime[i] = 0;
				}

				m_originalTarget = null;
				SearchTarget(i, prevTarget, retarget);

				bool movingTarget = m_targets[i] != null && m_targets[i].GetMovementComponent() != null;
				bool reusablePath = m_targets[i] != null && movementComponent != null && movementComponent.IsCurrentPathReusable();

				if (reusablePath && GetAttackRange(level.GetLayoutIndex(), false) == m_attackerData.GetAttackRange(false) &&
					level.GetLiveGlobalManager().SkipRetargetingIfOldTargetIsValid() && m_targets[i] == oldTarget && IsTargetValid(m_targets[i]) &&
					!movingTarget && IsMovingObject())
				{
					m_forgetTargetTime[i] = globals.GetForgetTargetTime();
				}
				else if (m_targets[i] != null)
				{
					if (IsTargetValid(m_targets[i]))
					{
						if (movementComponent != null)
						{
							movementComponent.NewTargetFound();
						}

						i_totalTargets += 1;
					}
					else
					{
						StopLoopingAttackEffect(m_targets[i]);
						m_targets[i] = null;
					}
				}

				if (m_targets[i] == null && movementComponent != null)
				{
					movementComponent.NoTargetFound();
				}

				if (m_targets[i] == null)
				{
					m_hitTime[i] = 0;

					if (m_burstTime[i] != 0)
					{
						m_attackCooldownOverride[i] = GetCooldownSpeed();
					}

					m_burstTime[i] = 0;
				}

				m_attackDelay[i] = 500;
			}
		}

		public bool GetUnk596()
		{
			return b_unk596;
		}

		public LogicGameObject SelectWall()
		{
			if (m_parent.GetHitpointComponent().GetTeam() == 1)
			{
				return null;
			}

			LogicArrayList<LogicGameObject> gameObjects = m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
			LogicGameObject closestWall = GetBestWallToBreak(gameObjects);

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
					m_rangePosition.m_x = gameObject.GetMidX() - m_parent.GetMidX();
					m_rangePosition.m_y = gameObject.GetMidY() - m_parent.GetMidY();

					int lengthSquared = m_rangePosition.GetLengthSquared();

					if ((lengthSquared < minDistance || closestWall == null) && ((LogicBuilding)gameObject).IsConnectedWall())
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

			if (CanTrackMultipleTargets())
			{
				return true;
			}

			int layout = m_parent.GetLevel().GetLayoutIndex();

			if (flying && !GetTrackAirTargets(layout, false))
			{
				return false;
			}

			return flying || GetTrackGroundTargets(layout, false);
		}

		public bool IsAlerted()
		{
			return i_alertTime > 0;
		}

		public void StartAllianceAlert(LogicGameObject gameObject, LogicGameObject target)
		{
			if (GetPreferredTarget() == null || ((LogicCharacter)m_parent).GetCharacterData().GetForceRetaliation() ||
				m_attackerData.GetPreferredTargetNoTargeting())
			{
				if ((m_parent == target || i_alertTime <= 0) && (!LogicDataTables.GetGlobals().IgnoreAllianceAlertForNonValidTargets() ||
																		   IsTargetValid(gameObject) && CanAttackHeightCheck(gameObject)))
				{
					for (int i = 0; i < i_targetCount; i++)
					{
						if (m_targets[i] != null && m_targets[i].GetGameObjectType() == LogicGameObjectType.CHARACTER)
						{
							return;
						}
					}

					i_alertTime = 1000;
					b_alerted = true;
				}
			}
		}

		public void ObstacleToDestroy(LogicGameObject obstacle)
		{
			if (m_parent.GetMovementComponent().GetPreferredMovementTarget() != null)
			{
				SelectTarget(obstacle, 0);
			}
			else if (m_targets[0] == null || !IsInRange(m_targets[0], 100))
			{
				if (IsTargetValid(obstacle))
				{
					if (LogicDataTables.GetGlobals().RememberOriginalTarget() && m_originalTarget == null)
					{
						m_originalTarget = m_targets[0];
					}

					m_targets[0] = obstacle;

					if (obstacle.GetGameObjectType() == LogicGameObjectType.BUILDING)
					{
						((LogicBuilding)obstacle).AttachAttacker();
					}
				}
				else
				{
					m_attackDelay[0] = 2500;
					m_targets[0] = null;
				}
			}
		}

		public LogicGameObject GetBestWallToBreak(LogicArrayList<LogicGameObject> gameObjects)
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();

			if (globals.GetWallBreakerSmartCountLimit() == 0 || i_totalTargets >= globals.GetWallBreakerSmartRetargetLimit())
			{
				return null;
			}

			LogicArrayList<LogicGameObject> characters = m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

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

				m_rangePosition.m_x = gameObject.GetMidX() - m_parent.GetMidX();
				m_rangePosition.m_y = gameObject.GetMidY() - m_parent.GetMidY();

				int distance = m_rangePosition.GetLengthSquared();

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

			LogicMovementComponent movementComponent = m_parent.GetMovementComponent();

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
			if (!b_value685)
			{
				return;
			}

			if (i_waitIdleTime >= 1)
			{
				i_waitIdleTime -= 16;
				return;
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();
			bool reflectsDamage = m_attackerData.GetReflectsDamage();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(23))
			{
				reflectsDamage = specialAbilityComponent.GetReflectsDamage();
			}

			if (reflectsDamage)
			{
				m_hitTime[0] += (int)((long)(i_value1024 + 100) * m_parent.ScaleValueWithFreeze(16) * (i_attackSpeedBoost + 100) / 10000);
				return;
			}

			if (m_attackerData.GetTargetGroups() || b_unk596 || GetFightWithGroups())
			{
				LogicVector2 previousPosition = new LogicVector2(m_unk604.m_x, m_unk604.m_y);

				UpdateGroupTarget();

				if (m_targetGroups.Size() < 1)
				{
					return;
				}

				int targetGroupsRadius = b_unk596 || GetFightWithGroups() ? i_targetGroupsRadius : m_attackerData.GetTargetGroupsRadius();

				if (!IsMovingObject())
				{
					LogicVector2 step = new LogicVector2(m_unk604.m_x - previousPosition.m_x, m_unk604.m_y - previousPosition.m_y);
					int length = step.Normalize(30);

					if (length <= 2 * targetGroupsRadius && length >= 31)
					{
						m_unk604.Set(previousPosition.m_x + step.m_x, previousPosition.m_y + step.m_y);
					}
				}

				LogicMovementComponent movementComponent = m_parent.GetMovementComponent();

				if (b_unk596 && movementComponent != null && !movementComponent.IsInNotPassablePosition())
				{
					LogicVector2 pathEndPosition = movementComponent.GetMovementSystem().GetPathEndPosition();
					LogicVector2 position = new LogicVector2(pathEndPosition.m_x << 8, pathEndPosition.m_y << 8);

					if (position.GetDistanceSquaredTo(m_unk604.m_x, m_unk604.m_y) > 0x10000 &&
						m_parent.GetTileMap().GetNearestPassablePosition(m_unk604.m_x, m_unk604.m_y, m_unk604, 512))
					{
						movementComponent.MoveTo(m_unk604.m_x, m_unk604.m_y, false);
					}
				}
			}
			else if (HasFixedTargeting())
			{
				LogicBuilding building = (LogicBuilding)m_parent;
				int turnSpeed = building.GetTurnSpeed();

				if (turnSpeed >= 1 && b_readyForAttack)
				{
					building.SetDirection((1000 * building.GetDirection() + 16 * turnSpeed) % 360000);
				}
			}
		}

		public override void Tick()
		{
			UpdateChainedAttack(64);

			if (i_value1316 >= 1)
			{
				i_value1316 -= 1;
			}

			LogicGlobals globals = LogicDataTables.GetGlobals();
			LogicBattleLog battleLog = m_parent.GetLevel().GetBattleLog();
			LogicHitpointComponent hitpointComponent = m_parent.GetHitpointComponent();

			if (!b_value685)
			{
				bool activated = true;

				if (battleLog.GetDestructionPercentage() <= globals.GetHiddenBuildingAppearDestructionPercentage())
				{
					if (m_attackerData.GetActivateCombatOnDamageTaken() >= 1)
					{
						if (hitpointComponent != null)
						{
							activated = hitpointComponent.GetValue252() >= m_attackerData.GetActivateCombatOnDamageTaken();
						}
					}
					else if (m_attackerData.GetActivateAfterSeconds() >= 1 && hitpointComponent != null && hitpointComponent.GetTeam() == 1)
					{
						activated = i_value1328 >= 15 * m_attackerData.GetActivateAfterSeconds();

						if (battleLog.HasDeployedUnitsOrSpells())
						{
							i_value1328 += 1;
						}
					}
				}

				if (!activated || m_parent.GetLevel().GetValue1216() && m_parent == m_parent.GetLevel().GetGameObjectManager().GetTownHall() ||
					m_parent.GetDefenceUnitProduction() != null)
				{
					return;
				}

				b_value685 = true;
				i_waitIdleTime = m_attackerData.GetCombatActivationDelay();
				RefreshCharacterTargets();
				m_parent.GetListener()?.PlayEffect(m_attackerData.GetCombatActivationEffect());
			}

			if (i_waitIdleTime > 0)
			{
				return;
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();
			bool reflectsDamage = m_attackerData.GetReflectsDamage();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(23))
			{
				reflectsDamage = specialAbilityComponent.GetReflectsDamage();
			}

			if (reflectsDamage)
			{
				return;
			}

			int layout = m_parent.GetLevel().GetLayoutIndex();
			bool altAttackMode = m_useAltAttackMode[layout];

			i_targetCount = m_attackerData.GetNumMultiTargets(altAttackMode);

			if (!m_parent.IsAlive() || m_parent.IsHidden() || m_attackerData.GetAmmoCount() >= 1 && i_ammo == 0 || m_parent.IsFullyFrozen())
			{
				for (int i = 0; i < i_targetCount; i++)
				{
					m_targets[i] = null;
					m_hitTime[i] = 0;
					m_burstTime[i] = 0;
					m_damage2Time[i] = 0;

					if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						if (((LogicCharacter)m_parent).GetCharacterData().IsUnderground())
						{
							m_hideTime[i] = globals.GetMinerHideTime() + m_parent.Rand(0) % globals.GetMinerHideTimeRandom();
						}
						else if (GetIsIncreasingDamage())
						{
							m_hideTime[i] = globals.GetInfernoDragonBeamCooldownTime();
						}
					}
				}

				m_originalTarget = null;
				i_prepareSpeed = m_attackerData.GetPrepareSpeed();
				m_targetGroups.Clear();
				m_unk604.Set(0, 0);
				m_targetGroupPosition.Set(0, 0);
				m_targetGroup = null;

				// 0x100B44658 clears all slots on freeze, hiding, death or exhaustion.
				if (m_value200 != null && m_value200.GetLooping())
				{
					StopAttackEffect();
				}

				BoostTick();
				return;
			}

			int tickLength = GetTickLength();

			if (m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING && m_attackerData.GetWakeUpSpace() >= 1)
			{
				int wakeUpSpace = m_attackerData.GetWakeUpSpace();
				int previousHousingSpace = i_deployedHousingSpace;

				i_deployedHousingSpace = battleLog.GetDeployedHousingSpace();

				if (globals.GetAllianceUnitHousingCostMultiplierForTotal() < 100 && battleLog.GetCastedAllianceUnits().Size() >= 1)
				{
					i_deployedHousingSpace += 1;
				}

				if (i_deployedHousingSpace < wakeUpSpace)
				{
					return;
				}

				if (previousHousingSpace < wakeUpSpace)
				{
					GetParentListener()?.RefreshState();
				}

				int previousWakeUpTime = i_wakeUpTime;

				i_wakeUpTime = LogicMath.Max(previousWakeUpTime - tickLength, 0);

				if (previousWakeUpTime > tickLength)
				{
					return;
				}
			}

			RefreshTarget(false);

			int scaledTickLength = GetScaledAttackTickLength();

			if ((b_readyForAttack || m_attackCooldownOverride[0] >= 1) && i_waitIdleTime <= 0)
			{
				i_damageTime += tickLength;
			}

			i_alertTime = LogicMath.Max(i_alertTime - tickLength, 0);
			i_value836 = LogicMath.Max(i_value836 - tickLength, 0);

			bool hasTarget = false;

			for (int i = 0; i < i_targetCount; i++)
			{
				m_forgetTargetTime[i] = LogicMath.Max(m_forgetTargetTime[i] - tickLength, 0);
				m_attackDelay[i] = LogicMath.Max(m_attackDelay[i] - tickLength, 0);
				m_attackCooldownOverride[i] = LogicMath.Max(m_attackCooldownOverride[i] - scaledTickLength, 0);
				m_damage2Time[i] = LogicMath.Max(m_damage2Time[i] - scaledTickLength, 0);

				if (m_targets[i] != null)
				{
					hasTarget = true;
				}
			}

			if (m_targetGroups.Size() >= 1)
			{
				for (int i = 0; i < m_targetGroups.Size(); i++)
				{
					LogicGameObject gameObject = m_targetGroups[i];

					if (gameObject.IsAlive() && !gameObject.IsHidden() &&
						(ShouldTargetFriendlyUnits() || GetFightWithGroups() || !gameObject.IsInvisible()) &&
						(IsMovingObject() || IsInRange(gameObject, 100)) &&
						(gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER || !((LogicCharacter)gameObject).GetRecalled() ||
						 ((LogicCharacter)gameObject).GetValue394()))
					{
						continue;
					}

					m_targetGroups.Remove(i--);

					if (m_targetGroup == gameObject)
					{
						m_targetGroup = null;
					}
				}

				if (m_targetGroups.Size() == 0 && GetFightWithGroups() && m_targets[0] != null && m_targets[0].IsWall())
				{
					ForceNewTarget(-1, false);
				}
			}

			bool targetGroups = m_attackerData.GetTargetGroups();

			if (targetGroups ? m_targetGroups.Size() > 0 || m_burstTime[0] > 0 : hasTarget)
			{
				i_prepareSpeed = LogicMath.Max(i_prepareSpeed - tickLength, 0);
			}
			else
			{
				i_prepareSpeed = LogicMath.Min(i_prepareSpeed + tickLength, m_attackerData.GetPrepareSpeed());
			}

			bool wasReadyForAttack = b_readyForAttack;

			b_readyForAttack = false;

			if (m_attackerData.GetAmmoCount() >= 1 && i_ammoReloadingTime >= 1)
			{
				i_ammoReloadingTime -= 1;
			}

			// With fewer targets than beams the free beams go to the targets again, in turn.
			int[] hitCounts = new int[10];
			bool multiHitsTarget = CanTrackMultipleTargets() && m_attackerData.GetMultiHitsTarget();

			if (multiHitsTarget)
			{
				int remainingHits = m_attackerData.GetNumMultiTargets(false);
				bool hitAdded = true;

				while (remainingHits >= 1 && hitAdded)
				{
					hitAdded = false;

					for (int i = 0; i < i_targetCount; i++)
					{
						LogicGameObject target = m_targets[i];

						if (remainingHits >= 1 && (target != null && CanHitTarget(target) || m_attackerData.GetCustomTargetHitBuildingInRange()) &&
							IsTargetValid(target))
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

			for (int i = 0; i < i_targetCount; i++)
			{
				if (m_hideTime[i] >= 1)
				{
					m_hideTime[i] = LogicMath.Max(m_hideTime[i] - tickLength, 0);
				}

				bool attacksAround = m_attackerData.IsSelfAsAoeCenter() && m_attackerData.CanAttackWhileMoving();
				bool attackBlocked = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(48);

				if (attackBlocked || m_targets[i] == null && !attacksAround)
				{
					if (targetGroups && (m_targetGroups.Size() > 0 || m_burstTime[0] > 0 || m_hitTime[i] >= GetFiringSpeed()))
					{
						m_forgetTargetTime[i] = globals.GetForgetTargetTime();
						b_readyForAttack = true;

						if (i_prepareSpeed != 0 || m_attackCooldownOverride[i] != 0)
						{
							attackPending = true;
						}
						else
						{
							m_hitTime[i] += scaledTickLength;

							if (m_hitTime[i] < GetFiringSpeed())
							{
								attackPending = true;
							}
							else
							{
								int burstCount = altAttackMode ? m_attackerData.GetAltBurstCount() : GetBurstCount();
								int burstDelay = altAttackMode ? m_attackerData.GetAltBurstDelay() : GetBurstDelay();
								bool attackFinished = true;

								if (burstCount < 1 || burstDelay < 1)
								{
									Hit(i, newTarget);
								}
								else
								{
									m_hitTime[i] = GetFiringSpeed();

									int previousHits = (burstDelay - 1 + m_burstTime[i]) / burstDelay;

									m_burstTime[i] += scaledTickLength;

									int hits = (burstDelay - 1 + m_burstTime[i]) / burstDelay;

									if (hits > previousHits)
									{
										Hit(i, newTarget);
									}

									attackFinished = hits > previousHits && hits >= burstCount;
								}

								if (attackFinished)
								{
									m_attackCooldownOverride[i] = GetCooldownSpeed();
									m_hitTime[i] = LogicMath.Min(m_hitTime[i] - GetFiringSpeed(), GetFiringSpeed());
									m_burstTime[i] = 0;
									m_targetGroups.Clear();
									m_unk604.Set(-1, -1);
									m_targetGroupPosition.Set(-1, -1);
									m_targetGroup = null;
								}
							}
						}
					}
					else
					{
						m_hitTime[i] = 0;

						if (m_burstTime[i] != 0)
						{
							m_attackCooldownOverride[i] = GetCooldownSpeed();
						}

						m_burstTime[i] = 0;

						if (targetGroups)
						{
							m_unk604.Set(-1, -1);
							m_targetGroupPosition.Set(-1, -1);
						}
					}
				}
				else
				{
					bool canHitTarget = attacksAround || CanHitTarget(m_targets[i]) || m_attackerData.GetCustomTargetHitBuildingInRange();

					if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						LogicCharacter character = (LogicCharacter)m_parent;

						if (character.GetRecalled() && !character.GetValue394())
						{
							canHitTarget = false;
						}
					}

					if (canHitTarget && !wasReadyForAttack)
					{
						m_hitTime[i] = m_attackerData.GetNewTargetAttackDelay();
						newTarget = true;
					}

					if (!canHitTarget && m_hitTime[i] < 1)
					{
						m_hitTime[i] = 0;

						if (m_burstTime[i] != 0)
						{
							m_attackCooldownOverride[i] = GetCooldownSpeed();
						}

						m_burstTime[i] = 0;

						if (GetIsIncreasingDamage() && wasReadyForAttack)
						{
							i_damageTime = 0;

							specialAbilityComponent?.TargetingTimerReset();

							if (b_unk502)
							{
								i_damageLevelEffect = 0;
							}
						}
					}
					else
					{
						m_forgetTargetTime[i] = globals.GetForgetTargetTime();
						b_readyForAttack = true;

						if (i_prepareSpeed != 0 || m_attackCooldownOverride[i] != 0)
						{
							attackPending = true;
						}
						else
						{
							m_hitTime[i] += scaledTickLength;

							if (m_hitTime[i] < GetFiringSpeed())
							{
								attackPending = true;
							}
							else
							{
								int burstCount = altAttackMode ? m_attackerData.GetAltBurstCount() : GetBurstCount();
								int burstDelay = altAttackMode ? m_attackerData.GetAltBurstDelay() : GetBurstDelay();
								bool attackFinished = true;

								if (burstCount < 1 || burstDelay < 1)
								{
									if (multiHitsTarget)
									{
										for (int j = 0; j < hitCounts[i]; j++)
										{
											Hit(i, newTarget);
											multiHitDone = true;
										}
									}
									else
									{
										Hit(i, newTarget);
									}
								}
								else
								{
									m_hitTime[i] = GetFiringSpeed();

									int previousHits = (burstDelay - 1 + m_burstTime[i]) / burstDelay % (burstCount + 1);

									m_burstTime[i] += scaledTickLength;

									int hits = (burstDelay - 1 + m_burstTime[i]) / burstDelay % (burstCount + 1);

									if (hits > previousHits)
									{
										Hit(i, newTarget);
									}

									attackFinished = hits > previousHits && hits == burstCount;
								}

								if (attackFinished)
								{
									m_attackCooldownOverride[i] = GetCooldownSpeed();
									m_burstTime[i] = 0;
									m_hitTime[i] = canHitTarget ? LogicMath.Min(m_hitTime[i] - GetFiringSpeed(), GetFiringSpeed()) : 0;
								}
							}
						}
					}
				}

				if (m_damage2Time[i] == 0 && m_damage2X[i] >= 0)
				{
					int damage2 = m_attackerData.GetDamage2();
					int damage2Min = m_attackerData.GetDamage2Min();
					int damage2Radius = m_attackerData.GetDamage2Radius();

					if (damage2Radius >= 1)
					{
						int targetType = GetTrackAirTargets(layout, false) ? GetTrackGroundTargets(layout, false) ? 2 : 0 : 1;
						int immunityMask = damage2 < 0 ? 60 : 0;

						if (damage2Min >= 1 && damage2Min != damage2)
						{
							m_parent.GetLevel().AreaDamageFalloff(m_parent.GetGlobalID(), m_damage2X[i], m_damage2Y[i], damage2Radius, damage2, damage2Min,
																	   m_attackerData.GetDamage2FalloffStart(), m_attackerData.GetDamage2FalloffEnd(),
																	   GetDamageMultiplierTarget(), GetDamageMultiplierPercent(), null, hitpointComponent.GetTeam(), null,
																	   targetType, immunityMask, m_attackerData.GetPushback(), m_attackerData.GetPushbackTime(),
																	   m_attackerData.GetPushbackHousingLimit(), false, m_attackerData.GetHeroDamageMultiplier(), 0,
																	   m_parent, 0, 0, false, 0);
						}
						else
						{
							m_parent.GetLevel().AreaDamage(m_parent.GetGlobalID(), m_damage2X[i], m_damage2Y[i], damage2Radius, damage2,
																GetDamageMultiplierTarget(), GetDamageMultiplierPercent(), null, hitpointComponent.GetTeam(), null, targetType,
																immunityMask, m_attackerData.GetPushback(), m_attackerData.GetPushbackTime(),
																m_attackerData.GetPushbackHousingLimit(), false, m_attackerData.GetHeroDamageMultiplier(), 0,
																m_parent, 100, 0, 0, 0, false);
						}
					}

					m_damage2X[i] = -1;
					m_damage2Y[i] = -1;
				}
			}

			if (multiHitDone)
			{
				for (int i = 0; i < i_targetCount; i++)
				{
					m_attackCooldownOverride[i] = GetCooldownSpeed();
					m_burstTime[i] = 0;
					m_hitTime[i] = 0;
				}
			}

			if (!attackPending && b_alerted)
			{
				m_targets[0] = null;
				m_originalTarget = null;
				m_attackDelay[0] = 0;
				b_alerted = false;
			}

			if (m_attackerData.GetSummonTroop() != null && !m_attackerData.GetSpawnOnAttack())
			{
				i_summonCooldownTime = LogicMath.Max(i_summonCooldownTime - scaledTickLength, 0);
				i_value456 = LogicMath.Max(i_value456 - scaledTickLength, 0);
				b_unk497 = i_value456 > 0;

				if (i_value456 <= 0 && i_summonCooldownTime <= 0 && m_targets[0] != null &&
					((LogicCharacter)m_parent).GetSummonTroopCount() < m_attackerData.GetSummonLimit())
				{
					SpawnEventParams spawnEventParams = new SpawnEventParams(null, 0, 0);
					spawnEventParams.SetPosition(m_parent.GetMidX(), m_parent.GetMidY());

					m_parent.SpawnEvent(spawnEventParams);

					b_unk497 = true;
					i_value456 = m_attackerData.GetSummonTime();
					i_summonCooldownTime = m_attackerData.GetSummonCooldown();
					m_targets[0] = null;
					m_originalTarget = null;
					m_attackDelay[0] = i_value456;
				}
			}

			if (HasFixedTargeting())
			{
				i_value460 += scaledTickLength;

				if (i_value460 >= GetFiringSpeed())
				{
					int burstCount = GetBurstCount();

					b_readyForAttack = true;

					if (burstCount < 1)
					{
						Hit(0, false);
						i_value460 = 0;
					}
					else
					{
						int burstDelay = GetBurstDelay();
						int previousHits = (burstDelay - 1 + i_value464) / burstDelay % (burstCount + 1);

						i_value464 += scaledTickLength;

						int hits = (burstDelay - 1 + i_value464) / burstDelay % (burstCount + 1);

						if (hits > previousHits)
						{
							Hit(0, false);

							if (hits == burstCount)
							{
								b_readyForAttack = false;
								i_value464 = 0;
								i_value460 = 0;
							}
						}
					}

					LogicBuilding building = (LogicBuilding)m_parent;

					if (building.GetTurnSpeed() == 0)
					{
						int direction = building.GetDirection();

						building.SetDirection(1000 * ((direction + 180) % 360));
						Hit(0, false);

						if (i_hitCount % 6 == 0)
						{
							building.SetDirection(1000 * ((direction + 270) % 360));
						}
					}
				}
			}

			BoostTick();

			if (i_undergroundTime >= 1)
			{
				i_undergroundTime -= 1;

				if (m_parent.GetMovementComponent() != null && m_parent.GetMovementComponent().GetMovementSystem().NotMoving())
				{
					LogicCharacter character = (LogicCharacter)m_parent;

					if ((!character.GetRecalled() || character.GetValue394()) &&
						character.GetCharacterData().GetSpecialAbilityType() != LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG && character.GetSpawnIdleTime() == 0 &&
						(specialAbilityComponent == null || !specialAbilityComponent.HasOverrideActive(51)))
					{
						i_undergroundTime = 0;
					}
				}

				if (i_undergroundTime <= 0)
				{
					if (m_parent.GetData().GetName() == "Battle Drill")
					{
						LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetSpellByName("DrillerSurfacing", null), m_parent.GetLevel(),
																							   m_parent.GetVillageType(), m_parent.GetStage());

						spell.SetInitialPosition(m_parent.GetMidX(), m_parent.GetMidY());
						m_parent.GetGameObjectManager().AddGameObject(spell, -1);
					}

					if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						LogicCharacter character = (LogicCharacter)m_parent;
						LogicGameObject target = m_targets[0];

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
			if (m_parent.GetHitpointComponent().GetTeam() == 1 || i_alertTime > 0 || gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER)
			{
				return;
			}

			LogicArrayList<LogicGameObject> characters = m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
			LogicGlobals globals = LogicDataTables.GetGlobals();

			m_rangePosition.Set(m_parent.GetMidX(), m_parent.GetMidY());

			int alertRadius = globals.GetAllianceAlertRadius() * globals.GetAllianceAlertRadius();
			int attackerRadius = globals.GetCharVersusCharRadiusForAttacker() * globals.GetCharVersusCharRadiusForAttacker();

			for (int i = 0; i < characters.Size(); i++)
			{
				LogicGameObject character = characters[i];
				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

				if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || m_rangePosition.GetDistanceSquared(character.GetPosition()) >= alertRadius)
				{
					continue;
				}

				if (globals.AlertOnlyWhenCloseEnough())
				{
					// The radius around the attacker stays in place for the characters after this one.
					m_rangePosition.Set(gameObject.GetMidX(), gameObject.GetMidY());

					if (m_rangePosition.GetDistanceSquared(character.GetPosition()) >= attackerRadius)
					{
						continue;
					}
				}

				character.GetCombatComponent()?.StartAllianceAlert(gameObject, m_parent);
			}
		}

		public int GetDamageLevel()
		{
			int value = 0;

			if (b_unk502)
			{
				value = i_damageTime;
			}
			else if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				value = i_hitCount;
			}

			if (!GetIsIncreasingDamage() || m_attackerData.GetMultiTargets(m_useAltAttackMode[m_parent.GetLevel().GetLayoutIndex()]))
			{
				return 0;
			}

			if (value >= m_attackerData.GetSwitchTimeLv3())
			{
				return 2;
			}

			return value >= m_attackerData.GetSwitchTimeLv2() ? 1 : 0;
		}

		public int GetWakeUpTime()
		{
			return i_wakeUpTime;
		}

		public int GetDeployedHousingSpace()
		{
			return i_deployedHousingSpace;
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.COMBAT;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			if (b_hasAltAttackMode)
			{
				for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
				{
					LogicJSONBoolean attackModeObject = jsonObject.GetJSONBoolean(GetLayoutVariableNameAttackMode(i, false));
					m_useAltAttackMode[i] = attackModeObject != null && attackModeObject.IsTrue();

					LogicJSONBoolean draftAttackModeObject = jsonObject.GetJSONBoolean(GetLayoutVariableNameAttackMode(i, true));
					m_draftUseAltAttackMode[i] = draftAttackModeObject != null && draftAttackModeObject.IsTrue();
				}
			}

			if (m_attackerData.GetAmmoCount() > 0)
			{
				LogicJSONNumber ammoObject = jsonObject.GetJSONNumber("ammo");
				i_ammo = ammoObject != null ? ammoObject.GetIntValue() : 0;
			}

			if (m_attackerData.GetTargetingConeAngle() > 0)
			{
				for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
				{
					LogicJSONNumber aimAngleObject = jsonObject.GetJSONNumber(GetLayoutVariableNameAimAngle(i, false));
					m_aimAngle[i] = aimAngleObject != null ? aimAngleObject.GetIntValue() : 0;

					LogicJSONNumber draftAimAngleObject = jsonObject.GetJSONNumber(GetLayoutVariableNameAimAngle(i, true));
					m_draftAimAngle[i] = draftAimAngleObject != null ? draftAimAngleObject.GetIntValue() : 0;
				}
			}
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			if (b_hasAltAttackMode)
			{
				for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
				{
					LogicJSONBoolean attackModeObject = jsonObject.GetJSONBoolean(GetLayoutVariableNameAttackMode(i, false));
					m_useAltAttackMode[i] = attackModeObject != null ? attackModeObject.IsTrue() : i > 0 && m_useAltAttackMode[0];
				}
			}

			if (m_attackerData.GetAmmoCount() > 0)
			{
				i_ammo = loadState ? LogicJSONHelper.GetInt(jsonObject, "ammo", 0) : m_attackerData.GetAmmoCount();
			}

			if (m_attackerData.GetTargetingConeAngle() > 0)
			{
				for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
				{
					LogicJSONNumber aimAngleObject = jsonObject.GetJSONNumber(GetLayoutVariableNameAimAngle(i, false));
					m_aimAngle[i] = aimAngleObject != null ? aimAngleObject.GetIntValue() : i > 0 ? m_aimAngle[0] : 0;
				}
			}
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			LogicLevel level = m_parent.GetLevel();

			if (b_hasAltAttackMode)
			{
				for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
				{
					if (level.IsLayoutLocked(i))
					{
						continue;
					}

					jsonObject.Put(GetLayoutVariableNameAttackMode(i, false), new LogicJSONBoolean(m_useAltAttackMode[i]));
					jsonObject.Put(GetLayoutVariableNameAttackMode(i, true), new LogicJSONBoolean(m_draftUseAltAttackMode[i]));
				}
			}

			if (i_ammo > 0)
			{
				jsonObject.Put("ammo", new LogicJSONNumber(i_ammo));
			}

			if (m_attackerData.GetTargetingConeAngle() > 0)
			{
				for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
				{
					if (level.IsLayoutLocked(i))
					{
						continue;
					}

					jsonObject.Put(GetLayoutVariableNameAimAngle(i, false), new LogicJSONNumber(m_aimAngle[i]));
					jsonObject.Put(GetLayoutVariableNameAimAngle(i, true), new LogicJSONNumber(m_draftAimAngle[i]));
				}
			}
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			if (b_hasAltAttackMode)
			{
				jsonObject.Put(GetLayoutVariableNameAttackMode(0, false), new LogicJSONBoolean(m_useAltAttackMode[layoutId]));
			}

			if (saveState && i_ammo >= 1)
			{
				jsonObject.Put("ammo", new LogicJSONNumber(i_ammo));
			}

			if (m_attackerData.GetTargetingConeAngle() > 0)
			{
				jsonObject.Put(GetLayoutVariableNameAimAngle(0, false), new LogicJSONNumber(m_aimAngle[layoutId]));
			}
		}

		public string GetLayoutVariableNameAttackMode(int idx, bool draftMode)
		{
			switch (idx)
			{
				case 0:
					return draftMode ? "attack_mode_draft" : "attack_mode";
				case 1:
					return draftMode ? "attack_mode_draft_war" : "attack_mode_war";
				case 2:
					return draftMode ? "attack_mode_d2" : "attack_mode2";
				case 3:
					return draftMode ? "attack_mode_d3" : "attack_mode3";
				case 4:
					return draftMode ? "attack_mode_d4" : "attack_mode4";
				case 5:
					return draftMode ? "attack_mode_d5" : "attack_mode5";
				case 6:
					return draftMode ? "attack_mode_dchal" : "attack_mode_chal";
				case 7:
					return draftMode ? "attack_mode_draft_arrw" : "attack_mode_arrw";
				case 8:
					return draftMode ? "attack_mode_d8" : "attack_mode8";
				case 9:
					return draftMode ? "attack_mode_d9" : "attack_mode9";
				case 10:
					return draftMode ? "attack_mode_d10" : "attack_mode10";
				case 11:
					return draftMode ? "attack_mode_d11" : "attack_mode11";
				case 12:
					return draftMode ? "attack_mode_leg_d" : "attack_mode_leg";
				default:
					Debugger.Error("Layout index out of bounds");
					return draftMode ? "attack_mode_draft" : "attack_mode";
			}
		}

		public string GetLayoutVariableNameAimAngle(int idx, bool draftMode)
		{
			switch (idx)
			{
				case 0:
					return draftMode ? "aim_angle_draft" : "aim_angle";
				case 1:
					return draftMode ? "aim_angle_draft_war" : "aim_angle_war";
				case 2:
					return draftMode ? "aim_angle_d2" : "aim_angle2";
				case 3:
					return draftMode ? "aim_angle_d3" : "aim_angle3";
				case 4:
					return draftMode ? "aim_angle_d4" : "aim_angle4";
				case 5:
					return draftMode ? "aim_angle_d5" : "aim_angle5";
				case 6:
					return draftMode ? "aim_angle_dchal" : "aim_angle5_chal";
				case 7:
					return draftMode ? "aim_angle_draft_arrw" : "aim_angle_arrw";
				case 8:
					return draftMode ? "aim_angle_d8" : "aim_angle8";
				case 9:
					return draftMode ? "aim_angle_d9" : "aim_angle9";
				case 10:
					return draftMode ? "aim_angle_d10" : "aim_angle10";
				case 11:
					return draftMode ? "aim_angle_d11" : "aim_angle11";
				case 12:
					return draftMode ? "aim_angle_leg_d" : "aim_angle_leg";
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
					((LogicCharacter)gameObject).GetCharacterData().IsSecondaryTroop() && ((LogicCharacter)gameObject).GetSummoner() == target)
				{
					return true;
				}

				return data == target;
			}

			LogicBuildingData buildingData = (LogicBuildingData)data;

			if (((LogicBuildingClassData)target).IsAnyBuilding() && !gameObject.IsWall())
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

				return combatComponent != null && combatComponent.b_value685;
			}

			return false;
		}

		internal int GetValue1272()
		{
			return i_value1272;
		}

		internal void SetValue1272(int value)
		{
			i_value1272 = value;
		}

		public LogicGameObject GetMaster()
		{
			return m_master;
		}

		/// <summary>The building whose LogicDefenceUnitProductionComponent created this unit.</summary>
		public LogicGameObject GetValue1288()
		{
			return m_value1288;
		}

		public void SetValue1288(LogicGameObject gameObject)
		{
			m_value1288 = gameObject;
		}

		public int Noise(int value)
		{
			return m_parent.Rand(value);
		}

		public bool GetIsIncreasingDamage()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(20))
			{
				return specialAbilityComponent.GetIncreasingDamage();
			}

			return m_attackerData.IsIncreasingDamage();
		}

		public int GetTickLength()
		{
			return m_parent.ScaleValueWithFreeze(64);
		}

		public int GetScaledAttackTickLength()
		{
			return (i_value1024 + 100) * m_parent.ScaleValueWithFreeze(64) * (i_attackSpeedBoost + i_value1164 + 100) / 10000;
		}

		public bool ShouldTargetFriendlyUnits()
		{
			return GetDamage(0) <= 0 && m_attackerData.GetShockwavePushStrength() == 0 && m_attackerData.GetDamage2() < 1;
		}

		public bool IsMovingObject()
		{
			LogicMovementComponent movementComponent = m_parent.GetMovementComponent();

			return movementComponent != null && movementComponent.GetMovementSystem().GetValue136() > 0;
		}

		public bool IsInRange(LogicGameObject gameObject, int percentage)
		{
			int layout = m_parent.GetLevel().GetLayoutIndex();
			int targetingConeAngle = m_attackerData.GetTargetingConeAngle();
			int aimAngle = targetingConeAngle != 0 ? m_aimAngle[layout] : 0;

			GetDistanceSquaredAndAngleTo(gameObject, m_rangePosition);

			int distanceSquared = m_rangePosition.m_x;
			int angle = m_rangePosition.m_y;

			if (m_parent.IsFlying() || gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				int minAttackRange = GetMinAttackRange();

				if (distanceSquared < minAttackRange * minAttackRange)
				{
					return false;
				}

				int hitBoxRadius = 256;

				if (!LogicDataTables.GetGlobals().ConstantHitBoxRadiusForFlyingUnits() && m_parent.IsFlying())
				{
					hitBoxRadius = LogicMath.Max(gameObject.GetWidthInTiles() - gameObject.PassableSubtilesAtEdge(), 2) << 8;
				}

				int attackRange = (GetAttackRange(layout, false) + hitBoxRadius) * percentage / 100;

				if (distanceSquared > attackRange * attackRange)
				{
					return false;
				}

				int damageRadius = m_attackerData.GetDamageRadius();

				if (m_attackerData.IsSelfAsAoeCenter() && attackRange > damageRadius && m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicVector2 position = m_parent.GetMovementComponent()?.GetMovementSystem().GetPosition();

					int x = position != null ? position.m_x : m_parent.GetMidX();
					int y = position != null ? position.m_y : m_parent.GetMidY();

					LogicGamePlayUtil.GetClosestPointInObject(x, y, gameObject, m_rangePosition);

					if (m_rangePosition.GetDistanceSquaredTo(x, y) > damageRadius * damageRadius)
					{
						return false;
					}
				}
			}
			else
			{
				int attackRange = GetAttackRange(layout, false) * percentage / 100;

				if (distanceSquared > attackRange * attackRange)
				{
					return false;
				}
			}

			return targetingConeAngle < 1 || LogicMath.GetAngleBetween(angle, LogicMath.NormalizeAngle180(aimAngle)) <= targetingConeAngle / 2;
		}

		public void GetDistanceSquaredAndAngleTo(LogicGameObject gameObject, LogicVector2 distanceSquaredAndAngle)
		{
			LogicVector2 position = m_parent.GetMovementComponent()?.GetMovementSystem().GetPosition();

			int x = position != null ? position.m_x : m_parent.GetMidX();
			int y = position != null ? position.m_y : m_parent.GetMidY();

			int distanceSquared;
			int distanceX;
			int distanceY;

			if (m_parent.IsFlying() || gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				distanceSquared = m_parent.GetDistanceSquaredTo(gameObject);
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

			int angle = m_attackerData.GetTargetingConeAngle() >= 1 ? LogicMath.NormalizeAngle180(LogicMath.GetAngle(distanceX, distanceY)) : 0;

			distanceSquaredAndAngle.Set(distanceSquared, angle);
		}

		public int GetDistanceSquaredTo(LogicGameObject gameObject)
		{
			if (m_parent.IsFlying() || gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				return m_parent.GetDistanceSquaredTo(gameObject);
			}

			int midX = m_parent.GetMidX();
			int midY = m_parent.GetMidY();

			LogicGamePlayUtil.GetClosestPointInObject(midX, midY, gameObject, m_rangePosition);

			return m_rangePosition.GetDistanceSquaredTo(midX, midY);
		}

		public int GetMinAttackRange()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(1))
			{
				return specialAbilityComponent.GetMinAttackRange();
			}

			return m_attackerData.GetMinAttackRange();
		}

		public bool AttacksTowardsTarget()
		{
			if (!m_parent.IsSiegeMachine())
			{
				return false;
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(41) || m_attackerData.IsPenetratingProjectile();
		}

		public void ForceNewTarget(int maxNoise, bool value706)
		{
			LogicData preferredTarget = GetPreferredTarget();

			if (preferredTarget == null || preferredTarget.GetDataType() != LogicDataType.BUILDING_CLASS || !((LogicBuildingClassData)preferredTarget).IsWall())
			{
				b_value706 = value706;
				i_value716 = maxNoise < 0 ? LogicDataTables.GetGlobals().GetForceNewTargetDefaultMaxNoise() : maxNoise;

				if (!value706)
				{
					m_forceNewTarget[0] = true;
				}
			}
		}

		public bool FindGroups(bool friendly)
		{
			int radius = b_unk596 || GetFightWithGroups() ? i_targetGroupsRadius : m_attackerData.GetTargetGroupsRadius();
			int tileSize = LogicMath.Max(2 * radius / 5, 1);
			int tileCount = 25600 / tileSize;

			if (25600 % tileSize > tileSize / 3)
			{
				tileCount += 1;
			}

			m_targetGroupWeights.Clear();
			m_targetGroupWeights.EnsureCapacity(tileCount * tileCount);

			for (int i = 0; i < tileCount * tileCount; i++)
			{
				m_targetGroupWeights.Add(0);
			}

			m_targetGroups.Clear();
			m_targetGroups.EnsureCapacity(20);

			if (friendly)
			{
				m_groupEnemyFilter.PassFriendlyOnly(m_parent);
			}
			else
			{
				m_groupEnemyFilter.PassEnemyOnly(m_parent);
			}

			m_targetGroupEnemyList.Clear();
			m_parent.GetGameObjectManager().GetGameObjects(m_targetGroupEnemyList, m_groupEnemyFilter);

			int range = m_attackerData.GetTargetGroupsRange();
			int groupSize = 2 * radius / tileSize;
			int maxTileWeight = 0;

			for (int i = 0; i < m_targetGroupEnemyList.Size(); i++)
			{
				LogicGameObject gameObject = m_targetGroupEnemyList[i];

				if (gameObject == m_parent || gameObject.IsHidden() || gameObject.IsInvisible() && !friendly || !gameObject.IsAlive() || !CanAttackHeightCheck(gameObject) ||
					friendly && gameObject.GetCombatComponent() != null && gameObject.GetCombatComponent().ShouldTargetFriendlyUnits())
				{
					continue;
				}

				int weight = 1;

				if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacter character = (LogicCharacter)gameObject;

					if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
					{
						continue;
					}

					weight = GetFightWithGroups() ? character.GetCharacterData().GetFriendlyGroupWeight() : character.GetCharacterData().GetEnemyGroupWeight();
				}

				if (!IsMovingObject() && !IsInRange(gameObject, 100))
				{
					continue;
				}

				int midX = gameObject.GetMidX();
				int midY = gameObject.GetMidY();

				if (range != 0)
				{
					int distanceX = m_parent.GetMidX() - midX;
					int distanceY = m_parent.GetMidY() - midY;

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

				m_targetGroupWeights[tileIdx] += weight;

				if (m_targetGroupWeights[tileIdx] > maxTileWeight)
				{
					maxTileWeight = m_targetGroupWeights[tileIdx];
				}
			}

			if (maxTileWeight == 0)
			{
				return false;
			}

			if (m_targetGroupWeightMultiplier.Size() == 0)
			{
				m_targetGroupWeightMultiplier.EnsureCapacity(groupSize * groupSize);

				int halfTileSize = tileSize >> 1;
				int halfGroupSize = (groupSize * tileSize) >> 1;

				if (IsMovingObject())
				{
					for (int i = 0; i < groupSize; i++)
					{
						int distanceY = halfTileSize - halfGroupSize + tileSize * i;

						for (int j = 0; j < groupSize; j++)
						{
							int distanceX = halfTileSize - halfGroupSize + tileSize * j;
							int distance = LogicMath.Clamp(radius - LogicMath.Sqrt(distanceX * distanceX + distanceY * distanceY), -halfTileSize, halfTileSize);

							m_targetGroupWeightMultiplier.Add(100 * (distance + halfTileSize) / (2 * halfTileSize));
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

							m_targetGroupWeightMultiplier.Add(100 * LogicMath.Max(radius - LogicMath.Sqrt(distanceX * distanceX + distanceY * distanceY), 0) / radius);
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
			int minWeight = m_attackerData.GetTargetGroupsMinWeight();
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
							int tileWeight = m_targetGroupWeights[j + l + (i + k) * tileCount];

							weight += tileWeight;
							score += m_targetGroupWeightMultiplier[l + k * groupSize] * tileWeight;
						}
					}

					if (weight < minWeight)
					{
						continue;
					}

					if (1000 * score > maxScore)
					{
						int distanceX = tileSize * groupSize / -2 - tileSize * j + m_parent.GetMidX();
						int distanceY = tileSize * groupSize / -2 - tileSize * i + m_parent.GetMidY();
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

			for (int i = 0; i < m_targetGroupEnemyList.Size(); i++)
			{
				LogicGameObject gameObject = m_targetGroupEnemyList[i];

				if (gameObject == m_parent || gameObject.IsHidden() || gameObject.IsInvisible() && !friendly || !gameObject.IsAlive() || !CanAttackHeightCheck(gameObject) ||
					friendly && gameObject.GetCombatComponent() != null && gameObject.GetCombatComponent().ShouldTargetFriendlyUnits())
				{
					continue;
				}

				int weight = 1;

				if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacter character = (LogicCharacter)gameObject;

					if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
					{
						continue;
					}

					weight = GetFightWithGroups() ? character.GetCharacterData().GetFriendlyGroupWeight() : character.GetCharacterData().GetEnemyGroupWeight();
				}

				int midX = gameObject.GetMidX();
				int midY = gameObject.GetMidY();

				if (midX >= startX && midX <= endX && midY >= startY && midY <= endY && (IsMovingObject() || IsInRange(gameObject, 100)))
				{
					m_targetGroups.Add(gameObject);
					totalWeight += weight;
				}
			}

			if (totalWeight >= minWeight)
			{
				UpdateGroupTarget();
				return m_targetGroups.Size() != 0;
			}

			m_targetGroups.Clear();
			return false;
		}

		public int GetCooldownSpeed()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(2))
			{
				return specialAbilityComponent.GetCooldownSpeed();
			}

			return m_attackerData.GetAttackCooldownOverride();
		}

		public bool GetFightWithGroups()
		{
			LogicHitpointComponent hitpointComponent = m_parent.GetHitpointComponent();

			if (hitpointComponent != null && hitpointComponent.GetTeam() == 1)
			{
				return false;
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(33))
			{
				return specialAbilityComponent.GetFightWithGroups();
			}

			return b_attackWithGroups;
		}

		public void SetMaster(LogicGameObject master, int value840, bool value1296)
		{
			if (master == null && m_parent.GetData().GetDataType() == LogicDataType.PET)
			{
				if (m_master != null)
				{
					m_master.RemoveSlave(m_parent);
				}

				master = ActivateHeroDeathAbility();
			}

			m_master = master;

			if (master != null)
			{
				master.AddSlave(m_parent);
			}

			i_value840 = value840;
			b_value1296 = value1296;
		}

		public LogicTargetList GetTargetList(LogicGameObject gameObject)
		{
			if ((m_attackerData.GetPreferMasterTarget() || b_value1296) && m_attackerData.GetPreferHeroes())
			{
				if (gameObject.IsHero())
				{
					return m_preferredTargetList;
				}

				if (m_master == null)
				{
					return m_value288;
				}

				if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					return m_preferredTargetList;
				}

				return m_master.GetCombatComponent().m_targets[0] == gameObject ? m_targetList : m_value288;
			}

			LogicData preferredTarget = GetPreferredTarget();

			if (preferredTarget != null && preferredTarget.GetDataType() == LogicDataType.BUILDING)
			{
				if (IsPreferredTarget(gameObject))
				{
					return m_preferredTargetList;
				}

				return LogicCombatComponent.IsPreferredTarget(((LogicBuildingData)preferredTarget).GetBuildingClass(), gameObject) ? m_targetList : m_value288;
			}

			return IsPreferredTarget(gameObject) ? m_targetList : m_value288;
		}

		public LogicGameObject PopulateTargetLists(int idx, LogicGameObject prevTarget, bool stickToPrevTarget)
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();
			LogicMovementComponent movementComponent = m_parent.GetMovementComponent();

			bool simpleSelect = !globals.MorePreciseTargetSelection() || globals.MovingUnitsUseSimpleSelect() && movementComponent != null;
			bool wallBreaker = IsWallBreaker();

			m_value288.Clear();
			m_targetList.Clear();
			m_preferredTargetList.Clear();
			m_enemyList.Clear();

			if (m_attackerData.IsMeteoriteGolemSmall())
			{
				LogicGameObjectFilter filter = new LogicGameObjectFilter();

				filter.AddObjectData(m_parent.GetData());
				filter.PassFriendlyOnly(m_parent);

				m_parent.GetGameObjectManager().GetGameObjects(m_enemyList, filter);

				filter.Destruct();

				for (int i = 0; i < m_enemyList.Size(); i++)
				{
					LogicGameObject gameObject = m_enemyList[i];

					if (gameObject == m_parent || !gameObject.IsAlive() || gameObject.IsHidden() || !CanAttackHeightCheck(gameObject))
					{
						continue;
					}

					LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

					if (hitpointComponent == null || gameObject.GetData() != m_parent.GetData() ||
						hitpointComponent.GetTeam() != m_parent.GetHitpointComponent().GetTeam())
					{
						continue;
					}

					LogicCharacter character = (LogicCharacter)gameObject;
					LogicCombatComponent combatComponent = character.GetCombatComponent();

					if (((LogicCharacter)m_parent).GetIsClonedUnit() || character.GetIsClonedUnit() || character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 ||
						combatComponent.i_undergroundTime > 0 || combatComponent.m_value1288 != null || !IsReachable(character))
					{
						continue;
					}

					if (!character.GetMovementComponent().IsInNotPassablePosition() || IsInRange(character, 100))
					{
						m_targetList.AddCandidate(character, GetDistanceSquaredTo(character));
					}
				}

				if (m_targetList.GetValue20() >= 1)
				{
					return null;
				}
			}

			m_parent.GetGameObjectManager().GetGameObjects(m_enemyList, m_enemyFilter);

			if (m_value1288 != null)
			{
				LogicCombatComponent combatComponent = m_value1288.GetCombatComponent();

				for (int i = 0; i < m_enemyList.Size(); i++)
				{
					LogicGameObject gameObject = m_enemyList[i];

					if (gameObject.IsHidden() || gameObject.IsInvisible() || !CanAttackHeightCheck(gameObject) ||
						gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER || gameObject == m_parent || !gameObject.IsAlive() || gameObject.IsWall())
					{
						continue;
					}

					LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

					if (hitpointComponent == null || hitpointComponent.IsDamagedRecently(globals.GetAllowRepairAfterDamageTicks()) ||
						hitpointComponent.GetHitpoints() == hitpointComponent.GetMaxHitpoints())
					{
						continue;
					}

					if (gameObject == m_value1288)
					{
						m_targetList.AddCandidate(gameObject, GetDistanceSquaredTo(gameObject));
					}
					else if (combatComponent != null)
					{
						int distanceSquared = combatComponent.GetDistanceSquaredTo(gameObject);
						int attackRange = combatComponent.GetAttackRange(0, false);

						if (distanceSquared <= attackRange * attackRange)
						{
							m_value288.AddCandidate(gameObject, GetDistanceSquaredTo(gameObject));
						}
					}
				}

				return null;
			}

			for (int i = 0; i < m_enemyList.Size(); i++)
			{
				LogicGameObject gameObject = m_enemyList[i];

				if (gameObject.IsHidden() || gameObject.IsInvisible() && !ShouldTargetFriendlyUnits() || !CanAttackHeightCheck(gameObject))
				{
					continue;
				}

				if (!wallBreaker && gameObject.IsWall() &&
					(m_master == null || m_master.GetCombatComponent().m_targets[0] != gameObject || ShouldTargetFriendlyUnits()))
				{
					continue;
				}

				if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacter character = (LogicCharacter)gameObject;
					LogicCombatComponent combatComponent = character.GetCombatComponent();

					if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 ||
						combatComponent != null && (combatComponent.i_undergroundTime > 0 || combatComponent.m_value1288 != null) || !IsReachable(character))
					{
						continue;
					}

					if (IsMovingObject() && character.GetMovementComponent() != null && character.GetMovementComponent().IsInNotPassablePosition() &&
						!movementComponent.IsFlying() && !movementComponent.IsUnderground() && !movementComponent.GetValue410() && !IsInRange(character, 100) &&
						!(character.IsHero() && m_attackerData.GetPreferHeroes()))
					{
						continue;
					}
				}

				bool targeted = false;

				for (int j = 0; j < i_targetCount; j++)
				{
					if (j != idx && m_targets[j] == gameObject)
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
					int distanceX = (gameObject.GetMidX() - m_parent.GetMidX()) >> 9;
					int distanceY = (gameObject.GetMidY() - m_parent.GetMidY()) >> 9;

					cost = distanceX * distanceX + distanceY * distanceY;
				}
				else if (globals.ConstantHitBoxRadiusForFlyingUnits() || !m_parent.IsFlying() || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
				{
					cost = GetDistanceSquaredTo(gameObject);
				}
				else
				{
					int distance = LogicMath.Max(LogicMath.GetRadius(m_parent.GetMidX() - gameObject.GetMidX(), m_parent.GetMidY() - gameObject.GetMidY()) +
												 ((gameObject.PassableSubtilesAtEdge() - gameObject.GetWidthInTiles()) << 8), 0);
					cost = distance * distance;
				}

				int minerTargetRandomPercentage = globals.GetMinerTargetRandomPercentage();

				if (minerTargetRandomPercentage >= 1 && m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
					((LogicCharacter)m_parent).GetCharacterData().IsUnderground() && i_hitCount >= 1)
				{
					cost += m_random.Rand(minerTargetRandomPercentage) * (cost / -100);
				}

				if (i_searchRadius >= 1 && movementComponent != null)
				{
					LogicGameObject baseBuilding = movementComponent.GetBaseBuilding();

					if (baseBuilding != null)
					{
						m_rangePosition.m_x = gameObject.GetMidX() - baseBuilding.GetMidX();
						m_rangePosition.m_y = gameObject.GetMidY() - baseBuilding.GetMidY();

						if (m_rangePosition.GetLengthSquared() > (i_searchRadius << 9) * (i_searchRadius << 9))
						{
							continue;
						}
					}

					if (!m_parent.IsHero())
					{
						m_rangePosition.m_x = gameObject.GetMidX() - m_parent.GetMidX();
						m_rangePosition.m_y = gameObject.GetMidY() - m_parent.GetMidY();

						int searchRadius = globals.GetClanDefenderSearchRadius() << 9;

						if (m_rangePosition.GetLengthSquared() > searchRadius * searchRadius)
						{
							continue;
						}
					}
				}

				if ((GetMinAttackRange() > 0 || m_attackerData.GetTargetingConeAngle() >= 1) && !IsInRange(gameObject, 100))
				{
					continue;
				}

				if (!ShouldTargetFriendlyUnits())
				{
					if (gameObject == prevTarget && stickToPrevTarget && gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
					{
						return gameObject;
					}

					UpdateTargetLists(gameObject, cost);
				}
				else if (gameObject != m_parent && gameObject.IsAlive())
				{
					LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

					if (hitpointComponent != null && (hitpointComponent.GetHitpoints() != hitpointComponent.GetMaxHitpoints() || hitpointComponent.IsDamagedRecently(30)))
					{
						m_targetList.AddCandidate(gameObject, cost);
					}
					else
					{
						m_value288.AddCandidate(gameObject, cost);
					}
				}
			}

			return null;
		}

		public bool IsReachable(LogicGameObject gameObject)
		{
			if (gameObject.IsFlying() && IsMovingObject() && !m_parent.IsFlying())
			{
				LogicMovementComponent movementComponent = m_parent.GetMovementComponent();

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
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(18))
			{
				return specialAbilityComponent.GetDamageRadius(0);
			}

			return m_attackerData.GetDamageRadius();
		}

		public void SearchTarget(int idx, LogicGameObject prevTarget, bool forced)
		{
			if (m_targetOverride != null && m_targetOverride.IsAlive())
			{
				SelectTarget(m_targetOverride, idx);
				return;
			}

			if (b_value1312 || i_value1316 > 0)
			{
				return;
			}

			if (m_value1320 != null)
			{
				SetMovementOverride(m_value1320.m_x, m_value1320.m_y);
				return;
			}

			if (GetFightWithGroups() && SearchFightWithGroupsTarget(idx, prevTarget))
			{
				return;
			}

			if (HasFixedTargeting())
			{
				return;
			}

			if (m_value1288 != null)
			{
				if (b_value710)
				{
					return;
				}

				LogicLevel level = m_parent.GetLevel();

				if (level.GetGameMode().IsInAttackPreparationMode())
				{
					LogicWorkerManager workerManager = level.GetWorkerManagerById(0);
					LogicGameObject workerTarget = workerManager != null ? workerManager.GetWorkerTarget(m_value1288) : null;

					if (workerTarget != null && workerTarget.GetGameObjectType() != LogicGameObjectType.VILLAGE_OBJECT)
					{
						SelectTarget(workerTarget, idx);
						return;
					}
				}
			}
			else if (ShouldTargetFriendlyUnits())
			{
				if (m_master != null && m_master.IsValidTarget272())
				{
					if (CanAttackHeightCheck(m_master))
					{
						SelectTarget(m_master, idx);
						return;
					}

					m_master = null;
				}

				if (LogicDataTables.GetGlobals().UseSmarterHealer())
				{
					LogicGameObject healTarget = SelectHealTarget();

					if (healTarget != null && IsTargetValid(healTarget))
					{
						SelectTarget(healTarget, idx);
					}

					return;
				}
			}

			if (m_attackerData.GetPreferredTargetNoTargeting() && m_master == null)
			{
				LogicGameObject closestTarget = SelectClosestTargetGO();

				if (closestTarget != null && IsTargetValid(closestTarget))
				{
					SelectTarget(closestTarget, idx);
					return;
				}
			}

			if (IsWallBreaker())
			{
				LogicGameObject wall = SelectWall();

				if (wall != null && IsTargetValid(wall))
				{
					SelectTarget(wall, idx);
					return;
				}
			}

			LogicGameObject target = PopulateTargetLists(idx, prevTarget, LogicDataTables.GetGlobals().StickToTargetedBuildingWhenForcingRetarget() && forced);

			if (target == null)
			{
				target = m_preferredTargetList.EvaluateTargets(this);

				if (target == null || !IsMovingObject() && !IsInRange(target, 100))
				{
					target = m_targetList.EvaluateTargets(this);

					if (target == null || !IsMovingObject() && !IsInRange(target, 100))
					{
						target = m_value288.EvaluateTargets(this);
					}
				}
			}

			SelectTarget(target, idx);
		}

		public int GetTotalAttackTimer(int idx)
		{
			if (m_attackCooldownOverride[idx] >= 1)
			{
				return GetTotalAttackTime() - m_attackCooldownOverride[idx];
			}

			if (!b_readyForAttack)
			{
				return 0;
			}

			return HasFixedTargeting() ? i_value464 : m_hitTime[idx];
		}

		public int GetTotalAttackTime()
		{
			return HasFixedTargeting() ? GetBurstDelay() * GetBurstCount() : GetTotalAttackSpeed();
		}

		public bool HasFixedTargeting()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			return specialAbilityComponent != null && specialAbilityComponent.HasFixedTargeting();
		}

		public int GetBurstCount()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(57))
			{
				return specialAbilityComponent.GetBurstCount(0);
			}

			return m_attackerData.GetBurstCount();
		}

		public int GetBurstDelay()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(58))
			{
				return specialAbilityComponent.GetBurstDelay();
			}

			return m_attackerData.GetBurstDelay();
		}

		public int GetFiringSpeed()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(3))
			{
				return specialAbilityComponent.GetFiringSpeed();
			}

			return m_useAltAttackMode[m_parent.GetLevel().GetLayoutIndex()] ? m_attackerData.GetAltAttackSpeed() : m_attackerData.GetAttackSpeed();
		}

		public void UpdateChainedAttack(int ms)
		{
			if (m_value1176.Size() == 0)
			{
				return;
			}

			i_value1224 -= ms;

			if (i_value1224 > 0)
			{
				return;
			}

			bool active;

			do
			{
				active = false;

				i_value1212 = (100 - i_value1216) * i_value1212 / 100;

				if (i_value1212 > 0 ? i_value1208 < 0 : i_value1208 > 0)
				{
					break;
				}

				for (int size = m_value1176.Size(); i_value1200 < size;)
				{
					LogicGameObject previousTarget = m_value1176[i_value1200++];

					if (previousTarget == null)
					{
						continue;
					}

					for (int i = 0; i < i_value1196; i++)
					{
						LogicGameObject target = FindNewChainedTargetCloseBy(previousTarget, i_value1204);

						if (target == null)
						{
							break;
						}

						target.GetHitpointComponent().CauseDamage(ApplyDamageMultipliers(i_value1212, m_value1248, i_value1256, target),
																  m_parent.GetGlobalID(), m_parent);

						if (b_value1228)
						{
							ApplyFrostOrStunOnHit(target, i_value1232, i_value1236, i_value1240);
						}

						m_value1176.Add(target);
						active = true;
					}
				}

				if (i_value1192-- <= 2)
				{
					active = false;
					break;
				}

				i_value1224 += i_value1220;
			} while (i_value1224 <= 0);

			if (!active)
			{
				m_value1176.Clear();
				i_value1192 = 0;
				i_value1196 = 0;
				i_value1200 = 0;
				i_value1204 = 0;
				i_value1208 = 0;
				i_value1212 = 0;
				i_value1216 = 0;
				i_value1220 = 0;
				i_value1224 = 0;
				b_value1228 = false;
			}
		}

		public void RefreshCharacterTargets()
		{
			int attackRange = GetAttackRange(0, false);
			int attackRangeSquared = attackRange * attackRange;

			LogicArrayList<LogicGameObject> characters = m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
			LogicVector2 position = new LogicVector2(m_parent.GetMidX(), m_parent.GetMidY());

			for (int i = 0; i < characters.Size(); i++)
			{
				LogicGameObject character = characters[i];
				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
				LogicCombatComponent combatComponent = character.GetCombatComponent();

				if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || combatComponent == null)
				{
					continue;
				}

				bool preferredTarget = combatComponent.IsPreferredTarget(m_parent);
				int distanceSquared = position.GetDistanceSquared(character.GetPosition());

				if (!preferredTarget && distanceSquared >= attackRangeSquared)
				{
					continue;
				}

				LogicGameObject target = combatComponent.m_targets[0];

				if (target != null)
				{
					if (combatComponent.m_targetOverride != null || combatComponent.b_value1312 || combatComponent.m_value1320 != null)
					{
						continue;
					}

					bool currentTargetPreferred = combatComponent.IsPreferredTarget(target);

					if (!preferredTarget || currentTargetPreferred)
					{
						if (preferredTarget != currentTargetPreferred || combatComponent.b_readyForAttack)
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
			int layout = m_parent.GetLevel().GetLayoutIndex();

			return draft ? m_draftUseAltAttackMode[layout] : m_useAltAttackMode[layout];
		}

		public bool UsesAmmo()
		{
			return m_attackerData.GetAmmoCount() > 0;
		}

		public void BoostTick()
		{
			for (int i = 0; i < 3; i++)
			{
				if (m_boostTime[i] >= 1 && --m_boostTime[i] == 0)
				{
					m_boostDamage[i] = 0;
				}
			}

			if (i_slowTime >= 1 && --i_slowTime == 0)
			{
				i_slowDamage = 0;
			}

			if (i_value1028 >= 1 && --i_value1028 == 0)
			{
				i_value1024 = 0;
			}

			if (i_attackSpeedBoostTime >= 1 && --i_attackSpeedBoostTime == 0)
			{
				i_attackSpeedBoost = 0;
			}
		}

		public bool CanTrackMultipleTargets()
		{
			return m_attackerData.GetMultiTargets(m_useAltAttackMode[m_parent.GetLevel().GetLayoutIndex()]);
		}

		public bool CanHitTarget(LogicGameObject gameObject)
		{
			if (!IsInRange(gameObject, 100) && !AttacksTowardsTarget())
			{
				return false;
			}

			if (m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING && !((LogicBuilding)m_parent).IsFacingTowards(gameObject))
			{
				return false;
			}

			if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicCharacter character = (LogicCharacter)gameObject;

				if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
				{
					return false;
				}
			}

			if (!m_attackMultipleBuildings || gameObject.IsWall() || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return true;
			}

			LogicMovementComponent movementComponent = m_parent.GetMovementComponent();

			return movementComponent == null || movementComponent.GetMovementSystem().NotMoving();
		}

		public void Hit(int idx, bool newTarget)
		{
			if (b_value706)
			{
				m_forceNewTarget[0] = true;
				b_value706 = false;
				i_value716 = LogicDataTables.GetGlobals().GetForceNewTargetDefaultMaxNoise();
			}

			if (newTarget)
			{
				i_value324 = 0;
			}

			if (m_attackerData.GetAmmoCount() >= 1 && i_ammo < 1)
			{
				return;
			}

			LogicGameObject target = m_targets[idx];

			if (m_attackerData.GetTargetGroups() && !IsMovingObject() && m_targetGroup != null)
			{
				target = m_targetGroup;
			}

			// LogicCombatComponent::hit (0x100B46C40). Stop the old beam before changing damage stages.
			int damageLevel = GetDamageLevel();

			if (damageLevel != i_damageLevelEffect)
			{
				i_damageLevelEffect = damageLevel;

				StopLoopingAttackEffect(target);

				LogicEffectData transition = i_damageLevelEffect == 2 ? m_attackerData.GetTransitionEffectLv3() :
											 i_damageLevelEffect == 1 ? m_attackerData.GetTransitionEffectLv2() : null;

				if (transition != null)
				{
					m_parent.GetListener()?.PlayEffect(transition, 0);
				}
			}

			m_value200 = GetAttackEffect();
			UpdateAttackEffect(m_value200, idx);
			UpdateAttackEffect(m_attackerData.GetAttackEffect2(), idx);
			m_parent.GetListener()?.OnAttack(idx);

			LogicHitpointComponent parentHitpointComponent = m_parent.GetHitpointComponent();
			LogicHitpointComponent targetHitpointComponent = target?.GetHitpointComponent();

			if (m_attackerData.IsMeteoriteGolemSmall() && targetHitpointComponent != null && target.IsAlive() && target.GetData() == m_parent.GetData() &&
				targetHitpointComponent.GetTeam() == parentHitpointComponent.GetTeam() && !((LogicCharacter)m_parent).GetIsClonedUnit() &&
				!((LogicCharacter)target).GetIsClonedUnit())
			{
				int parentHitpointPercentage = 100 * parentHitpointComponent.GetHitpoints() / parentHitpointComponent.GetMaxHitpoints();
				int targetHitpointPercentage = 100 * targetHitpointComponent.GetHitpoints() / targetHitpointComponent.GetMaxHitpoints();

				parentHitpointComponent.ForceKill();
				targetHitpointComponent.ForceKill();

				SpawnEventParams spawnEventParams = new SpawnEventParams(LogicDataTables.GetCharacterByName("MeteoriteGolem", null), 1,
																		 (((LogicCharacter)target).GetUpgradeLevel() + ((LogicCharacter)m_parent).GetUpgradeLevel()) / 2);

				spawnEventParams.SetShieldTime(1000);
				spawnEventParams.SetPosition((target.GetX() + m_parent.GetX()) / 2, (target.GetY() + m_parent.GetY()) / 2);
				spawnEventParams.SetValue48(parentHitpointComponent.GetTeam() == 0);

				LogicCharacter spawnedCharacter = m_parent.SpawnEvent(spawnEventParams);

				if (spawnedCharacter != null)
				{
					spawnedCharacter.GetHitpointComponent()
									.SetHitpoints(LogicMath.Max(spawnedCharacter.GetMaxHitpoints() * (parentHitpointPercentage + targetHitpointPercentage) / 20000, 1));
				}

				return;
			}

			if (b_spawnOnAttack && GetProjectile(null, out _) == null)
			{
				SpawnEventParams spawnEventParams = new SpawnEventParams(null, 0, 0);
				spawnEventParams.SetPosition(m_parent.GetMidX(), m_parent.GetMidY());

				m_parent.SpawnEvent(spawnEventParams);
				IncreaseAttackCount();

				return;
			}

			bool flyingTarget = target != null && target.IsFlying();
			int targetOffset = flyingTarget ? 2 * target.GetTargetedEffectOffset() : 0;
			int damage = GetDamage(0);

			if (m_attackerData.GetDamagePermilHp() >= 1 && targetHitpointComponent != null)
			{
				damage += (int)((long)targetHitpointComponent.GetMaxHitpoints() * m_attackerData.GetDamagePermilHp() / 1000);
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();
			LogicProjectileData activationProjectileData = null;

			int projectileBounces = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(21)
				? specialAbilityComponent.GetProjectileBounces()
				: m_attackerData.GetProjectileBounces();
			int bounceCount = projectileBounces;

			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicCharacter character = (LogicCharacter)m_parent;

				if (character.IsHero())
				{
					if (specialAbilityComponent != null)
					{
						activationProjectileData = specialAbilityComponent.GetActivationProjectile();
					}
					else if (character.GetValue391() && character.GetAbilityTime() >= 1)
					{
						LogicHeroData heroData = (LogicHeroData)character.GetData();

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

			int chainShootingDistance = GetChainShootingDistance();

			if (chainShootingDistance > 0)
			{
				bounceCount = 0;
			}

			int projectileSpellDamageBoost = 0;

			if (m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
			{
				LogicBuilding building = (LogicBuilding)m_parent;

				if (building.GetMiniLevel() >= 0)
				{
					projectileSpellDamageBoost = building.GetBuildingData().GetMiniLevelData().GetProjectileSpellDamageBoost(building.GetMiniLevel());
				}
			}

			LogicData damageMultiplierTarget = GetDamageMultiplierTarget();
			int damageMultiplierPercent = GetDamageMultiplierPercent();
			LogicProjectileData projectileData = GetProjectile(target, out _);

			if (projectileData == null)
			{
				// A healer without a projectile has nothing to do at a target that is full or cannot be healed.
				if (target == null || damage >= 0 || targetHitpointComponent != null && !targetHitpointComponent.IsImmuneToHealing() &&
					targetHitpointComponent.GetHitpoints() != targetHitpointComponent.GetMaxHitpoints())
				{
					if (target != null && m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
					{
						LogicVector2 shieldInfo = new LogicVector2();

						if (m_parent.GetLevel().GetProjectileShieldInfo(target.GetMidX(), target.GetMidY(), shieldInfo))
						{
							damage = shieldInfo.m_y * damage / 100;
						}
					}

					int damageRadius = GetDamageRadius();

					if (damageRadius >= 1)
					{
						LogicGameObject center = m_attackerData.IsSelfAsAoeCenter() ? m_parent : target;

						if (center != null)
						{
							m_parent.GetLevel().AreaDamage(m_parent.GetGlobalID(), center.GetMidX(), center.GetMidY(), damageRadius, damage, damageMultiplierTarget,
																damageMultiplierPercent, null, parentHitpointComponent.GetTeam(), null, flyingTarget ? 0 : 1, damage < 0 ? 60 : 0,
																m_attackerData.GetPushback(), m_attackerData.GetPushbackTime(),
																m_attackerData.GetPushbackHousingLimit(), false, m_attackerData.GetHeroDamageMultiplier(), 0,
																m_parent, 100, 0, 0, 0, false);
						}
					}
					else if (target != null)
					{
						int targetDamage = ApplyDamageReductionToStorages(damage, target);

						targetHitpointComponent.CauseDamage(ApplyDamageMultipliers(targetDamage, damageMultiplierTarget, damageMultiplierPercent, target),
															m_parent.GetGlobalID(), m_parent);
						target.GetCombatComponent()?.ReflectionHit(m_parent);

						if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
						{
							LogicCharacter character = (LogicCharacter)m_parent;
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
									m_parent.GetLevel().BoostCharacter(target, spellData.GetSpeedBoost(spellLevel), spellData.GetSpeedBoost2(spellLevel),
																			spellData.GetDamageBoostPercent(spellLevel), spellData.GetAttackSpeedBoost(spellLevel),
																			boostTime / 16, true, 3, -1);
								}
							}
						}

						ApplyFrostOrStunOnHit(target, GetStunOnHitTime(0), GetFrostOnHitTime(), GetFrostOnHitPercent());

						if (targetHitpointComponent.GetHitpoints() == 0)
						{
							if (m_attackerData.GetMultiTargets(m_useAltAttackMode[m_parent.GetLevel().GetLayoutIndex()]))
							{
								m_hideTime[idx] = m_attackerData.GetAlternatePickNewTargetDelay();
							}

							if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
							{
								if (((LogicCharacter)m_parent).GetCharacterData().IsUnderground())
								{
									m_hideTime[idx] = LogicDataTables.GetGlobals().GetMinerHideTime() +
														   m_parent.Rand(0) % LogicDataTables.GetGlobals().GetMinerHideTimeRandom();
								}
								else if (GetIsIncreasingDamage())
								{
									m_hideTime[idx] = LogicDataTables.GetGlobals().GetInfernoDragonBeamCooldownTime();
								}
							}
						}

						if (m_attackerData.GetPreventsHealing() && !targetHitpointComponent.HasShield())
						{
							targetHitpointComponent.SetValue276(60 * GetFiringSpeed() / 1000);
						}

						if (GetChainAttackDistance() >= 1)
						{
							AddChainedAttack(target, targetDamage);
							UpdateChainedAttack(64);
						}

						if (m_attackerData.GetPushback() >= 1 && target.GetMovementComponent() != null)
						{
							target.GetMovementComponent().GetMovementSystem()
								  .PushbackFromPoint(target, m_parent.GetMidX(), m_parent.GetMidY(), m_parent.GetGlobalID(), m_attackerData.GetPushback(),
													 m_attackerData.GetPushbackTime(), m_attackerData.GetPushbackHousingLimit(), false);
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

				if (m_attackerData.GetRageProjectile() != null &&
					(m_parent.IsHero() ? ((LogicCharacter)m_parent).GetAbilityTime() >= 1 : IsBoostedPositively()))
				{
					projectileData = m_attackerData.GetRageProjectile();
				}

				int projectileCount = GetBurstCount() >= 1 && GetBurstDelay() == 0 ? GetBurstCount() : 1;

				if (m_useAltAttackMode[m_parent.GetLevel().GetLayoutIndex()])
				{
					projectileCount = m_attackerData.GetAltBurstCount() < 1 || m_attackerData.GetAltBurstDelay() != 0 ? 1 : m_attackerData.GetAltBurstCount();
				}

				bool penetratingOverride = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(41);
				int team = parentHitpointComponent != null ? parentHitpointComponent.GetTeam() : -1;

				for (int i = 0; i < projectileCount; i++)
				{
					LogicProjectile projectile = (LogicProjectile)LogicGameObjectFactory.CreateGameObject(projectileData, m_parent.GetLevel(),
																										  m_parent.GetVillageType(), m_parent.GetStage());

					if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && projectileData.HasBunkerTroops() &&
						((LogicCharacter)m_parent).GetCharacterData().GetProjetileConsumesBunkerTroops())
					{
						projectile.SetValue616(m_parent.GetBunkerComponent().ConsumeBunkerUnitForAttack(out int bunkerUnitLevel), bunkerUnitLevel);
					}

					projectile.SetInitialPosition(m_parent, m_parent.GetMidX(), m_parent.GetMidY());
					projectile.SetBounceCount(bounceCount);

					if (i >= projectileCount - m_attackerData.GetDummyProjectileCount())
					{
						projectile.SetDummyProjectile(true);
					}

					if (target == null && (m_targetGroups.Size() > 0 || m_burstTime[0] >= 1))
					{
						projectile.SetTargetPos(m_unk604.m_x, m_unk604.m_y, targetOffset, team, flyingTarget);
					}
					else if (m_attackerData.IsSelfAsAoeCenter() && m_attackerData.CanAttackWhileMoving())
					{
						projectile.SetTargetPos(m_parent.GetMidX(), m_parent.GetMidY(), targetOffset, team, flyingTarget);
					}
					else if (target != null || HasFixedTargeting())
					{
						int randomRadius = projectileData.GetTargetPosRandomRadius();

						if (m_attackerData.GetShockwavePushStrength() == 0 && !penetratingOverride && !m_attackerData.IsPenetratingProjectile())
						{
							if (m_attackerData.IsSelfAsAoeCenter())
							{
								projectile.SetTargetPos(m_parent.GetMidX(), m_parent.GetMidY(), targetOffset, team, flyingTarget);
							}
							else if (projectileData.GetTrackTarget())
							{
								projectile.SetTarget(m_parent.GetMidX(), m_parent.GetMidY(), i_hitCount, target, projectileData.GetRandomHitPositionOnCharacters());
							}
							else if (randomRadius != 0)
							{
								if (m_attackerData.GetDummyProjectileCount() > 0 && i == 0)
								{
									randomRadius = 0;
								}

								int offsetX = m_random.Rand(2 * randomRadius) - randomRadius;
								int offsetY = m_random.Rand(2 * randomRadius) - randomRadius;

								projectile.SetTargetPos(target.GetMidX() + offsetX, target.GetMidY() + offsetY, targetOffset, team, flyingTarget);
							}
							else
							{
								int targetX = target.GetMidX();
								int targetY = target.GetMidY();

								if (target.GetGameObjectType() == LogicGameObjectType.BUILDING)
								{
									// The projectile lands at the side of the building that the attacker sees.
									LogicVector2 offset = new LogicVector2(m_parent.GetMidX() - targetX, m_parent.GetMidY() - targetY);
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
								: m_attackerData.GetPenetratingExtraRange();
							int range = GetAttackRange(m_parent.GetLevel().GetLayoutIndex(), false) + 256 + penetratingExtraRange;

							LogicVector2 direction = new LogicVector2(range, 0);

							if (m_parent.GetGameObjectType() != LogicGameObjectType.BUILDING && targetHitpointComponent != null && targetHitpointComponent.GetHitpoints() > 0)
							{
								direction.Set(target.GetMidX() - m_parent.GetMidX(), target.GetMidY() - m_parent.GetMidY());
								direction.Normalize(range);
							}
							else
							{
								direction.Rotate(m_parent.GetDirection());
							}

							if (randomRadius != 0 && (i != 0 || m_attackerData.GetDummyProjectileCount() == 0))
							{
								int offsetX = m_random.Rand(2 * randomRadius) - randomRadius;
								int offsetY = m_random.Rand(2 * randomRadius) - randomRadius;

								direction.Set(direction.m_x + offsetX, direction.m_y + offsetY);
								direction.Normalize(range);
							}

							if (m_attackerData.GetShockwavePushStrength() != 0)
							{
								projectile.SetShockwave(m_parent.GetMidX(), m_parent.GetMidY(), m_parent.GetMidX() + direction.m_x,
														m_parent.GetMidY() + direction.m_y, targetOffset, GetMinAttackRange(), range + 256,
														m_parent.GetDirection(), m_attackerData.GetShockwavePushStrength(), m_attackerData.GetShockwaveArcLength(),
														m_attackerData.GetShockwaveExpandRadius(), team, flyingTarget, m_attackerData.GetDamage(0));
							}
							else
							{
								if (projectileData.GetTrackTarget())
								{
									projectile.SetTarget(m_parent.GetMidX(), m_parent.GetMidY(), i_hitCount, target, projectileData.GetRandomHitPositionOnCharacters());
								}
								else
								{
									projectile.SetTargetPos(m_parent.GetMidX() + direction.m_x, m_parent.GetMidY() + direction.m_y, targetOffset, team, flyingTarget);
								}

								projectile.SetPenetratingInfo(penetratingOverride ? specialAbilityComponent.GetPenetratingRadius() : m_attackerData.GetPenetratingRadius(),
															  penetratingExtraRange);
							}
						}
					}

					projectile.SetInitialPosition(m_parent, m_parent.GetMidX(), m_parent.GetMidY());

					if (damage < 0 && targetHitpointComponent != null && targetHitpointComponent.IsImmuneToHealing())
					{
						damage = 0;
					}

					bool hasHitEffect = false;

					if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						LogicCharacter character = (LogicCharacter)m_parent;
						LogicCharacterData characterData = character.GetCharacterData();

						if (characterData.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE && character.GetIsOldSpecialAbilityActive())
						{
							projectile.SetHitEffect(characterData.GetSpecialAbilityEffect(character.GetUpgradeLevel()), null);
							hasHitEffect = true;
						}
					}

					projectile.SetDamage(damage);
					projectile.SetPreferredTargetDamageMod(GetPreferredTarget(), damageMultiplierTarget, damageMultiplierPercent);
					projectile.SetValue596(GetDamageBoostPercentTotal());
					projectile.SetValue600(projectileSpellDamageBoost);
					projectile.SetValue572(m_attackerData.GetHeroDamageMultiplier());
					projectile.SetDamageRadius(GetDamageRadius());
					projectile.SetPushback(m_attackerData.GetPushback(), m_attackerData.GetPushbackTime(), m_attackerData.GetPushbackHousingLimit());

					if (GetFrostOnHitTime() >= 1)
					{
						projectile.SetFrostOnHit(GetFrostOnHitTime() / 64, GetFrostOnHitPercent());
					}

					if (GetStunOnHitTime(0) >= 1)
					{
						projectile.SetStunTime(GetStunOnHitTime(0) / 64);
					}

					if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(17))
					{
						projectile.SetHitEffect(specialAbilityComponent.GetHitEffect(), null);
						hasHitEffect = true;
					}

					if (!hasHitEffect || projectile.GetHitEffect() == null)
					{
						projectile.SetHitEffect(GetHitEffect(), GetHitEffect2());
					}

					projectile.SetSpeedMod(m_attackerData.GetSpeedMod());
					projectile.SetStatusEffectTime(m_attackerData.GetStatusEffectTime());
					projectile.SetMyTeam(team);

					m_parent.GetGameObjectManager().AddGameObject(projectile, -1);

					if (target != null && chainShootingDistance >= 1)
					{
						int distanceX = target.GetMidX() - m_parent.GetMidX();
						int distanceY = target.GetMidY() - m_parent.GetMidY();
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
				if (m_attackerData.GetDamage2() != 0)
				{
					LogicGameObject center = GetProjectile(null, out _) != null ? m_parent : target;

					m_damage2Time[idx] = m_attackerData.GetDamage2Delay();
					m_damage2X[idx] = center.GetMidX();
					m_damage2Y[idx] = center.GetMidY();
				}

				if (m_attackerData.GetHitSpell() != null)
				{
					LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(m_attackerData.GetHitSpell(), m_parent.GetLevel(),
																						   m_parent.GetVillageType(), m_parent.GetStage());

					spell.SetUpgradeLevel(m_attackerData.GetHitSpellLevel());
					spell.SetInitialPosition(target.GetMidX(), target.GetMidY());
					spell.SetTeam(parentHitpointComponent.GetTeam());

					m_parent.GetGameObjectManager().AddGameObject(spell, -1);
				}
			}

			if (m_attackerData.GetAmmoCount() >= 1 && i_ammoReloadingTime <= 0)
			{
				i_ammoReloadingTime = i_ammoReloadingTotalTime;
				i_ammo -= 1;

				if (i_ammo == 0)
				{
					m_parent.GetListener()?.PlayEffect(m_attackerData.GetNoAmmoEffect(), 0);
					StopLoopingAttackEffect(target);
					GetParentListener()?.RefreshState();
				}
			}

			if (target != null)
			{
				if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacterData characterData = ((LogicCharacter)m_parent).GetCharacterData();
					int pushback = characterData.GetPushbackAfterHit();

					if (pushback >= 1 && m_parent.GetMovementComponent() != null)
					{
						LogicMovementSystem movementSystem = m_parent.GetMovementComponent().GetMovementSystem();

						int direction = movementSystem.GetDirection();
						int time = 2 * pushback / (3 * LogicMath.Max(characterData.GetPushbackSpeed(), 1));

						m_rangePosition.Set(-(pushback * LogicMath.Sin(direction + 90)) / 1024, -(pushback * LogicMath.Sin(direction)) / 1024);
						movementSystem.ManualPushBack(m_rangePosition, time, m_parent.GetGlobalID(), false, false);
					}
				}

				target.GetCombatComponent()?.AttackedBy(m_parent);
			}

			if (specialAbilityComponent != null)
			{
				int selfDamage = specialAbilityComponent.GetSelfDamagePerHit();

				if (selfDamage != 0 && parentHitpointComponent != null && parentHitpointComponent.GetHitpoints() >= 1 && !parentHitpointComponent.GetValue49() &&
					parentHitpointComponent.GetImmortality() <= 0)
				{
					parentHitpointComponent.CauseDamage(selfDamage, 0, m_parent);
				}
			}

			IncreaseAttackCount();

			bool retargetAfterHit = m_attackerData.GetRetargetAfterHit();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(56))
			{
				retargetAfterHit = specialAbilityComponent.GetRetargetAfterHit();
			}

			if (retargetAfterHit)
			{
				ForceNewTarget(-1, false);
			}
		}

		public LogicData GetDamageMultiplierTarget()
		{
			LogicData preferredTarget = GetPreferredTarget();

			if (preferredTarget != null && i_preferredTargetDamageMod != 100)
			{
				return preferredTarget;
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(39))
			{
				return specialAbilityComponent.GetExtraDamageTarget();
			}

			return m_attackerData.GetDamageMultiplierPercent() != 100 ? m_attackerData.GetDamageMultiplierTarget() : null;
		}

		public int GetDamageMultiplierPercent()
		{
			if (GetPreferredTarget() != null && i_preferredTargetDamageMod != 100)
			{
				return i_preferredTargetDamageMod;
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(39))
			{
				return specialAbilityComponent.GetExtraDamagePercentageAgainstTarget();
			}

			return m_attackerData.GetDamageMultiplierTarget() != null ? m_attackerData.GetDamageMultiplierPercent() : 100;
		}

		public void UpdateGroupTarget()
		{
			if (IsMovingObject())
			{
				if (m_unk660.m_x == -1 && m_unk660.m_y == -1)
				{
					m_unk660.Set(m_parent.GetX(), m_parent.GetY());
				}

				long totalX = 0;
				long totalY = 0;
				long totalWeight = 0;

				for (int i = 0; i < m_targetGroups.Size(); i++)
				{
					LogicGameObject gameObject = m_targetGroups[i];
					int weight = 1;

					if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						LogicCharacterData data = ((LogicCharacter)gameObject).GetCharacterData();
						weight = GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
					}

					totalX += gameObject.GetMidX() * weight;
					totalY += gameObject.GetMidY() * weight;
					totalWeight += weight;
				}

				if (totalWeight <= 0)
				{
					return;
				}

				m_unk604.Set((int)(totalX / totalWeight), (int)(totalY / totalWeight));

				LogicVector2 offset = new LogicVector2(m_unk660.m_x - m_unk604.m_x, m_unk660.m_y - m_unk604.m_y);

				offset.Normalize(3072);

				m_targetGroupPosition.Set((m_parent.GetMidX() + m_unk604.m_x + offset.m_x) / 2, (m_parent.GetMidY() + m_unk604.m_y + offset.m_y) / 2);

				if (!b_unk596)
				{
					return;
				}

				totalX = 0;
				totalY = 0;
				totalWeight = 0;

				for (int i = 0; i < m_targetGroups.Size(); i++)
				{
					LogicGameObject gameObject = m_targetGroups[i];
					LogicCombatComponent combatComponent = gameObject.GetCombatComponent();
					int weight = 1;

					if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						LogicCharacterData data = ((LogicCharacter)gameObject).GetCharacterData();
						weight = GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
					}

					if (combatComponent != null && combatComponent.m_targets[0] != null)
					{
						offset.Set(combatComponent.m_targets[0].GetMidX() - gameObject.GetMidX(), combatComponent.m_targets[0].GetMidY() - gameObject.GetMidY());
						offset.Normalize(512);

						totalX += (long)offset.m_x * weight;
						totalY += (long)offset.m_y * weight;
						totalWeight += weight;
					}
				}

				if (totalWeight > 0)
				{
					offset.Set((int)(totalX / totalWeight), (int)(totalY / totalWeight));
					offset.Normalize(512);

					m_unk604.Substract(offset);
				}
			}
			else if (m_hitTime[0] <= GetFiringSpeed())
			{
				int midX = m_parent.GetMidX();
				int midY = m_parent.GetMidY();
				int maxWeight = 0;
				int minDistance = 0;

				LogicGameObject bestTarget = null;

				for (int i = 0; i < m_targetGroups.Size(); i++)
				{
					LogicGameObject gameObject = m_targetGroups[i];

					if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						LogicCharacterData data = ((LogicCharacter)gameObject).GetCharacterData();

						int weight = GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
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
					m_targetGroup = bestTarget;
					m_unk604.Set(bestTarget.GetX() + (bestTarget.GetWidthInTiles() << 8), bestTarget.GetY() + (bestTarget.GetWidthInTiles() << 8));
					m_targetGroupPosition.Set(midX, midY);
				}
			}
			else if (m_targetGroup != null)
			{
				m_unk604.Set(m_targetGroup.GetX() + (m_targetGroup.GetWidthInTiles() << 8), m_targetGroup.GetY() + (m_targetGroup.GetWidthInTiles() << 8));
			}
		}

		public void AddChainedAttack(LogicGameObject target, int damage)
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();
			bool chainAttackOverride = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(31);

			i_value1192 = chainAttackOverride ? specialAbilityComponent.GetChainAttackDepth() : m_attackerData.GetChainAttackDepth();
			i_value1196 = chainAttackOverride ? specialAbilityComponent.GetChainAttackFactor() : m_attackerData.GetChainAttackFactor();

			m_value1176.Clear();
			m_value1176.Add(target);

			i_value1200 = 0;
			i_value1204 = GetChainAttackDistance();
			i_value1208 = damage;
			i_value1212 = damage;
			i_value1216 = chainAttackOverride
				? specialAbilityComponent.GetChainAttackDamageReductionPercent()
				: m_attackerData.GetChainAttackDamageReductionPercent();
			i_value1220 = chainAttackOverride ? specialAbilityComponent.GetChainAttackDelay() : m_attackerData.GetChainAttackDelay();
			i_value1224 = i_value1220 + 64;
			b_value1228 = chainAttackOverride && specialAbilityComponent.IsChainAttackFrostOrStunEnabled();
			i_value1232 = GetStunOnHitTime(0);
			i_value1236 = GetFrostOnHitTime();
			i_value1240 = GetFrostOnHitPercent();
			m_value1248 = GetDamageMultiplierTarget();
			i_value1256 = GetDamageMultiplierPercent();
		}

		public int GetChainAttackDistance()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(31))
			{
				return specialAbilityComponent.GetChainAttackDistance();
			}

			return m_attackerData.GetChainAttackDistance();
		}

		public int GetStunOnHitTime(int statGetType)
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(54))
			{
				return specialAbilityComponent.GetStunOnHitTime(statGetType);
			}

			return 0;
		}

		public int GetFrostOnHitTime()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(13))
			{
				return specialAbilityComponent.GetFrostOnHitTime();
			}

			return m_attackerData.GetFrostOnHitTime();
		}

		public int GetFrostOnHitPercent()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(13))
			{
				return specialAbilityComponent.GetFrostOnHitPercent();
			}

			return m_attackerData.GetFrostOnHitPercent();
		}

		public LogicGameObject FindNewChainedTargetCloseBy(LogicGameObject gameObject, int distance)
		{
			m_enemyList.Clear();
			m_parent.GetGameObjectManager().GetGameObjects(m_enemyList, m_enemyFilter);

			LogicGameObject closestTarget = null;

			int minDistance = 0x7FFFFFFF;
			int maxHitpoints = 0;

			for (int i = 0, size = m_enemyList.Size(); i < size; i++)
			{
				LogicGameObject target = m_enemyList[i];

				if (target.IsHidden() || target.IsWall() || !CanAttackHeightCheck(target))
				{
					continue;
				}

				if (target.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacter character = (LogicCharacter)target;
					LogicCombatComponent combatComponent = character.GetCombatComponent();

					if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 ||
						combatComponent != null && (combatComponent.i_undergroundTime > 0 || combatComponent.m_value1288 != null))
					{
						continue;
					}
				}

				if (m_value1176.IndexOf(target) != -1)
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
			LogicSpecialAbilityComponent abilities = m_parent.GetSpecialAbilityComponent();

			return abilities != null && abilities.HasOverrideActive(32) ? abilities.GetPreAttackEffect() : m_attackerData.GetPreAttackEffect();
		}

		/// <summary>0x100B4A048. The hero's mode, damage stage and shared building effect take precedence in that order.</summary>
		public LogicEffectData GetAttackEffect()
		{
			int damageLevel = GetDamageLevel();
			LogicSpecialAbilityComponent abilities = m_parent.GetSpecialAbilityComponent();
			LogicEffectData effect = abilities != null && abilities.HasOverrideActive(14) ? abilities.GetAttackEffect() : m_attackerData.GetAttackEffect();

			if (m_parent.IsHero() && m_parent.GetMovementComponent()?.IsFlying() == true)
			{
				effect = m_attackerData.GetAltAttackEffect() ?? effect;
			}

			if (damageLevel == 1)
			{
				effect = m_attackerData.GetAttackEffectLv2() ?? effect;
			}
			else if (damageLevel == 2)
			{
				effect = m_attackerData.GetAttackEffectLv3() ?? effect;
			}

			if (m_parent is LogicBuilding building && building.GetBuildingData().GetShareHeroCombatData())
			{
				effect = m_attackerData.GetAttackEffectShared() ?? effect;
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
				m_parent.GetListener()?.PlayTargetedEffect(effect, m_targets[idx], i_value324);
				return;
			}

			LogicProjectileData projectile = GetProjectile(null, out _);

			if (projectile == null)
			{
				m_parent.GetListener()?.PlayEffect(effect, i_value324);
				return;
			}

			if (m_attackerData.GetTargetGroups())
			{
				m_value216.Set(m_unk604.m_x - m_parent.GetMidX(), m_unk604.m_y - m_parent.GetMidY());
			}
			else if (m_targets[idx] != null)
			{
				m_value216.Set(m_targets[idx].GetMidX() - m_parent.GetMidX(), m_targets[idx].GetMidY() - m_parent.GetMidY());
			}

			m_value216.Normalize((projectile.GetStartOffset() << 9) / 100);
			m_parent.GetListener()?.PlayEffect(effect, m_value216, i_value324);
		}

		// 0x100B3F828 and 0x100B43E9C. Other slots can still be using the same effect.
		private void StopLoopingAttackEffect(LogicGameObject target)
		{
			if (m_value200 != null && m_value200.GetLooping())
			{
				StopAttackEffectWithTarget(target);
			}
		}

		private void StopAttackEffectWithTarget(LogicGameObject target)
		{
			if (target != null && m_value200 != null)
			{
				m_parent.GetListener()?.StopEffectsWithTarget(m_value200, target);
			}

			m_parent.GetListener()?.StopEffects(GetPreAttackEffect());
		}

		/// <summary>0x100B468BC. The current attack may have started under an override that has since expired.</summary>
		public void StopAttackEffect()
		{
			if (m_value200 != null)
			{
				m_parent.GetListener()?.StopEffects(m_value200);
				m_value200 = null;
			}

			m_parent.GetListener()?.StopEffects(GetPreAttackEffect());
		}

		public LogicEffectData GetHitEffect()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(17))
			{
				return specialAbilityComponent.GetHitEffect();
			}

			return m_attackerData.GetHitEffect();
		}

		public LogicEffectData GetHitEffect2()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(17))
			{
				return null;
			}

			return m_attackerData.GetHitEffect2();
		}

		public int ApplyDamageMultipliers(int damage, LogicData target, int percent, LogicGameObject gameObject)
		{
			if (LogicCombatComponent.IsPreferredTarget(target, gameObject))
			{
				damage = percent * damage / 100;
			}

			if (damage < 0 && gameObject.IsHero())
			{
				return m_attackerData.GetHeroDamageMultiplier() * damage / 100;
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
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			specialAbilityProjectile = specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(10);

			if (specialAbilityProjectile)
			{
				return specialAbilityComponent.GetProjectile();
			}

			bool altProjectile = m_useAltAttackMode[m_parent.GetLevel().GetLayoutIndex()];

			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicCharacter character = (LogicCharacter)m_parent;

				if (character.GetIsOldSpecialAbilityActive() &&
					character.GetCharacterData().GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE)
				{
					altProjectile = true;
				}
			}

			return m_attackerData.GetProjectile(altProjectile, ChooseProjectileVariant(altProjectile, target));
		}

		public void IncreaseAttackCount()
		{
			i_hitCount += 1;
			i_value324 += 1;

			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
				((LogicCharacter)m_parent).GetCharacterData().GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE &&
				m_targets[0] != null && !IsInRange(m_targets[0], 100))
			{
				for (int i = 0; i < i_targetCount; i++)
				{
					m_hitTime[i] = 0;

					if (m_burstTime[i] != 0)
					{
						m_attackCooldownOverride[i] = GetCooldownSpeed();
					}

					m_burstTime[i] = 0;
				}

				b_readyForAttack = false;
				b_unk497 = false;

				RefreshTarget(true);
			}
		}

		public int GetDamage(int statGetType)
		{
			int damage = GetRawDamage();
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(4))
			{
				damage = specialAbilityComponent.GetDamage(statGetType);
			}

			int attackSpeed = m_attackerData.GetAttackSpeed() + m_attackerData.GetAttackCooldownOverride();

			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicCharacter character = (LogicCharacter)m_parent;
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
			else if (m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
			{
				LogicBuilding building = (LogicBuilding)m_parent;
				int miniLevel = building.GetMiniLevel();

				if (miniLevel >= 0)
				{
					LogicMiniLevelData miniLevelData = building.GetBuildingData().GetMiniLevelData();
					bool altAttackMode = m_useAltAttackMode[m_parent.GetLevel().GetLayoutIndex()];

					int dps = miniLevelData.GetDPS(miniLevel);

					if (!m_attackerData.GetMultiTargets(altAttackMode))
					{
						if (altAttackMode)
						{
							dps = miniLevelData.GetAltDPS(miniLevel);
							attackSpeed = m_attackerData.GetAltAttackSpeed() + m_attackerData.GetAttackCooldownOverride();
						}
						else if (GetIsIncreasingDamage())
						{
							int damageLevel = GetDamageLevel();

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

			int boostDamage = GetPositiveBoostPercentage() * damage / 100;
			int slowDamage = i_slowTime >= 1 ? i_slowDamage * damage / 100 : 0;
			int extraDamage = i_damageBoostPercentage * damage / 100;

			if (specialAbilityComponent != null)
			{
				if (specialAbilityComponent.HasOverrideActive(40))
				{
					damage += specialAbilityComponent.GetExtraDamageFlat();
				}

				if (specialAbilityComponent.HasOverrideActive(39) && m_targets[0] != null && m_targets[0].GetData() == specialAbilityComponent.GetExtraDamageTarget())
				{
					damage += specialAbilityComponent.GetExtraDamagePercentageAgainstTarget() * damage / 100;
				}
			}

			damage += boostDamage + slowDamage + extraDamage;

			LogicBattleModifierData battleModifierData = m_parent.GetLevel().GetGameMode().GetBattleModifierData();

			return battleModifierData != null ? battleModifierData.ApplyDamage(m_parent, damage) : damage;
		}

		public int GetChainShootingDistance()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(22))
			{
				return specialAbilityComponent.GetChainShootingDistance();
			}

			return m_attackerData.GetChainShootingDistance();
		}

		public bool IsBoostedPositively()
		{
			return m_boostTime[0] > 0 || m_boostTime[1] > 0 || m_boostTime[2] > 0;
		}

		public bool IsPenetratingProjectile()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			return specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(41) || m_attackerData.IsPenetratingProjectile();
		}

		public int GetDamageBoostPercentTotal()
		{
			int percentage = GetPositiveBoostPercentage();

			if (i_slowTime >= 1)
			{
				percentage += i_slowDamage;
			}

			return i_damageBoostPercentage + percentage;
		}

		public int ApplyDamageReductionToStorages(int damage, LogicGameObject gameObject)
		{
			if (m_attackerData.GetDamageReductionToStorages() == 0 || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return damage;
			}

			LogicBuildingData buildingData = (LogicBuildingData)gameObject.GetData();

			if (buildingData.GetMaxStoredDarkElixir(0) <= 0 && buildingData.GetMaxStoredElixir(0) <= 0 && buildingData.GetMaxStoredGold(0) <= 0 &&
				!buildingData.IsTownHall() && !buildingData.IsTownHallVillage2() && !buildingData.IsOutpost())
			{
				return damage;
			}

			return LogicMath.Max(100 - m_attackerData.GetDamageReductionToStorages(), 0) * damage / 100;
		}

		public void ReflectionHit(LogicGameObject gameObject)
		{
			if (gameObject == null || m_hitTime[0] < GetTotalAttackTime() || !gameObject.IsAlive() || !m_parent.IsAlive())
			{
				return;
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();
			bool reflectsDamage = m_attackerData.GetReflectsDamage();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(23))
			{
				reflectsDamage = specialAbilityComponent.GetReflectsDamage();
			}

			if (reflectsDamage && CanAttackHeightCheck(gameObject) && IsInRange(gameObject, 100) && gameObject.IsValidTarget272())
			{
				m_targets[0] = gameObject;
				Hit(0, true);
				m_targets[0] = null;
				m_hitTime[0] = 0;
			}
		}

		public bool SetMovementOverride(int x, int y)
		{
			m_value1320 = null;
			m_targetOverride = null;
			m_targets[0] = null;

			if (m_parent.GetMidX() == x && m_parent.GetMidY() == y)
			{
				return true;
			}

			b_value1312 = true;

			if ((b_readyForAttack || m_attackCooldownOverride[0] >= 1) && i_waitIdleTime <= 0)
			{
				StopAttack();
			}

			LogicMovementComponent movementComponent = m_parent.GetMovementComponent();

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
					SetTargetOverride(obstacle, 1);
					m_value1320 = new LogicVector2(x, y);
				}
			}

			LogicLevel level = m_parent.GetLevel();
			LogicArrayList<LogicGameObject> slaves = m_parent.GetSlaves();

			if (slaves != null && level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("MovementOverrideForPets", true))
			{
				for (int i = 0; i < slaves.Size(); i++)
				{
					LogicGameObject slave = slaves[i];

					if (!b_value1312 || slave == null || slave.GetCombatComponent() == null)
					{
						continue;
					}

					if (!slave.IsFlying() && !level.GetTileMap(level.GetCurrentStage()).IsPassablePathFinder(slave.GetMidX() >> 8, slave.GetMidY() >> 8))
					{
						continue;
					}

					LogicCombatComponent combatComponent = slave.GetCombatComponent();

					if (!combatComponent.b_value1312)
					{
						if (combatComponent.m_targets[0] != null)
						{
							LogicGameObject target = combatComponent.m_originalTarget != null ? m_originalTarget : combatComponent.m_targets[0];
							int distance = combatComponent.i_value840 + slave.GetMovementComponent().GetAttackDist(target);

							if (distance * distance >= LogicGamePlayUtil.GetDistSqFromMaster(slave.IsFlying(), combatComponent.m_targets[0], m_parent))
							{
								continue;
							}
						}

						if (!slave.IsFlying() && !m_parent.GetTileMap().IsPassablePathFinder(x >> 8, y >> 8))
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
			if (i_value836 == 0)
			{
				FindGroups(true);
				i_value836 = LogicDataTables.GetGlobals().GetForgetTargetTime();
			}

			m_targetGroupEnemyList.Clear();
			m_groupWeights.Clear();
			m_targetGroupEnemyList.EnsureCapacity(m_enemyList.Size());
			m_groupWeights.EnsureCapacity(m_enemyList.Size());

			b_value706 = false;

			int attackRange = GetAttackRange(m_parent.GetLevel().GetLayoutIndex(), false);
			int maxWeight = 0;
			int totalWeight = 0;
			int fightingWeight = 0;
			bool attacksWall = false;

			LogicGameObject bestTarget = null;

			for (int i = 0; i < m_targetGroups.Size(); i++)
			{
				LogicGameObject gameObject = m_targetGroups[i];
				int weight = 1;

				if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacterData data = ((LogicCharacter)gameObject).GetCharacterData();

					weight = GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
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
						target.GetDistanceSquaredTo(m_parent) > attackRange * attackRange)
					{
						continue;
					}
				}

				int index = m_targetGroupEnemyList.IndexOf(target);

				if (index == -1)
				{
					m_targetGroupEnemyList.Add(target);
					m_groupWeights.Add(weight);
				}
				else
				{
					weight += m_groupWeights[index];
					m_groupWeights[index] = weight;
				}

				if (weight > maxWeight)
				{
					maxWeight = weight;
					bestTarget = target;
				}
			}

			if (bestTarget == null && attacksWall)
			{
				for (int i = 0; i < m_targetGroups.Size(); i++)
				{
					LogicGameObject gameObject = m_targetGroups[i];
					int weight = 1;

					if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						LogicCharacterData data = ((LogicCharacter)gameObject).GetCharacterData();

						weight = GetFightWithGroups() ? data.GetFriendlyGroupWeight() : data.GetEnemyGroupWeight();
					}

					LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

					if (combatComponent == null || combatComponent.m_targets[0] == null)
					{
						continue;
					}

					int index = m_targetGroupEnemyList.IndexOf(combatComponent.m_targets[0]);

					if (index == -1)
					{
						m_targetGroupEnemyList.Add(combatComponent.m_targets[0]);
						m_groupWeights.Add(weight);
					}
					else
					{
						weight += m_groupWeights[index];
						m_groupWeights[index] = weight;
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
				int minWeight = m_attackerData.GetTargetGroupsMinWeight();

				if (!LogicDataTables.GetGlobals().WardenWaitsForGroupRetargeting() || totalWeight < minWeight || fightingWeight >= minWeight)
				{
					SelectTarget(bestTarget, idx);
				}
				else if (IsInRange(bestTarget, 100))
				{
					SelectTarget(bestTarget, idx);
					b_value706 = true;
				}

				return true;
			}

			int groupRefreshInterval = m_parent.GetLevel().GetLiveGlobalManager().GetWardenGroupRefreshInterval();

			if (groupRefreshInterval >= 1 && m_targetGroups.Size() == 0)
			{
				i_value836 = LogicMath.Min(i_value836, groupRefreshInterval);
			}

			if (prevTarget != null && i_alertTime <= 0 && prevTarget.IsAlive() && IsInRange(prevTarget, 100) && (attacksWall || !prevTarget.IsWall()))
			{
				SelectTarget(prevTarget, idx);
				return true;
			}

			return false;
		}

		public LogicGameObject SelectHealTarget()
		{
			if (ai_healerTargetWeights == null)
			{
				ai_healerTargetWeights = new int[625];
			}

			Array.Clear(ai_healerTargetWeights, 0, 625);

			m_enemyList.Clear();
			m_parent.GetGameObjectManager().GetGameObjects(m_enemyList, m_enemyFilter);

			int cloneWeightPercent = LogicDataTables.GetGlobals().GetCloneHealerWeightPercent();

			for (int i = 0; i < m_enemyList.Size(); i++)
			{
				LogicGameObject gameObject = m_enemyList[i];
				LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();
				LogicCombatComponent combatComponent = gameObject.GetCombatComponent();
				LogicMovementComponent movementComponent = gameObject.GetMovementComponent();

				if (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER || !gameObject.IsAlive() ||
					hitpointComponent != null && hitpointComponent.GetImmortality() > 0 || gameObject.IsSiegeMachine() ||
					gameObject.GetData() == m_parent.GetData() || !gameObject.IsValidTarget272() || !CanAttackHeightCheck(gameObject) ||
					combatComponent != null && (combatComponent.m_master != null || combatComponent.GetDamage(0) < 0) ||
					movementComponent != null && movementComponent.GetMovementSystem().GetValue136() < 1)
				{
					continue;
				}

				int tileX = gameObject.GetMidX() >> 10;
				int tileY = gameObject.GetMidY() >> 10;

				if ((uint)tileX < 25 && (uint)tileY < 25)
				{
					LogicCharacter character = (LogicCharacter)gameObject;
					int weight = character.GetCharacterData().GetHealerWeight();

					if (character.GetIsClonedUnit())
					{
						weight = LogicMath.Max(weight * cloneWeightPercent / 100, 1);
					}

					weight = weight / 2 + 1;

					// The upper half counts everybody on the tile, the lower half only those who need healing.
					ai_healerTargetWeights[tileX + 25 * tileY] += weight << 16;

					if (hitpointComponent != null && (hitpointComponent.GetHitpoints() != hitpointComponent.GetMaxHitpoints() || hitpointComponent.IsDamagedRecently(30)))
					{
						ai_healerTargetWeights[tileX + 25 * tileY] += weight;
					}
				}
			}

			LogicGameObject currentTarget = m_targets[0];
			int currentTile = -1;

			if (currentTarget != null && currentTarget.IsValidTarget272())
			{
				int tileX = currentTarget.GetMidX() >> 10;
				int tileY = currentTarget.GetMidY() >> 10;

				if ((uint)tileX < 25 && (uint)tileY < 25)
				{
					currentTile = tileX + 25 * tileY;
				}
			}
			else
			{
				currentTarget = null;
			}

			int attackRange = m_attackerData.GetAttackRange(false);
			int midX = m_parent.GetMidX();
			int midY = m_parent.GetMidY();
			int currentDistance = currentTile >= 0
				? LogicMath.GetRadius((((currentTile % 25) << 10) | 512) - midX, (((currentTile / 25) << 10) | 512) - midY)
				: LogicMath.GetRadius(-7168, 512);

			currentDistance = LogicMath.Max(currentDistance - attackRange, 0) >> 9;

			int bestBenefit = (currentTile >= 0 ? GetBenefit(currentTile) : 0) - (currentDistance + ((currentDistance * currentDistance) >> 2));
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

				int totalWeight = ai_healerTargetWeights[i] >> 16;
				int totalBenefit = LogicMath.Min(totalWeight, 20) - distance;

				if (totalWeight > 1 && totalBenefit > bestTotalBenefit)
				{
					bestTotalBenefit = totalBenefit;
					bestTotalTile = i;
				}

				int benefit = GetBenefit(i);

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

			for (int i = 0; i < m_enemyList.Size(); i++)
			{
				LogicGameObject gameObject = m_enemyList[i];
				LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();
				LogicCombatComponent combatComponent = gameObject.GetCombatComponent();
				LogicMovementComponent movementComponent = gameObject.GetMovementComponent();

				if (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER || !gameObject.IsAlive() || hitpointComponent == null ||
					hitpointComponent.GetImmortality() > 0 || gameObject.IsSiegeMachine() || !CanAttackHeightCheck(gameObject) || !gameObject.IsValidTarget272() ||
					combatComponent != null && (combatComponent.m_master != null || combatComponent.GetDamage(0) < 0) ||
					movementComponent != null && movementComponent.GetMovementSystem().GetValue136() < 1)
				{
					continue;
				}

				LogicCharacter character = (LogicCharacter)gameObject;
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

				if ((uint)tileX < 25 && (uint)tileY < 25)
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
					m_rangePosition.m_x = centerX - gameObject.GetMidX();
					m_rangePosition.m_y = centerY - gameObject.GetMidY();

					int distanceSquared = m_rangePosition.GetLengthSquared();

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
			m_preferredTargetList.Clear();
			m_value288.Clear();
			m_targetList.Clear();
			m_enemyList.Clear();

			m_parent.GetGameObjectManager().GetGameObjects(m_enemyList, m_enemyFilter);

			LogicGlobals globals = LogicDataTables.GetGlobals();
			LogicGameObject closestTarget = null;

			int minDistance = 0x7FFFFFFF;

			for (int i = 0; i < m_enemyList.Size(); i++)
			{
				LogicGameObject gameObject = m_enemyList[i];

				if (gameObject.IsHidden() || gameObject.IsInvisible() && !ShouldTargetFriendlyUnits() || !CanAttackHeightCheck(gameObject) ||
					!gameObject.IsValidTarget272() || gameObject.IsWall() && !((LogicBuilding)gameObject).IsConnectedWall())
				{
					continue;
				}

				int distance;

				if (!globals.MorePreciseTargetSelection() || globals.MovingUnitsUseSimpleSelect() && m_parent.GetMovementComponent() != null)
				{
					int distanceX = (gameObject.GetMidX() - m_parent.GetMidX()) >> 9;
					int distanceY = (gameObject.GetMidY() - m_parent.GetMidY()) >> 9;

					distance = distanceX * distanceX + distanceY * distanceY;
				}
				else
				{
					distance = GetDistanceSquaredTo(gameObject);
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
			LogicData preferredTarget = GetPreferredTarget();
			LogicTargetList targetList;

			int charVersusCharRadius = globals.GetCharVersusCharRadiusForAttacker();

			if (!globals.MorePreciseTargetSelection() || globals.MovingUnitsUseSimpleSelect() && m_parent.GetMovementComponent() != null)
			{
				charVersusCharRadius /= 512;
			}

			bool closeCharacter = gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER && charVersusCharRadius * charVersusCharRadius > cost;

			if (m_master == null)
			{
				LogicProjectileData projectileData = GetProjectile(null, out _);

				if (projectileData != null && projectileData.GetPullTarget())
				{
					targetList = gameObject.IsSiegeMachine() ? m_value288 : m_targetList;
				}
				else
				{
					bool forceRetaliation = false;

					if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						LogicCharacter character = (LogicCharacter)m_parent;

						forceRetaliation = character.GetCharacterData().GetForceRetaliation() && (!character.GetValue391() || character.GetAbilityTime() < 1);
					}

					if (!forceRetaliation && (preferredTarget != null || m_attackerData.GetPreferHeroes()))
					{
						targetList = GetTargetList(gameObject);
					}
					else if ((forceRetaliation || i_alertTime > 0) && closeCharacter && gameObject.GetMovementComponent() != null &&
							 !gameObject.GetMovementComponent().GetPatrolEnabled())
					{
						targetList = i_alertTime >= 1 ? m_preferredTargetList : m_targetList;
					}
					else
					{
						targetList = forceRetaliation ? GetTargetList(gameObject) : m_value288;
					}
				}
			}
			else if (!m_master.IsValidTarget272())
			{
				targetList = GetTargetList(gameObject);
			}
			else
			{
				bool preferMasterTarget = m_attackerData.GetPreferMasterTarget() || b_value1296;

				if (preferredTarget != null || m_attackerData.GetPreferHeroes() || preferMasterTarget)
				{
					targetList = GetTargetList(gameObject);

					if (!preferMasterTarget || !m_attackerData.GetPreferHeroes())
					{
						targetList = targetList == m_targetList ? m_preferredTargetList : m_targetList;
					}
				}
				else if (i_alertTime >= 1 && closeCharacter && gameObject.GetMovementComponent() != null && !gameObject.GetMovementComponent().GetPatrolEnabled())
				{
					targetList = m_preferredTargetList;
				}
				else
				{
					targetList = m_targetList;
				}

				if (m_master.GetCombatComponent().m_targets[0] == gameObject)
				{
					cost = 0;
				}
				else
				{
					int distance = i_value840 + m_parent.GetMovementComponent().GetAttackDist(gameObject);

					cost = LogicGamePlayUtil.GetDistSqFromMaster(m_parent.IsFlying(), gameObject, m_master);

					if (distance * distance < cost)
					{
						targetList = m_value288;
					}
				}
			}

			targetList.AddCandidate(gameObject, cost);
		}

		public bool IsPreferredTarget(LogicGameObject gameObject)
		{
			if (LogicCombatComponent.IsPreferredTarget(GetPreferredTarget(), gameObject))
			{
				return true;
			}

			if (m_attackerData.GetPreferHeroes() &&
				(gameObject.IsHero() || m_master != null && gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER))
			{
				return true;
			}

			if (m_attackerData.GetPreferMasterTarget() || b_value1296)
			{
				return m_master != null && m_master.GetCombatComponent().m_targets[0] == gameObject;
			}

			return false;
		}

		public void SetData(LogicAttackerItemData data, int damagePercentage)
		{
			m_attackerData = data;
			i_prepareSpeed = data.GetPrepareSpeed();
			i_damage = data.GetDamage(0) * damagePercentage / 100;
			m_preferredTarget = data.GetPreferredTargetData();
			i_preferredTargetDamageMod = 100 * data.GetPreferredTargetDamageMod();
			b_preferredTargetNotTargeting = data.GetPreferredTargetNoTargeting();
			b_unk502 = true;
			i_summonCooldownTime = data.GetSummonCooldown() / 8;
			i_wakeUpTime = data.GetWakeUpSpeed();
			b_spawnOnAttack = data.GetSpawnOnAttack();

			if (data.GetFightWithGroups() && m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				b_groupNoDamageMod = true;
				b_attackWithGroups = true;
				i_targetGroupsRadius = data.GetTargetGroupsRadius();
			}

			if (data.HasAlternativeAttackMode())
			{
				b_hasAltAttackMode = true;
			}

			i_targetCount = data.GetNumMultiTargets(m_useAltAttackMode[m_parent.GetLevel().GetLayoutIndex()]);

			if (data.GetAmmoCount() >= 1)
			{
				int time = LogicMath.Max(GetFiringSpeed() / 64, 1);

				i_ammoReloadingTotalTime = time;
				i_ammoReloadingTime = time;
			}

			if (GetDamage(0) > 0 || data.GetShockwavePushStrength() != 0 || data.GetDamage2() >= 1)
			{
				m_enemyFilter.PassEnemyOnly(m_parent);
			}
			else
			{
				m_enemyFilter.PassFriendlyOnly(m_parent);
			}

			b_value685 = data.GetActivateCombatOnDamageTaken() <= 0 && data.GetActivateAfterSeconds() < 1;
			i_value1164 = 0;

			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && m_parent.GetHitpointComponent().GetTeam() == 0)
			{
				LogicCharacter character = (LogicCharacter)m_parent;

				for (int i = 0; i < character.GetValue480().Size(); i++)
				{
					LogicCharacterItemData itemData = character.GetValue480()[i];

					if (itemData != null)
					{
						i_value1164 += itemData.GetAttackSpeedPercentage(character.GetValue496()[i]);
					}
				}
			}

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();
			bool retargetAfterHit = data.GetRetargetAfterHit();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(56))
			{
				retargetAfterHit = specialAbilityComponent.GetRetargetAfterHit();
			}

			if (retargetAfterHit && m_parent.IsSiegeMachine())
			{
				b_value690 = true;
			}
		}

		public void RotateAimAngle(int count, int layout, bool draft)
		{
			if (m_attackerData.GetTargetingConeAngle() != 0)
			{
				int[] aimAngle = draft ? m_draftAimAngle : m_aimAngle;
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
			for (int i = 0; i < i_targetCount; i++)
			{
				m_targets[i] = null;
			}

			m_originalTarget = null;
		}

		public void ClearBoosts()
		{
			for (int i = 0; i < 3; i++)
			{
				m_boostTime[i] = 0;
				m_boostDamage[i] = 0;
			}

			i_slowTime = 0;
			i_slowDamage = 0;
			i_attackSpeedBoost = 0;
			i_attackSpeedBoostTime = 0;
			i_value1024 = 0;
			i_value1028 = 0;
		}

		/// <summary>Boosts one of three slots, or slows down when the slot is -1. Slots do not add up: the biggest counts.</summary>
		public void Boost(int damage, int attackSpeedBoost, int time, int slot)
		{
			if (slot == -1)
			{
				if (damage < 0)
				{
					int slowDamage = LogicMath.Max(damage, -100);

					if (slowDamage < i_slowDamage || slowDamage == i_slowDamage && i_slowTime < time)
					{
						i_slowDamage = slowDamage;
						i_slowTime = time;
					}
				}

				if (attackSpeedBoost < 0)
				{
					int slowAttackSpeed = LogicMath.Max(attackSpeedBoost, -100);

					if (slowAttackSpeed < i_value1024 || slowAttackSpeed == i_value1024 && i_value1028 < time)
					{
						i_value1024 = slowAttackSpeed;
						i_value1028 = time;
					}
				}
			}
			else
			{
				if (damage >= 1 && (m_boostDamage[slot] < damage || m_boostDamage[slot] == damage && m_boostTime[slot] < time))
				{
					m_boostDamage[slot] = damage;
					m_boostTime[slot] = time;
				}

				if (attackSpeedBoost >= 1 &&
					(i_attackSpeedBoost < attackSpeedBoost || i_attackSpeedBoost == attackSpeedBoost && i_attackSpeedBoostTime < time))
				{
					i_attackSpeedBoost = attackSpeedBoost;
					i_attackSpeedBoostTime = time;
				}
			}
		}

		public int GetPositiveBoostPercentage()
		{
			return LogicMath.Max(LogicMath.Max(LogicMath.Max(m_boostDamage[0], m_boostDamage[1]), m_boostDamage[2]), 0);
		}

		public int GetPositiveBoostPercentage(int slot)
		{
			return m_boostTime[slot] < 1 ? 0 : m_boostDamage[slot];
		}

		public int GetRawDamage()
		{
			bool altAttackMode = m_useAltAttackMode[m_parent.GetLevel().GetLayoutIndex()];

			if (m_attackerData.GetMultiTargets(altAttackMode))
			{
				return m_attackerData.GetDamage(0);
			}

			if (altAttackMode)
			{
				return m_attackerData.GetAltDamage(0);
			}

			if (GetIsIncreasingDamage())
			{
				int damageLevel = GetDamageLevel();

				if (damageLevel != 0)
				{
					return m_attackerData.GetDamage(damageLevel);
				}
			}

			return i_damage;
		}

		public int GetDPS(int statGetType)
		{
			return LogicGamePlayUtil.SingleHitToDPS(GetDamage(statGetType), GetTotalAttackSpeed());
		}

		public int GetTotalAttackSpeed()
		{
			return GetFiringSpeed() + GetCooldownSpeed();
		}

		public void UnLoadAmmo()
		{
			i_ammo = 0;
			GetParentListener()?.RefreshState();
		}

		public int ChooseProjectileVariant(bool alt, LogicGameObject target)
		{
			if (target == null || target.GetHitpointComponent() == null)
			{
				return 0;
			}

			LogicArrayList<int> variantByTargetMaxHP = m_attackerData.GetProjectileVariantByTargetMaxHP();

			int targetMaxHP = target.GetHitpointComponent().GetMaxHitpoints();
			int count = LogicMath.Min(variantByTargetMaxHP.Size(), m_attackerData.GetNumProjectileVariants(alt));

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
			m_attackDelay[idx] = delay;
			m_targets[idx] = null;
			m_originalTarget = null;
		}

		public int GetBenefit(int idx)
		{
			int x = idx % 25;
			int y = idx / 25;
			int benefit = (ushort)ai_healerTargetWeights[idx];

			if (y > 0)
			{
				benefit += (ushort)ai_healerTargetWeights[idx - 25] >> 2;
			}

			if (y < 24)
			{
				benefit += (ushort)ai_healerTargetWeights[idx + 25] >> 2;
			}

			if (x > 0)
			{
				benefit += (ushort)ai_healerTargetWeights[idx - 1] >> 2;
			}

			if (x < 24)
			{
				benefit += (ushort)ai_healerTargetWeights[idx + 1] >> 2;
			}

			return LogicMath.Min(benefit >> 1, 20);
		}

		public void SetUntargettable(int ms)
		{
			i_undergroundTime = ms;
		}

		public LogicVector2 GetCustomTargetSelectionPosition()
		{
			return m_targetGroups.Size() <= 0 && m_burstTime[0] < 1 ? null : m_targetGroupPosition;
		}

		public void SetDamageBoostPercentage(int percentage)
		{
			i_damageBoostPercentage = percentage;
		}

		public void SetWaitIdleTime(int time)
		{
			i_waitIdleTime = time;
		}

		public LogicGameObject ActivateHeroDeathAbility()
		{
			LogicCharacter pet = (LogicCharacter)m_parent;
			LogicPetData petData = (LogicPetData)pet.GetData();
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

				if (projectileData != null && m_master != null)
				{
					int midX = pet.GetMidX();
					int midY = pet.GetMidY();

					LogicProjectile projectile = (LogicProjectile)LogicGameObjectFactory.CreateGameObject(projectileData, pet.GetLevel(), pet.GetVillageType(), pet.GetStage());

					projectile.SetInitialPosition(pet, midX, midY);
					projectile.SetTarget(midX, midY, i_hitCount, m_master, false);

					pet.GetGameObjectManager().AddGameObject(projectile, -1);

					IncreaseAttackCount();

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
				LogicCharacter character = (LogicCharacter)characters[i];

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
			if (m_attackerData.GetCustomTargetHitBuildingInRange() && m_targets[0] == null)
			{
				m_targets[0] = gameObject;
			}
		}

		public void ForceHitSelf()
		{
			if (m_attackCooldownOverride[0] <= 0)
			{
				m_targets[0] = m_parent;
				Hit(0, false);
			}
		}

		public void SetTargetOverride(LogicGameObject gameObject, int maxNoise)
		{
			LogicLevel level = m_parent.GetLevel();
			LogicArrayList<LogicGameObject> slaves = m_parent.GetSlaves();

			m_value1320 = null;

			if (b_value1312)
			{
				m_parent.GetMovementComponent().Stop();

				b_value1312 = false;
				i_value1316 = LogicDataTables.GetGlobals().GetMovementOverrideCooldownMS() / 64;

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

			if (m_targetOverride != gameObject)
			{
				m_targetOverride = gameObject;
				ForceNewTarget(maxNoise, false);

				if (gameObject != null)
				{
					i_value1316 = 0;

					if (slaves != null && level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("MovementOverrideForPets", true))
					{
						for (int i = 0; i < slaves.Size(); i++)
						{
							slaves[i].GetCombatComponent().i_value1316 = 0;
						}
					}
				}
			}
		}

		public bool HasBurstAttack(bool alt)
		{
			return !alt && GetBurstCount() > 1;
		}

		public int GetDPSFromBurstAttack(bool alt, int extraDamage, int statGetType)
		{
			if (alt)
			{
				return m_attackerData.GetDPSFromBurstAttack(true, extraDamage);
			}

			return LogicGamePlayUtil.GetDPSFromBurstAttack(GetDamage(statGetType) + extraDamage, GetBurstCount(), GetBurstDelay(), GetTotalAttackSpeed(),
														   m_attackerData.GetTargetGroups());
		}
	}
}