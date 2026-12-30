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

		private string[] as_animation;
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

		private bool b_flying;
		private bool b_jumper;
		private bool b_isUnderground;
		private bool b_isSecondaryTroop;
		private int i_donateXP;
		private bool b_attackMultipleBuildings;
		private int i_itemSlotCount;
		private LogicSkinData m_defaultSkin;
		private LogicArrayList<LogicData> m_defaultItems;
		private LogicCapitalSquadData m_squad;
		private bool b_balloonGoblin;
		private bool b_randomizeSecSpawnDist;
		private bool b_smoothJump;
		private bool b_scaleByTH;
		private bool b_triggersTraps;
		private bool b_boostedIfAlone;
		private bool b_pickNewTargetAfterPushback;

		private int i_speed;
		private int i_pushbackSpeed;
		private int i_hitEffectOffset;
		private int i_targetedEffectOffset;
		private int i_specialAbilityType;
		private int i_unlockedBarrackLevel;
		private int i_dieDamageRadius;
		private int i_dieDamageDelay;
		private int i_secondarySpawnDistance;
		private int i_secondarySpawnOffset;
		private int i_maxTrainingCount;
		private int i_movementOffsetAmount;
		private int i_movementOffsetSpeed;
		private int i_spawnIdle;
		private int i_autoMergeDistance;
		private int i_autoMergeGroupSize;
		private int i_invisibilityRadius;
		private int i_healthReductionPerSecond;
		private int i_friendlyGroupWeight;
		private int i_enemyGroupWeight;
		private int i_chainShootingDistance;
		private int i_boostRadius;
		private int i_boostDamagePerfect;
		private int i_boostAttackSpeed;
		private int i_loseHpPerTick;
		private int i_loseHpInterval;

		protected int[] m_hitpoints;
		protected int[] m_unitsInCamp;
		protected int[] m_strengthWeight;
		protected int[] m_specialAbilityLevel;
		protected int[] m_specialAbilityAttribute;
		protected int[] m_specialAbilityAttribute2;
		protected int[] m_specialAbilityAttribute3;

		private int[] ai_secondaryTroopCount;
		private int[] ai_attackCount;
		private int[] ai_abilityAttackCount;
		private int[] ai_dieDamage;
		private int[] ai_scale;
		private int[] ai_auraSpellLevel;
		private int[] ai_retributionSpellLevel;
		private int[] ai_retributionSpellTriggerHealth;

		private string s_specialAbilityIcon;
		private string s_specialAbilityHideClipName;
		private string s_customDefenderIcon;
		private int i_jumpHeightPercent;

		private string s_specialAbilityName;
		private string s_specialAbilityInfo;
		private string s_bigPictureSWF;
		private string s_auraTID;
		private string s_auraDescTID;
		private string s_auraBigPictureExportName;

		protected LogicAttackerItemData[] m_attackerItemData;

		private int[] ai_defenseBonus;
		private LogicEffectData m_spawnWhenDamagedEffectData;
		private bool b_noDieDamageForSuicide;
		private bool b_dontSpawnSecondaryWhenEjected;
		private bool b_noClipping;
		private int i_pushbackAfterHit;
		private LogicEffectData m_loseHpEffectData;
		private LogicData m_preferredMovementTargetData;
		private bool b_avoidNoiseInAttackPositionSelection;
		private LogicCharacterData m_defensiveTroopData;
		private int i_wallMovementCost;
		private int i_bunkerDegenerationTime;
		private int i_bunkerSpawnDist;
		private int i_spawnWhenDamaged;
		private int i_value1028;
		private int i_darkCrownHousing;
		private bool b_carryOverToNextStage;
		private bool b_forceRetaliation;
		private int i_deathShowTimeMS;
		private LogicCharacterData[] m_evolveToCharacterData;
		private LogicEffectData[] m_evolveEffectData;
		private int[] ai_evolveOnDamageDealt;
		private int[] ai_evolveTime;
		private LogicArrayList<LogicSpecialAbilityData>[] m_specialAbilities;
		private LogicArrayList<int>[] m_specialAbilitiesLevel;
		private LogicArrayList<LogicCharacterData> m_bunkerTroops;
		private int[][] m_bunkerTroopCount;
		private bool b_value889;
		private bool b_doesNotOpenCC;
		private bool b_value890;
		private bool b_meteoriteGolemSmall;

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
			ai_secondaryTroopCount = new int[upgradeLevelCount];
			m_unitsInCamp = new int[upgradeLevelCount];
			m_strengthWeight = new int[upgradeLevelCount];
			as_animation = new string[upgradeLevelCount];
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
			ai_scale = new int[upgradeLevelCount];
			ai_attackCount = new int[upgradeLevelCount];
			ai_abilityAttackCount = new int[upgradeLevelCount];
			ai_dieDamage = new int[upgradeLevelCount];
			ai_auraSpellLevel = new int[upgradeLevelCount];
			ai_retributionSpellLevel = new int[upgradeLevelCount];
			ai_retributionSpellTriggerHealth = new int[upgradeLevelCount];

			ai_defenseBonus = new int[upgradeLevelCount];
			m_evolveToCharacterData = new LogicCharacterData[upgradeLevelCount];
			m_evolveEffectData = new LogicEffectData[upgradeLevelCount];
			ai_evolveOnDamageDealt = new int[upgradeLevelCount];
			ai_evolveTime = new int[upgradeLevelCount];
			m_specialAbilities = new LogicArrayList<LogicSpecialAbilityData>[upgradeLevelCount];
			m_specialAbilitiesLevel = new LogicArrayList<int>[upgradeLevelCount];

			int previewCount = GetArraySize("PreviewScenario");
			int altPreviewCount = GetArraySize("AltPreviewScenario");

			for (int i = 0; i < m_hitpoints.Length; i++)
			{
				m_attackerItemData[i] = new LogicAttackerItemData();
				m_attackerItemData[i].CreateReferences(m_row, this, i);

				as_animation[i] = GetClampedValue("Animation", i);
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
				ai_secondaryTroopCount[i] = GetClampedIntegerValue("SecondaryTroopCnt", i);
				m_unitsInCamp[i] = GetClampedIntegerValue("UnitsInCamp", i);
				m_specialAbilityLevel[i] = GetClampedIntegerValue("SpecialAbilityLevel", i);
				m_specialAbilityEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("SpecialAbilityEffect", i), this);
				m_deployEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("DeployEffect", i), this);
				m_dieEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("DieEffect", i), this);
				m_dieEffect2Data[i] = LogicDataTables.GetEffectByName(GetClampedValue("DieEffect2", i), this);
				m_dieDamageEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("DieDamageEffect", i), this);
				ai_attackCount[i] = GetClampedIntegerValue("AttackCount", i);
				ai_abilityAttackCount[i] = GetClampedIntegerValue("AbilityAttackCount", i);
				ai_dieDamage[i] = GetClampedIntegerValue("DieDamage", i);
				m_strengthWeight[i] = GetClampedIntegerValue("StrengthWeight", i);
				ai_scale[i] = GetClampedIntegerValue("Scale", i);

				if (ai_scale[i] == 0)
				{
					ai_scale[i] = 100;
				}

				m_auraSpellData[i] = LogicDataTables.GetSpellByName(GetClampedValue("AuraSpell", i), this);
				ai_auraSpellLevel[i] = GetClampedIntegerValue("AuraSpellLevel", i);
				m_retributionSpellData[i] = LogicDataTables.GetSpellByName(GetClampedValue("RetributionSpell", i), this);
				ai_retributionSpellLevel[i] = GetClampedIntegerValue("RetributionSpellLevel", i);
				ai_retributionSpellTriggerHealth[i] = GetClampedIntegerValue("RetributionSpellTriggerHealth", i);
				m_specialAbilityAttribute[i] = GetClampedIntegerValue("SpecialAbilityAttribute", i);
				m_specialAbilityAttribute2[i] = GetClampedIntegerValue("SpecialAbilityAttribute2", i);
				m_specialAbilityAttribute3[i] = GetClampedIntegerValue("SpecialAbilityAttribute3", i);

				m_evolveToCharacterData[i] = LogicDataTables.GetCharacterByName(GetClampedValue("EvolveToCharacter", i), this);
				m_evolveEffectData[i] = LogicDataTables.GetEffectByName(GetClampedValue("EvolveEffect", i), this);
				ai_evolveOnDamageDealt[i] = GetClampedIntegerValue("EvolveOnDamageDealt", i);
				ai_evolveTime[i] = GetClampedIntegerValue("EvolveTime", i);
				ai_defenseBonus[i] = GetClampedIntegerValue("DefenseBonus", i);
				LoadSpecialAbilities(i);
			}

			m_moveStartsEffect = LogicDataTables.GetEffectByName(GetValue("MoveStartsEffect", 0), this);
			i_specialAbilityType = GetSpecialAbilityTypeFromCSV();

			string specialAbilitySpell = GetValue("SpecialAbilitySpell", 0);

			if (specialAbilitySpell.Length > 0)
			{
				m_specialAbilitySpellData = LogicDataTables.GetSpellByName(specialAbilitySpell, this);
			}

			s_specialAbilityIcon = GetValue("SpecialAbilityIcon", 0);
			s_specialAbilityHideClipName = GetValue("SpecialAbilityHideClipName", 0);
			s_customDefenderIcon = GetValue("CustomDefenderIcon", 0);
			i_jumpHeightPercent = GetIntegerValue("JumpHeightPercent", 0);

			if (i_jumpHeightPercent == 0)
			{
				i_jumpHeightPercent = 100;
			}

			s_specialAbilityName = GetValue("SpecialAbilityName", 0);
			s_specialAbilityInfo = GetValue("SpecialAbilityInfo", 0);
			s_bigPictureSWF = GetValue("BigPictureSWF", 0);
			i_dieDamageRadius = (GetIntegerValue("DieDamageRadius", 0) << 9) / 100;
			i_dieDamageDelay = GetIntegerValue("DieDamageDelay", 0);

			if (i_dieDamageDelay > 4000)
			{
				Debugger.Warning("m_dieDamageDelay too big");
				i_dieDamageDelay = 4000;
			}

			i_deathShowTimeMS = GetIntegerValue("DeathShowTimeMS", 0);

			if (i_deathShowTimeMS == 0)
			{
				i_deathShowTimeMS = 5000;
			}

			m_secondaryTroopData = LogicDataTables.GetCharacterByName(GetValue("SecondaryTroop", 0), this);
			b_isSecondaryTroop = GetBooleanValue("IsSecondaryTroop", 0);
			i_donateXP = GetIntegerValue("DonateXP", 0);
			i_secondarySpawnDistance = (GetIntegerValue("SecondarySpawnDist", 0) << 9) / 100;
			i_secondarySpawnOffset = (GetIntegerValue("SecondarySpawnOffset", 0) << 9) / 100;
			m_tombstoneData = LogicDataTables.GetObstacleByName(GetValue("TombStone", 0), this);
			i_maxTrainingCount = GetIntegerValue("MaxTrainingCount", 0);
			i_unlockedBarrackLevel = GetIntegerValue("BarrackLevel", 0) - 1;
			b_flying = GetBooleanValue("IsFlying", 0);
			b_jumper = GetBooleanValue("IsJumper", 0);
			i_movementOffsetAmount = GetIntegerValue("MovementOffsetAmount", 0);
			i_movementOffsetSpeed = GetIntegerValue("MovementOffsetSpeed", 0);
			b_balloonGoblin = GetName().Equals("Balloon Goblin");
			i_spawnIdle = GetIntegerValue("SpawnIdle", 0);

			b_attackMultipleBuildings = GetBooleanValue("AttackMultipleBuildings", 0);
			m_defaultSkin = (LogicSkinData)LogicDataTables.GetTable(LogicDataType.SKIN).GetDataByName(GetValue("DefaultSkin", 0), this);
			m_squad = IsCapitalObject() ? LogicDataTables.GetCapitalSquadByName(GetValue("Squad", 0), this) : null;
			i_itemSlotCount = GetIntegerValue("ItemSlotCount", 0);
			m_defaultItems = new LogicArrayList<LogicData>();

			foreach (string name in GetValue("DefaultItems", 0).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
			{
				m_defaultItems.Add(LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM).GetDataByName(name, this));
			}

			if (!m_attackerItemData[0].IsSelfAsAoeCenter())
			{
				b_attackMultipleBuildings = false;
			}

			i_speed = (GetIntegerValue("Speed", 0) << 9) / 100;
			b_pickNewTargetAfterPushback = GetBooleanValue("PickNewTargetAfterPushback", 0);
			i_pushbackSpeed = GetIntegerValue("PushbackSpeed", 0);
			i_targetedEffectOffset = (GetIntegerValue("TargetedEffectOffset", 0) << 9) / 100;
			i_hitEffectOffset = LogicMath.Min(-1414 * i_targetedEffectOffset / 1000, 0);
			b_randomizeSecSpawnDist = GetBooleanValue("RandomizeSecSpawnDist", 0);
			i_autoMergeDistance = (GetIntegerValue("AutoMergeDistance", 0) << 9) / 100;
			i_autoMergeGroupSize = GetIntegerValue("AutoMergeGroupSize", 0);
			i_invisibilityRadius = (GetIntegerValue("InvisibilityRadius", 0) << 9) / 100;
			i_healthReductionPerSecond = GetIntegerValue("HealthReductionPerSecond", 0);
			b_isUnderground = GetBooleanValue("IsUnderground", 0);
			b_smoothJump = GetBooleanValue("SmoothJump", 0);
			s_auraTID = GetValue("AuraTID", 0);
			s_auraDescTID = GetValue("AuraDescTID", 0);
			s_auraBigPictureExportName = GetValue("AuraBigPictureExportName", 0);
			i_friendlyGroupWeight = GetIntegerValue("FriendlyGroupWeight", 0);
			i_enemyGroupWeight = GetIntegerValue("EnemyGroupWeight", 0);
			b_scaleByTH = GetBooleanValue("ScaleByTH", 0);
			i_loseHpPerTick = GetIntegerValue("LoseHpPerTick", 0);
			i_loseHpInterval = GetIntegerValue("LoseHpInterval", 0);
			b_triggersTraps = GetBooleanValue("TriggersTraps", 0);
			i_chainShootingDistance = GetIntegerValue("ChainShootingDistance", 0);
			b_boostedIfAlone = GetBooleanValue("BoostedIfAlone", 0);
			i_boostRadius = (GetIntegerValue("BoostRadius", 0) << 9) / 100;
			i_boostDamagePerfect = GetIntegerValue("BoostDmgPerfect", 0);
			i_boostAttackSpeed = GetIntegerValue("BoostAttackSpeed", 0);

			m_spawnWhenDamagedEffectData = LogicDataTables.GetEffectByName(GetValue("SpawnWhenDamagedEffect", 0), this);
			b_noDieDamageForSuicide = GetBooleanValue("NoDieDamageForSuicide", 0);
			b_dontSpawnSecondaryWhenEjected = GetBooleanValue("DontSpawnSecondaryWhenEjected", 0);
			b_noClipping = GetBooleanValue("NoClipping", 0);
			i_pushbackAfterHit = GetIntegerValue("PushbackAfterHit", 0);
			m_loseHpEffectData = LogicDataTables.GetEffectByName(GetValue("LoseHpEffect", 0), this);

			string preferredMovementTarget = GetValue("PreferredMovementTarget", 0);

			if (preferredMovementTarget.Length > 0)
			{
				m_preferredMovementTargetData = (LogicData)LogicDataTables.GetBuildingClassByName(preferredMovementTarget, null) ??
													 LogicDataTables.GetBuildingByName(preferredMovementTarget, this);
			}

			b_avoidNoiseInAttackPositionSelection = GetBooleanValue("AvoidNoiseInAttackPositionSelection", 0);
			m_defensiveTroopData = LogicDataTables.GetCharacterByName(GetValue("DefensiveTroop", 0), this);
			i_wallMovementCost = GetIntegerValue("WallMovementCost", 0);
			LoadBunkerTroops();
			i_spawnWhenDamaged = 100 * GetIntegerValue("SpawnWhenDamaged", 0);
			i_darkCrownHousing = GetValue("DarkCrownHousing", 0).Length != 0 ? GetIntegerValue("DarkCrownHousing", 0) : GetHousingSpace();
			i_value1028 = i_spawnWhenDamaged >= 1 ? 1 : 0;
			b_carryOverToNextStage = !b_isSecondaryTroop || GetBooleanValue("CarryOverToNextStage", 0);
			b_forceRetaliation = GetBooleanValue("ForceRetaliation", 0);
			b_value889 = GetName().Equals("GoblinDragon") || GetName().Equals("Giant PEKKA");
			b_value890 = GetName().Contains("Party");
			b_doesNotOpenCC = GetBooleanValue("DoesNotOpenCC", 0);
			b_meteoriteGolemSmall = GetName().Equals("MeteoriteGolemSmall");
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
				i_bunkerDegenerationTime = GetIntegerValue("BunkerDegenerationTime", 0);
				i_bunkerSpawnDist = (GetIntegerValue("BunkerSpawnDist", 0) << 9) / 100;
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
			return i_specialAbilityType;
		}

		public override int GetRequiredProductionHouseLevel()
		{
			return i_unlockedBarrackLevel;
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
			return b_isUnderground;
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
			return i_itemSlotCount;
		}

		public LogicArrayList<LogicData> GetDefaultItems()
		{
			return m_defaultItems;
		}

		public bool IsSecondaryTroop()
		{
			return b_isSecondaryTroop;
		}

		public int GetSpeed()
		{
			return i_speed;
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
			return ai_abilityAttackCount[upgLevel];
		}

		public bool GetAttackMultipleBuildings()
		{
			return b_attackMultipleBuildings;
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
			return b_randomizeSecSpawnDist;
		}

		public bool GetSmoothJump()
		{
			return b_smoothJump;
		}

		public bool GetScaleByTH()
		{
			return b_scaleByTH;
		}

		public bool GetTriggersTraps()
		{
			return b_triggersTraps;
		}

		public bool GetBoostedIfAlone()
		{
			return b_boostedIfAlone;
		}

		public bool GetPickNewTargetAfterPushback()
		{
			return b_pickNewTargetAfterPushback;
		}

		public int GetPushbackSpeed()
		{
			return i_pushbackSpeed;
		}

		public int GetHitEffectOffset()
		{
			return i_hitEffectOffset;
		}

		public int GetTargetedEffectOffset()
		{
			return i_targetedEffectOffset;
		}

		public int GetDieDamageRadius()
		{
			return i_dieDamageRadius;
		}

		public int GetDieDamage(int upgLevel)
		{
			return LogicGamePlayUtil.DPSToSingleHit(ai_dieDamage[upgLevel], 1000);
		}

		public int GetDieDamageDelay()
		{
			return i_dieDamageDelay;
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
			return i_secondarySpawnDistance;
		}

		public int GetSecondarySpawnOffset()
		{
			return i_secondarySpawnOffset;
		}

		public int GetJumpHeightPercent()
		{
			return i_jumpHeightPercent;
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

			return fallback ? s_specialAbilityIcon : string.Empty;
		}

		public LogicEffectData GetMovingEffect(int upgLevel)
		{
			return m_movingEffect[upgLevel];
		}

		public int GetMaxTrainingCount()
		{
			return i_maxTrainingCount;
		}

		public int GetMovementOffsetAmount()
		{
			return i_movementOffsetAmount;
		}

		public int GetMovementOffsetSpeed()
		{
			return i_movementOffsetSpeed;
		}

		public int GetSpawnIdle()
		{
			return i_spawnIdle;
		}

		public int GetAutoMergeDistance()
		{
			return i_autoMergeDistance;
		}

		public int GetAutoMergeGroupSize()
		{
			return i_autoMergeGroupSize;
		}

		public int GetInvisibilityRadius()
		{
			return i_invisibilityRadius;
		}

		public int GetHealthReductionPerSecond()
		{
			return i_healthReductionPerSecond;
		}

		/// <summary>The housing space that counts for abilities that start when friendly troops die.</summary>
		public int GetDarkCrownHousing()
		{
			return i_darkCrownHousing;
		}

		public int GetFriendlyGroupWeight()
		{
			return i_friendlyGroupWeight;
		}

		public int GetEnemyGroupWeight()
		{
			return i_enemyGroupWeight;
		}

		public int GetChainShootingDistance()
		{
			return i_chainShootingDistance;
		}

		public int GetBoostRadius()
		{
			return i_boostRadius;
		}

		public int GetBoostDamagePerfect()
		{
			return i_boostDamagePerfect;
		}

		public int GetBoostAttackSpeed()
		{
			return i_boostAttackSpeed;
		}

		public int GetLoseHpPerTick()
		{
			return i_loseHpPerTick;
		}

		public int GetLoseHpInterval()
		{
			return i_loseHpInterval;
		}

		public string GetSpecialAbilityName()
		{
			return s_specialAbilityName;
		}

		public string GetSpecialAbilityInfo()
		{
			return s_specialAbilityInfo;
		}

		public string GetBigPictureSWF()
		{
			return s_bigPictureSWF;
		}

		public string GetAuraTID()
		{
			return s_auraTID;
		}

		public LogicSpellData GetAuraSpell(int upgLevel)
		{
			return m_auraSpellData[upgLevel];
		}

		public int GetAuraSpellLevel(int upgLevel)
		{
			return ai_auraSpellLevel[upgLevel];
		}

		public LogicSpellData GetRetributionSpell(int upgLevel)
		{
			return m_retributionSpellData[upgLevel];
		}

		public int GetRetributionSpellLevel(int upgLevel)
		{
			return ai_retributionSpellLevel[upgLevel];
		}

		public int GetRetributionSpellTriggerHealth(int upgLevel)
		{
			return ai_retributionSpellTriggerHealth[upgLevel];
		}

		public string GetAuraDescTID()
		{
			return s_auraDescTID;
		}

		public string GetAuraBigPictureExportName()
		{
			return s_auraBigPictureExportName;
		}

		public bool IsFlying()
		{
			return b_flying;
		}

		public bool IsJumper()
		{
			return b_jumper;
		}

		public bool IsBalloonGoblin()
		{
			return b_balloonGoblin;
		}

		public bool IsUnlockedForBarrackLevel(int barrackLevel)
		{
			return IsEnabledBySuperLicence() || i_unlockedBarrackLevel != -1 && i_unlockedBarrackLevel <= barrackLevel;
		}

		public int GetDonateXP()
		{
			return i_donateXP != 0 ? i_donateXP : GetHousingSpace();
		}

		public int GetStrengthWeight(int upgLevel)
		{
			return m_strengthWeight[upgLevel];
		}

		public int GetSecondaryTroopCount(int upgLevel)
		{
			return ai_secondaryTroopCount[upgLevel];
		}

		public int GetAttackCount(int upgLevel)
		{
			return ai_attackCount[upgLevel];
		}

		public override int GetCombatItemType()
		{
			// v17.360.13 0x1009E3E40, filled by LogicCharacterData::createReferences
			return GetUnitOfType() == 3 ? LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE : LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER;
		}

		public int GetDefenseBonus(int upgLevel)
		{
			return ai_defenseBonus[upgLevel];
		}

		public LogicEffectData GetSpawnWhenDamagedEffect()
		{
			return m_spawnWhenDamagedEffectData;
		}

		public bool GetNoDieDamageForSuicide()
		{
			return b_noDieDamageForSuicide;
		}

		public bool GetDontSpawnSecondaryWhenEjected()
		{
			return b_dontSpawnSecondaryWhenEjected;
		}

		public bool GetNoClipping()
		{
			return b_noClipping;
		}

		public int GetPushbackAfterHit()
		{
			return i_pushbackAfterHit;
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
			return b_avoidNoiseInAttackPositionSelection;
		}

		public LogicCharacterData GetDefensiveTroop()
		{
			return m_defensiveTroopData;
		}

		public int GetWallMovementCost()
		{
			return i_wallMovementCost;
		}

		public int GetBunkerDegenerationTime()
		{
			return i_bunkerDegenerationTime;
		}

		public int GetBunkerSpawnDist()
		{
			return i_bunkerSpawnDist;
		}

		public override int GetImmunityType()
		{
			return GetUnitOfType() == 3 ? 1 : 2;
		}

		public int GetSpawnWhenDamaged()
		{
			return i_spawnWhenDamaged;
		}

		/// <summary>How many units come out each time the object has lost GetSpawnWhenDamaged hitpoints.</summary>
		public int GetValue1028()
		{
			return i_value1028;
		}

		public bool GetCarryOverToNextStage()
		{
			return b_carryOverToNextStage;
		}

		public bool GetForceRetaliation()
		{
			return b_forceRetaliation;
		}

		public int GetDeathShowTimeMS()
		{
			return i_deathShowTimeMS;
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
			return ai_evolveOnDamageDealt[upgLevel];
		}

		public int GetEvolveTime(int upgLevel)
		{
			return ai_evolveTime[upgLevel];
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
			return b_value889;
		}

		public bool GetDoesNotOpenCC()
		{
			return b_doesNotOpenCC;
		}

		/// <summary>The units of the birthday events have "Party" in their name.</summary>
		public bool GetValue890()
		{
			return b_value890;
		}

		public bool IsMeteoriteGolemSmall()
		{
			return b_meteoriteGolemSmall;
		}
	}
}