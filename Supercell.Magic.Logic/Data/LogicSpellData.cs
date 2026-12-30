using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicSpellData : LogicCombatItemData
	{
		private int[] m_damage;
		private int[] m_troopDamagePermil;
		private int[] m_buildingDamagePermil;
		private int[] m_graveyardHousing;
		private int[] m_resurrectHitpointPercentage;
		private int[] m_poisonDamage;
		private int[] m_executeHealthPermil;
		private int[] m_damagePermilMin;
		private int[] m_damageBoostPercent;
		private int[] m_preferredDamagePermilMin;
		private int[] m_boostTimeMS;
		private int[] m_speedBoost;
		private int[] m_speedBoost2;
		private int[] m_duplicateLifetime;
		private int[] m_jumpBoostMS;
		private int[] m_jumpHousingLimit;
		private int[] m_freezeTimeMS;
		private int[] m_duplicateHousing;
		private int[] m_strengthWeight;
		private int[] m_radius;
		private int[] m_randomRadius;
		private int[] m_timeBetweenHitsMS;
		private int[] m_buildingDamageBoostPercent;
		private int[] m_shieldProjectileSpeed;
		private int[] m_shieldProjectileDamageMod;
		private int[] m_extraHealthPermil;
		private int[] m_extraHealthMin;
		private int[] m_extraHealthMax;
		private int[] m_attackSpeedBoost;
		private int[] m_maxUnitsHit;
		private int[] m_numberOfHits;

		private bool m_randomRadiusAffectsOnlyGfx;
		private bool m_poisonIncreaseSlowly;
		private bool m_poisonAffectAir;
		private bool m_scaleByTownHall;
		private bool m_snapToGrid;
		private bool m_boostDefenders;
		private bool m_boostLinkedToPoison;
		private bool m_scaleDeployEffects;

		private int m_pauseCombatComponentMs;
		private int m_damageTHPercent;
		private int m_shrinkReduceSpeedRatio;
		private int m_shrinkHitpointsRatio;
		private int m_deployEffect2Delay;
		private int m_hitTimeMS;
		private int m_deployTimeMS;
		private int m_chargingTimeMS;
		private int m_spellForgeLevel;
		private int m_numObstacles;
		private int m_preferredTargetDamageMod;
		private int m_heroDamageMultiplier;

		private string m_targetInfoString;

		private LogicObstacleData m_spawnObstacle;
		private LogicData m_preferredTarget;
		private int m_graveyardUnitHousing;

		private LogicCharacterData[][] m_summonTroop;
		private int[][] m_unitsToSpawn;
		private int[][] m_spawnUpgradeLevel;
		private int[][] m_spawnDuration;
		private int[][] m_spawnFirstGroupSize;

		private LogicEffectData[] m_preDeployEffect;
		private LogicEffectData[] m_deployEffect;
		private LogicEffectData[] m_deployEffect2;
		private LogicEffectData[] m_enemyDeployEffect;
		private LogicEffectData[] m_chargingEffect;
		private LogicEffectData[] m_hitEffect;

		private int[] m_minDamage;
		private LogicEffectData[] m_inactiveEffectData;
		private LogicEffectData[] m_endEffectData;
		private int[] m_freezeOuterTimeMS;
		private int[] m_immortalTime;
		private int[] m_shieldTime;
		private int[] m_shieldProtectionPercent;
		private int[] m_changeTeamTime;
		private int[] m_invisibilityTime;
		private int[] m_stunTimeMS;
		private int[] m_givenSpecialAbilityLevel;
		private int[] m_tornadoForce1;
		private int[] m_tornadoForce2;
		private int[] m_tornadoForce3;
		private int[] m_tornadoForce4;
		private int[] m_tornadoForce5;
		private int[] m_tornadoForceAir1;
		private int[] m_tornadoForceAir2;
		private int[] m_tornadoForceAir3;
		private int[] m_tornadoForceAir4;
		private int[] m_tornadoForceAir5;
		private int[] m_tornadoRotationSpeed;
		private int[] m_tornadoSpeedTowardsCenter;
		private int[] m_tornadoInnerRadius;
		private int[] m_tornadoInnerForcePercent;
		private int[] m_tornadoOuterForcePercent;
		private int[] m_recallHousing;
		private int m_coneAngle;
		private int m_minRadius;
		private int m_freezePercent;
		private bool m_destroyWalls;
		private bool m_affectsSiegeMachines;
		private bool m_hideImmunityVFX;
		private LogicCharacterData m_graveyardGroundUnitData;
		private LogicCharacterData m_graveyardAirUnitData;
		private LogicSpecialAbilityData m_giveSpecialAbilityData;
		private LogicSpellData m_chainSpellData;
		private bool m_useNoSpawnDelay;
		private LogicObstacleData m_tombStoneData;
		private int m_numTombStones;
		private bool m_overgrowth;
		private int m_targetingRadius;
		private LogicProjectileData m_targetedProjectileData;
		private LogicEffectData m_targetedAgainEffectData;
		private bool m_masterAura;
		private bool m_noClipping;
		private int m_value1012;
		private LogicData[] m_value1080;

		public LogicSpellData(CSVRow row, LogicDataTable table) : base(row, table)
		{
		}

		/// <summary>The number of attacks on a district for which the spell stays. Only the spells of the Clan Capital do.</summary>
		public virtual int GetCapitalAttackCount()
		{
			return 0;
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_damage = new int[m_upgradeLevelCount];
			m_troopDamagePermil = new int[m_upgradeLevelCount];
			m_buildingDamagePermil = new int[m_upgradeLevelCount];
			m_graveyardHousing = new int[m_upgradeLevelCount];
			m_resurrectHitpointPercentage = new int[m_upgradeLevelCount];
			m_executeHealthPermil = new int[m_upgradeLevelCount];
			m_damagePermilMin = new int[m_upgradeLevelCount];
			m_preferredDamagePermilMin = new int[m_upgradeLevelCount];
			m_boostTimeMS = new int[m_upgradeLevelCount];
			m_speedBoost = new int[m_upgradeLevelCount];
			m_speedBoost2 = new int[m_upgradeLevelCount];
			m_damageBoostPercent = new int[m_upgradeLevelCount];
			m_duplicateLifetime = new int[m_upgradeLevelCount];
			m_duplicateHousing = new int[m_upgradeLevelCount];
			m_radius = new int[m_upgradeLevelCount];
			m_numberOfHits = new int[m_upgradeLevelCount];
			m_randomRadius = new int[m_upgradeLevelCount];
			m_timeBetweenHitsMS = new int[m_upgradeLevelCount];
			m_jumpBoostMS = new int[m_upgradeLevelCount];
			m_jumpHousingLimit = new int[m_upgradeLevelCount];
			m_freezeTimeMS = new int[m_upgradeLevelCount];
			m_strengthWeight = new int[m_upgradeLevelCount];
			m_buildingDamageBoostPercent = new int[m_upgradeLevelCount];
			m_shieldProjectileSpeed = new int[m_upgradeLevelCount];
			m_shieldProjectileDamageMod = new int[m_upgradeLevelCount];
			m_extraHealthPermil = new int[m_upgradeLevelCount];
			m_extraHealthMin = new int[m_upgradeLevelCount];
			m_extraHealthMax = new int[m_upgradeLevelCount];
			m_poisonDamage = new int[m_upgradeLevelCount];
			m_attackSpeedBoost = new int[m_upgradeLevelCount];
			m_maxUnitsHit = new int[m_upgradeLevelCount];
			m_summonTroop = new LogicCharacterData[m_upgradeLevelCount][];
			m_unitsToSpawn = new int[m_upgradeLevelCount][];
			m_spawnUpgradeLevel = new int[m_upgradeLevelCount][];
			m_spawnDuration = new int[m_upgradeLevelCount][];
			m_spawnFirstGroupSize = new int[m_upgradeLevelCount][];

			m_preDeployEffect = new LogicEffectData[m_upgradeLevelCount];
			m_deployEffect = new LogicEffectData[m_upgradeLevelCount];
			m_deployEffect2 = new LogicEffectData[m_upgradeLevelCount];
			m_enemyDeployEffect = new LogicEffectData[m_upgradeLevelCount];
			m_chargingEffect = new LogicEffectData[m_upgradeLevelCount];
			m_hitEffect = new LogicEffectData[m_upgradeLevelCount];
			m_minDamage = new int[m_upgradeLevelCount];
			m_inactiveEffectData = new LogicEffectData[m_upgradeLevelCount];
			m_endEffectData = new LogicEffectData[m_upgradeLevelCount];
			m_freezeOuterTimeMS = new int[m_upgradeLevelCount];
			m_immortalTime = new int[m_upgradeLevelCount];
			m_shieldTime = new int[m_upgradeLevelCount];
			m_shieldProtectionPercent = new int[m_upgradeLevelCount];
			m_changeTeamTime = new int[m_upgradeLevelCount];
			m_invisibilityTime = new int[m_upgradeLevelCount];
			m_stunTimeMS = new int[m_upgradeLevelCount];
			m_givenSpecialAbilityLevel = new int[m_upgradeLevelCount];
			m_tornadoForce1 = new int[m_upgradeLevelCount];
			m_tornadoForce2 = new int[m_upgradeLevelCount];
			m_tornadoForce3 = new int[m_upgradeLevelCount];
			m_tornadoForce4 = new int[m_upgradeLevelCount];
			m_tornadoForce5 = new int[m_upgradeLevelCount];
			m_tornadoForceAir1 = new int[m_upgradeLevelCount];
			m_tornadoForceAir2 = new int[m_upgradeLevelCount];
			m_tornadoForceAir3 = new int[m_upgradeLevelCount];
			m_tornadoForceAir4 = new int[m_upgradeLevelCount];
			m_tornadoForceAir5 = new int[m_upgradeLevelCount];
			m_tornadoRotationSpeed = new int[m_upgradeLevelCount];
			m_tornadoSpeedTowardsCenter = new int[m_upgradeLevelCount];
			m_tornadoInnerRadius = new int[m_upgradeLevelCount];
			m_tornadoInnerForcePercent = new int[m_upgradeLevelCount];
			m_tornadoOuterForcePercent = new int[m_upgradeLevelCount];
			m_recallHousing = new int[m_upgradeLevelCount];

			for (int i = 0; i < m_upgradeLevelCount; i++)
			{
				m_damage[i] = LogicGamePlayUtil.DPSToSingleHit(GetClampedIntegerValue("Damage", i), 1000);
				m_troopDamagePermil[i] = GetClampedIntegerValue("TroopDamagePermil", i);
				m_buildingDamagePermil[i] = GetClampedIntegerValue("BuildingDamagePermil", i);
				m_graveyardHousing[i] = GetClampedIntegerValue("GraveyardHousing", i);
				m_resurrectHitpointPercentage[i] = GetClampedIntegerValue("ResurrectHitpointPercentage", i);
				m_executeHealthPermil[i] = GetClampedIntegerValue("ExecuteHealthPermil", i);
				m_damagePermilMin[i] = GetClampedIntegerValue("DamagePermilMin", i);
				m_preferredDamagePermilMin[i] = GetClampedIntegerValue("PreferredDamagePermilMin", i);
				m_boostTimeMS[i] = GetClampedIntegerValue("BoostTimeMS", i);
				m_speedBoost[i] = GetClampedIntegerValue("SpeedBoost", i);
				m_speedBoost2[i] = GetClampedIntegerValue("SpeedBoost2", i);
				m_damageBoostPercent[i] = GetClampedIntegerValue("DamageBoostPercent", i);
				m_duplicateLifetime[i] = GetClampedIntegerValue("DuplicateLifetime", i);
				m_duplicateHousing[i] = GetClampedIntegerValue("DuplicateHousing", i);
				m_radius[i] = (GetClampedIntegerValue("Radius", i) << 9) / 100;
				m_numberOfHits[i] = GetClampedIntegerValue("NumberOfHits", i);
				m_randomRadius[i] = (GetClampedIntegerValue("RandomRadius", i) << 9) / 100;
				m_timeBetweenHitsMS[i] = GetClampedIntegerValue("TimeBetweenHitsMS", i);
				m_jumpBoostMS[i] = GetClampedIntegerValue("JumpBoostMS", i);
				m_jumpHousingLimit[i] = GetClampedIntegerValue("JumpHousingLimit", i);
				m_hitEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("HitEffect", i), this);
				m_chargingEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("ChargingEffect", i), this);
				m_preDeployEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("PreDeployEffect", i), this);
				m_deployEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("DeployEffect", i), this);
				m_enemyDeployEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("EnemyDeployEffect", i), this);
				m_deployEffect2[i] = LogicDataTables.GetEffectByName(GetClampedValue("DeployEffect2", i), this);
				m_freezeTimeMS[i] = GetClampedIntegerValue("FreezeTimeMS", i);
				m_strengthWeight[i] = GetClampedIntegerValue("StrengthWeight", i);
				m_buildingDamageBoostPercent[i] = GetClampedIntegerValue("BuildingDamageBoostPercent", i);
				m_shieldProjectileSpeed[i] = GetClampedIntegerValue("ShieldProjectileSpeed", i);
				m_shieldProjectileDamageMod[i] = GetClampedIntegerValue("ShieldProjectileDamageMod", i);
				m_extraHealthPermil[i] = GetClampedIntegerValue("ExtraHealthPermil", i);
				m_extraHealthMin[i] = GetClampedIntegerValue("ExtraHealthMin", i);
				m_extraHealthMax[i] = GetClampedIntegerValue("ExtraHealthMax", i);
				m_poisonDamage[i] = LogicGamePlayUtil.DPSToSingleHit(GetClampedIntegerValue("PoisonDPS", i), 1000);
				m_attackSpeedBoost[i] = GetClampedIntegerValue("AttackSpeedBoost", i);
				m_maxUnitsHit[i] = GetClampedIntegerValue("MaxUnitsHit", i);

				m_minDamage[i] = LogicGamePlayUtil.DPSToSingleHit(GetClampedIntegerValue("MinDamage", i), 1000);
				m_inactiveEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("InactiveEffect", i), this);
				m_endEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("EndEffect", i), this);
				m_freezeOuterTimeMS[i] = GetClampedIntegerValue("FreezeOuterTimeMS", i);
				m_immortalTime[i] = GetClampedIntegerValue("ImmortalTime", i);
				m_shieldTime[i] = GetClampedIntegerValue("ShieldTime", i);
				m_shieldProtectionPercent[i] = GetClampedIntegerValue("ShieldProtectionPercent", i);
				m_changeTeamTime[i] = GetClampedIntegerValue("ChangeTeamTime", i);
				m_invisibilityTime[i] = GetClampedIntegerValue("InvisibilityTime", i);
				m_stunTimeMS[i] = GetClampedIntegerValue("StunTimeMS", i);
				m_givenSpecialAbilityLevel[i] = GetClampedIntegerValue("GivenSpecialAbilityLevel", i) - 1;
				m_tornadoForce1[i] = GetClampedIntegerValue("TornadoForce1", i);
				m_tornadoForce2[i] = GetClampedIntegerValue("TornadoForce2", i);
				m_tornadoForce3[i] = GetClampedIntegerValue("TornadoForce3", i);
				m_tornadoForce4[i] = GetClampedIntegerValue("TornadoForce4", i);
				m_tornadoForce5[i] = GetClampedIntegerValue("TornadoForce5", i);
				m_tornadoForceAir1[i] = GetClampedIntegerValue("TornadoForceAir1", i);
				m_tornadoForceAir2[i] = GetClampedIntegerValue("TornadoForceAir2", i);
				m_tornadoForceAir3[i] = GetClampedIntegerValue("TornadoForceAir3", i);
				m_tornadoForceAir4[i] = GetClampedIntegerValue("TornadoForceAir4", i);
				m_tornadoForceAir5[i] = GetClampedIntegerValue("TornadoForceAir5", i);
				m_tornadoRotationSpeed[i] = GetClampedIntegerValue("TornadoRotationSpeed", i);
				m_tornadoSpeedTowardsCenter[i] = GetClampedIntegerValue("TornadoSpeedTowardsCenter", i);
				m_tornadoInnerRadius[i] = GetClampedIntegerValue("TornadoInnerRadius", i);
				m_tornadoInnerForcePercent[i] = GetClampedIntegerValue("TornadoInnerForcePercent", i);
				m_tornadoOuterForcePercent[i] = GetClampedIntegerValue("TornadoOuterForcePercent", i);
				m_recallHousing[i] = GetClampedIntegerValue("RecallHousing", i);

				string summonTroop = GetClampedValue("SummonTroop", i);

				if (summonTroop.Length != 0)
				{
					string[] summonTroops = summonTroop.Split(';');
					string[] unitsToSpawn = GetClampedValue("UnitsToSpawn", i).Split(';');
					string[] spawnUpgradeLevels = GetClampedValue("SpawnUpgradeLevel", i).Split(';');
					string[] spawnDurations = GetClampedValue("SpawnDuration", i).Split(';');
					string[] spawnFirstGroupSizes = GetClampedValue("SpawnFirstGroupSize", i).Split(';');

					m_summonTroop[i] = new LogicCharacterData[summonTroops.Length];
					m_unitsToSpawn[i] = new int[unitsToSpawn.Length];
					m_spawnUpgradeLevel[i] = new int[spawnUpgradeLevels.Length];
					m_spawnDuration[i] = new int[spawnDurations.Length];
					m_spawnFirstGroupSize[i] = new int[spawnFirstGroupSizes.Length];

					for (int j = 0; j < summonTroops.Length; j++)
					{
						m_summonTroop[i][j] = LogicDataTables.GetCharacterByName(summonTroops[j], this);
					}

					for (int j = 0; j < unitsToSpawn.Length; j++)
					{
						m_unitsToSpawn[i][j] = LogicStringUtil.ConvertToInt(unitsToSpawn[j]);
					}

					for (int j = 0; j < spawnUpgradeLevels.Length; j++)
					{
						m_spawnUpgradeLevel[i][j] = LogicMath.Max(LogicStringUtil.ConvertToInt(spawnUpgradeLevels[j]), 1) - 1;
					}

					for (int j = 0; j < spawnDurations.Length; j++)
					{
						m_spawnDuration[i][j] = LogicStringUtil.ConvertToInt(spawnDurations[j]);
					}

					for (int j = 0; j < spawnFirstGroupSizes.Length; j++)
					{
						m_spawnFirstGroupSize[i][j] = LogicStringUtil.ConvertToInt(spawnFirstGroupSizes[j]);
					}
				}
			}

			m_poisonIncreaseSlowly = GetBooleanValue("PoisonIncreaseSlowly", 0);
			m_poisonAffectAir = GetBooleanValue("PoisonAffectAir", 0);
			m_scaleByTownHall = GetBooleanValue("ScaleByTH", 0);
			m_pauseCombatComponentMs = GetIntegerValue("PauseCombatComponentsMs", 0);
			m_damageTHPercent = GetIntegerValue("DamageTHPercent", 0);

			if (m_damageTHPercent <= 0)
			{
				m_damageTHPercent = 100;
			}

			m_shrinkReduceSpeedRatio = GetIntegerValue("ShrinkReduceSpeedRatio", 0);
			m_shrinkHitpointsRatio = GetIntegerValue("ShrinkHitpointsRatio", 0);
			m_deployEffect2Delay = GetIntegerValue("DeployEffect2Delay", 0);
			m_hitTimeMS = GetIntegerValue("HitTimeMS", 0);
			m_deployTimeMS = GetIntegerValue("DeployTimeMS", 0);
			m_chargingTimeMS = GetIntegerValue("ChargingTimeMS", 0);
			m_spellForgeLevel = GetIntegerValue("SpellForgeLevel", 0) - 1;
			m_randomRadiusAffectsOnlyGfx = GetBooleanValue("RandomRadiusAffectsOnlyGfx", 0);
			m_spawnObstacle = LogicDataTables.GetObstacleByName(GetValue("SpawnObstacle", 0), this);
			m_numObstacles = GetIntegerValue("NumObstacles", 0);
			m_targetInfoString = GetValue("TargetInfoString", 0);

			string preferredTarget = GetValue("PreferredTarget", 0);

			if (preferredTarget.Length != 0)
			{
				m_preferredTarget = LogicDataTables.GetBuildingClassByName(preferredTarget, null);

				if (m_preferredTarget == null)
				{
					m_preferredTarget = LogicDataTables.GetBuildingByName(preferredTarget, null);

					if (m_preferredTarget == null)
					{
						m_preferredTarget = LogicDataTables.GetCharacterByName(preferredTarget, null);

						if (m_preferredTarget == null)
						{
							Debugger.Warning(string.Format("CSV row ({0}) has an invalid reference ({1})", GetName(), preferredTarget));
						}
					}
				}
			}

			m_preferredTargetDamageMod = GetIntegerValue("PreferredTargetDamageMod", 0);

			if (m_preferredTargetDamageMod == 0)
			{
				m_preferredTargetDamageMod = 100;
			}

			m_heroDamageMultiplier = GetIntegerValue("HeroDamageMultiplier", 0);

			if (m_heroDamageMultiplier == 0)
			{
				m_heroDamageMultiplier = 100;
			}

			m_snapToGrid = GetBooleanValue("SnapToGrid", 0);
			m_boostDefenders = GetBooleanValue("BoostDefenders", 0);
			m_boostLinkedToPoison = GetBooleanValue("BoostLinkedToPoison", 0);
			m_scaleDeployEffects = GetBooleanValue("ScaleDeployEffects", 0);
			m_graveyardUnitHousing = GetIntegerValue("GraveyardUnitHousing", 0);

			m_coneAngle = GetIntegerValue("ConeAngle", 0);
			m_minRadius = (GetIntegerValue("MinRadius", 0) << 9) / 100;
			m_freezePercent = GetIntegerValue("FreezePercent", 0);

			if (m_freezePercent < 1 || m_freezePercent > 100)
			{
				m_freezePercent = 100;
			}

			m_destroyWalls = GetBooleanValue("DestroyWalls", 0);
			m_affectsSiegeMachines = GetBooleanValue("AffectsSiegeMachines", 0);
			m_hideImmunityVFX = GetBooleanValue("HideImmunityVFX", 0);
			if (m_graveyardUnitHousing > 0)
			{
				m_graveyardGroundUnitData = LogicDataTables.GetCharacterByName(GetValue("GraveyardGroundUnit", 0), this);
				m_graveyardAirUnitData = LogicDataTables.GetCharacterByName(GetValue("GraveyardAirUnit", 0), this);
			}

			m_giveSpecialAbilityData = LogicDataTables.GetSpecialAbilityByName(GetValue("GiveSpecialAbility", 0), this);
			m_chainSpellData = LogicDataTables.GetSpellByName(GetValue("ChainSpell", 0), this);
			m_useNoSpawnDelay = GetBooleanValue("UseNoSpawnDelay", 0);

			// LogicSpellData::createReferences (0x100A82440) carries the last nonempty preview forward.
			if (m_row.GetColumnIndexByName("PreviewScenario") >= 0)
			{
				int count = GetArraySize("PreviewScenario");
				m_value1080 = new LogicData[m_upgradeLevelCount];
				LogicData preview = null;

				for (int i = 0; i < m_upgradeLevelCount; i++)
				{
					if (i < count)
					{
						string name = GetValue("PreviewScenario", i);

						if (name.Length != 0)
						{
							preview = LogicDataTables.GetPreviewScenarioByName(name, this);
						}
					}

					m_value1080[i] = preview;
				}
			}

			m_tombStoneData = LogicDataTables.GetObstacleByName(GetValue("TombStone", 0), this);
			m_numTombStones = GetIntegerValue("NumTombStones", 0);
			m_overgrowth = GetBooleanValue("Overgrowth", 0);
			m_targetingRadius = (GetIntegerValue("TargetingRadius", 0) << 9) / 100;
			m_targetedProjectileData = LogicDataTables.GetProjectileByName(GetValue("TargetedProjectile", 0), this);
			m_targetedAgainEffectData = LogicDataTables.GetEffectByName(GetValue("TargetedAgainEffect", 0), this);
			m_masterAura = GetBooleanValue("MasterAura", 0);
			m_noClipping = GetBooleanValue("NoClipping", 0);
			m_value1012 = (GetBooleanValue("ImmunitySiegeMachines", 0) ? 1 : 0) |
							   (GetBooleanValue("ImmunityOtherCharacters", 0) ? 2 : 0) |
							   (GetBooleanValue("ImmunityTH_CC", 0) ? 4 : 0) |
							   (GetBooleanValue("ImmunityStorages", 0) ? 8 : 0) |
							   (GetBooleanValue("ImmunityWalls", 0) ? 16 : 0) |
							   (GetBooleanValue("ImmunityOtherBuildings", 0) ? 32 : 0);
			ParseStatBars();
		}

		/// <summary>The immunity types (see LogicGameObjectData.GetImmunityType) that this spell does not affect.</summary>
		public int GetValue1012()
		{
			return m_value1012;
		}

		public override int GetRequiredProductionHouseLevel()
		{
			return m_spellForgeLevel;
		}

		// LogicSpellData::getTotalTime (0x100A85E54).
		public int GetTotalTime(int upgLevel)
		{
			if (m_freezeTimeMS[upgLevel] != 0)
			{
				return m_freezeTimeMS[upgLevel];
			}

			int duration = m_shieldTime[upgLevel] != 0 ? m_shieldTime[upgLevel] : m_immortalTime[upgLevel];
			return duration + m_timeBetweenHitsMS[upgLevel] * (m_numberOfHits[upgLevel] - 1);
		}

		public bool IsDamageSpell()
		{
			return m_damage[0] > 0 || m_buildingDamagePermil[0] > 0 || m_troopDamagePermil[0] > 0 || m_poisonDamage[0] > 0;
		}

		/// <summary>v17.360.13 LogicSpellData::hasGraveyardCapability(int)</summary>
		public bool HasGraveyardCapability(int upgLevel)
		{
			return m_graveyardHousing[upgLevel] >= 1 && m_graveyardUnitHousing > 0;
		}

		/// <summary>v17.360.13 LogicSpellData::isConsideredAttackingSpell (0x100A85F88)</summary>
		public bool IsConsideredAttackingSpell(int upgLevel, bool graveyard)
		{
			return m_damage[0] > 0 || m_buildingDamagePermil[0] > 0 || m_summonTroop[upgLevel] != null || graveyard && HasGraveyardCapability(upgLevel) ||
				   m_resurrectHitpointPercentage[upgLevel] > 0;
		}

		public bool GetRandomRadiusAffectsOnlyGfx()
		{
			return m_randomRadiusAffectsOnlyGfx;
		}

		public bool GetPoisonIncreaseSlowly()
		{
			return m_poisonIncreaseSlowly;
		}

		public bool GetPoisonAffectAir()
		{
			return m_poisonAffectAir;
		}

		public bool IsScaleByTownHall()
		{
			return m_scaleByTownHall;
		}

		public bool GetSnapToGrid()
		{
			return m_snapToGrid;
		}

		public bool GetBoostDefenders()
		{
			return m_boostDefenders;
		}

		public bool GetBoostLinkedToPoison()
		{
			return m_boostLinkedToPoison;
		}

		public bool GetScaleDeployEffects()
		{
			return m_scaleDeployEffects;
		}

		public int GetDamage(int upgLevel)
		{
			return m_damage[upgLevel];
		}

		public int GetPauseCombatComponentMs()
		{
			return m_pauseCombatComponentMs;
		}

		public int GetDamageTHPercent()
		{
			return m_damageTHPercent;
		}

		public int GetShrinkReduceSpeedRatio()
		{
			return m_shrinkReduceSpeedRatio;
		}

		public int GetShrinkHitpointsRatio()
		{
			return m_shrinkHitpointsRatio;
		}

		public int GetDeployEffect2Delay()
		{
			return m_deployEffect2Delay;
		}

		public int GetHitTimeMS()
		{
			return m_hitTimeMS;
		}

		public int GetDeployTimeMS()
		{
			return m_deployTimeMS;
		}

		public int GetChargingTimeMS()
		{
			return m_chargingTimeMS;
		}

		public int GetSpellForgeLevel()
		{
			return m_spellForgeLevel;
		}

		public int GetNumObstacles()
		{
			return m_numObstacles;
		}

		public int GetPreferredTargetDamageMod()
		{
			return m_preferredTargetDamageMod;
		}

		public int GetHeroDamageMultiplier()
		{
			return m_heroDamageMultiplier;
		}

		public string GetTargetInfoString()
		{
			return m_targetInfoString;
		}

		public int GetBuildingDamagePermil(int upgLevel)
		{
			return m_buildingDamagePermil[upgLevel];
		}

		public int GetTroopDamagePermil(int upgLevel)
		{
			return m_troopDamagePermil[upgLevel];
		}

		public int GetExecuteHealthPermil(int upgLevel)
		{
			return m_executeHealthPermil[upgLevel];
		}

		public int GetDamagePermilMin(int upgLevel)
		{
			return m_damagePermilMin[upgLevel];
		}

		public int GetPreferredDamagePermilMin(int upgLevel)
		{
			return m_preferredDamagePermilMin[upgLevel];
		}

		public int GetPoisonDamage(int upgLevel)
		{
			return m_poisonDamage[upgLevel];
		}

		public int GetDamageBoostPercent(int upgLevel)
		{
			return m_damageBoostPercent[upgLevel];
		}

		public int GetBuildingDamageBoostPercent(int upgLevel)
		{
			return m_buildingDamageBoostPercent[upgLevel];
		}

		public int GetSpeedBoost(int upgLevel)
		{
			return m_speedBoost[upgLevel];
		}

		public int GetSpeedBoost2(int upgLevel)
		{
			return m_speedBoost2[upgLevel];
		}

		public int GetJumpBoostMS(int upgLevel)
		{
			return m_jumpBoostMS[upgLevel];
		}

		public int GetJumpHousingLimit(int upgLevel)
		{
			return m_jumpHousingLimit[upgLevel];
		}

		public int GetFreezeTimeMS(int upgLevel)
		{
			return m_freezeTimeMS[upgLevel];
		}

		public int GetDuplicateHousing(int upgLevel)
		{
			return m_duplicateHousing[upgLevel];
		}

		public int GetDuplicateLifetime(int upgLevel)
		{
			return m_duplicateLifetime[upgLevel];
		}

		public int GetUnitsToSpawn(int upgLevel, int idx)
		{
			return m_unitsToSpawn[upgLevel][idx];
		}

		public int GetSpawnUpgradeLevel(int upgLevel, int idx)
		{
			return m_spawnUpgradeLevel[upgLevel][idx];
		}

		public int GetSpawnDuration(int upgLevel, int idx)
		{
			return m_spawnDuration[upgLevel][idx];
		}

		public int GetSpawnFirstGroupSize(int upgLevel, int idx)
		{
			return m_spawnFirstGroupSize[upgLevel][idx];
		}

		public int GetStrengthWeight(int upgLevel)
		{
			return m_strengthWeight[upgLevel];
		}

		public int GetRandomRadius(int upgLevel)
		{
			return m_randomRadius[upgLevel];
		}

		public int GetRadius(int upgLevel)
		{
			return m_radius[upgLevel];
		}

		public int GetTimeBetweenHitsMS(int upgLevel)
		{
			return m_timeBetweenHitsMS[upgLevel];
		}

		public int GetMaxUnitsHit(int upgLevel)
		{
			return m_maxUnitsHit[upgLevel];
		}

		public int GetNumberOfHits(int upgLevel)
		{
			return m_numberOfHits[upgLevel];
		}

		public int GetExtraHealthPermil(int upgLevel)
		{
			return m_extraHealthPermil[upgLevel];
		}

		public int GetExtraHealthMin(int upgLevel)
		{
			return m_extraHealthMin[upgLevel];
		}

		public int GetExtraHealthMax(int upgLevel)
		{
			return m_extraHealthMax[upgLevel];
		}

		public int GetShieldProjectileSpeed(int upgLevel)
		{
			return m_shieldProjectileSpeed[upgLevel];
		}

		public int GetShieldProjectileDamageMod(int upgLevel)
		{
			return m_shieldProjectileDamageMod[upgLevel];
		}

		public int GetAttackSpeedBoost(int upgLevel)
		{
			return m_attackSpeedBoost[upgLevel];
		}

		public int GetBoostTimeMS(int upgLevel)
		{
			return m_boostTimeMS[upgLevel];
		}

		public LogicObstacleData GetSpawnObstacle()
		{
			return m_spawnObstacle;
		}

		public LogicEffectData GetPreDeployEffect(int upgLevel)
		{
			return m_preDeployEffect[upgLevel];
		}

		public LogicEffectData GetDeployEffect(int upgLevel)
		{
			return m_deployEffect[upgLevel];
		}

		public LogicEffectData GetEnemyDeployEffect(int upgLevel)
		{
			return m_enemyDeployEffect[upgLevel];
		}

		public LogicEffectData GetDeployEffect2(int upgLevel)
		{
			return m_deployEffect2[upgLevel];
		}

		public LogicEffectData GetChargingEffect(int upgLevel)
		{
			return m_chargingEffect[upgLevel];
		}

		public LogicEffectData GetHitEffect(int upgLevel)
		{
			return m_hitEffect[upgLevel];
		}

		public LogicData GetPreferredTarget()
		{
			return m_preferredTarget;
		}

		public LogicCharacterData GetSummonTroop()
		{
			return m_summonTroop[0]?[0];
		}

		public LogicCharacterData GetSummonTroop(int upgLevel, int idx)
		{
			return m_summonTroop[upgLevel][idx];
		}

		/// <summary>How many different troops the spell summons.</summary>
		public int GetSummonTroopCount(int upgLevel)
		{
			return m_summonTroop[upgLevel] != null ? m_summonTroop[upgLevel].Length : 0;
		}

		public override int GetCombatItemType()
		{
			return 1;
		}

		public int GetMinDamage(int upgLevel)
		{
			return m_minDamage[upgLevel];
		}

		public LogicEffectData GetInactiveEffect(int upgLevel)
		{
			return m_inactiveEffectData[upgLevel];
		}

		public LogicEffectData GetEndEffect(int upgLevel)
		{
			return m_endEffectData[upgLevel];
		}

		public int GetFreezeOuterTimeMS(int upgLevel)
		{
			return m_freezeOuterTimeMS[upgLevel];
		}

		public int GetImmortalTime(int upgLevel)
		{
			return m_immortalTime[upgLevel];
		}

		public int GetShieldTime(int upgLevel)
		{
			return m_shieldTime[upgLevel];
		}

		public int GetShieldProtectionPercent(int upgLevel)
		{
			return m_shieldProtectionPercent[upgLevel];
		}

		public int GetChangeTeamTime(int upgLevel)
		{
			return m_changeTeamTime[upgLevel];
		}

		public int GetInvisibilityTime(int upgLevel)
		{
			return m_invisibilityTime[upgLevel];
		}

		public int GetStunTimeMS(int upgLevel)
		{
			return m_stunTimeMS[upgLevel];
		}

		public int GetGivenSpecialAbilityLevel(int upgLevel)
		{
			return m_givenSpecialAbilityLevel[upgLevel];
		}

		public int GetTornadoForce(int tier, int upgLevel, bool air)
		{
			if (tier <= 0)
			{
				return air ? m_tornadoForceAir1[upgLevel] : m_tornadoForce1[upgLevel];
			}

			switch (tier)
			{
				case 1:
					return air ? m_tornadoForceAir2[upgLevel] : m_tornadoForce2[upgLevel];
				case 2:
					return air ? m_tornadoForceAir3[upgLevel] : m_tornadoForce3[upgLevel];
				case 3:
					return air ? m_tornadoForceAir4[upgLevel] : m_tornadoForce4[upgLevel];
				default:
					return air ? m_tornadoForceAir5[upgLevel] : m_tornadoForce5[upgLevel];
			}
		}

		public int GetTornadoRotationSpeed(int upgLevel)
		{
			return m_tornadoRotationSpeed[upgLevel];
		}

		public int GetTornadoSpeedTowardsCenter(int upgLevel)
		{
			return m_tornadoSpeedTowardsCenter[upgLevel];
		}

		public int GetTornadoInnerRadius(int upgLevel)
		{
			return m_tornadoInnerRadius[upgLevel];
		}

		public int GetTornadoInnerForcePercent(int upgLevel)
		{
			return m_tornadoInnerForcePercent[upgLevel];
		}

		public int GetTornadoOuterForcePercent(int upgLevel)
		{
			return m_tornadoOuterForcePercent[upgLevel];
		}

		public int GetRecallHousing(int upgLevel)
		{
			return m_recallHousing[upgLevel];
		}

		public int GetGraveyardHousing(int upgLevel)
		{
			return m_graveyardHousing[upgLevel];
		}

		public int GetGraveyardUnitHousing()
		{
			return m_graveyardUnitHousing;
		}

		public int GetResurrectHitpointPercentage(int upgLevel)
		{
			return m_resurrectHitpointPercentage[upgLevel];
		}

		public int GetConeAngle()
		{
			return m_coneAngle;
		}

		public int GetMinRadius()
		{
			return m_minRadius;
		}

		public int GetFreezePercent()
		{
			return m_freezePercent;
		}

		public bool GetDestroyWalls()
		{
			return m_destroyWalls;
		}

		public bool GetAffectsSiegeMachines()
		{
			return m_affectsSiegeMachines;
		}

		public bool GetHideImmunityVFX()
		{
			return m_hideImmunityVFX;
		}

		public LogicCharacterData GetGraveyardGroundUnit()
		{
			return m_graveyardGroundUnitData;
		}

		public LogicCharacterData GetGraveyardAirUnit()
		{
			return m_graveyardAirUnitData;
		}

		public LogicSpecialAbilityData GetGiveSpecialAbility()
		{
			return m_giveSpecialAbilityData;
		}

		public LogicSpellData GetChainSpell()
		{
			return m_chainSpellData;
		}

		public bool GetUseNoSpawnDelay()
		{
			return m_useNoSpawnDelay;
		}

		public LogicObstacleData GetTombStone()
		{
			return m_tombStoneData;
		}

		public int GetNumTombStones()
		{
			return m_numTombStones;
		}

		public bool GetOvergrowth()
		{
			return m_overgrowth;
		}

		public int GetTargetingRadius()
		{
			return m_targetingRadius;
		}

		public LogicProjectileData GetTargetedProjectile()
		{
			return m_targetedProjectileData;
		}

		public LogicEffectData GetTargetedAgainEffect()
		{
			return m_targetedAgainEffectData;
		}

		public bool GetMasterAura()
		{
			return m_masterAura;
		}

		public bool GetNoClipping()
		{
			return m_noClipping;
		}
	}
}