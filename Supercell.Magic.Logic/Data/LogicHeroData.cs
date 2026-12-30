using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicHeroData : LogicCharacterData
	{
		private bool b_noDefence;
		private bool b_abilityOnce;
		private bool b_abilityStealth;
		private bool b_abilityAffectsHero;
		private bool b_hasAltMode;
		private bool b_altModeFlying;

		private int i_maxSearchRadiusForDefender;
		private int i_abilityCooldown;
		private int i_activationTime;
		private int i_activeDuration;
		private int i_alertRadius;
		private int i_abilityRadius;
		private int i_sleepOffsetX;
		private int i_sleepOffsetY;
		private int i_patrolRadius;
		private int i_abilityDelay;

		private int[] ai_abilityLevelFromHeroLevel; // 1456
		private int i_value1620;
		private int[] ai_abilityTime;
		private int[] ai_requiredHeroTavernLevel;
		private int[] ai_levelGrantedByTavernLevel;
		private int[] ai_abilitySpeedBoost;
		private int[] ai_abilitySpeedBoost2;
		private int[] ai_abilityDamageBoostPercent;
		private int[] ai_abilitySummonTroopCount;
		private int[] ai_abilityHealthIncrease;
		private int[] ai_abilityShieldProjectileSpeed;
		private int[] ai_abilityShieldProjectileDamageMod;
		private int[] ai_abilitySpellLevel;
		private int[] ai_abilityDamageBoostOffset;
		private int[] ai_abilityDamageBoost;
		private int[] ai_regenerationTimeSecs;
		private int[] ai_requiredTownHallLevel;
		private int[] ai_strengthWeight2;
		private int[] ai_migrationGearLevel;

		private string s_value1208;
		private string s_value1256;
		private string s_value1272;
		private string s_value1288;
		private string s_value1304;
		private string s_value1320;
		private string s_value1336;
		private string s_value1352;
		private string s_value1368;
		private string[] as_value1672;
		private string[] as_value1688;
		private string s_value1696;
		private string s_smallPictureSWF;
		private string s_smallPicture;
		private string s_abilityTID;
		private string s_abilityDescTID;
		private string s_abilityIcon;
		private string s_abilityBigPictureExportName;

		private LogicCharacterData m_abilityAffectsCharacterData;
		private LogicCharacterData m_abilitySummonTroopData;
		private LogicEffectData m_abilityTriggerEffectData;
		private LogicEffectData m_specialAbilityEffectData;
		private LogicEffectData m_celebreateEffectData;

		private LogicSpellData[] m_abilitySpellData;

		private LogicProjectileData[] m_abilityProjectileData;
		private int[] ai_abilityDamage;
		private int[] ai_abilityExtraPowerMaxLevel;
		private bool b_abilityAffectsSummonedUnits;
		private bool b_useAutoHeroAbility;
		private int i_abilityProjectileBounces;
		private int i_abilityProjectileRange;
		private int i_abilityProjectileCount;
		private LogicEffectData m_controlledMoveEffectData;

		public LogicHeroData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicHeroData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_maxSearchRadiusForDefender = (GetIntegerValue("MaxSearchRadiusForDefender", 0) << 9) / 100;

			int biggestArraySize = m_row.GetBiggestArraySize();

			m_abilitySpellData = new LogicSpellData[biggestArraySize];
			ai_regenerationTimeSecs = new int[biggestArraySize];
			ai_requiredTownHallLevel = new int[biggestArraySize];
			ai_abilityLevelFromHeroLevel = new int[biggestArraySize];
			i_value1620 = 0;
			as_value1672 = new string[biggestArraySize];
			as_value1688 = new string[biggestArraySize];
			ai_abilityTime = new int[biggestArraySize];
			ai_requiredHeroTavernLevel = new int[biggestArraySize];
			ai_levelGrantedByTavernLevel = new int[biggestArraySize];
			ai_abilitySpeedBoost = new int[biggestArraySize];
			ai_abilitySpeedBoost2 = new int[biggestArraySize];
			ai_abilityDamageBoostPercent = new int[biggestArraySize];
			ai_abilitySummonTroopCount = new int[biggestArraySize];
			ai_abilityHealthIncrease = new int[biggestArraySize];
			ai_abilityShieldProjectileSpeed = new int[biggestArraySize];
			ai_abilityShieldProjectileDamageMod = new int[biggestArraySize];
			ai_abilitySpellLevel = new int[biggestArraySize];
			ai_abilityDamageBoostOffset = new int[biggestArraySize];
			ai_abilityDamageBoost = new int[biggestArraySize];
			ai_strengthWeight2 = new int[biggestArraySize];
			ai_migrationGearLevel = new int[biggestArraySize];
			m_abilityProjectileData = new LogicProjectileData[biggestArraySize];
			ai_abilityDamage = new int[biggestArraySize];
			ai_abilityExtraPowerMaxLevel = new int[biggestArraySize];

			for (int i = 0; i < biggestArraySize; i++)
			{
				ai_regenerationTimeSecs[i] = LogicMath.Max(60 * GetClampedIntegerValue("RegenerationTimeMinutes", i), 1);
				ai_requiredTownHallLevel[i] = GetClampedIntegerValue("RequiredTownHallLevel", i) - 1;
				ai_requiredHeroTavernLevel[i] = GetClampedIntegerValue("RequiredHeroTavernLevel", i) - 1;
				ai_levelGrantedByTavernLevel[i] = GetClampedIntegerValue("LevelGrantedByTavernLevel", i) - 1;
				ai_abilityTime[i] = GetClampedIntegerValue("AbilityTime", i);
				ai_abilitySpeedBoost[i] = GetClampedIntegerValue("AbilitySpeedBoost", i);
				ai_abilitySpeedBoost2[i] = GetClampedIntegerValue("AbilitySpeedBoost2", i);
				ai_abilityDamageBoostPercent[i] = GetClampedIntegerValue("AbilityDamageBoostPercent", i);
				ai_abilitySummonTroopCount[i] = GetClampedIntegerValue("AbilitySummonTroopCount", i);
				ai_abilityHealthIncrease[i] = GetClampedIntegerValue("AbilityHealthIncrease", i);
				ai_abilityShieldProjectileSpeed[i] = GetClampedIntegerValue("AbilityShieldProjectileSpeed", i);
				ai_abilityShieldProjectileDamageMod[i] = GetClampedIntegerValue("AbilityShieldProjectileDamageMod", i);
				m_abilitySpellData[i] = LogicDataTables.GetSpellByName(GetClampedValue("AbilitySpell", i), this);
				ai_abilitySpellLevel[i] = GetClampedIntegerValue("AbilitySpellLevel", i);
				// 0x100A417C8. A simultaneous change to several ability values still advances the level just once.
				if (i > 0 && (ai_abilityDamageBoostPercent[i] != ai_abilityDamageBoostPercent[i - 1] ||
							  ai_abilityTime[i] != ai_abilityTime[i - 1] ||
							  ai_abilitySpellLevel[i] != ai_abilitySpellLevel[i - 1] ||
							  m_abilitySpellData[i] != m_abilitySpellData[i - 1] ||
							  ai_abilitySummonTroopCount[i] != ai_abilitySummonTroopCount[i - 1] ||
							  ai_abilityHealthIncrease[i] != ai_abilityHealthIncrease[i - 1]))
				{
					i_value1620++;
				}

				ai_abilityLevelFromHeroLevel[i] = i_value1620;
				ai_abilityDamageBoostOffset[i] = GetClampedIntegerValue("AbilityDamageBoostOffset", i);

				int damage = m_attackerItemData[i].GetDPS(0);
				int offset = ai_abilityDamageBoostOffset[i];

				ai_abilityDamageBoost[i] = (100 * (damage + offset) + damage / 2) / damage - 100;
				ai_strengthWeight2[i] = GetClampedIntegerValue("StrengthWeight2", i);
				ai_migrationGearLevel[i] = GetClampedIntegerValue("MigrationGearLevel", i) - 1;

				m_abilityProjectileData[i] = LogicDataTables.GetProjectileByName(GetClampedValue("AbilityProjectile", i), this);
				ai_abilityDamage[i] = 100 * GetClampedIntegerValue("AbilityDamage", i);
				ai_abilityExtraPowerMaxLevel[i] = GetClampedIntegerValue("AbilityExtraPowerMaxLevel", i);

				// Keep animation table names. The server resource list omits the multi-table animations.csv.
				as_value1688[i] = GetClampedValue("AltModeAnimation", i);
				as_value1672[i] = GetClampedValue("AnimationActivated", i);
			}

			i_alertRadius = (GetIntegerValue("AlertRadius", 0) << 9) / 100;
			b_abilityStealth = GetBooleanValue("AbilityStealth", 0);
			i_abilityRadius = GetIntegerValue("AbilityRadius", 0);
			b_abilityAffectsHero = GetBooleanValue("AbilityAffectsHero", 0);
			m_abilityAffectsCharacterData = LogicDataTables.GetCharacterByName(GetValue("AbilityAffectsCharacter", 0), this);
			m_abilityTriggerEffectData = LogicDataTables.GetEffectByName(GetValue("AbilityTriggerEffect", 0), this);
			b_abilityOnce = GetBooleanValue("AbilityOnce", 0);
			i_abilityCooldown = GetIntegerValue("AbilityCooldown", 0);
			m_abilitySummonTroopData = LogicDataTables.GetCharacterByName(GetValue("AbilitySummonTroop", 0), this);
			m_specialAbilityEffectData = LogicDataTables.GetEffectByName(GetValue("SpecialAbilityEffect", 0), this);
			m_celebreateEffectData = LogicDataTables.GetEffectByName(GetValue("CelebrateEffect", 0), this);
			i_sleepOffsetX = (GetIntegerValue("SleepOffsetX", 0) << 9) / 100;
			i_sleepOffsetY = (GetIntegerValue("SleepOffsetY", 0) << 9) / 100;
			i_patrolRadius = (GetIntegerValue("PatrolRadius", 0) << 9) / 100;
			s_value1208 = GetValue("ShortInfoTID", 0);
			s_smallPictureSWF = GetValue("SmallPictureSWF", 0);
			s_smallPicture = GetValue("SmallPicture", 0);
			s_value1256 = GetValue("SquarePictureSWF", 0);
			s_value1272 = GetValue("SquarePicture", 0);
			s_value1288 = GetValue("ArmyTrainingPictureSWF", 0);
			s_value1304 = GetValue("ArmyTrainingPicture", 0);
			s_value1320 = GetValue("HeroFlagSWF", 0);
			s_value1336 = GetValue("HeroFlagExportName", 0);
			s_value1352 = GetValue("HeroFlagBaseExportName", 0);
			s_value1368 = GetValue("HeroBannerPrefix", 0);
			s_abilityTID = GetValue("AbilityTID", 0);
			s_abilityDescTID = GetValue("AbilityDescTID", 0);
			s_abilityIcon = GetValue("AbilityIcon", 0);
			i_abilityDelay = GetIntegerValue("AbilityDelay", 0);
			s_abilityBigPictureExportName = GetValue("AbilityBigPictureExportName", 0);
			b_hasAltMode = GetBooleanValue("HasAltMode", 0);
			b_altModeFlying = GetBooleanValue("AltModeFlying", 0);
			b_noDefence = GetBooleanValue("NoDefence", 0);
			i_activationTime = GetIntegerValue("ActivationTime", 0);
			i_activeDuration = GetIntegerValue("ActiveDuration", 0);

			b_abilityAffectsSummonedUnits = GetBooleanValue("AbilityAffectsSummonedUnits", 0);
			b_useAutoHeroAbility = GetBooleanValue("UseAutoHeroAbility", 0);
			i_abilityProjectileBounces = GetIntegerValue("AbilityProjectileBounces", 0);
			i_abilityProjectileRange = (GetIntegerValue("AbilityProjectileRange", 0) << 9) / 100;
			i_abilityProjectileCount = GetIntegerValue("AbilityProjectileCount", 0);
			s_value1696 = GetValue("Gender", 0);
			m_controlledMoveEffectData = LogicDataTables.GetEffectByName(GetValue("ControlledMoveEffect", 0), this);
		}

		public int GetAbilityLevelFromHeroLevel(int upgLevel)
		{
			return upgLevel < 0 || upgLevel >= GetUpgradeLevelCount() ? 0 : ai_abilityLevelFromHeroLevel[upgLevel];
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
			return ai_migrationGearLevel[upgLevel];
		}

		public bool GetAbilityStealth()
		{
			return b_abilityStealth;
		}

		public bool GetAbilityAffectsHero()
		{
			return b_abilityAffectsHero;
		}

		public int GetAbilityHealthIncrease(int upgLevel)
		{
			return ai_abilityHealthIncrease[upgLevel];
		}

		public bool HasHasAltMode()
		{
			return b_hasAltMode;
		}

		public bool GetAltModeFlying()
		{
			return b_altModeFlying;
		}

		public int GetMaxSearchRadiusForDefender()
		{
			return i_maxSearchRadiusForDefender;
		}

		public int GetActivationTime()
		{
			return i_activationTime;
		}

		public int GetActiveDuration()
		{
			return i_activeDuration;
		}

		public int GetAlertRadius()
		{
			return i_alertRadius;
		}

		public int GetAbilityRadius()
		{
			return i_abilityRadius;
		}

		public int GetSleepOffsetX()
		{
			return i_sleepOffsetX;
		}

		public int GetSleepOffsetY()
		{
			return i_sleepOffsetY;
		}

		public int GetPatrolRadius()
		{
			return i_patrolRadius;
		}

		public int GetAbilityDelay()
		{
			return i_abilityDelay;
		}

		public string GetSmallPictureSWF()
		{
			return s_smallPictureSWF;
		}

		public string GetSmallPicture()
		{
			return s_smallPicture;
		}

		public string GetAbilityTID()
		{
			return s_abilityTID;
		}

		public string GetAbilityDescTID()
		{
			return s_abilityDescTID;
		}

		public string GetAbilityIcon()
		{
			return s_abilityIcon;
		}

		public string GetAbilityBigPictureExportName()
		{
			return s_abilityBigPictureExportName;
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
			return ai_abilitySpellLevel[upgLevel];
		}

		/// <summary>Heroes of the Hero Hall depend on the hall this town hall allows, the others on the town hall itself.</summary>
		public override int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
		{
			if (ai_requiredHeroTavernLevel[GetUpgradeLevelCount() - 1] > 0)
			{
				return GetMaxUpgradeLevelForHeroTavernLevel(LogicDataTables.GetHeroTavernData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
			}

			for (int i = GetUpgradeLevelCount() - 1; i >= 0; i--)
			{
				if (ai_requiredTownHallLevel[i] <= townHallLevel)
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
				if (ai_requiredHeroTavernLevel[i] <= heroTavernLevel)
				{
					return i;
				}
			}

			return -1;
		}

		public int GetLevelGrantedByTavernLevel(int index)
		{
			return ai_levelGrantedByTavernLevel[index];
		}

		public int GetRequiredHeroTavernLevel(int index)
		{
			return ai_requiredHeroTavernLevel[index];
		}

		public int GetRequiredTownHallLevel(int index)
		{
			return ai_requiredTownHallLevel[index];
		}

		public int GetAbilityShieldProjectileSpeed(int upgLevel)
		{
			return ai_abilityShieldProjectileSpeed[upgLevel];
		}

		public int GetAbilityShieldProjectileDamageMod(int upgLevel)
		{
			return ai_abilityShieldProjectileDamageMod[upgLevel];
		}

		public int GetAbilityTime(int index)
		{
			return ai_abilityTime[index];
		}

		public int GetAbilityCooldown()
		{
			return i_abilityCooldown;
		}

		public int GetAbilitySpeedBoost(int index)
		{
			return ai_abilitySpeedBoost[index];
		}

		public int GetAbilitySpeedBoost2(int index)
		{
			return ai_abilitySpeedBoost2[index];
		}

		public int GetAbilityDamageBoostPercent(int index)
		{
			return ai_abilityDamageBoostPercent[index];
		}

		public int GetAbilityDamageBoost(int index)
		{
			return ai_abilityDamageBoost[index];
		}

		public int GetAbilitySummonTroopCount(int index)
		{
			return ai_abilitySummonTroopCount[index];
		}

		public bool HasNoDefence()
		{
			return b_noDefence;
		}

		public bool HasOnceAbility()
		{
			return b_abilityOnce;
		}

		public int GetHeroHitpoints(int hp, int upgLevel)
		{
			int regenTime = ai_regenerationTimeSecs[upgLevel];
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
			if (ai_abilityTime[upgLevel] <= 0)
			{
				return m_abilitySpellData[upgLevel] != null;
			}

			return true;
		}

		public int GetFullRegenerationTimeSec(int upgLevel)
		{
			return ai_regenerationTimeSecs[upgLevel];
		}

		public int GetSecondsToFullHealth(int hp, int upgLevel, bool noRegeneration)
		{
			if (noRegeneration)
			{
				return 0;
			}

			int maxHp = m_hitpoints[upgLevel];
			int regenTime = ai_regenerationTimeSecs[upgLevel];
			int missingHp = maxHp - LogicMath.Clamp(hp, 0, maxHp);

			if (regenTime == 1 && missingHp > 0)
			{
				return 1;
			}

			return 60 * (missingHp * (regenTime / 60) / maxHp);
		}

		public int GetStrengthWeight2(int upgLevel)
		{
			return ai_strengthWeight2[upgLevel];
		}

		public bool IsFlying(int mode)
		{
			if (mode == 1)
			{
				if (b_hasAltMode)
				{
					return b_altModeFlying;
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
			return ai_abilityDamage[upgLevel];
		}

		public int GetAbilityExtraPowerMaxLevel(int upgLevel)
		{
			return ai_abilityExtraPowerMaxLevel[upgLevel];
		}

		public bool GetAbilityAffectsSummonedUnits()
		{
			return b_abilityAffectsSummonedUnits;
		}

		public bool GetUseAutoHeroAbility()
		{
			return b_useAutoHeroAbility;
		}

		public int GetAbilityProjectileBounces()
		{
			return i_abilityProjectileBounces;
		}

		public int GetAbilityProjectileRange()
		{
			return i_abilityProjectileRange;
		}

		public int GetAbilityProjectileCount()
		{
			return i_abilityProjectileCount;
		}

		public LogicEffectData GetControlledMoveEffect()
		{
			return m_controlledMoveEffectData;
		}

		public bool GetRefreshTargetAfterAbilityProjectile()
		{
			return i_abilityProjectileRange > 0;
		}
	}
}