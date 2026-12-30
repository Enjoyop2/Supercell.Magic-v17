using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicSpellData : LogicCombatItemData
	{
		private int[] ai_damage;
		private int[] ai_troopDamagePermil;
		private int[] ai_buildingDamagePermil;
		private int[] ai_graveyardHousing;
		private int[] ai_resurrectHitpointPercentage;
		private int[] ai_poisonDamage;
		private int[] ai_executeHealthPermil;
		private int[] ai_damagePermilMin;
		private int[] ai_damageBoostPercent;
		private int[] ai_preferredDamagePermilMin;
		private int[] ai_boostTimeMS;
		private int[] ai_speedBoost;
		private int[] ai_speedBoost2;
		private int[] ai_duplicateLifetime;
		private int[] ai_jumpBoostMS;
		private int[] ai_jumpHousingLimit;
		private int[] ai_freezeTimeMS;
		private int[] ai_duplicateHousing;
		private int[] ai_strengthWeight;
		private int[] ai_radius;
		private int[] ai_randomRadius;
		private int[] ai_timeBetweenHitsMS;
		private int[] ai_buildingDamageBoostPercent;
		private int[] ai_shieldProjectileSpeed;
		private int[] ai_shieldProjectileDamageMod;
		private int[] ai_extraHealthPermil;
		private int[] ai_extraHealthMin;
		private int[] ai_extraHealthMax;
		private int[] ai_attackSpeedBoost;
		private int[] ai_maxUnitsHit;
		private int[] ai_numberOfHits;

		private bool b_randomRadiusAffectsOnlyGfx;
		private bool b_poisonIncreaseSlowly;
		private bool b_poisonAffectAir;
		private bool b_scaleByTownHall;
		private bool b_snapToGrid;
		private bool b_boostDefenders;
		private bool b_boostLinkedToPoison;
		private bool b_scaleDeployEffects;

		private int i_pauseCombatComponentMs;
		private int i_damageTHPercent;
		private int i_shrinkReduceSpeedRatio;
		private int i_shrinkHitpointsRatio;
		private int i_deployEffect2Delay;
		private int i_hitTimeMS;
		private int i_deployTimeMS;
		private int i_chargingTimeMS;
		private int i_spellForgeLevel;
		private int i_numObstacles;
		private int i_preferredTargetDamageMod;
		private int i_heroDamageMultiplier;

		private string s_targetInfoString;

		private LogicObstacleData m_spawnObstacle;
		private LogicData m_preferredTarget;
		private int i_graveyardUnitHousing;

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

		private int[] ai_minDamage;
		private LogicEffectData[] m_inactiveEffectData;
		private LogicEffectData[] m_endEffectData;
		private int[] ai_freezeOuterTimeMS;
		private int[] ai_immortalTime;
		private int[] ai_shieldTime;
		private int[] ai_shieldProtectionPercent;
		private int[] ai_changeTeamTime;
		private int[] ai_invisibilityTime;
		private int[] ai_stunTimeMS;
		private int[] ai_givenSpecialAbilityLevel;
		private int[] ai_tornadoForce1;
		private int[] ai_tornadoForce2;
		private int[] ai_tornadoForce3;
		private int[] ai_tornadoForce4;
		private int[] ai_tornadoForce5;
		private int[] ai_tornadoForceAir1;
		private int[] ai_tornadoForceAir2;
		private int[] ai_tornadoForceAir3;
		private int[] ai_tornadoForceAir4;
		private int[] ai_tornadoForceAir5;
		private int[] ai_tornadoRotationSpeed;
		private int[] ai_tornadoSpeedTowardsCenter;
		private int[] ai_tornadoInnerRadius;
		private int[] ai_tornadoInnerForcePercent;
		private int[] ai_tornadoOuterForcePercent;
		private int[] ai_recallHousing;
		private int i_coneAngle;
		private int i_minRadius;
		private int i_freezePercent;
		private bool b_destroyWalls;
		private bool b_affectsSiegeMachines;
		private bool b_hideImmunityVFX;
		private LogicCharacterData m_graveyardGroundUnitData;
		private LogicCharacterData m_graveyardAirUnitData;
		private LogicSpecialAbilityData m_giveSpecialAbilityData;
		private LogicSpellData m_chainSpellData;
		private bool b_useNoSpawnDelay;
		private LogicObstacleData m_tombStoneData;
		private int i_numTombStones;
		private bool b_overgrowth;
		private int i_targetingRadius;
		private LogicProjectileData m_targetedProjectileData;
		private LogicEffectData m_targetedAgainEffectData;
		private bool b_masterAura;
		private bool b_noClipping;
		private int i_value1012;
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

			ai_damage = new int[m_upgradeLevelCount];
			ai_troopDamagePermil = new int[m_upgradeLevelCount];
			ai_buildingDamagePermil = new int[m_upgradeLevelCount];
			ai_graveyardHousing = new int[m_upgradeLevelCount];
			ai_resurrectHitpointPercentage = new int[m_upgradeLevelCount];
			ai_executeHealthPermil = new int[m_upgradeLevelCount];
			ai_damagePermilMin = new int[m_upgradeLevelCount];
			ai_preferredDamagePermilMin = new int[m_upgradeLevelCount];
			ai_boostTimeMS = new int[m_upgradeLevelCount];
			ai_speedBoost = new int[m_upgradeLevelCount];
			ai_speedBoost2 = new int[m_upgradeLevelCount];
			ai_damageBoostPercent = new int[m_upgradeLevelCount];
			ai_duplicateLifetime = new int[m_upgradeLevelCount];
			ai_duplicateHousing = new int[m_upgradeLevelCount];
			ai_radius = new int[m_upgradeLevelCount];
			ai_numberOfHits = new int[m_upgradeLevelCount];
			ai_randomRadius = new int[m_upgradeLevelCount];
			ai_timeBetweenHitsMS = new int[m_upgradeLevelCount];
			ai_jumpBoostMS = new int[m_upgradeLevelCount];
			ai_jumpHousingLimit = new int[m_upgradeLevelCount];
			ai_freezeTimeMS = new int[m_upgradeLevelCount];
			ai_strengthWeight = new int[m_upgradeLevelCount];
			ai_buildingDamageBoostPercent = new int[m_upgradeLevelCount];
			ai_shieldProjectileSpeed = new int[m_upgradeLevelCount];
			ai_shieldProjectileDamageMod = new int[m_upgradeLevelCount];
			ai_extraHealthPermil = new int[m_upgradeLevelCount];
			ai_extraHealthMin = new int[m_upgradeLevelCount];
			ai_extraHealthMax = new int[m_upgradeLevelCount];
			ai_poisonDamage = new int[m_upgradeLevelCount];
			ai_attackSpeedBoost = new int[m_upgradeLevelCount];
			ai_maxUnitsHit = new int[m_upgradeLevelCount];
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
			ai_minDamage = new int[m_upgradeLevelCount];
			m_inactiveEffectData = new LogicEffectData[m_upgradeLevelCount];
			m_endEffectData = new LogicEffectData[m_upgradeLevelCount];
			ai_freezeOuterTimeMS = new int[m_upgradeLevelCount];
			ai_immortalTime = new int[m_upgradeLevelCount];
			ai_shieldTime = new int[m_upgradeLevelCount];
			ai_shieldProtectionPercent = new int[m_upgradeLevelCount];
			ai_changeTeamTime = new int[m_upgradeLevelCount];
			ai_invisibilityTime = new int[m_upgradeLevelCount];
			ai_stunTimeMS = new int[m_upgradeLevelCount];
			ai_givenSpecialAbilityLevel = new int[m_upgradeLevelCount];
			ai_tornadoForce1 = new int[m_upgradeLevelCount];
			ai_tornadoForce2 = new int[m_upgradeLevelCount];
			ai_tornadoForce3 = new int[m_upgradeLevelCount];
			ai_tornadoForce4 = new int[m_upgradeLevelCount];
			ai_tornadoForce5 = new int[m_upgradeLevelCount];
			ai_tornadoForceAir1 = new int[m_upgradeLevelCount];
			ai_tornadoForceAir2 = new int[m_upgradeLevelCount];
			ai_tornadoForceAir3 = new int[m_upgradeLevelCount];
			ai_tornadoForceAir4 = new int[m_upgradeLevelCount];
			ai_tornadoForceAir5 = new int[m_upgradeLevelCount];
			ai_tornadoRotationSpeed = new int[m_upgradeLevelCount];
			ai_tornadoSpeedTowardsCenter = new int[m_upgradeLevelCount];
			ai_tornadoInnerRadius = new int[m_upgradeLevelCount];
			ai_tornadoInnerForcePercent = new int[m_upgradeLevelCount];
			ai_tornadoOuterForcePercent = new int[m_upgradeLevelCount];
			ai_recallHousing = new int[m_upgradeLevelCount];

			for (int i = 0; i < m_upgradeLevelCount; i++)
			{
				ai_damage[i] = LogicGamePlayUtil.DPSToSingleHit(GetClampedIntegerValue("Damage", i), 1000);
				ai_troopDamagePermil[i] = GetClampedIntegerValue("TroopDamagePermil", i);
				ai_buildingDamagePermil[i] = GetClampedIntegerValue("BuildingDamagePermil", i);
				ai_graveyardHousing[i] = GetClampedIntegerValue("GraveyardHousing", i);
				ai_resurrectHitpointPercentage[i] = GetClampedIntegerValue("ResurrectHitpointPercentage", i);
				ai_executeHealthPermil[i] = GetClampedIntegerValue("ExecuteHealthPermil", i);
				ai_damagePermilMin[i] = GetClampedIntegerValue("DamagePermilMin", i);
				ai_preferredDamagePermilMin[i] = GetClampedIntegerValue("PreferredDamagePermilMin", i);
				ai_boostTimeMS[i] = GetClampedIntegerValue("BoostTimeMS", i);
				ai_speedBoost[i] = GetClampedIntegerValue("SpeedBoost", i);
				ai_speedBoost2[i] = GetClampedIntegerValue("SpeedBoost2", i);
				ai_damageBoostPercent[i] = GetClampedIntegerValue("DamageBoostPercent", i);
				ai_duplicateLifetime[i] = GetClampedIntegerValue("DuplicateLifetime", i);
				ai_duplicateHousing[i] = GetClampedIntegerValue("DuplicateHousing", i);
				ai_radius[i] = (GetClampedIntegerValue("Radius", i) << 9) / 100;
				ai_numberOfHits[i] = GetClampedIntegerValue("NumberOfHits", i);
				ai_randomRadius[i] = (GetClampedIntegerValue("RandomRadius", i) << 9) / 100;
				ai_timeBetweenHitsMS[i] = GetClampedIntegerValue("TimeBetweenHitsMS", i);
				ai_jumpBoostMS[i] = GetClampedIntegerValue("JumpBoostMS", i);
				ai_jumpHousingLimit[i] = GetClampedIntegerValue("JumpHousingLimit", i);
				m_hitEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("HitEffect", i), this);
				m_chargingEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("ChargingEffect", i), this);
				m_preDeployEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("PreDeployEffect", i), this);
				m_deployEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("DeployEffect", i), this);
				m_enemyDeployEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("EnemyDeployEffect", i), this);
				m_deployEffect2[i] = LogicDataTables.GetEffectByName(GetClampedValue("DeployEffect2", i), this);
				ai_freezeTimeMS[i] = GetClampedIntegerValue("FreezeTimeMS", i);
				ai_strengthWeight[i] = GetClampedIntegerValue("StrengthWeight", i);
				ai_buildingDamageBoostPercent[i] = GetClampedIntegerValue("BuildingDamageBoostPercent", i);
				ai_shieldProjectileSpeed[i] = GetClampedIntegerValue("ShieldProjectileSpeed", i);
				ai_shieldProjectileDamageMod[i] = GetClampedIntegerValue("ShieldProjectileDamageMod", i);
				ai_extraHealthPermil[i] = GetClampedIntegerValue("ExtraHealthPermil", i);
				ai_extraHealthMin[i] = GetClampedIntegerValue("ExtraHealthMin", i);
				ai_extraHealthMax[i] = GetClampedIntegerValue("ExtraHealthMax", i);
				ai_poisonDamage[i] = LogicGamePlayUtil.DPSToSingleHit(GetClampedIntegerValue("PoisonDPS", i), 1000);
				ai_attackSpeedBoost[i] = GetClampedIntegerValue("AttackSpeedBoost", i);
				ai_maxUnitsHit[i] = GetClampedIntegerValue("MaxUnitsHit", i);

				ai_minDamage[i] = LogicGamePlayUtil.DPSToSingleHit(GetClampedIntegerValue("MinDamage", i), 1000);
				m_inactiveEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("InactiveEffect", i), this);
				m_endEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("EndEffect", i), this);
				ai_freezeOuterTimeMS[i] = GetClampedIntegerValue("FreezeOuterTimeMS", i);
				ai_immortalTime[i] = GetClampedIntegerValue("ImmortalTime", i);
				ai_shieldTime[i] = GetClampedIntegerValue("ShieldTime", i);
				ai_shieldProtectionPercent[i] = GetClampedIntegerValue("ShieldProtectionPercent", i);
				ai_changeTeamTime[i] = GetClampedIntegerValue("ChangeTeamTime", i);
				ai_invisibilityTime[i] = GetClampedIntegerValue("InvisibilityTime", i);
				ai_stunTimeMS[i] = GetClampedIntegerValue("StunTimeMS", i);
				ai_givenSpecialAbilityLevel[i] = GetClampedIntegerValue("GivenSpecialAbilityLevel", i) - 1;
				ai_tornadoForce1[i] = GetClampedIntegerValue("TornadoForce1", i);
				ai_tornadoForce2[i] = GetClampedIntegerValue("TornadoForce2", i);
				ai_tornadoForce3[i] = GetClampedIntegerValue("TornadoForce3", i);
				ai_tornadoForce4[i] = GetClampedIntegerValue("TornadoForce4", i);
				ai_tornadoForce5[i] = GetClampedIntegerValue("TornadoForce5", i);
				ai_tornadoForceAir1[i] = GetClampedIntegerValue("TornadoForceAir1", i);
				ai_tornadoForceAir2[i] = GetClampedIntegerValue("TornadoForceAir2", i);
				ai_tornadoForceAir3[i] = GetClampedIntegerValue("TornadoForceAir3", i);
				ai_tornadoForceAir4[i] = GetClampedIntegerValue("TornadoForceAir4", i);
				ai_tornadoForceAir5[i] = GetClampedIntegerValue("TornadoForceAir5", i);
				ai_tornadoRotationSpeed[i] = GetClampedIntegerValue("TornadoRotationSpeed", i);
				ai_tornadoSpeedTowardsCenter[i] = GetClampedIntegerValue("TornadoSpeedTowardsCenter", i);
				ai_tornadoInnerRadius[i] = GetClampedIntegerValue("TornadoInnerRadius", i);
				ai_tornadoInnerForcePercent[i] = GetClampedIntegerValue("TornadoInnerForcePercent", i);
				ai_tornadoOuterForcePercent[i] = GetClampedIntegerValue("TornadoOuterForcePercent", i);
				ai_recallHousing[i] = GetClampedIntegerValue("RecallHousing", i);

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

			b_poisonIncreaseSlowly = GetBooleanValue("PoisonIncreaseSlowly", 0);
			b_poisonAffectAir = GetBooleanValue("PoisonAffectAir", 0);
			b_scaleByTownHall = GetBooleanValue("ScaleByTH", 0);
			i_pauseCombatComponentMs = GetIntegerValue("PauseCombatComponentsMs", 0);
			i_damageTHPercent = GetIntegerValue("DamageTHPercent", 0);

			if (i_damageTHPercent <= 0)
			{
				i_damageTHPercent = 100;
			}

			i_shrinkReduceSpeedRatio = GetIntegerValue("ShrinkReduceSpeedRatio", 0);
			i_shrinkHitpointsRatio = GetIntegerValue("ShrinkHitpointsRatio", 0);
			i_deployEffect2Delay = GetIntegerValue("DeployEffect2Delay", 0);
			i_hitTimeMS = GetIntegerValue("HitTimeMS", 0);
			i_deployTimeMS = GetIntegerValue("DeployTimeMS", 0);
			i_chargingTimeMS = GetIntegerValue("ChargingTimeMS", 0);
			i_spellForgeLevel = GetIntegerValue("SpellForgeLevel", 0) - 1;
			b_randomRadiusAffectsOnlyGfx = GetBooleanValue("RandomRadiusAffectsOnlyGfx", 0);
			m_spawnObstacle = LogicDataTables.GetObstacleByName(GetValue("SpawnObstacle", 0), this);
			i_numObstacles = GetIntegerValue("NumObstacles", 0);
			s_targetInfoString = GetValue("TargetInfoString", 0);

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

			i_preferredTargetDamageMod = GetIntegerValue("PreferredTargetDamageMod", 0);

			if (i_preferredTargetDamageMod == 0)
			{
				i_preferredTargetDamageMod = 100;
			}

			i_heroDamageMultiplier = GetIntegerValue("HeroDamageMultiplier", 0);

			if (i_heroDamageMultiplier == 0)
			{
				i_heroDamageMultiplier = 100;
			}

			b_snapToGrid = GetBooleanValue("SnapToGrid", 0);
			b_boostDefenders = GetBooleanValue("BoostDefenders", 0);
			b_boostLinkedToPoison = GetBooleanValue("BoostLinkedToPoison", 0);
			b_scaleDeployEffects = GetBooleanValue("ScaleDeployEffects", 0);
			i_graveyardUnitHousing = GetIntegerValue("GraveyardUnitHousing", 0);

			i_coneAngle = GetIntegerValue("ConeAngle", 0);
			i_minRadius = (GetIntegerValue("MinRadius", 0) << 9) / 100;
			i_freezePercent = GetIntegerValue("FreezePercent", 0);

			if (i_freezePercent < 1 || i_freezePercent > 100)
			{
				i_freezePercent = 100;
			}

			b_destroyWalls = GetBooleanValue("DestroyWalls", 0);
			b_affectsSiegeMachines = GetBooleanValue("AffectsSiegeMachines", 0);
			b_hideImmunityVFX = GetBooleanValue("HideImmunityVFX", 0);
			if (i_graveyardUnitHousing > 0)
			{
				m_graveyardGroundUnitData = LogicDataTables.GetCharacterByName(GetValue("GraveyardGroundUnit", 0), this);
				m_graveyardAirUnitData = LogicDataTables.GetCharacterByName(GetValue("GraveyardAirUnit", 0), this);
			}

			m_giveSpecialAbilityData = LogicDataTables.GetSpecialAbilityByName(GetValue("GiveSpecialAbility", 0), this);
			m_chainSpellData = LogicDataTables.GetSpellByName(GetValue("ChainSpell", 0), this);
			b_useNoSpawnDelay = GetBooleanValue("UseNoSpawnDelay", 0);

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
			i_numTombStones = GetIntegerValue("NumTombStones", 0);
			b_overgrowth = GetBooleanValue("Overgrowth", 0);
			i_targetingRadius = (GetIntegerValue("TargetingRadius", 0) << 9) / 100;
			m_targetedProjectileData = LogicDataTables.GetProjectileByName(GetValue("TargetedProjectile", 0), this);
			m_targetedAgainEffectData = LogicDataTables.GetEffectByName(GetValue("TargetedAgainEffect", 0), this);
			b_masterAura = GetBooleanValue("MasterAura", 0);
			b_noClipping = GetBooleanValue("NoClipping", 0);
			i_value1012 = (GetBooleanValue("ImmunitySiegeMachines", 0) ? 1 : 0) |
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
			return i_value1012;
		}

		public override int GetRequiredProductionHouseLevel()
		{
			return i_spellForgeLevel;
		}

		// LogicSpellData::getTotalTime (0x100A85E54).
		public int GetTotalTime(int upgLevel)
		{
			if (ai_freezeTimeMS[upgLevel] != 0)
			{
				return ai_freezeTimeMS[upgLevel];
			}

			int duration = ai_shieldTime[upgLevel] != 0 ? ai_shieldTime[upgLevel] : ai_immortalTime[upgLevel];
			return duration + ai_timeBetweenHitsMS[upgLevel] * (ai_numberOfHits[upgLevel] - 1);
		}

		public bool IsDamageSpell()
		{
			return ai_damage[0] > 0 || ai_buildingDamagePermil[0] > 0 || ai_troopDamagePermil[0] > 0 || ai_poisonDamage[0] > 0;
		}

		/// <summary>v17.360.13 LogicSpellData::hasGraveyardCapability(int)</summary>
		public bool HasGraveyardCapability(int upgLevel)
		{
			return ai_graveyardHousing[upgLevel] >= 1 && i_graveyardUnitHousing > 0;
		}

		/// <summary>v17.360.13 LogicSpellData::isConsideredAttackingSpell (0x100A85F88)</summary>
		public bool IsConsideredAttackingSpell(int upgLevel, bool graveyard)
		{
			return ai_damage[0] > 0 || ai_buildingDamagePermil[0] > 0 || m_summonTroop[upgLevel] != null || graveyard && HasGraveyardCapability(upgLevel) ||
				   ai_resurrectHitpointPercentage[upgLevel] > 0;
		}

		public bool GetRandomRadiusAffectsOnlyGfx()
		{
			return b_randomRadiusAffectsOnlyGfx;
		}

		public bool GetPoisonIncreaseSlowly()
		{
			return b_poisonIncreaseSlowly;
		}

		public bool GetPoisonAffectAir()
		{
			return b_poisonAffectAir;
		}

		public bool IsScaleByTownHall()
		{
			return b_scaleByTownHall;
		}

		public bool GetSnapToGrid()
		{
			return b_snapToGrid;
		}

		public bool GetBoostDefenders()
		{
			return b_boostDefenders;
		}

		public bool GetBoostLinkedToPoison()
		{
			return b_boostLinkedToPoison;
		}

		public bool GetScaleDeployEffects()
		{
			return b_scaleDeployEffects;
		}

		public int GetDamage(int upgLevel)
		{
			return ai_damage[upgLevel];
		}

		public int GetPauseCombatComponentMs()
		{
			return i_pauseCombatComponentMs;
		}

		public int GetDamageTHPercent()
		{
			return i_damageTHPercent;
		}

		public int GetShrinkReduceSpeedRatio()
		{
			return i_shrinkReduceSpeedRatio;
		}

		public int GetShrinkHitpointsRatio()
		{
			return i_shrinkHitpointsRatio;
		}

		public int GetDeployEffect2Delay()
		{
			return i_deployEffect2Delay;
		}

		public int GetHitTimeMS()
		{
			return i_hitTimeMS;
		}

		public int GetDeployTimeMS()
		{
			return i_deployTimeMS;
		}

		public int GetChargingTimeMS()
		{
			return i_chargingTimeMS;
		}

		public int GetSpellForgeLevel()
		{
			return i_spellForgeLevel;
		}

		public int GetNumObstacles()
		{
			return i_numObstacles;
		}

		public int GetPreferredTargetDamageMod()
		{
			return i_preferredTargetDamageMod;
		}

		public int GetHeroDamageMultiplier()
		{
			return i_heroDamageMultiplier;
		}

		public string GetTargetInfoString()
		{
			return s_targetInfoString;
		}

		public int GetBuildingDamagePermil(int upgLevel)
		{
			return ai_buildingDamagePermil[upgLevel];
		}

		public int GetTroopDamagePermil(int upgLevel)
		{
			return ai_troopDamagePermil[upgLevel];
		}

		public int GetExecuteHealthPermil(int upgLevel)
		{
			return ai_executeHealthPermil[upgLevel];
		}

		public int GetDamagePermilMin(int upgLevel)
		{
			return ai_damagePermilMin[upgLevel];
		}

		public int GetPreferredDamagePermilMin(int upgLevel)
		{
			return ai_preferredDamagePermilMin[upgLevel];
		}

		public int GetPoisonDamage(int upgLevel)
		{
			return ai_poisonDamage[upgLevel];
		}

		public int GetDamageBoostPercent(int upgLevel)
		{
			return ai_damageBoostPercent[upgLevel];
		}

		public int GetBuildingDamageBoostPercent(int upgLevel)
		{
			return ai_buildingDamageBoostPercent[upgLevel];
		}

		public int GetSpeedBoost(int upgLevel)
		{
			return ai_speedBoost[upgLevel];
		}

		public int GetSpeedBoost2(int upgLevel)
		{
			return ai_speedBoost2[upgLevel];
		}

		public int GetJumpBoostMS(int upgLevel)
		{
			return ai_jumpBoostMS[upgLevel];
		}

		public int GetJumpHousingLimit(int upgLevel)
		{
			return ai_jumpHousingLimit[upgLevel];
		}

		public int GetFreezeTimeMS(int upgLevel)
		{
			return ai_freezeTimeMS[upgLevel];
		}

		public int GetDuplicateHousing(int upgLevel)
		{
			return ai_duplicateHousing[upgLevel];
		}

		public int GetDuplicateLifetime(int upgLevel)
		{
			return ai_duplicateLifetime[upgLevel];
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
			return ai_strengthWeight[upgLevel];
		}

		public int GetRandomRadius(int upgLevel)
		{
			return ai_randomRadius[upgLevel];
		}

		public int GetRadius(int upgLevel)
		{
			return ai_radius[upgLevel];
		}

		public int GetTimeBetweenHitsMS(int upgLevel)
		{
			return ai_timeBetweenHitsMS[upgLevel];
		}

		public int GetMaxUnitsHit(int upgLevel)
		{
			return ai_maxUnitsHit[upgLevel];
		}

		public int GetNumberOfHits(int upgLevel)
		{
			return ai_numberOfHits[upgLevel];
		}

		public int GetExtraHealthPermil(int upgLevel)
		{
			return ai_extraHealthPermil[upgLevel];
		}

		public int GetExtraHealthMin(int upgLevel)
		{
			return ai_extraHealthMin[upgLevel];
		}

		public int GetExtraHealthMax(int upgLevel)
		{
			return ai_extraHealthMax[upgLevel];
		}

		public int GetShieldProjectileSpeed(int upgLevel)
		{
			return ai_shieldProjectileSpeed[upgLevel];
		}

		public int GetShieldProjectileDamageMod(int upgLevel)
		{
			return ai_shieldProjectileDamageMod[upgLevel];
		}

		public int GetAttackSpeedBoost(int upgLevel)
		{
			return ai_attackSpeedBoost[upgLevel];
		}

		public int GetBoostTimeMS(int upgLevel)
		{
			return ai_boostTimeMS[upgLevel];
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
			return ai_minDamage[upgLevel];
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
			return ai_freezeOuterTimeMS[upgLevel];
		}

		public int GetImmortalTime(int upgLevel)
		{
			return ai_immortalTime[upgLevel];
		}

		public int GetShieldTime(int upgLevel)
		{
			return ai_shieldTime[upgLevel];
		}

		public int GetShieldProtectionPercent(int upgLevel)
		{
			return ai_shieldProtectionPercent[upgLevel];
		}

		public int GetChangeTeamTime(int upgLevel)
		{
			return ai_changeTeamTime[upgLevel];
		}

		public int GetInvisibilityTime(int upgLevel)
		{
			return ai_invisibilityTime[upgLevel];
		}

		public int GetStunTimeMS(int upgLevel)
		{
			return ai_stunTimeMS[upgLevel];
		}

		public int GetGivenSpecialAbilityLevel(int upgLevel)
		{
			return ai_givenSpecialAbilityLevel[upgLevel];
		}

		public int GetTornadoForce(int tier, int upgLevel, bool air)
		{
			if (tier <= 0)
			{
				return air ? ai_tornadoForceAir1[upgLevel] : ai_tornadoForce1[upgLevel];
			}

			switch (tier)
			{
				case 1:
					return air ? ai_tornadoForceAir2[upgLevel] : ai_tornadoForce2[upgLevel];
				case 2:
					return air ? ai_tornadoForceAir3[upgLevel] : ai_tornadoForce3[upgLevel];
				case 3:
					return air ? ai_tornadoForceAir4[upgLevel] : ai_tornadoForce4[upgLevel];
				default:
					return air ? ai_tornadoForceAir5[upgLevel] : ai_tornadoForce5[upgLevel];
			}
		}

		public int GetTornadoRotationSpeed(int upgLevel)
		{
			return ai_tornadoRotationSpeed[upgLevel];
		}

		public int GetTornadoSpeedTowardsCenter(int upgLevel)
		{
			return ai_tornadoSpeedTowardsCenter[upgLevel];
		}

		public int GetTornadoInnerRadius(int upgLevel)
		{
			return ai_tornadoInnerRadius[upgLevel];
		}

		public int GetTornadoInnerForcePercent(int upgLevel)
		{
			return ai_tornadoInnerForcePercent[upgLevel];
		}

		public int GetTornadoOuterForcePercent(int upgLevel)
		{
			return ai_tornadoOuterForcePercent[upgLevel];
		}

		public int GetRecallHousing(int upgLevel)
		{
			return ai_recallHousing[upgLevel];
		}

		public int GetGraveyardHousing(int upgLevel)
		{
			return ai_graveyardHousing[upgLevel];
		}

		public int GetGraveyardUnitHousing()
		{
			return i_graveyardUnitHousing;
		}

		public int GetResurrectHitpointPercentage(int upgLevel)
		{
			return ai_resurrectHitpointPercentage[upgLevel];
		}

		public int GetConeAngle()
		{
			return i_coneAngle;
		}

		public int GetMinRadius()
		{
			return i_minRadius;
		}

		public int GetFreezePercent()
		{
			return i_freezePercent;
		}

		public bool GetDestroyWalls()
		{
			return b_destroyWalls;
		}

		public bool GetAffectsSiegeMachines()
		{
			return b_affectsSiegeMachines;
		}

		public bool GetHideImmunityVFX()
		{
			return b_hideImmunityVFX;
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
			return b_useNoSpawnDelay;
		}

		public LogicObstacleData GetTombStone()
		{
			return m_tombStoneData;
		}

		public int GetNumTombStones()
		{
			return i_numTombStones;
		}

		public bool GetOvergrowth()
		{
			return b_overgrowth;
		}

		public int GetTargetingRadius()
		{
			return i_targetingRadius;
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
			return b_masterAura;
		}

		public bool GetNoClipping()
		{
			return b_noClipping;
		}
	}
}