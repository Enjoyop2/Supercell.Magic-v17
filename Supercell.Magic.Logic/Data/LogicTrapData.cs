using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicTrapData : LogicGameObjectData
	{
		private string m_swf;
		private string m_bigPictureSWF;
		private string m_exportNameLocked;
		private int m_hintPriority;
		private LogicData m_previewScenario;
		private LogicData m_altPreviewScenario;
		private string[] m_exportName;
		private string[] m_bigPicture;
		private string[] m_exportNameTriggered;
		private string[] m_exportNameBuildAnim;
		private string[] m_exportNameBroken;
		private string[] m_exportNameTriggeredAir;
		private string[] m_exportNameAir;
		private string[] m_exportNameBuildAnimAir;
		private string[] m_exportNameBrokenAir;

		private bool m_enableByCalendar;
		private bool m_hasAltMode;
		private bool m_visible;
		private bool m_ejectVictims;
		private bool m_airTrigger;
		private bool m_groundTrigger;

		private int m_upgradeLevelCount;
		private int m_preferredTargetDamageMod;
		private int m_minTriggerHousingLimit;
		private int m_timeBetweenSpawnsMS;
		private int m_spawnInitialDelayMS;
		private int m_throwDistance;
		private int m_triggerRadius;
		private int m_directionCount;
		private int m_actionFrame;
		private int m_pushback;
		private int m_speedMod;
		private int m_damageMod;
		private int m_hitDelayMS;
		private int m_hitCount;

		private int[] m_constructionTimes;
		private int[] m_townHallLevel;
		private int[] m_buildCost;
		private int[] m_strenghtWeight;
		private int[] m_damage;
		private int[] m_damageRadius;
		private int[] m_ejectHousingLimit;
		private int[] m_numSpawns;
		private int[] m_durationMS;

		private int m_width;
		private int m_height;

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

		private int[] m_maxProjectileCount;
		private int[] m_spawnLvl;
		private int m_pushbackTime;
		private int m_pushbackHousingLimit;
		private bool m_disabled;
		private bool m_penetratingProjectile;
		private int m_penetratingRadius;
		private int m_penetratingExtraRange;
		private int m_maxTargetRange;
		private int m_fadeTimeMS;

		public LogicTrapData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicTrapData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_width = GetIntegerValue("Width", 0);
			m_height = GetIntegerValue("Height", 0);

			m_upgradeLevelCount = m_row.GetBiggestArraySize();

			m_swf = GetValue("SWF", 0);
			m_bigPictureSWF = GetValue("BigPictureSWF", 0);
			m_exportNameLocked = GetValue("ExportNameLocked", 0);
			m_hintPriority = GetIntegerValue("HintPriority", 0);
			m_previewScenario = LogicDataTables.GetPreviewScenarioByName(GetValue("PreviewScenario", 0), this);
			m_altPreviewScenario = LogicDataTables.GetPreviewScenarioByName(GetValue("AltPreviewScenario", 0), this);
			m_exportName = new string[m_upgradeLevelCount];
			m_bigPicture = new string[m_upgradeLevelCount];
			m_exportNameTriggered = new string[m_upgradeLevelCount];
			m_exportNameBuildAnim = new string[m_upgradeLevelCount];
			m_exportNameBroken = new string[m_upgradeLevelCount];
			m_exportNameTriggeredAir = new string[m_upgradeLevelCount];
			m_exportNameAir = new string[m_upgradeLevelCount];
			m_exportNameBuildAnimAir = new string[m_upgradeLevelCount];
			m_exportNameBrokenAir = new string[m_upgradeLevelCount];

			m_buildCost = new int[m_upgradeLevelCount];
			m_townHallLevel = new int[m_upgradeLevelCount];
			m_strenghtWeight = new int[m_upgradeLevelCount];
			m_damage = new int[m_upgradeLevelCount];
			m_damageRadius = new int[m_upgradeLevelCount];
			m_ejectHousingLimit = new int[m_upgradeLevelCount];
			m_numSpawns = new int[m_upgradeLevelCount];
			m_durationMS = new int[m_upgradeLevelCount];
			m_constructionTimes = new int[m_upgradeLevelCount];

			m_projectileData = new LogicProjectileData[m_upgradeLevelCount];
			m_maxProjectileCount = new int[m_upgradeLevelCount];
			m_spawnLvl = new int[m_upgradeLevelCount];

			for (int i = 0; i < m_upgradeLevelCount; i++)
			{
				m_exportName[i] = GetClampedValue("ExportName", i);
				m_bigPicture[i] = GetClampedValue("BigPicture", i);
				m_exportNameTriggered[i] = GetClampedValue("ExportNameTriggered", i);
				m_exportNameBuildAnim[i] = GetClampedValue("ExportNameBuildAnim", i);
				m_exportNameBroken[i] = GetClampedValue("ExportNameBroken", i);
				m_exportNameTriggeredAir[i] = GetClampedValue("ExportNameTriggeredAir", i);
				m_exportNameAir[i] = GetClampedValue("ExportNameAir", i);
				m_exportNameBuildAnimAir[i] = GetClampedValue("ExportNameBuildAnimAir", i);
				m_exportNameBrokenAir[i] = GetClampedValue("ExportNameBrokenAir", i);

				m_buildCost[i] = GetClampedIntegerValue("BuildCost", i);
				m_townHallLevel[i] = LogicMath.Max(GetClampedIntegerValue("TownHallLevel", i) - 1, 0);
				m_strenghtWeight[i] = GetClampedIntegerValue("StrengthWeight", i);
				m_damage[i] = LogicGamePlayUtil.DPSToSingleHit(GetClampedIntegerValue("Damage", i), 1000);
				m_damageRadius[i] = (GetClampedIntegerValue("DamageRadius", i) << 9) / 100;
				m_ejectHousingLimit[i] = GetIntegerValue("EjectHousingLimit", i);
				m_numSpawns[i] = GetClampedIntegerValue("NumSpawns", i);
				m_durationMS[i] = GetClampedIntegerValue("DurationMS", i);
				m_constructionTimes[i] = 86400 * GetIntegerValue("BuildTimeD", i) +
											  3600 * GetIntegerValue("BuildTimeH", i) +
											  60 * GetIntegerValue("BuildTimeM", i);
				m_projectileData[i] = LogicDataTables.GetProjectileByName(GetValue("Projectile", i), this);

				m_maxProjectileCount[i] = GetClampedIntegerValue("MaxProjectileCount", i);
				m_spawnLvl[i] = GetClampedIntegerValue("SpawnLvl", i);
			}

			m_preferredTargetData = LogicDataTables.GetCharacterByName(GetValue("PreferredTarget", 0), this);
			m_preferredTargetDamageMod = GetIntegerValue("PreferredTargetDamageMod", 0);

			if (m_preferredTargetDamageMod == 0)
			{
				m_preferredTargetDamageMod = 100;
			}

			m_buildResourceData = LogicDataTables.GetResourceByName(GetValue("BuildResource", 0), this);

			if (m_buildResourceData == null)
			{
				Debugger.Error("build resource is not defined for trap: " + GetName());
			}

			m_ejectVictims = GetBooleanValue("EjectVictims", 0);
			m_actionFrame = 1000 * GetIntegerValue("ActionFrame", 0) / 24;
			m_pushback = (GetIntegerValue("Pushback", 0) << 9) / 100;
			m_effectData = LogicDataTables.GetEffectByName(GetValue("Effect", 0), this);
			m_effect2Data = LogicDataTables.GetEffectByName(GetValue("Effect2", 0), this);
			m_effectBrokenData = LogicDataTables.GetEffectByName(GetValue("EffectBroken", 0), this);
			m_damageEffectData = LogicDataTables.GetEffectByName(GetValue("DamageEffect", 0), this);
			m_pickUpEffectData = LogicDataTables.GetEffectByName(GetValue("PickUpEffect", 0), this);
			m_placingEffectData = LogicDataTables.GetEffectByName(GetValue("PlacingEffect", 0), this);
			m_appearEffectData = LogicDataTables.GetEffectByName(GetValue("AppearEffect", 0), this);
			m_toggleAttackModeEffectData = LogicDataTables.GetEffectByName(GetValue("ToggleAttackModeEffect", 0), this);
			m_triggerRadius = (GetIntegerValue("TriggerRadius", 0) << 9) / 100;
			m_directionCount = GetIntegerValue("DirectionCount", 0);
			m_spell = LogicDataTables.GetSpellByName(GetValue("Spell", 0), this);
			m_airTrigger = GetBooleanValue("AirTrigger", 0);
			m_groundTrigger = GetBooleanValue("GroundTrigger", 0);
			m_speedMod = GetIntegerValue("SpeedMod", 0);
			m_damageMod = GetIntegerValue("DamageMod", 0);
			m_hitDelayMS = GetIntegerValue("HitDelayMS", 0);
			m_hitCount = GetIntegerValue("HitCnt", 0);
			m_minTriggerHousingLimit = GetIntegerValue("MinTriggerHousingLimit", 0);
			m_spawnedCharGroundData = LogicDataTables.GetCharacterByName(GetValue("SpawnedCharGround", 0), this);
			m_spawnedCharAirData = LogicDataTables.GetCharacterByName(GetValue("SpawnedCharAir", 0), this);
			m_timeBetweenSpawnsMS = GetIntegerValue("TimeBetweenSpawnsMs", 0);
			m_spawnInitialDelayMS = GetIntegerValue("SpawnInitialDelayMs", 0);
			m_throwDistance = GetIntegerValue("ThrowDistance", 0);
			m_hasAltMode = GetBooleanValue("HasAltMode", 0);
			m_visible = GetBooleanValue("Visible", 0);
			m_enableByCalendar = GetBooleanValue("EnabledByCalendar", 0);

			if (m_enableByCalendar)
			{
				if (m_upgradeLevelCount > 1)
				{
					Debugger.Error("Temporary traps should not have upgrade levels!");
				}
			}

			m_pushbackTime = GetIntegerValue("PushbackTime", 0);
			m_pushbackHousingLimit = GetIntegerValue("PushbackHousingLimit", 0);
			m_disabled = GetBooleanValue("Disabled", 0);
			m_penetratingProjectile = GetBooleanValue("PenetratingProjectile", 0);
			m_penetratingRadius = (GetIntegerValue("PenetratingRadius", 0) << 9) / 100;
			m_penetratingExtraRange = (GetIntegerValue("PenetratingExtraRange", 0) << 9) / 100;
			m_maxTargetRange = 2 * m_triggerRadius;

			int maxTargetRange = GetIntegerValue("MaxTargetRange", 0);

			if (maxTargetRange >= 1)
			{
				m_maxTargetRange = (maxTargetRange << 9) / 100;
			}

			m_fadeTimeMS = 1000;

			int fadeTimeMS = GetIntegerValue("FadeTimeMS", 0);

			if (fadeTimeMS >= 1)
			{
				m_fadeTimeMS = fadeTimeMS;
			}
		}

		public string GetIconExportName(int upgLevel)
		{
			return m_directionCount > 0 ? m_exportName[upgLevel] + "_0" : m_exportName[upgLevel];
		}

		public string GetExportName(int upgLevel, bool air, int direction)
		{
			string name = air ? m_exportNameAir[upgLevel] : m_exportName[upgLevel];
			return m_directionCount > 0 ? name + "_" + direction : name;
		}

		public string GetExportNameTriggered(int upgLevel, bool air, int direction)
		{
			string name = air ? m_exportNameTriggeredAir[upgLevel] : m_exportNameTriggered[upgLevel];
			return m_directionCount > 0 ? name + "_" + direction : name;
		}

		public string GetExportNameUpgrade(int upgLevel, bool air)
		{
			return air ? m_exportNameBuildAnimAir[upgLevel] : m_exportNameBuildAnim[upgLevel];
		}

		public string GetExportNameBroken(int upgLevel, bool air, int direction)
		{
			string name = air ? m_exportNameBrokenAir[upgLevel] : m_exportNameBroken[upgLevel];
			return m_directionCount > 0 ? name + "_" + direction : name;
		}

		public string GetExportNameLocked()
		{
			return m_exportNameLocked;
		}

		public int GetWidth()
		{
			return m_width;
		}

		public int GetHeight()
		{
			return m_height;
		}

		public int GetUpgradeLevelCount()
		{
			return m_upgradeLevelCount;
		}

		public int GetSpawnInitialDelayMS()
		{
			return m_spawnInitialDelayMS;
		}

		public int GetNumSpawns(int upgLevel)
		{
			return m_numSpawns[upgLevel];
		}

		public int GetConstructionTime(int upgLevel, LogicLevel level)
		{
			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(m_constructionTimes[upgLevel], level, this, upgLevel);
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
				return m_buildCost[upgLevel];
			}

			return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(m_buildCost[upgLevel], level, this, upgLevel);
		}

		public int GetRequiredTownHallLevel(int upgLevel)
		{
			return m_townHallLevel[upgLevel];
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
			return m_hasAltMode;
		}

		/// <summary>The attacker sees it from the start.</summary>
		public bool IsVisible()
		{
			return m_visible;
		}

		public int GetThrowDistance()
		{
			return m_throwDistance;
		}

		public int GetDirectionCount()
		{
			return m_directionCount;
		}

		public int GetDamage(int idx)
		{
			return m_damage[idx];
		}

		public int GetDamageRadius(int idx)
		{
			return m_damageRadius[idx];
		}

		public override bool IsEnableByCalendar()
		{
			return m_enableByCalendar;
		}

		public int GetStrengthWeight(int idx)
		{
			return m_strenghtWeight[idx];
		}

		public int GetEjectHousingLimit(int idx)
		{
			return m_ejectHousingLimit[idx];
		}

		public int GetPushback()
		{
			return m_pushback;
		}

		public int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
		{
			int count = m_upgradeLevelCount;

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
			return m_ejectVictims;
		}

		public bool GetAirTrigger()
		{
			return m_airTrigger;
		}

		public bool GetGroundTrigger()
		{
			return m_groundTrigger;
		}

		public int GetMinTriggerHousingLimit()
		{
			return m_minTriggerHousingLimit;
		}

		public int GetTimeBetweenSpawnsMS()
		{
			return m_timeBetweenSpawnsMS;
		}

		public int GetTriggerRadius()
		{
			return m_triggerRadius;
		}

		public int GetActionFrame()
		{
			return m_actionFrame;
		}

		public int GetSpeedMod()
		{
			return m_speedMod;
		}

		public int GetDamageMod()
		{
			return m_damageMod;
		}

		public int GetDurationMS(int upgLevel)
		{
			return m_durationMS[upgLevel];
		}

		public int GetHitDelayMS()
		{
			return m_hitDelayMS;
		}

		public int GetHitCount()
		{
			return m_hitCount;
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
			return m_preferredTargetDamageMod;
		}

		public int GetMaxProjectileCount(int upgLevel)
		{
			return m_maxProjectileCount[upgLevel];
		}

		public int GetSpawnLvl(int upgLevel)
		{
			return m_spawnLvl[upgLevel];
		}

		public int GetPushbackTime()
		{
			return m_pushbackTime;
		}

		public int GetPushbackHousingLimit()
		{
			return m_pushbackHousingLimit;
		}

		public bool GetDisabled()
		{
			return m_disabled;
		}

		public bool GetPenetratingProjectile()
		{
			return m_penetratingProjectile;
		}

		public int GetPenetratingRadius()
		{
			return m_penetratingRadius;
		}

		public int GetPenetratingExtraRange()
		{
			return m_penetratingExtraRange;
		}

		public int GetMaxTargetRange()
		{
			return m_maxTargetRange;
		}

		public int GetFadeTimeMS()
		{
			return m_fadeTimeMS;
		}

		/// <summary>The trap hits one troop only, so the troop has to be large enough for it.</summary>
		public bool IsSingleTarget()
		{
			if (m_damageRadius[0] != 0 || m_penetratingRadius != 0 || m_ejectVictims || m_spell != null)
			{
				return false;
			}

			return m_projectileData[0] == null || m_maxProjectileCount[0] < 2;
		}

		/// <summary>The trap shoots along a line, so it is triggered by troops in front of it.</summary>
		public bool HasRectangularTriggerArea(int upgLevel)
		{
			return m_directionCount >= 1 && m_projectileData[upgLevel] != null && m_projectileData[upgLevel].GetPenetratingHitBoxWidth() > 0;
		}
	}
}