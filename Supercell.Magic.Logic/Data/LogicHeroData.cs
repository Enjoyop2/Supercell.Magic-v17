using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicHeroData : LogicCharacterData
	{
		private bool m_noDefence;
		private bool m_abilityOnce;
		private bool m_abilityStealth;
		private bool m_abilityAffectsHero;
		private bool m_hasAltMode;
		private bool m_altModeFlying;

		private int m_maxSearchRadiusForDefender;
		private int m_abilityCooldown;
		private int m_activationTime;
		private int m_activeDuration;
		private int m_alertRadius;
		private int m_abilityRadius;
		private int m_sleepOffsetX;
		private int m_sleepOffsetY;
		private int m_patrolRadius;
		private int m_abilityDelay;

		private int[] m_abilityLevelFromHeroLevel; // 1456
		private int m_value1620;
		private int[] m_abilityTime;
		private int[] m_requiredHeroTavernLevel;
		private int[] m_levelGrantedByTavernLevel;
		private int[] m_abilitySpeedBoost;
		private int[] m_abilitySpeedBoost2;
		private int[] m_abilityDamageBoostPercent;
		private int[] m_abilitySummonTroopCount;
		private int[] m_abilityHealthIncrease;
		private int[] m_abilityShieldProjectileSpeed;
		private int[] m_abilityShieldProjectileDamageMod;
		private int[] m_abilitySpellLevel;
		private int[] m_abilityDamageBoostOffset;
		private int[] m_abilityDamageBoost;
		private int[] m_regenerationTimeSecs;
		private int[] m_requiredTownHallLevel;
		private int[] m_strengthWeight2;
		private int[] m_migrationGearLevel;

		private string m_value1208;
		private string m_value1256;
		private string m_value1272;
		private string m_value1288;
		private string m_value1304;
		private string m_value1320;
		private string m_value1336;
		private string m_value1352;
		private string m_value1368;
		private string[] m_value1672;
		private string[] m_value1688;
		private string m_value1696;
		private string m_smallPictureSWF;
		private string m_smallPicture;
		private string m_abilityTID;
		private string m_abilityDescTID;
		private string m_abilityIcon;
		private string m_abilityBigPictureExportName;

		private LogicCharacterData m_abilityAffectsCharacterData;
		private LogicCharacterData m_abilitySummonTroopData;
		private LogicEffectData m_abilityTriggerEffectData;
		private LogicEffectData m_specialAbilityEffectData;
		private LogicEffectData m_celebreateEffectData;

		private LogicSpellData[] m_abilitySpellData;

		private LogicProjectileData[] m_abilityProjectileData;
		private int[] m_abilityDamage;
		private int[] m_abilityExtraPowerMaxLevel;
		private bool m_abilityAffectsSummonedUnits;
		private bool m_useAutoHeroAbility;
		private int m_abilityProjectileBounces;
		private int m_abilityProjectileRange;
		private int m_abilityProjectileCount;
		private LogicEffectData m_controlledMoveEffectData;

		public LogicHeroData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicHeroData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_maxSearchRadiusForDefender = (GetIntegerValue("MaxSearchRadiusForDefender", 0) << 9) / 100;

			int biggestArraySize = m_row.GetBiggestArraySize();

			m_abilitySpellData = new LogicSpellData[biggestArraySize];
			m_regenerationTimeSecs = new int[biggestArraySize];
			m_requiredTownHallLevel = new int[biggestArraySize];
			m_abilityLevelFromHeroLevel = new int[biggestArraySize];
			m_value1620 = 0;
			m_value1672 = new string[biggestArraySize];
			m_value1688 = new string[biggestArraySize];
			m_abilityTime = new int[biggestArraySize];
			m_requiredHeroTavernLevel = new int[biggestArraySize];
			m_levelGrantedByTavernLevel = new int[biggestArraySize];
			m_abilitySpeedBoost = new int[biggestArraySize];
			m_abilitySpeedBoost2 = new int[biggestArraySize];
			m_abilityDamageBoostPercent = new int[biggestArraySize];
			m_abilitySummonTroopCount = new int[biggestArraySize];
			m_abilityHealthIncrease = new int[biggestArraySize];
			m_abilityShieldProjectileSpeed = new int[biggestArraySize];
			m_abilityShieldProjectileDamageMod = new int[biggestArraySize];
			m_abilitySpellLevel = new int[biggestArraySize];
			m_abilityDamageBoostOffset = new int[biggestArraySize];
			m_abilityDamageBoost = new int[biggestArraySize];
			m_strengthWeight2 = new int[biggestArraySize];
			m_migrationGearLevel = new int[biggestArraySize];
			m_abilityProjectileData = new LogicProjectileData[biggestArraySize];
			m_abilityDamage = new int[biggestArraySize];
			m_abilityExtraPowerMaxLevel = new int[biggestArraySize];

			for (int i = 0; i < biggestArraySize; i++)
			{
				m_regenerationTimeSecs[i] = LogicMath.Max(60 * GetClampedIntegerValue("RegenerationTimeMinutes", i), 1);
				m_requiredTownHallLevel[i] = GetClampedIntegerValue("RequiredTownHallLevel", i) - 1;
				m_requiredHeroTavernLevel[i] = GetClampedIntegerValue("RequiredHeroTavernLevel", i) - 1;
				m_levelGrantedByTavernLevel[i] = GetClampedIntegerValue("LevelGrantedByTavernLevel", i) - 1;
				m_abilityTime[i] = GetClampedIntegerValue("AbilityTime", i);
				m_abilitySpeedBoost[i] = GetClampedIntegerValue("AbilitySpeedBoost", i);
				m_abilitySpeedBoost2[i] = GetClampedIntegerValue("AbilitySpeedBoost2", i);
				m_abilityDamageBoostPercent[i] = GetClampedIntegerValue("AbilityDamageBoostPercent", i);
				m_abilitySummonTroopCount[i] = GetClampedIntegerValue("AbilitySummonTroopCount", i);
				m_abilityHealthIncrease[i] = GetClampedIntegerValue("AbilityHealthIncrease", i);
				m_abilityShieldProjectileSpeed[i] = GetClampedIntegerValue("AbilityShieldProjectileSpeed", i);
				m_abilityShieldProjectileDamageMod[i] = GetClampedIntegerValue("AbilityShieldProjectileDamageMod", i);
				m_abilitySpellData[i] = LogicDataTables.GetSpellByName(GetClampedValue("AbilitySpell", i), this);
				m_abilitySpellLevel[i] = GetClampedIntegerValue("AbilitySpellLevel", i);
				// 0x100A417C8. A simultaneous change to several ability values still advances the level just once.
				if (i > 0 && (m_abilityDamageBoostPercent[i] != m_abilityDamageBoostPercent[i - 1] ||
							  m_abilityTime[i] != m_abilityTime[i - 1] ||
							  m_abilitySpellLevel[i] != m_abilitySpellLevel[i - 1] ||
							  m_abilitySpellData[i] != m_abilitySpellData[i - 1] ||
							  m_abilitySummonTroopCount[i] != m_abilitySummonTroopCount[i - 1] ||
							  m_abilityHealthIncrease[i] != m_abilityHealthIncrease[i - 1]))
				{
					m_value1620++;
				}

				m_abilityLevelFromHeroLevel[i] = m_value1620;
				m_abilityDamageBoostOffset[i] = GetClampedIntegerValue("AbilityDamageBoostOffset", i);

				int damage = m_attackerItemData[i].GetDPS(0);
				int offset = m_abilityDamageBoostOffset[i];

				m_abilityDamageBoost[i] = (100 * (damage + offset) + damage / 2) / damage - 100;
				m_strengthWeight2[i] = GetClampedIntegerValue("StrengthWeight2", i);
				m_migrationGearLevel[i] = GetClampedIntegerValue("MigrationGearLevel", i) - 1;

				m_abilityProjectileData[i] = LogicDataTables.GetProjectileByName(GetClampedValue("AbilityProjectile", i), this);
				m_abilityDamage[i] = 100 * GetClampedIntegerValue("AbilityDamage", i);
				m_abilityExtraPowerMaxLevel[i] = GetClampedIntegerValue("AbilityExtraPowerMaxLevel", i);

				// Keep animation table names. The server resource list omits the multi-table animations.csv.
				m_value1688[i] = GetClampedValue("AltModeAnimation", i);
				m_value1672[i] = GetClampedValue("AnimationActivated", i);
			}

			m_alertRadius = (GetIntegerValue("AlertRadius", 0) << 9) / 100;
			m_abilityStealth = GetBooleanValue("AbilityStealth", 0);
			m_abilityRadius = GetIntegerValue("AbilityRadius", 0);
			m_abilityAffectsHero = GetBooleanValue("AbilityAffectsHero", 0);
			m_abilityAffectsCharacterData = LogicDataTables.GetCharacterByName(GetValue("AbilityAffectsCharacter", 0), this);
			m_abilityTriggerEffectData = LogicDataTables.GetEffectByName(GetValue("AbilityTriggerEffect", 0), this);
			m_abilityOnce = GetBooleanValue("AbilityOnce", 0);
			m_abilityCooldown = GetIntegerValue("AbilityCooldown", 0);
			m_abilitySummonTroopData = LogicDataTables.GetCharacterByName(GetValue("AbilitySummonTroop", 0), this);
			m_specialAbilityEffectData = LogicDataTables.GetEffectByName(GetValue("SpecialAbilityEffect", 0), this);
			m_celebreateEffectData = LogicDataTables.GetEffectByName(GetValue("CelebrateEffect", 0), this);
			m_sleepOffsetX = (GetIntegerValue("SleepOffsetX", 0) << 9) / 100;
			m_sleepOffsetY = (GetIntegerValue("SleepOffsetY", 0) << 9) / 100;
			m_patrolRadius = (GetIntegerValue("PatrolRadius", 0) << 9) / 100;
			m_value1208 = GetValue("ShortInfoTID", 0);
			m_smallPictureSWF = GetValue("SmallPictureSWF", 0);
			m_smallPicture = GetValue("SmallPicture", 0);
			m_value1256 = GetValue("SquarePictureSWF", 0);
			m_value1272 = GetValue("SquarePicture", 0);
			m_value1288 = GetValue("ArmyTrainingPictureSWF", 0);
			m_value1304 = GetValue("ArmyTrainingPicture", 0);
			m_value1320 = GetValue("HeroFlagSWF", 0);
			m_value1336 = GetValue("HeroFlagExportName", 0);
			m_value1352 = GetValue("HeroFlagBaseExportName", 0);
			m_value1368 = GetValue("HeroBannerPrefix", 0);
			m_abilityTID = GetValue("AbilityTID", 0);
			m_abilityDescTID = GetValue("AbilityDescTID", 0);
			m_abilityIcon = GetValue("AbilityIcon", 0);
			m_abilityDelay = GetIntegerValue("AbilityDelay", 0);
			m_abilityBigPictureExportName = GetValue("AbilityBigPictureExportName", 0);
			m_hasAltMode = GetBooleanValue("HasAltMode", 0);
			m_altModeFlying = GetBooleanValue("AltModeFlying", 0);
			m_noDefence = GetBooleanValue("NoDefence", 0);
			m_activationTime = GetIntegerValue("ActivationTime", 0);
			m_activeDuration = GetIntegerValue("ActiveDuration", 0);

			m_abilityAffectsSummonedUnits = GetBooleanValue("AbilityAffectsSummonedUnits", 0);
			m_useAutoHeroAbility = GetBooleanValue("UseAutoHeroAbility", 0);
			m_abilityProjectileBounces = GetIntegerValue("AbilityProjectileBounces", 0);
			m_abilityProjectileRange = (GetIntegerValue("AbilityProjectileRange", 0) << 9) / 100;
			m_abilityProjectileCount = GetIntegerValue("AbilityProjectileCount", 0);
			m_value1696 = GetValue("Gender", 0);
			m_controlledMoveEffectData = LogicDataTables.GetEffectByName(GetValue("ControlledMoveEffect", 0), this);
		}

		public int GetAbilityLevelFromHeroLevel(int upgLevel)
		{
			return upgLevel < 0 || upgLevel >= GetUpgradeLevelCount() ? 0 : m_abilityLevelFromHeroLevel[upgLevel];
		}

		public int GetNextHeroLevelWithAbilityUpgrade(int upgLevel)
		{
			int level = GetAbilityLevelFromHeroLevel(upgLevel);

			for (int i = upgLevel + 1; i < GetUpgradeLevelCount(); i++)
			{
				if (GetAbilityLevelFromHeroLevel(i) > level)
				{
					return i;
				}
			}

			return 0;
		}

		/// <summary>0x100A42748. The first upgrade of any already unlocked special ability.</summary>
		public int GetNextHeroLevelWithSpecialAbilityUpgrade(int upgLevel)
		{
			if (HasSpecialAbilities(upgLevel))
			{
				LogicArrayList<int> levels = GetSpecialAbilitiesLevel(upgLevel);

				for (int i = upgLevel + 1; i < GetUpgradeLevelCount(); i++)
				{
					LogicArrayList<int> nextLevels = GetSpecialAbilitiesLevel(i);

					for (int j = 0; j < levels.Size(); j++)
					{
						if (nextLevels[j] > levels[j])
						{
							return i;
						}
					}
				}
			}

			return 0;
		}

		public int GetUnlockSpecialAbilityLevel()
		{
			for (int i = 0; i < GetUpgradeLevelCount(); i++)
			{
				if (HasSpecialAbilities(i))
				{
					return i;
				}
			}

			return 0;
		}

		public int GetMigrationGearLevel(int upgLevel)
		{
			return m_migrationGearLevel[upgLevel];
		}

		public bool GetAbilityStealth()
		{
			return m_abilityStealth;
		}

		public bool GetAbilityAffectsHero()
		{
			return m_abilityAffectsHero;
		}

		public int GetAbilityHealthIncrease(int upgLevel)
		{
			return m_abilityHealthIncrease[upgLevel];
		}

		public bool HasHasAltMode()
		{
			return m_hasAltMode;
		}

		public bool GetAltModeFlying()
		{
			return m_altModeFlying;
		}

		public int GetMaxSearchRadiusForDefender()
		{
			return m_maxSearchRadiusForDefender;
		}

		public int GetActivationTime()
		{
			return m_activationTime;
		}

		public int GetActiveDuration()
		{
			return m_activeDuration;
		}

		public int GetAlertRadius()
		{
			return m_alertRadius;
		}

		public int GetAbilityRadius()
		{
			return m_abilityRadius;
		}

		public int GetSleepOffsetX()
		{
			return m_sleepOffsetX;
		}

		public int GetSleepOffsetY()
		{
			return m_sleepOffsetY;
		}

		public int GetPatrolRadius()
		{
			return m_patrolRadius;
		}

		public int GetAbilityDelay()
		{
			return m_abilityDelay;
		}

		public string GetSmallPictureSWF()
		{
			return m_smallPictureSWF;
		}

		public string GetSmallPicture()
		{
			return m_smallPicture;
		}

		public string GetAbilityTID()
		{
			return m_abilityTID;
		}

		public string GetAbilityDescTID()
		{
			return m_abilityDescTID;
		}

		public string GetAbilityIcon()
		{
			return m_abilityIcon;
		}

		public string GetAbilityBigPictureExportName()
		{
			return m_abilityBigPictureExportName;
		}

		public LogicCharacterData GetAbilityAffectsCharacter()
		{
			return m_abilityAffectsCharacterData;
		}

		public LogicCharacterData GetAbilitySummonTroop()
		{
			return m_abilitySummonTroopData;
		}

		public LogicEffectData GetAbilityTriggerEffect()
		{
			return m_abilityTriggerEffectData;
		}

		public LogicEffectData GetSpecialAbilityEffect()
		{
			return m_specialAbilityEffectData;
		}

		public LogicEffectData GetCelebreateEffect()
		{
			return m_celebreateEffectData;
		}

		public LogicSpellData GetAbilitySpell(int upgLevel)
		{
			return m_abilitySpellData[upgLevel];
		}

		public int GetAbilitySpellLevel(int upgLevel)
		{
			return m_abilitySpellLevel[upgLevel];
		}

		/// <summary>Heroes of the Hero Hall depend on the hall this town hall allows, the others on the town hall itself.</summary>
		public override int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
		{
			if (m_requiredHeroTavernLevel[GetUpgradeLevelCount() - 1] > 0)
			{
				return GetMaxUpgradeLevelForHeroTavernLevel(LogicDataTables.GetHeroTavernData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
			}

			for (int i = GetUpgradeLevelCount() - 1; i >= 0; i--)
			{
				if (m_requiredTownHallLevel[i] <= townHallLevel)
				{
					return i;
				}
			}

			return -1;
		}

		/// <summary>v17.360.13 LogicHeroData::getRecommendedLevel (0x100A428AC): half of what the town hall allows, down to a multiple of five.</summary>
		public int GetRecommendedLevel(int townHallLevel)
		{
			return 5 * ((GetMaxUpgradeLevelForTownHallLevel(townHallLevel) / 2 + 1) / 5) - 1;
		}

		public int GetMaxUpgradeLevelForHeroTavernLevel(int heroTavernLevel)
		{
			for (int i = GetUpgradeLevelCount() - 1; i >= 0; i--)
			{
				if (m_requiredHeroTavernLevel[i] <= heroTavernLevel)
				{
					return i;
				}
			}

			return -1;
		}

		public int GetLevelGrantedByTavernLevel(int index)
		{
			return m_levelGrantedByTavernLevel[index];
		}

		public int GetRequiredHeroTavernLevel(int index)
		{
			return m_requiredHeroTavernLevel[index];
		}

		public int GetRequiredTownHallLevel(int index)
		{
			return m_requiredTownHallLevel[index];
		}

		public int GetAbilityShieldProjectileSpeed(int upgLevel)
		{
			return m_abilityShieldProjectileSpeed[upgLevel];
		}

		public int GetAbilityShieldProjectileDamageMod(int upgLevel)
		{
			return m_abilityShieldProjectileDamageMod[upgLevel];
		}

		public int GetAbilityTime(int index)
		{
			return m_abilityTime[index];
		}

		public int GetAbilityCooldown()
		{
			return m_abilityCooldown;
		}

		public int GetAbilitySpeedBoost(int index)
		{
			return m_abilitySpeedBoost[index];
		}

		public int GetAbilitySpeedBoost2(int index)
		{
			return m_abilitySpeedBoost2[index];
		}

		public int GetAbilityDamageBoostPercent(int index)
		{
			return m_abilityDamageBoostPercent[index];
		}

		public int GetAbilityDamageBoost(int index)
		{
			return m_abilityDamageBoost[index];
		}

		public int GetAbilitySummonTroopCount(int index)
		{
			return m_abilitySummonTroopCount[index];
		}

		public bool HasNoDefence()
		{
			return m_noDefence;
		}

		public bool HasOnceAbility()
		{
			return m_abilityOnce;
		}

		public int GetHeroHitpoints(int hp, int upgLevel)
		{
			int regenTime = m_regenerationTimeSecs[upgLevel];
			int hitpoints = m_hitpoints[upgLevel];

			if (regenTime == 1)
			{
				return hp > 0 ? 0 : hitpoints;
			}

			return hitpoints * (LogicMath.Max(regenTime - LogicMath.Max(0, hp), 0) / 60) / (regenTime / 60);
		}

		public bool HasEnoughHealthForDefence(int hp, int upgLevel)
		{
			return m_hitpoints[upgLevel] == hp;
		}

		public bool HasAbility(int upgLevel)
		{
			if (m_abilityTime[upgLevel] <= 0)
			{
				return m_abilitySpellData[upgLevel] != null;
			}

			return true;
		}

		public int GetFullRegenerationTimeSec(int upgLevel)
		{
			return m_regenerationTimeSecs[upgLevel];
		}

		public int GetSecondsToFullHealth(int hp, int upgLevel, bool noRegeneration)
		{
			if (noRegeneration)
			{
				return 0;
			}

			int maxHp = m_hitpoints[upgLevel];
			int regenTime = m_regenerationTimeSecs[upgLevel];
			int missingHp = maxHp - LogicMath.Clamp(hp, 0, maxHp);

			if (regenTime == 1 && missingHp > 0)
			{
				return 1;
			}

			return 60 * (missingHp * (regenTime / 60) / maxHp);
		}

		public int GetStrengthWeight2(int upgLevel)
		{
			return m_strengthWeight2[upgLevel];
		}

		public bool IsFlying(int mode)
		{
			if (mode == 1)
			{
				if (m_hasAltMode)
				{
					return m_altModeFlying;
				}
			}

			return IsFlying();
		}

		public override int GetCombatItemType()
		{
			return LogicCombatItemData.COMBAT_ITEM_TYPE_HERO;
		}

		public LogicProjectileData GetAbilityProjectile(int upgLevel)
		{
			return m_abilityProjectileData[upgLevel];
		}

		public int GetAbilityDamage(int upgLevel)
		{
			return m_abilityDamage[upgLevel];
		}

		public int GetAbilityExtraPowerMaxLevel(int upgLevel)
		{
			return m_abilityExtraPowerMaxLevel[upgLevel];
		}

		public bool GetAbilityAffectsSummonedUnits()
		{
			return m_abilityAffectsSummonedUnits;
		}

		public bool GetUseAutoHeroAbility()
		{
			return m_useAutoHeroAbility;
		}

		public int GetAbilityProjectileBounces()
		{
			return m_abilityProjectileBounces;
		}

		public int GetAbilityProjectileRange()
		{
			return m_abilityProjectileRange;
		}

		public int GetAbilityProjectileCount()
		{
			return m_abilityProjectileCount;
		}

		public LogicEffectData GetControlledMoveEffect()
		{
			return m_controlledMoveEffectData;
		}

		public bool GetRefreshTargetAfterAbilityProjectile()
		{
			return m_abilityProjectileRange > 0;
		}
	}
}