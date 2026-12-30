using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicObstacleData : LogicGameObjectData
	{
		private bool
			b_passable,
			b_isFadedAndPassableInCombat,
			b_isBuildable,
			b_isTombstone,
			b_legacyLootCart,
			b_lightsOn,
			b_tallGrass,
			b_tallGrassSpawnPoint,
			b_jumpable,
			b_isWater;

		private int
			i_lootCount,
			i_clearCost,
			i_clearTimeSecs,
			i_fadeTimeMs,
			i_respawnWeight,
			i_lootMultiplierVersion2,
			i_width,
			i_height,
			i_passableSubtilesAtEdge,
			i_tombGroup,
			i_appearancePeriodHours,
			i_minRespawnTimeHours,
			i_spawnRadius,
			i_spawnIntervalSeconds,
			i_spawnCount,
			i_maxSpawned,
			i_maxLifetimeSpawns,
			i_redMul,
			i_greenMul,
			i_blueMul,
			i_village2RespawnCount,
			i_respawnStage,
			i_variationCount,
			i_lootHighlightPercentage,
			i_collectLootOnSelect;

		private string
			s_exportName,
			s_exportNameBase,
			s_highlightExportName;

		private LogicResourceData m_clearResourceData;
		private LogicResourceData m_lootResourceData;
		private LogicEffectData m_clearEffect;
		private LogicEffectData m_pickUpEffect;
		private LogicObstacleData m_spawnObstacle;

		public LogicObstacleData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicObstacleData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			s_exportName = GetValue("ExportName", 0);
			i_collectLootOnSelect = GetIntegerValue("CollectLootOnSelect", 0);
			s_exportNameBase = GetValue("ExportNameBase", 0);
			i_width = GetIntegerValue("Width", 0);
			i_height = GetIntegerValue("Height", 0);
			i_passableSubtilesAtEdge = GetIntegerValue("PassableSubtilesAtEdge", 0);
			b_passable = GetBooleanValue("Passable", 0);
			b_isFadedAndPassableInCombat = GetBooleanValue("IsFadedAndPassableInCombat", 0);
			m_clearEffect = LogicDataTables.GetEffectByName(GetValue("ClearEffect", 0), this);
			m_pickUpEffect = LogicDataTables.GetEffectByName(GetValue("PickUpEffect", 0), this);
			b_isBuildable = GetBooleanValue("IsBuildable", 0);
			b_isTombstone = GetBooleanValue("IsTombstone", 0);
			i_tombGroup = GetIntegerValue("TombGroup", 0);
			i_appearancePeriodHours = GetIntegerValue("AppearancePeriodHours", 0);
			i_minRespawnTimeHours = GetIntegerValue("MinRespawnTimeHours", 0);
			i_redMul = GetIntegerValue("RedMul", 0);
			i_greenMul = GetIntegerValue("GreenMul", 0);
			i_blueMul = GetIntegerValue("BlueMul", 0);
			b_lightsOn = GetBooleanValue("LightsOn", 0);
			i_village2RespawnCount = GetIntegerValue("Village2RespawnCount", 0);
			i_respawnStage = GetIntegerValue("RespawnStage", 0);
			i_variationCount = GetIntegerValue("VariationCount", 0);
			b_tallGrass = GetBooleanValue("TallGrass", 0);
			b_tallGrassSpawnPoint = GetBooleanValue("TallGrassSpawnPoint", 0);
			b_jumpable = GetBooleanValue("Jumpable", 0);
			b_isWater = GetBooleanValue("IsWater", 0);
			i_lootHighlightPercentage = GetIntegerValue("LootHighlightPercentage", 0);
			s_highlightExportName = GetValue("HighlightExportName", 0);

			m_clearResourceData = LogicDataTables.GetResourceByName(GetValue("ClearResource", 0), this);

			if (m_clearResourceData == null)
			{
				Debugger.Error("Clear resource is not defined for obstacle: " + GetName());
			}

			i_clearCost = GetIntegerValue("ClearCost", 0);
			i_clearTimeSecs = GetIntegerValue("ClearTimeSeconds", 0);
			i_fadeTimeMs = GetIntegerValue("FadeTimeMS", 0);
			b_legacyLootCart = string.Equals(GetName(), "LegacyLootCart");
			i_respawnWeight = GetIntegerValue("RespawnWeight", 0);

			string lootResourceName = GetValue("LootResource", 0);

			if (lootResourceName.Length <= 0)
			{
				i_respawnWeight = 0;
			}
			else
			{
				m_lootResourceData = LogicDataTables.GetResourceByName(lootResourceName, this);
				i_lootCount = GetIntegerValue("LootCount", 0);
			}

			i_lootMultiplierVersion2 = GetIntegerValue("LootMultiplierForVersion2", 0);

			if (i_lootMultiplierVersion2 == 0)
			{
				i_lootMultiplierVersion2 = 1;
			}

			string spawnObstacle = GetValue("SpawnObstacle", 0);

			if (spawnObstacle.Length > 0)
			{
				m_spawnObstacle = LogicDataTables.GetObstacleByName(spawnObstacle, this);
				i_spawnRadius = GetIntegerValue("SpawnRadius", 0);
				i_spawnIntervalSeconds = GetIntegerValue("SpawnIntervalSeconds", 0);
				i_spawnCount = GetIntegerValue("SpawnCount", 0);
				i_maxSpawned = GetIntegerValue("MaxSpawned", 0);
				i_maxLifetimeSpawns = GetIntegerValue("MaxLifetimeSpawns", 0);
			}
		}

		public override void CreateReferences2()
		{
			if (m_lootResourceData != null)
			{
				if (m_lootResourceData.GetVillageType() != GetVillageType() && !m_lootResourceData.IsPremiumCurrency())
				{
					Debugger.Error("invalid resource");
				}
			}

			if (m_clearResourceData.GetVillageType() != GetVillageType() && !m_clearResourceData.IsPremiumCurrency())
			{
				Debugger.Error("invalid clear resource");
			}
		}

		public int GetRespawnWeight() =>
			i_respawnWeight;

		public int GetClearTime() =>
			i_clearTimeSecs;

		public LogicResourceData GetClearResourceData() =>
			m_clearResourceData;

		public LogicResourceData GetLootResourceData() =>
			m_lootResourceData;

		public int GetLootCount() =>
			i_lootCount;

		public int GetClearCost() =>
			i_clearCost;

		public int GetLootMultiplierVersion2() =>
			i_lootMultiplierVersion2;

		public int GetFadeTimeMs() =>
			i_fadeTimeMs;

		public bool IsBuildable() =>
			b_isBuildable;

		public bool IsLegacyLootCart() =>
			b_legacyLootCart;

		public string GetExportName() =>
			s_exportName;

		public string GetExportNameBase() =>
			s_exportNameBase;

		public int GetWidth() =>
			i_width;

		public int GetHeight() =>
			i_height;

		public int GetPassableSubtilesAtEdge() =>
			i_passableSubtilesAtEdge;

		public bool IsFadedAndPassableInCombat() =>
			b_isFadedAndPassableInCombat;

		public bool IsPassable() =>
			b_passable;

		public int GetTombGroup() =>
			i_tombGroup;

		public LogicEffectData GetClearEffect() =>
			m_clearEffect;

		public LogicEffectData GetPickUpEffect() =>
			m_pickUpEffect;

		public LogicObstacleData GetSpawnObstacle() =>
			m_spawnObstacle;

		public bool IsTombstone() =>
			b_isTombstone;

		public int GetAppearancePeriodHours() =>
			i_appearancePeriodHours;

		public int GetMinRespawnTimeHours() =>
			i_minRespawnTimeHours;

		public int GetSpawnRadius() =>
			i_spawnRadius;

		public int GetSpawnIntervalSeconds() =>
			i_spawnIntervalSeconds;

		public int GetSpawnCount() =>
			i_spawnCount;

		public int GetMaxSpawned() =>
			i_maxSpawned;

		public int GetMaxLifetimeSpawns() =>
			i_maxLifetimeSpawns;

		public int GetRedMul() =>
			i_redMul;

		public int GetGreenMul() =>
			i_greenMul;

		public int GetBlueMul() =>
			i_blueMul;

		public bool IsLightsOn() =>
			b_lightsOn;

		public int GetVillage2RespawnCount() =>
			i_village2RespawnCount;

		/// <summary>The Builder Base stage where it grows back.</summary>
		public int GetRespawnStage() =>
			i_respawnStage;

		public int GetVariationCount() =>
			i_variationCount;

		public bool IsTallGrass() =>
			b_tallGrass;

		public bool IsJumpable() =>
			b_jumpable;

		public bool IsWater() =>
			b_isWater;

		public bool IsTallGrassSpawnPoint() =>
			b_tallGrassSpawnPoint;

		public int GetLootHighlightPercentage() =>
			i_lootHighlightPercentage;

		public string GetHighlightExportName() =>
			s_highlightExportName;

		/// <summary>How much of the loot the player gets each time.</summary>
		public int GetCollectLootOnSelect() =>
			i_collectLootOnSelect;

		public bool IsBonusGembox() =>
			GetName() == "Bonus Gembox";
	}
}