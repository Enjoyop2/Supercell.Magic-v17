using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicTrapData : LogicGameObjectData
	{
		private string s_swf;
		private string s_bigPictureSWF;
		private string s_exportNameLocked;
		private int i_hintPriority;
		private LogicData m_previewScenario;
		private LogicData m_altPreviewScenario;
		private string[] as_exportName;
		private string[] as_bigPicture;
		private string[] as_exportNameTriggered;
		private string[] as_exportNameBuildAnim;
		private string[] as_exportNameBroken;
		private string[] as_exportNameTriggeredAir;
		private string[] as_exportNameAir;
		private string[] as_exportNameBuildAnimAir;
		private string[] as_exportNameBrokenAir;

		private bool b_enableByCalendar;
		private bool b_hasAltMode;
		private bool b_visible;
		private bool b_ejectVictims;
		private bool b_airTrigger;
		private bool b_groundTrigger;

		private int i_upgradeLevelCount;
		private int i_preferredTargetDamageMod;
		private int i_minTriggerHousingLimit;
		private int i_timeBetweenSpawnsMS;
		private int i_spawnInitialDelayMS;
		private int i_throwDistance;
		private int i_triggerRadius;
		private int i_directionCount;
		private int i_actionFrame;
		private int i_pushback;
		private int i_speedMod;
		private int i_damageMod;
		private int i_hitDelayMS;
		private int i_hitCount;

		private int[] ai_constructionTimes;
		private int[] ai_townHallLevel;
		private int[] ai_buildCost;
		private int[] ai_strenghtWeight;
		private int[] ai_damage;
		private int[] ai_damageRadius;
		private int[] ai_ejectHousingLimit;
		private int[] ai_numSpawns;
		private int[] ai_durationMS;

		private int i_width;
		private int i_height;

		private LogicProjectileData[] m_projectileData;

		private LogicSpellData m_spell;
		private LogicEffectData m_effectData;
		private LogicEffectData m_effect2Data;
		private LogicEffectData m_effectBrokenData;
		private LogicEffectData m_damageEffectData;
		private LogicEffectData m_pickUpEffectData;
		private LogicEffectData m_placingEffectData;
		private LogicEffectData m_appearEffectData;
		private LogicEffectData m_toggleAttackModeEffectData;
		private LogicCharacterData m_preferredTargetData;
		private LogicCharacterData m_spawnedCharGroundData;
		private LogicCharacterData m_spawnedCharAirData;
		private LogicResourceData m_buildResourceData;

		private int[] ai_maxProjectileCount;
		private int[] ai_spawnLvl;
		private int i_pushbackTime;
		private int i_pushbackHousingLimit;
		private bool b_disabled;
		private bool b_penetratingProjectile;
		private int i_penetratingRadius;
		private int i_penetratingExtraRange;
		private int i_maxTargetRange;
		private int i_fadeTimeMS;

		public LogicTrapData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicTrapData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_width = GetIntegerValue("Width", 0);
			i_height = GetIntegerValue("Height", 0);

			i_upgradeLevelCount = m_row.GetBiggestArraySize();

			s_swf = GetValue("SWF", 0);
			s_bigPictureSWF = GetValue("BigPictureSWF", 0);
			s_exportNameLocked = GetValue("ExportNameLocked", 0);
			i_hintPriority = GetIntegerValue("HintPriority", 0);
			m_previewScenario = LogicDataTables.GetPreviewScenarioByName(GetValue("PreviewScenario", 0), this);
			m_altPreviewScenario = LogicDataTables.GetPreviewScenarioByName(GetValue("AltPreviewScenario", 0), this);
			as_exportName = new string[i_upgradeLevelCount];
			as_bigPicture = new string[i_upgradeLevelCount];
			as_exportNameTriggered = new string[i_upgradeLevelCount];
			as_exportNameBuildAnim = new string[i_upgradeLevelCount];
			as_exportNameBroken = new string[i_upgradeLevelCount];
			as_exportNameTriggeredAir = new string[i_upgradeLevelCount];
			as_exportNameAir = new string[i_upgradeLevelCount];
			as_exportNameBuildAnimAir = new string[i_upgradeLevelCount];
			as_exportNameBrokenAir = new string[i_upgradeLevelCount];

			ai_buildCost = new int[i_upgradeLevelCount];
			ai_townHallLevel = new int[i_upgradeLevelCount];
			ai_strenghtWeight = new int[i_upgradeLevelCount];
			ai_damage = new int[i_upgradeLevelCount];
			ai_damageRadius = new int[i_upgradeLevelCount];
			ai_ejectHousingLimit = new int[i_upgradeLevelCount];
			ai_numSpawns = new int[i_upgradeLevelCount];
			ai_durationMS = new int[i_upgradeLevelCount];
			ai_constructionTimes = new int[i_upgradeLevelCount];

			m_projectileData = new LogicProjectileData[i_upgradeLevelCount];
			ai_maxProjectileCount = new int[i_upgradeLevelCount];
			ai_spawnLvl = new int[i_upgradeLevelCount];

			for (int i = 0; i < i_upgradeLevelCount; i++)
			{
				as_exportName[i] = GetClampedValue("ExportName", i);
				as_bigPicture[i] = GetClampedValue("BigPicture", i);
				as_exportNameTriggered[i] = GetClampedValue("ExportNameTriggered", i);
				as_exportNameBuildAnim[i] = GetClampedValue("ExportNameBuildAnim", i);
				as_exportNameBroken[i] = GetClampedValue("ExportNameBroken", i);
				as_exportNameTriggeredAir[i] = GetClampedValue("ExportNameTriggeredAir", i);
				as_exportNameAir[i] = GetClampedValue("ExportNameAir", i);
				as_exportNameBuildAnimAir[i] = GetClampedValue("ExportNameBuildAnimAir", i);
				as_exportNameBrokenAir[i] = GetClampedValue("ExportNameBrokenAir", i);

				ai_buildCost[i] = GetClampedIntegerValue("BuildCost", i);
				ai_townHallLevel[i] = LogicMath.Max(GetClampedIntegerValue("TownHallLevel", i) - 1, 0);
				ai_strenghtWeight[i] = GetClampedIntegerValue("StrengthWeight", i);
				ai_damage[i] = LogicGamePlayUtil.DPSToSingleHit(GetClampedIntegerValue("Damage", i), 1000);
				ai_damageRadius[i] = (GetClampedIntegerValue("DamageRadius", i) << 9) / 100;
				ai_ejectHousingLimit[i] = GetIntegerValue("EjectHousingLimit", i);
				ai_numSpawns[i] = GetClampedIntegerValue("NumSpawns", i);
				ai_durationMS[i] = GetClampedIntegerValue("DurationMS", i);
				ai_constructionTimes[i] = 86400 * GetIntegerValue("BuildTimeD", i) +
											  3600 * GetIntegerValue("BuildTimeH", i) +
											  60 * GetIntegerValue("BuildTimeM", i);
				m_projectileData[i] = LogicDataTables.GetProjectileByName(GetValue("Projectile", i), this);

				ai_maxProjectileCount[i] = GetClampedIntegerValue("MaxProjectileCount", i);
				ai_spawnLvl[i] = GetClampedIntegerValue("SpawnLvl", i);
			}

			m_preferredTargetData = LogicDataTables.GetCharacterByName(GetValue("PreferredTarget", 0), this);
			i_preferredTargetDamageMod = GetIntegerValue("PreferredTargetDamageMod", 0);

			if (i_preferredTargetDamageMod == 0)
			{
				i_preferredTargetDamageMod = 100;
			}

			m_buildResourceData = LogicDataTables.GetResourceByName(GetValue("BuildResource", 0), this);

			if (m_buildResourceData == null)
			{
				Debugger.Error("build resource is not defined for trap: " + GetName());
			}

			b_ejectVictims = GetBooleanValue("EjectVictims", 0);
			i_actionFrame = 1000 * GetIntegerValue("ActionFrame", 0) / 24;
			i_pushback = (GetIntegerValue("Pushback", 0) << 9) / 100;
			m_effectData = LogicDataTables.GetEffectByName(GetValue("Effect", 0), this);
			m_effect2Data = LogicDataTables.GetEffectByName(GetValue("Effect2", 0), this);
			m_effectBrokenData = LogicDataTables.GetEffectByName(GetValue("EffectBroken", 0), this);
			m_damageEffectData = LogicDataTables.GetEffectByName(GetValue("DamageEffect", 0), this);
			m_pickUpEffectData = LogicDataTables.GetEffectByName(GetValue("PickUpEffect", 0), this);
			m_placingEffectData = LogicDataTables.GetEffectByName(GetValue("PlacingEffect", 0), this);
			m_appearEffectData = LogicDataTables.GetEffectByName(GetValue("AppearEffect", 0), this);
			m_toggleAttackModeEffectData = LogicDataTables.GetEffectByName(GetValue("ToggleAttackModeEffect", 0), this);
			i_triggerRadius = (GetIntegerValue("TriggerRadius", 0) << 9) / 100;
			i_directionCount = GetIntegerValue("DirectionCount", 0);
			m_spell = LogicDataTables.GetSpellByName(GetValue("Spell", 0), this);
			b_airTrigger = GetBooleanValue("AirTrigger", 0);
			b_groundTrigger = GetBooleanValue("GroundTrigger", 0);
			i_speedMod = GetIntegerValue("SpeedMod", 0);
			i_damageMod = GetIntegerValue("DamageMod", 0);
			i_hitDelayMS = GetIntegerValue("HitDelayMS", 0);
			i_hitCount = GetIntegerValue("HitCnt", 0);
			i_minTriggerHousingLimit = GetIntegerValue("MinTriggerHousingLimit", 0);
			m_spawnedCharGroundData = LogicDataTables.GetCharacterByName(GetValue("SpawnedCharGround", 0), this);
			m_spawnedCharAirData = LogicDataTables.GetCharacterByName(GetValue("SpawnedCharAir", 0), this);
			i_timeBetweenSpawnsMS = GetIntegerValue("TimeBetweenSpawnsMs", 0);
			i_spawnInitialDelayMS = GetIntegerValue("SpawnInitialDelayMs", 0);
			i_throwDistance = GetIntegerValue("ThrowDistance", 0);
			b_hasAltMode = GetBooleanValue("HasAltMode", 0);
			b_visible = GetBooleanValue("Visible", 0);
			b_enableByCalendar = GetBooleanValue("EnabledByCalendar", 0);

			if (b_enableByCalendar)
			{
				if (i_upgradeLevelCount > 1)
				{
					Debugger.Error("Temporary traps should not have upgrade levels!");
				}
			}

			i_pushbackTime = GetIntegerValue("PushbackTime", 0);
			i_pushbackHousingLimit = GetIntegerValue("PushbackHousingLimit", 0);
			b_disabled = GetBooleanValue("Disabled", 0);
			b_penetratingProjectile = GetBooleanValue("PenetratingProjectile", 0);
			i_penetratingRadius = (GetIntegerValue("PenetratingRadius", 0) << 9) / 100;
			i_penetratingExtraRange = (GetIntegerValue("PenetratingExtraRange", 0) << 9) / 100;
			i_maxTargetRange = 2 * i_triggerRadius;

			int maxTargetRange = GetIntegerValue("MaxTargetRange", 0);

			if (maxTargetRange >= 1)
			{
				i_maxTargetRange = (maxTargetRange << 9) / 100;
			}

			i_fadeTimeMS = 1000;

			int fadeTimeMS = GetIntegerValue("FadeTimeMS", 0);

			if (fadeTimeMS >= 1)
			{
				i_fadeTimeMS = fadeTimeMS;
			}
		}

		public string GetIconExportName(int upgLevel)
		{
			return i_directionCount > 0 ? as_exportName[upgLevel] + "_0" : as_exportName[upgLevel];
		}

		public string GetExportName(int upgLevel, bool air, int direction)
		{
			string name = air ? as_exportNameAir[upgLevel] : as_exportName[upgLevel];
			return i_directionCount > 0 ? name + "_" + direction : name;
		}

		public string GetExportNameTriggered(int upgLevel, bool air, int direction)
		{
			string name = air ? as_exportNameTriggeredAir[upgLevel] : as_exportNameTriggered[upgLevel];
			return i_directionCount > 0 ? name + "_" + direction : name;
		}

		public string GetExportNameUpgrade(int upgLevel, bool air)
		{
			return air ? as_exportNameBuildAnimAir[upgLevel] : as_exportNameBuildAnim[upgLevel];
		}

		public string GetExportNameBroken(int upgLevel, bool air, int direction)
		{
			string name = air ? as_exportNameBrokenAir[upgLevel] : as_exportNameBroken[upgLevel];
			return i_directionCount > 0 ? name + "_" + direction : name;
		}

		public string GetExportNameLocked()
		{
			return s_exportNameLocked;
		}

		public int GetWidth()
		{
			return i_width;
		}

		public int GetHeight()
		{
			return i_height;
		}

		public int GetUpgradeLevelCount()
		{
			return i_upgradeLevelCount;
		}

		public int GetSpawnInitialDelayMS()
		{
			return i_spawnInitialDelayMS;
		}

		public int GetNumSpawns(int upgLevel)
		{
			return ai_numSpawns[upgLevel];
		}

		public int GetConstructionTime(int upgLevel, LogicLevel level)
		{
			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(ai_constructionTimes[upgLevel], level, this, upgLevel);
		}

		public LogicResourceData GetBuildResource()
		{
			return m_buildResourceData;
		}

		public int GetBuildCost(int upgLevel, LogicLevel level)
		{
			// v17.360.13 LogicTrapData::getBuildCost (0x100A922A8)
			if (upgLevel >= GetUpgradeLevelCount())
			{
				return 0;
			}

			if (IsCapitalObject())
			{
				return ai_buildCost[upgLevel];
			}

			return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(ai_buildCost[upgLevel], level, this, upgLevel);
		}

		public int GetRequiredTownHallLevel(int upgLevel)
		{
			return ai_townHallLevel[upgLevel];
		}

		/// <summary>The number of attacks on a district in which the trap goes off, 0 for a trap that goes off once.</summary>
		public virtual int GetCapitalTriggerCount()
		{
			return 0;
		}

		public LogicCharacterData GetSpawnedCharAir()
		{
			return m_spawnedCharAirData;
		}

		public LogicCharacterData GetSpawnedCharGround()
		{
			return m_spawnedCharGroundData;
		}

		public bool HasAlternativeMode()
		{
			return b_hasAltMode;
		}

		/// <summary>The attacker sees it from the start.</summary>
		public bool IsVisible()
		{
			return b_visible;
		}

		public int GetThrowDistance()
		{
			return i_throwDistance;
		}

		public int GetDirectionCount()
		{
			return i_directionCount;
		}

		public int GetDamage(int idx)
		{
			return ai_damage[idx];
		}

		public int GetDamageRadius(int idx)
		{
			return ai_damageRadius[idx];
		}

		public override bool IsEnableByCalendar()
		{
			return b_enableByCalendar;
		}

		public int GetStrengthWeight(int idx)
		{
			return ai_strenghtWeight[idx];
		}

		public int GetEjectHousingLimit(int idx)
		{
			return ai_ejectHousingLimit[idx];
		}

		public int GetPushback()
		{
			return i_pushback;
		}

		public int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
		{
			int count = i_upgradeLevelCount;

			while (count > 0)
			{
				if (GetRequiredTownHallLevel(--count) <= townHallLevel)
				{
					return count;
				}
			}

			return -1;
		}

		public bool GetEjectVictims()
		{
			return b_ejectVictims;
		}

		public bool GetAirTrigger()
		{
			return b_airTrigger;
		}

		public bool GetGroundTrigger()
		{
			return b_groundTrigger;
		}

		public int GetMinTriggerHousingLimit()
		{
			return i_minTriggerHousingLimit;
		}

		public int GetTimeBetweenSpawnsMS()
		{
			return i_timeBetweenSpawnsMS;
		}

		public int GetTriggerRadius()
		{
			return i_triggerRadius;
		}

		public int GetActionFrame()
		{
			return i_actionFrame;
		}

		public int GetSpeedMod()
		{
			return i_speedMod;
		}

		public int GetDamageMod()
		{
			return i_damageMod;
		}

		public int GetDurationMS(int upgLevel)
		{
			return ai_durationMS[upgLevel];
		}

		public int GetHitDelayMS()
		{
			return i_hitDelayMS;
		}

		public int GetHitCount()
		{
			return i_hitCount;
		}

		public LogicSpellData GetSpell()
		{
			return m_spell;
		}

		public LogicProjectileData GetProjectile(int idx)
		{
			return m_projectileData[idx];
		}

		public LogicEffectData GetEffect()
		{
			return m_effectData;
		}

		public LogicEffectData GetEffect2()
		{
			return m_effect2Data;
		}

		public LogicEffectData GetEffectBroken()
		{
			return m_effectBrokenData;
		}

		public LogicEffectData GetDamageEffect()
		{
			return m_damageEffectData;
		}

		public LogicEffectData GetPickUpEffect()
		{
			return m_pickUpEffectData;
		}

		public LogicEffectData GetPlacingEffect()
		{
			return m_placingEffectData;
		}

		public LogicEffectData GetAppearEffect()
		{
			return m_appearEffectData;
		}

		public LogicEffectData GetToggleAttackModeEffect()
		{
			return m_toggleAttackModeEffectData;
		}

		public LogicCharacterData GetPreferredTarget()
		{
			return m_preferredTargetData;
		}

		public int GetPreferredTargetDamageMod()
		{
			return i_preferredTargetDamageMod;
		}

		public int GetMaxProjectileCount(int upgLevel)
		{
			return ai_maxProjectileCount[upgLevel];
		}

		public int GetSpawnLvl(int upgLevel)
		{
			return ai_spawnLvl[upgLevel];
		}

		public int GetPushbackTime()
		{
			return i_pushbackTime;
		}

		public int GetPushbackHousingLimit()
		{
			return i_pushbackHousingLimit;
		}

		public bool GetDisabled()
		{
			return b_disabled;
		}

		public bool GetPenetratingProjectile()
		{
			return b_penetratingProjectile;
		}

		public int GetPenetratingRadius()
		{
			return i_penetratingRadius;
		}

		public int GetPenetratingExtraRange()
		{
			return i_penetratingExtraRange;
		}

		public int GetMaxTargetRange()
		{
			return i_maxTargetRange;
		}

		public int GetFadeTimeMS()
		{
			return i_fadeTimeMS;
		}

		/// <summary>The trap hits one troop only, so the troop has to be large enough for it.</summary>
		public bool IsSingleTarget()
		{
			if (ai_damageRadius[0] != 0 || i_penetratingRadius != 0 || b_ejectVictims || m_spell != null)
			{
				return false;
			}

			return m_projectileData[0] == null || ai_maxProjectileCount[0] < 2;
		}

		/// <summary>The trap shoots along a line, so it is triggered by troops in front of it.</summary>
		public bool HasRectangularTriggerArea(int upgLevel)
		{
			return i_directionCount >= 1 && m_projectileData[upgLevel] != null && m_projectileData[upgLevel].GetPenetratingHitBoxWidth() > 0;
		}
	}
}