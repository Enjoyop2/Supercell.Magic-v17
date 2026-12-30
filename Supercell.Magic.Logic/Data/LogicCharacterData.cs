using System;

using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicCharacterData : LogicCombatItemData
	{
		public const int SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE = 0;
		public const int SPECIAL_ABILITY_TYPE_RAGE_ALONE = 1;
		public const int SPECIAL_ABILITY_TYPE_POISON_TARGET = 2;
		public const int SPECIAL_ABILITY_TYPE_SHOOT_PROJECTILES_ON_DEATH = 3;
		public const int SPECIAL_ABILITY_TYPE_PHOENIX_EGG = 4;
		public const int SPECIAL_ABILITY_TYPE_STUN_TARGET_ON_SURFACING = 5;

		private LogicCharacterData m_secondaryTroopData;
		private LogicSpellData m_specialAbilitySpellData;
		private LogicObstacleData m_tombstoneData;
		private LogicEffectData m_moveStartsEffect;

		private string[] m_animation;
		private LogicEffectData[] m_deployEffect2;
		private LogicEffectData[] m_undergroundEffect;
		private LogicEffectData[] m_underwaterEffect;
		private LogicEffectData[] m_movingEffect;
		private LogicData[] m_previewScenario;
		private LogicData[] m_altPreviewScenario;

		private LogicEffectData[] m_specialAbilityEffectData;
		private LogicEffectData[] m_deployEffectData;
		private LogicEffectData[] m_dieEffectData;
		private LogicEffectData[] m_dieEffect2Data;
		private LogicEffectData[] m_dieDamageEffectData;
		private LogicSpellData[] m_auraSpellData;
		private LogicSpellData[] m_retributionSpellData;

		private bool m_flying;
		private bool m_jumper;
		private bool m_isUnderground;
		private bool m_isSecondaryTroop;
		private int m_donateXP;
		private bool m_attackMultipleBuildings;
		private int m_itemSlotCount;
		private LogicSkinData m_defaultSkin;
		private LogicArrayList<LogicData> m_defaultItems;
		private LogicCapitalSquadData m_squad;
		private bool m_balloonGoblin;
		private bool m_randomizeSecSpawnDist;
		private bool m_smoothJump;
		private bool m_scaleByTH;
		private bool m_triggersTraps;
		private bool m_boostedIfAlone;
		private bool m_pickNewTargetAfterPushback;

		private int m_speed;
		private int m_pushbackSpeed;
		private int m_hitEffectOffset;
		private int m_targetedEffectOffset;
		private int m_specialAbilityType;
		private int m_unlockedBarrackLevel;
		private int m_dieDamageRadius;
		private int m_dieDamageDelay;
		private int m_secondarySpawnDistance;
		private int m_secondarySpawnOffset;
		private int m_maxTrainingCount;
		private int m_movementOffsetAmount;
		private int m_movementOffsetSpeed;
		private int m_spawnIdle;
		private int m_autoMergeDistance;
		private int m_autoMergeGroupSize;
		private int m_invisibilityRadius;
		private int m_healthReductionPerSecond;
		private int m_friendlyGroupWeight;
		private int m_enemyGroupWeight;
		private int m_chainShootingDistance;
		private int m_boostRadius;
		private int m_boostDamagePerfect;
		private int m_boostAttackSpeed;
		private int m_loseHpPerTick;
		private int m_loseHpInterval;

		protected int[] m_hitpoints;
		protected int[] m_unitsInCamp;
		protected int[] m_strengthWeight;
		protected int[] m_specialAbilityLevel;
		protected int[] m_specialAbilityAttribute;
		protected int[] m_specialAbilityAttribute2;
		protected int[] m_specialAbilityAttribute3;

		private int[] m_secondaryTroopCount;
		private int[] m_attackCount;
		private int[] m_abilityAttackCount;
		private int[] m_dieDamage;
		private int[] m_scale;
		private int[] m_auraSpellLevel;
		private int[] m_retributionSpellLevel;
		private int[] m_retributionSpellTriggerHealth;

		private string m_specialAbilityIcon;
		private string m_specialAbilityHideClipName;
		private string m_customDefenderIcon;
		private int m_jumpHeightPercent;

		private string m_specialAbilityName;
		private string m_specialAbilityInfo;
		private string m_bigPictureSWF;
		private string m_auraTID;
		private string m_auraDescTID;
		private string m_auraBigPictureExportName;

		protected LogicAttackerItemData[] m_attackerItemData;

		private int[] m_defenseBonus;
		private LogicEffectData m_spawnWhenDamagedEffectData;
		private bool m_noDieDamageForSuicide;
		private bool m_dontSpawnSecondaryWhenEjected;
		private bool m_noClipping;
		private int m_pushbackAfterHit;
		private LogicEffectData m_loseHpEffectData;
		private LogicData m_preferredMovementTargetData;
		private bool m_avoidNoiseInAttackPositionSelection;
		private LogicCharacterData m_defensiveTroopData;
		private int m_wallMovementCost;
		private int m_bunkerDegenerationTime;
		private int m_bunkerSpawnDist;
		private int m_spawnWhenDamaged;
		private int m_value1028;
		private int m_darkCrownHousing;
		private bool m_carryOverToNextStage;
		private bool m_forceRetaliation;
		private int m_deathShowTimeMS;
		private LogicCharacterData[] m_evolveToCharacterData;
		private LogicEffectData[] m_evolveEffectData;
		private int[] m_evolveOnDamageDealt;
		private int[] m_evolveTime;
		private LogicArrayList<LogicSpecialAbilityData>[] m_specialAbilities;
		private LogicArrayList<int>[] m_specialAbilitiesLevel;
		private LogicArrayList<LogicCharacterData> m_bunkerTroops;
		private int[][] m_bunkerTroopCount;
		private bool m_value889;
		private bool m_doesNotOpenCC;
		private bool m_value890;
		private bool m_meteoriteGolemSmall;

		public LogicCharacterData(CSVRow row, LogicDataTable table) : base(row, table)
		{
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int upgradeLevelCount = GetUpgradeLevelCount();

			m_attackerItemData = new LogicAttackerItemData[upgradeLevelCount];
			m_specialAbilityEffectData = new LogicEffectData[upgradeLevelCount];
			m_auraSpellData = new LogicSpellData[upgradeLevelCount];
			m_retributionSpellData = new LogicSpellData[upgradeLevelCount];
			m_deployEffectData = new LogicEffectData[upgradeLevelCount];
			m_dieEffectData = new LogicEffectData[upgradeLevelCount];
			m_dieEffect2Data = new LogicEffectData[upgradeLevelCount];
			m_dieDamageEffectData = new LogicEffectData[upgradeLevelCount];

			m_hitpoints = new int[upgradeLevelCount];
			m_secondaryTroopCount = new int[upgradeLevelCount];
			m_unitsInCamp = new int[upgradeLevelCount];
			m_strengthWeight = new int[upgradeLevelCount];
			m_animation = new string[upgradeLevelCount];
			m_deployEffect2 = new LogicEffectData[upgradeLevelCount];
			m_undergroundEffect = new LogicEffectData[upgradeLevelCount];
			m_underwaterEffect = new LogicEffectData[upgradeLevelCount];
			m_movingEffect = new LogicEffectData[upgradeLevelCount];
			m_previewScenario = new LogicData[upgradeLevelCount];
			m_altPreviewScenario = new LogicData[upgradeLevelCount];

			m_specialAbilityLevel = new int[upgradeLevelCount];
			m_specialAbilityAttribute = new int[upgradeLevelCount];
			m_specialAbilityAttribute2 = new int[upgradeLevelCount];
			m_specialAbilityAttribute3 = new int[upgradeLevelCount];
			m_scale = new int[upgradeLevelCount];
			m_attackCount = new int[upgradeLevelCount];
			m_abilityAttackCount = new int[upgradeLevelCount];
			m_dieDamage = new int[upgradeLevelCount];
			m_auraSpellLevel = new int[upgradeLevelCount];
			m_retributionSpellLevel = new int[upgradeLevelCount];
			m_retributionSpellTriggerHealth = new int[upgradeLevelCount];

			m_defenseBonus = new int[upgradeLevelCount];
			m_evolveToCharacterData = new LogicCharacterData[upgradeLevelCount];
			m_evolveEffectData = new LogicEffectData[upgradeLevelCount];
			m_evolveOnDamageDealt = new int[upgradeLevelCount];
			m_evolveTime = new int[upgradeLevelCount];
			m_specialAbilities = new LogicArrayList<LogicSpecialAbilityData>[upgradeLevelCount];
			m_specialAbilitiesLevel = new LogicArrayList<int>[upgradeLevelCount];

			int previewCount = GetArraySize("PreviewScenario");
			int altPreviewCount = GetArraySize("AltPreviewScenario");

			for (int i = 0; i < m_hitpoints.Length; i++)
			{
				m_attackerItemData[i] = new LogicAttackerItemData();
				m_attackerItemData[i].CreateReferences(m_row, this, i);

				m_animation[i] = GetClampedValue("Animation", i);
				m_deployEffect2[i] = LogicDataTables.GetEffectByName(GetClampedValue("DeployEffect2", i), this);
				m_undergroundEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("UndergroundEffect", i), this);
				m_underwaterEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("UnderwaterEffect", i), this);
				m_movingEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("MovingEffect", i), this);

				string previewScenario = i < previewCount ? GetValue("PreviewScenario", i) : string.Empty;
				m_previewScenario[i] = previewScenario.Length > 0
					? LogicDataTables.GetPreviewScenarioByName(previewScenario, this)
					: i > 0 ? m_previewScenario[i - 1] : null;

				string altPreviewScenario = i < altPreviewCount ? GetValue("AltPreviewScenario", i) : string.Empty;
				m_altPreviewScenario[i] = altPreviewScenario.Length > 0
					? LogicDataTables.GetPreviewScenarioByName(altPreviewScenario, this)
					: i > 0 ? m_altPreviewScenario[i - 1] : null;

				m_hitpoints[i] = GetClampedIntegerValue("Hitpoints", i);
				m_secondaryTroopCount[i] = GetClampedIntegerValue("SecondaryTroopCnt", i);
				m_unitsInCamp[i] = GetClampedIntegerValue("UnitsInCamp", i);
				m_specialAbilityLevel[i] = GetClampedIntegerValue("SpecialAbilityLevel", i);
				m_specialAbilityEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("SpecialAbilityEffect", i), this);
				m_deployEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("DeployEffect", i), this);
				m_dieEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("DieEffect", i), this);
				m_dieEffect2Data[i] = LogicDataTables.GetEffectByName(GetClampedValue("DieEffect2", i), this);
				m_dieDamageEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("DieDamageEffect", i), this);
				m_attackCount[i] = GetClampedIntegerValue("AttackCount", i);
				m_abilityAttackCount[i] = GetClampedIntegerValue("AbilityAttackCount", i);
				m_dieDamage[i] = GetClampedIntegerValue("DieDamage", i);
				m_strengthWeight[i] = GetClampedIntegerValue("StrengthWeight", i);
				m_scale[i] = GetClampedIntegerValue("Scale", i);

				if (m_scale[i] == 0)
				{
					m_scale[i] = 100;
				}

				m_auraSpellData[i] = LogicDataTables.GetSpellByName(GetClampedValue("AuraSpell", i), this);
				m_auraSpellLevel[i] = GetClampedIntegerValue("AuraSpellLevel", i);
				m_retributionSpellData[i] = LogicDataTables.GetSpellByName(GetClampedValue("RetributionSpell", i), this);
				m_retributionSpellLevel[i] = GetClampedIntegerValue("RetributionSpellLevel", i);
				m_retributionSpellTriggerHealth[i] = GetClampedIntegerValue("RetributionSpellTriggerHealth", i);
				m_specialAbilityAttribute[i] = GetClampedIntegerValue("SpecialAbilityAttribute", i);
				m_specialAbilityAttribute2[i] = GetClampedIntegerValue("SpecialAbilityAttribute2", i);
				m_specialAbilityAttribute3[i] = GetClampedIntegerValue("SpecialAbilityAttribute3", i);

				m_evolveToCharacterData[i] = LogicDataTables.GetCharacterByName(GetClampedValue("EvolveToCharacter", i), this);
				m_evolveEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("EvolveEffect", i), this);
				m_evolveOnDamageDealt[i] = GetClampedIntegerValue("EvolveOnDamageDealt", i);
				m_evolveTime[i] = GetClampedIntegerValue("EvolveTime", i);
				m_defenseBonus[i] = GetClampedIntegerValue("DefenseBonus", i);
				LoadSpecialAbilities(i);
			}

			m_moveStartsEffect = LogicDataTables.GetEffectByName(GetValue("MoveStartsEffect", 0), this);
			m_specialAbilityType = GetSpecialAbilityTypeFromCSV();

			string specialAbilitySpell = GetValue("SpecialAbilitySpell", 0);

			if (specialAbilitySpell.Length > 0)
			{
				m_specialAbilitySpellData = LogicDataTables.GetSpellByName(specialAbilitySpell, this);
			}

			m_specialAbilityIcon = GetValue("SpecialAbilityIcon", 0);
			m_specialAbilityHideClipName = GetValue("SpecialAbilityHideClipName", 0);
			m_customDefenderIcon = GetValue("CustomDefenderIcon", 0);
			m_jumpHeightPercent = GetIntegerValue("JumpHeightPercent", 0);

			if (m_jumpHeightPercent == 0)
			{
				m_jumpHeightPercent = 100;
			}

			m_specialAbilityName = GetValue("SpecialAbilityName", 0);
			m_specialAbilityInfo = GetValue("SpecialAbilityInfo", 0);
			m_bigPictureSWF = GetValue("BigPictureSWF", 0);
			m_dieDamageRadius = (GetIntegerValue("DieDamageRadius", 0) << 9) / 100;
			m_dieDamageDelay = GetIntegerValue("DieDamageDelay", 0);

			if (m_dieDamageDelay > 4000)
			{
				Debugger.Warning("m_dieDamageDelay too big");
				m_dieDamageDelay = 4000;
			}

			m_deathShowTimeMS = GetIntegerValue("DeathShowTimeMS", 0);

			if (m_deathShowTimeMS == 0)
			{
				m_deathShowTimeMS = 5000;
			}

			m_secondaryTroopData = LogicDataTables.GetCharacterByName(GetValue("SecondaryTroop", 0), this);
			m_isSecondaryTroop = GetBooleanValue("IsSecondaryTroop", 0);
			m_donateXP = GetIntegerValue("DonateXP", 0);
			m_secondarySpawnDistance = (GetIntegerValue("SecondarySpawnDist", 0) << 9) / 100;
			m_secondarySpawnOffset = (GetIntegerValue("SecondarySpawnOffset", 0) << 9) / 100;
			m_tombstoneData = LogicDataTables.GetObstacleByName(GetValue("TombStone", 0), this);
			m_maxTrainingCount = GetIntegerValue("MaxTrainingCount", 0);
			m_unlockedBarrackLevel = GetIntegerValue("BarrackLevel", 0) - 1;
			m_flying = GetBooleanValue("IsFlying", 0);
			m_jumper = GetBooleanValue("IsJumper", 0);
			m_movementOffsetAmount = GetIntegerValue("MovementOffsetAmount", 0);
			m_movementOffsetSpeed = GetIntegerValue("MovementOffsetSpeed", 0);
			m_balloonGoblin = GetName().Equals("Balloon Goblin");
			m_spawnIdle = GetIntegerValue("SpawnIdle", 0);

			m_attackMultipleBuildings = GetBooleanValue("AttackMultipleBuildings", 0);
			m_defaultSkin = (LogicSkinData)LogicDataTables.GetTable(LogicDataType.SKIN).GetDataByName(GetValue("DefaultSkin", 0), this);
			m_squad = IsCapitalObject() ? LogicDataTables.GetCapitalSquadByName(GetValue("Squad", 0), this) : null;
			m_itemSlotCount = GetIntegerValue("ItemSlotCount", 0);
			m_defaultItems = new LogicArrayList<LogicData>();

			foreach (string name in GetValue("DefaultItems", 0).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
			{
				m_defaultItems.Add(LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM).GetDataByName(name, this));
			}

			if (!m_attackerItemData[0].IsSelfAsAoeCenter())
			{
				m_attackMultipleBuildings = false;
			}

			m_speed = (GetIntegerValue("Speed", 0) << 9) / 100;
			m_pickNewTargetAfterPushback = GetBooleanValue("PickNewTargetAfterPushback", 0);
			m_pushbackSpeed = GetIntegerValue("PushbackSpeed", 0);
			m_targetedEffectOffset = (GetIntegerValue("TargetedEffectOffset", 0) << 9) / 100;
			m_hitEffectOffset = LogicMath.Min(-1414 * m_targetedEffectOffset / 1000, 0);
			m_randomizeSecSpawnDist = GetBooleanValue("RandomizeSecSpawnDist", 0);
			m_autoMergeDistance = (GetIntegerValue("AutoMergeDistance", 0) << 9) / 100;
			m_autoMergeGroupSize = GetIntegerValue("AutoMergeGroupSize", 0);
			m_invisibilityRadius = (GetIntegerValue("InvisibilityRadius", 0) << 9) / 100;
			m_healthReductionPerSecond = GetIntegerValue("HealthReductionPerSecond", 0);
			m_isUnderground = GetBooleanValue("IsUnderground", 0);
			m_smoothJump = GetBooleanValue("SmoothJump", 0);
			m_auraTID = GetValue("AuraTID", 0);
			m_auraDescTID = GetValue("AuraDescTID", 0);
			m_auraBigPictureExportName = GetValue("AuraBigPictureExportName", 0);
			m_friendlyGroupWeight = GetIntegerValue("FriendlyGroupWeight", 0);
			m_enemyGroupWeight = GetIntegerValue("EnemyGroupWeight", 0);
			m_scaleByTH = GetBooleanValue("ScaleByTH", 0);
			m_loseHpPerTick = GetIntegerValue("LoseHpPerTick", 0);
			m_loseHpInterval = GetIntegerValue("LoseHpInterval", 0);
			m_triggersTraps = GetBooleanValue("TriggersTraps", 0);
			m_chainShootingDistance = GetIntegerValue("ChainShootingDistance", 0);
			m_boostedIfAlone = GetBooleanValue("BoostedIfAlone", 0);
			m_boostRadius = (GetIntegerValue("BoostRadius", 0) << 9) / 100;
			m_boostDamagePerfect = GetIntegerValue("BoostDmgPerfect", 0);
			m_boostAttackSpeed = GetIntegerValue("BoostAttackSpeed", 0);

			m_spawnWhenDamagedEffectData = LogicDataTables.GetEffectByName(GetValue("SpawnWhenDamagedEffect", 0), this);
			m_noDieDamageForSuicide = GetBooleanValue("NoDieDamageForSuicide", 0);
			m_dontSpawnSecondaryWhenEjected = GetBooleanValue("DontSpawnSecondaryWhenEjected", 0);
			m_noClipping = GetBooleanValue("NoClipping", 0);
			m_pushbackAfterHit = GetIntegerValue("PushbackAfterHit", 0);
			m_loseHpEffectData = LogicDataTables.GetEffectByName(GetValue("LoseHpEffect", 0), this);

			string preferredMovementTarget = GetValue("PreferredMovementTarget", 0);

			if (preferredMovementTarget.Length > 0)
			{
				m_preferredMovementTargetData = (LogicData)LogicDataTables.GetBuildingClassByName(preferredMovementTarget, null) ??
													 LogicDataTables.GetBuildingByName(preferredMovementTarget, this);
			}

			m_avoidNoiseInAttackPositionSelection = GetBooleanValue("AvoidNoiseInAttackPositionSelection", 0);
			m_defensiveTroopData = LogicDataTables.GetCharacterByName(GetValue("DefensiveTroop", 0), this);
			m_wallMovementCost = GetIntegerValue("WallMovementCost", 0);
			LoadBunkerTroops();
			m_spawnWhenDamaged = 100 * GetIntegerValue("SpawnWhenDamaged", 0);
			m_darkCrownHousing = GetValue("DarkCrownHousing", 0).Length != 0 ? GetIntegerValue("DarkCrownHousing", 0) : GetHousingSpace();
			m_value1028 = m_spawnWhenDamaged >= 1 ? 1 : 0;
			m_carryOverToNextStage = !m_isSecondaryTroop || GetBooleanValue("CarryOverToNextStage", 0);
			m_forceRetaliation = GetBooleanValue("ForceRetaliation", 0);
			m_value889 = GetName().Equals("GoblinDragon") || GetName().Equals("Giant PEKKA");
			m_value890 = GetName().Contains("Party");
			m_doesNotOpenCC = GetBooleanValue("DoesNotOpenCC", 0);
			m_meteoriteGolemSmall = GetName().Equals("MeteoriteGolemSmall");
			ParseStatBars();
		}

		public override void CreateReferences2()
		{
			base.CreateReferences2();

			if (m_tombstoneData != null)
			{
				if (!m_tombstoneData.IsEnabledInVillageType(GetVillageType()))
				{
					Debugger.Error(string.Format("invalid tombstone for unit '{0}' villageType's do not match", GetName()));
				}
			}
		}

		private void LoadSpecialAbilities(int upgLevel)
		{
			string names = GetClampedValue("SpecialAbilities", upgLevel);
			string levels = GetClampedValue("SpecialAbilitiesLevel", upgLevel);

			if (names.Length > 0)
			{
				string[] nameArray = names.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
				string[] levelArray = levels.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

				m_specialAbilities[upgLevel] = new LogicArrayList<LogicSpecialAbilityData>();
				m_specialAbilitiesLevel[upgLevel] = new LogicArrayList<int>();

				for (int i = 0; i < nameArray.Length; i++)
				{
					m_specialAbilities[upgLevel].Add(LogicDataTables.GetSpecialAbilityByName(nameArray[i], this));
					m_specialAbilitiesLevel[upgLevel].Add(LogicStringUtil.ConvertToInt(levelArray[i]));
				}
			}
		}

		private void LoadBunkerTroops()
		{
			m_bunkerTroops = new LogicArrayList<LogicCharacterData>();
			m_bunkerTroopCount = new int[GetArraySize("BunkerTroops")][];

			if (m_bunkerTroopCount.Length > 0)
			{
				m_bunkerDegenerationTime = GetIntegerValue("BunkerDegenerationTime", 0);
				m_bunkerSpawnDist = (GetIntegerValue("BunkerSpawnDist", 0) << 9) / 100;
			}

			for (int i = 0; i < m_bunkerTroopCount.Length; i++)
			{
				m_bunkerTroops.Add(LogicDataTables.GetCharacterByName(GetValue("BunkerTroops", i), this));
				m_bunkerTroopCount[i] = new int[GetUpgradeLevelCount()];

				for (int j = 0; j < m_bunkerTroopCount[i].Length; j++)
				{
					m_bunkerTroopCount[i][j] = GetClampedIntegerValue(string.Format("BunkerTroopCount{0}", i + 1), j);
				}
			}
		}

		private int GetSpecialAbilityTypeFromCSV()
		{
			string name = GetValue("SpecialAbilityType", 0);

			if (string.Equals(name, "SpecialProjectile", StringComparison.InvariantCultureIgnoreCase))
			{
				return LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE;
			}

			if (string.Equals(name, "RageAlone", StringComparison.InvariantCultureIgnoreCase))
			{
				return LogicCharacterData.SPECIAL_ABILITY_TYPE_RAGE_ALONE;
			}

			if (string.Equals(name, "PoisonTarget", StringComparison.InvariantCultureIgnoreCase))
			{
				return LogicCharacterData.SPECIAL_ABILITY_TYPE_POISON_TARGET;
			}

			if (string.Equals(name, "ShootProjectilesOnDeath", StringComparison.InvariantCultureIgnoreCase))
			{
				return LogicCharacterData.SPECIAL_ABILITY_TYPE_SHOOT_PROJECTILES_ON_DEATH;
			}

			if (string.Equals(name, "PhoenixEgg", StringComparison.InvariantCultureIgnoreCase))
			{
				return LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG;
			}

			if (string.Equals(name, "StunTargetOnSurfacing", StringComparison.InvariantCultureIgnoreCase))
			{
				return LogicCharacterData.SPECIAL_ABILITY_TYPE_STUN_TARGET_ON_SURFACING;
			}

			return -1;
		}

		public int GetSpecialAbilityType()
		{
			return m_specialAbilityType;
		}

		public override int GetRequiredProductionHouseLevel()
		{
			return m_unlockedBarrackLevel;
		}

		public LogicAttackerItemData GetAttackerItemData(int idx)
		{
			return m_attackerItemData[idx];
		}

		/// <summary>v17.360.13 LogicCharacterData::doesHealing (0x1009F53EC).</summary>
		public bool DoesHealing()
		{
			return m_attackerItemData[0].GetDamage(0) < 0;
		}

		/// <summary>A unit that only heals does not attack.</summary>
		public bool IsConsideredAttackingUnit(int upgLevel, bool checkSpecialAbilities)
		{
			if (checkSpecialAbilities)
			{
				LogicArrayList<LogicSpecialAbilityData> specialAbilities = GetSpecialAbilities(upgLevel);

				for (int i = 0; specialAbilities != null && i < specialAbilities.Size(); i++)
				{
					if (specialAbilities[i].IsConsideredAttackingAbility(GetSpecialAbilitiesLevel(upgLevel)[i] - 1))
					{
						return true;
					}
				}
			}

			return m_attackerItemData[upgLevel].GetDamage(0) >= 0 || m_secondaryTroopData != null || GetEvolveToCharacter(upgLevel) != null;
		}

		public override bool IsUnderground()
		{
			return m_isUnderground;
		}

		public int GetHitpoints(int index)
		{
			return m_hitpoints[index];
		}

		public int GetUnitsInCamp(int index)
		{
			return m_unitsInCamp[index];
		}

		public LogicSkinData GetDefaultSkin()
		{
			return m_defaultSkin;
		}

		/// <summary>The squad that a troop of the Clan Capital comes as, or null.</summary>
		public LogicCapitalSquadData GetSquad()
		{
			return m_squad;
		}

		public int GetItemSlotCount()
		{
			return m_itemSlotCount;
		}

		public LogicArrayList<LogicData> GetDefaultItems()
		{
			return m_defaultItems;
		}

		public bool IsSecondaryTroop()
		{
			return m_isSecondaryTroop;
		}

		public int GetSpeed()
		{
			return m_speed;
		}

		public int GetSpecialAbilityLevel(int upgLevel)
		{
			return m_specialAbilityLevel[upgLevel];
		}

		public int GetSpecialAbilityAttribute(int upgLevel)
		{
			return m_specialAbilityAttribute[upgLevel];
		}

		public int GetSpecialAbilityAttribute2(int upgLevel)
		{
			return m_specialAbilityAttribute2[upgLevel];
		}

		public int GetSpecialAbilityAttribute3(int upgLevel)
		{
			return m_specialAbilityAttribute3[upgLevel];
		}

		public int GetAbilityAttackCount(int upgLevel)
		{
			return m_abilityAttackCount[upgLevel];
		}

		public bool GetAttackMultipleBuildings()
		{
			return m_attackMultipleBuildings;
		}

		public LogicCharacterData GetSecondaryTroop()
		{
			return m_secondaryTroopData;
		}

		public LogicSpellData GetSpecialAbilitySpell()
		{
			return m_specialAbilitySpellData;
		}

		public LogicObstacleData GetTombstone()
		{
			return m_tombstoneData;
		}

		public LogicEffectData GetMoveStartsEffect()
		{
			return m_moveStartsEffect;
		}

		public bool GetRandomizeSecSpawnDist()
		{
			return m_randomizeSecSpawnDist;
		}

		public bool GetSmoothJump()
		{
			return m_smoothJump;
		}

		public bool GetScaleByTH()
		{
			return m_scaleByTH;
		}

		public bool GetTriggersTraps()
		{
			return m_triggersTraps;
		}

		public bool GetBoostedIfAlone()
		{
			return m_boostedIfAlone;
		}

		public bool GetPickNewTargetAfterPushback()
		{
			return m_pickNewTargetAfterPushback;
		}

		public int GetPushbackSpeed()
		{
			return m_pushbackSpeed;
		}

		public int GetHitEffectOffset()
		{
			return m_hitEffectOffset;
		}

		public int GetTargetedEffectOffset()
		{
			return m_targetedEffectOffset;
		}

		public int GetDieDamageRadius()
		{
			return m_dieDamageRadius;
		}

		public int GetDieDamage(int upgLevel)
		{
			return LogicGamePlayUtil.DPSToSingleHit(m_dieDamage[upgLevel], 1000);
		}

		public int GetDieDamageDelay()
		{
			return m_dieDamageDelay;
		}

		public LogicEffectData GetDieEffect(int upgLevel)
		{
			return m_dieEffectData[upgLevel];
		}

		public LogicEffectData GetDieEffect2(int upgLevel)
		{
			return m_dieEffect2Data[upgLevel];
		}

		public LogicEffectData GetSpecialAbilityEffect(int upgLevel)
		{
			return m_specialAbilityEffectData[upgLevel];
		}

		public int GetSecondarySpawnDistance()
		{
			return m_secondarySpawnDistance;
		}

		public int GetSecondarySpawnOffset()
		{
			return m_secondarySpawnOffset;
		}

		public int GetJumpHeightPercent()
		{
			return m_jumpHeightPercent;
		}

		public string GetSpecialAbilityIconName(string name, int upgLevel, bool fallback)
		{
			LogicArrayList<LogicSpecialAbilityData> abilities = m_specialAbilities[upgLevel];

			if (abilities == null)
			{
				return string.Empty;
			}

			for (int i = 0; i < abilities.Size(); i++)
			{
				LogicSpecialAbilityData ability = abilities[i];

				if (name.Length == 0 || string.Equals(ability.GetName(), name, StringComparison.OrdinalIgnoreCase))
				{
					string icon = ability.GetIconExportName();

					if (!string.IsNullOrEmpty(icon))
					{
						return icon;
					}
				}
			}

			return fallback ? m_specialAbilityIcon : string.Empty;
		}

		public LogicEffectData GetMovingEffect(int upgLevel)
		{
			return m_movingEffect[upgLevel];
		}

		public int GetMaxTrainingCount()
		{
			return m_maxTrainingCount;
		}

		public int GetMovementOffsetAmount()
		{
			return m_movementOffsetAmount;
		}

		public int GetMovementOffsetSpeed()
		{
			return m_movementOffsetSpeed;
		}

		public int GetSpawnIdle()
		{
			return m_spawnIdle;
		}

		public int GetAutoMergeDistance()
		{
			return m_autoMergeDistance;
		}

		public int GetAutoMergeGroupSize()
		{
			return m_autoMergeGroupSize;
		}

		public int GetInvisibilityRadius()
		{
			return m_invisibilityRadius;
		}

		public int GetHealthReductionPerSecond()
		{
			return m_healthReductionPerSecond;
		}

		/// <summary>The housing space that counts for abilities that start when friendly troops die.</summary>
		public int GetDarkCrownHousing()
		{
			return m_darkCrownHousing;
		}

		public int GetFriendlyGroupWeight()
		{
			return m_friendlyGroupWeight;
		}

		public int GetEnemyGroupWeight()
		{
			return m_enemyGroupWeight;
		}

		public int GetChainShootingDistance()
		{
			return m_chainShootingDistance;
		}

		public int GetBoostRadius()
		{
			return m_boostRadius;
		}

		public int GetBoostDamagePerfect()
		{
			return m_boostDamagePerfect;
		}

		public int GetBoostAttackSpeed()
		{
			return m_boostAttackSpeed;
		}

		public int GetLoseHpPerTick()
		{
			return m_loseHpPerTick;
		}

		public int GetLoseHpInterval()
		{
			return m_loseHpInterval;
		}

		public string GetSpecialAbilityName()
		{
			return m_specialAbilityName;
		}

		public string GetSpecialAbilityInfo()
		{
			return m_specialAbilityInfo;
		}

		public string GetBigPictureSWF()
		{
			return m_bigPictureSWF;
		}

		public string GetAuraTID()
		{
			return m_auraTID;
		}

		public LogicSpellData GetAuraSpell(int upgLevel)
		{
			return m_auraSpellData[upgLevel];
		}

		public int GetAuraSpellLevel(int upgLevel)
		{
			return m_auraSpellLevel[upgLevel];
		}

		public LogicSpellData GetRetributionSpell(int upgLevel)
		{
			return m_retributionSpellData[upgLevel];
		}

		public int GetRetributionSpellLevel(int upgLevel)
		{
			return m_retributionSpellLevel[upgLevel];
		}

		public int GetRetributionSpellTriggerHealth(int upgLevel)
		{
			return m_retributionSpellTriggerHealth[upgLevel];
		}

		public string GetAuraDescTID()
		{
			return m_auraDescTID;
		}

		public string GetAuraBigPictureExportName()
		{
			return m_auraBigPictureExportName;
		}

		public bool IsFlying()
		{
			return m_flying;
		}

		public bool IsJumper()
		{
			return m_jumper;
		}

		public bool IsBalloonGoblin()
		{
			return m_balloonGoblin;
		}

		public bool IsUnlockedForBarrackLevel(int barrackLevel)
		{
			return IsEnabledBySuperLicence() || m_unlockedBarrackLevel != -1 && m_unlockedBarrackLevel <= barrackLevel;
		}

		public int GetDonateXP()
		{
			return m_donateXP != 0 ? m_donateXP : GetHousingSpace();
		}

		public int GetStrengthWeight(int upgLevel)
		{
			return m_strengthWeight[upgLevel];
		}

		public int GetSecondaryTroopCount(int upgLevel)
		{
			return m_secondaryTroopCount[upgLevel];
		}

		public int GetAttackCount(int upgLevel)
		{
			return m_attackCount[upgLevel];
		}

		public override int GetCombatItemType()
		{
			// v17.360.13 0x1009E3E40, filled by LogicCharacterData::createReferences
			return GetUnitOfType() == 3 ? LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE : LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER;
		}

		public int GetDefenseBonus(int upgLevel)
		{
			return m_defenseBonus[upgLevel];
		}

		public LogicEffectData GetSpawnWhenDamagedEffect()
		{
			return m_spawnWhenDamagedEffectData;
		}

		public bool GetNoDieDamageForSuicide()
		{
			return m_noDieDamageForSuicide;
		}

		public bool GetDontSpawnSecondaryWhenEjected()
		{
			return m_dontSpawnSecondaryWhenEjected;
		}

		public bool GetNoClipping()
		{
			return m_noClipping;
		}

		public int GetPushbackAfterHit()
		{
			return m_pushbackAfterHit;
		}

		public LogicEffectData GetLoseHpEffect()
		{
			return m_loseHpEffectData;
		}

		public LogicData GetPreferredMovementTarget()
		{
			return m_preferredMovementTargetData;
		}

		public bool GetAvoidNoiseInAttackPositionSelection()
		{
			return m_avoidNoiseInAttackPositionSelection;
		}

		public LogicCharacterData GetDefensiveTroop()
		{
			return m_defensiveTroopData;
		}

		public int GetWallMovementCost()
		{
			return m_wallMovementCost;
		}

		public int GetBunkerDegenerationTime()
		{
			return m_bunkerDegenerationTime;
		}

		public int GetBunkerSpawnDist()
		{
			return m_bunkerSpawnDist;
		}

		public override int GetImmunityType()
		{
			return GetUnitOfType() == 3 ? 1 : 2;
		}

		public int GetSpawnWhenDamaged()
		{
			return m_spawnWhenDamaged;
		}

		/// <summary>How many units come out each time the object has lost GetSpawnWhenDamaged hitpoints.</summary>
		public int GetValue1028()
		{
			return m_value1028;
		}

		public bool GetCarryOverToNextStage()
		{
			return m_carryOverToNextStage;
		}

		public bool GetForceRetaliation()
		{
			return m_forceRetaliation;
		}

		public int GetDeathShowTimeMS()
		{
			return m_deathShowTimeMS;
		}

		public LogicEffectData GetDieDamageEffect(int upgLevel)
		{
			return m_dieDamageEffectData[upgLevel];
		}

		public LogicCharacterData GetEvolveToCharacter(int upgLevel)
		{
			return m_evolveToCharacterData[upgLevel];
		}

		public LogicEffectData GetEvolveEffect(int upgLevel)
		{
			return m_evolveEffectData[upgLevel];
		}

		public int GetEvolveOnDamageDealt(int upgLevel)
		{
			return m_evolveOnDamageDealt[upgLevel];
		}

		public int GetEvolveTime(int upgLevel)
		{
			return m_evolveTime[upgLevel];
		}

		public LogicArrayList<LogicSpecialAbilityData> GetSpecialAbilities(int upgLevel)
		{
			return m_specialAbilities[upgLevel];
		}

		public LogicArrayList<int> GetSpecialAbilitiesLevel(int upgLevel)
		{
			return m_specialAbilitiesLevel[upgLevel];
		}

		public bool HasSpecialAbilities(int upgLevel)
		{
			LogicArrayList<int> levels = m_specialAbilitiesLevel[upgLevel];

			if (levels != null)
			{
				for (int i = 0; i < levels.Size(); i++)
				{
					if (levels[i] > 0)
					{
						return true;
					}
				}
			}

			return false;
		}

		public bool HasSpecialAbilityWithAltMode(int upgLevel)
		{
			LogicArrayList<LogicSpecialAbilityData> abilities = m_specialAbilities[upgLevel];

			for (int i = 0; abilities != null && i < abilities.Size(); i++)
			{
				int level = m_specialAbilitiesLevel[upgLevel][i] - 1;

				if (abilities[i].GetTriggerCooldownOnDeactivation(level))
				{
					return true;
				}
			}

			return false;
		}

		public bool HasSpecialAbilityWithSingleActivation(int upgLevel)
		{
			LogicArrayList<LogicSpecialAbilityData> abilities = m_specialAbilities[upgLevel];

			for (int i = 0; abilities != null && i < abilities.Size(); i++)
			{
				int level = m_specialAbilitiesLevel[upgLevel][i] - 1;

				if (abilities[i].GetMaxActivations(level) == 1)
				{
					return true;
				}
			}

			return false;
		}

		public bool IsAnySpecialAbilitiesActivatedByPlayerInput(int upgLevel)
		{
			LogicArrayList<LogicSpecialAbilityData> abilities = m_specialAbilities[upgLevel];

			for (int i = 0; abilities != null && i < abilities.Size(); i++)
			{
				int level = m_specialAbilitiesLevel[upgLevel][i] - 1;

				if (abilities[i].GetActiveAfterPlayerInput(level))
				{
					return true;
				}
			}

			return false;
		}

		public int GetBunkerUnitTypeCount()
		{
			return m_bunkerTroops.Size();
		}

		public LogicCharacterData GetBunkerTroopType(int idx)
		{
			return m_bunkerTroops[idx];
		}

		public int GetBunkerTroopCount(int idx, int upgLevel)
		{
			return m_bunkerTroopCount[idx][upgLevel];
		}

		public bool GetProjetileConsumesBunkerTroops()
		{
			LogicProjectileData projectile = m_attackerItemData[0].GetProjectile(false, 0);
			return projectile != null && projectile.HasBunkerTroops();
		}

		/// <summary>The units whose death counts as a killed boss.</summary>
		public bool GetValue889()
		{
			return m_value889;
		}

		public bool GetDoesNotOpenCC()
		{
			return m_doesNotOpenCC;
		}

		/// <summary>The units of the birthday events have "Party" in their name.</summary>
		public bool GetValue890()
		{
			return m_value890;
		}

		public bool IsMeteoriteGolemSmall()
		{
			return m_meteoriteGolemSmall;
		}
	}
}