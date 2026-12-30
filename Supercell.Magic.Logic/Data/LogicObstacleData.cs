using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicObstacleData : LogicGameObjectData
	{
		private LogicResourceData m_clearResourceData;
		private LogicResourceData m_lootResourceData;
		private LogicEffectData m_clearEffect;
		private LogicEffectData m_pickUpEffect;
		private LogicObstacleData m_spawnObstacle;

		private string m_exportName;
		private string m_exportNameBase;
		private string m_highlightExportName;

		private bool m_passable;
		private bool m_isFadedAndPassableInCombat;
		private bool m_isBuildable;
		private bool m_isTombstone;
		private bool m_legacyLootCart;
		private bool m_lightsOn;
		private bool m_tallGrass;
		private bool m_tallGrassSpawnPoint;
		private bool m_jumpable;
		private bool m_isWater;

		private int m_lootCount;
		private int m_clearCost;
		private int m_clearTimeSecs;
		private int m_fadeTimeMs;
		private int m_respawnWeight;
		private int m_lootMultiplierVersion2;
		private int m_width;
		private int m_height;
		private int m_passableSubtilesAtEdge;
		private int m_tombGroup;
		private int m_appearancePeriodHours;
		private int m_minRespawnTimeHours;
		private int m_spawnRadius;
		private int m_spawnIntervalSeconds;
		private int m_spawnCount;
		private int m_maxSpawned;
		private int m_maxLifetimeSpawns;
		private int m_redMul;
		private int m_greenMul;
		private int m_blueMul;
		private int m_village2RespawnCount;
		private int m_respawnStage;
		private int m_variationCount;
		private int m_lootHighlightPercentage;
		private int m_collectLootOnSelect;

		public LogicObstacleData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicObstacleData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_exportName = GetValue("ExportName", 0);
			m_collectLootOnSelect = GetIntegerValue("CollectLootOnSelect", 0);
			m_exportNameBase = GetValue("ExportNameBase", 0);
			m_width = GetIntegerValue("Width", 0);
			m_height = GetIntegerValue("Height", 0);
			m_passableSubtilesAtEdge = GetIntegerValue("PassableSubtilesAtEdge", 0);
			m_passable = GetBooleanValue("Passable", 0);
			m_isFadedAndPassableInCombat = GetBooleanValue("IsFadedAndPassableInCombat", 0);
			m_clearEffect = LogicDataTables.GetEffectByName(GetValue("ClearEffect", 0), this);
			m_pickUpEffect = LogicDataTables.GetEffectByName(GetValue("PickUpEffect", 0), this);
			m_isBuildable = GetBooleanValue("IsBuildable", 0);
			m_isTombstone = GetBooleanValue("IsTombstone", 0);
			m_tombGroup = GetIntegerValue("TombGroup", 0);
			m_appearancePeriodHours = GetIntegerValue("AppearancePeriodHours", 0);
			m_minRespawnTimeHours = GetIntegerValue("MinRespawnTimeHours", 0);
			m_redMul = GetIntegerValue("RedMul", 0);
			m_greenMul = GetIntegerValue("GreenMul", 0);
			m_blueMul = GetIntegerValue("BlueMul", 0);
			m_lightsOn = GetBooleanValue("LightsOn", 0);
			m_village2RespawnCount = GetIntegerValue("Village2RespawnCount", 0);
			m_respawnStage = GetIntegerValue("RespawnStage", 0);
			m_variationCount = GetIntegerValue("VariationCount", 0);
			m_tallGrass = GetBooleanValue("TallGrass", 0);
			m_tallGrassSpawnPoint = GetBooleanValue("TallGrassSpawnPoint", 0);
			m_jumpable = GetBooleanValue("Jumpable", 0);
			m_isWater = GetBooleanValue("IsWater", 0);
			m_lootHighlightPercentage = GetIntegerValue("LootHighlightPercentage", 0);
			m_highlightExportName = GetValue("HighlightExportName", 0);

			m_clearResourceData = LogicDataTables.GetResourceByName(GetValue("ClearResource", 0), this);

			if (m_clearResourceData == null)
			{
				Debugger.Error("Clear resource is not defined for obstacle: " + GetName());
			}

			m_clearCost = GetIntegerValue("ClearCost", 0);
			m_clearTimeSecs = GetIntegerValue("ClearTimeSeconds", 0);
			m_fadeTimeMs = GetIntegerValue("FadeTimeMS", 0);
			m_legacyLootCart = string.Equals(GetName(), "LegacyLootCart");
			m_respawnWeight = GetIntegerValue("RespawnWeight", 0);

			string lootResourceName = GetValue("LootResource", 0);

			if (lootResourceName.Length <= 0)
			{
				m_respawnWeight = 0;
			}
			else
			{
				m_lootResourceData = LogicDataTables.GetResourceByName(lootResourceName, this);
				m_lootCount = GetIntegerValue("LootCount", 0);
			}

			m_lootMultiplierVersion2 = GetIntegerValue("LootMultiplierForVersion2", 0);

			if (m_lootMultiplierVersion2 == 0)
			{
				m_lootMultiplierVersion2 = 1;
			}

			string spawnObstacle = GetValue("SpawnObstacle", 0);

			if (spawnObstacle.Length > 0)
			{
				m_spawnObstacle = LogicDataTables.GetObstacleByName(spawnObstacle, this);
				m_spawnRadius = GetIntegerValue("SpawnRadius", 0);
				m_spawnIntervalSeconds = GetIntegerValue("SpawnIntervalSeconds", 0);
				m_spawnCount = GetIntegerValue("SpawnCount", 0);
				m_maxSpawned = GetIntegerValue("MaxSpawned", 0);
				m_maxLifetimeSpawns = GetIntegerValue("MaxLifetimeSpawns", 0);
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

		public int GetRespawnWeight()
		{
			return m_respawnWeight;
		}

		public int GetClearTime()
		{
			return m_clearTimeSecs;
		}

		public LogicResourceData GetClearResourceData()
		{
			return m_clearResourceData;
		}

		public LogicResourceData GetLootResourceData()
		{
			return m_lootResourceData;
		}

		public int GetLootCount()
		{
			return m_lootCount;
		}

		public int GetClearCost()
		{
			return m_clearCost;
		}

		public int GetLootMultiplierVersion2()
		{
			return m_lootMultiplierVersion2;
		}

		public int GetFadeTimeMs()
		{
			return m_fadeTimeMs;
		}

		public bool IsBuildable()
		{
			return m_isBuildable;
		}

		public bool IsLegacyLootCart()
		{
			return m_legacyLootCart;
		}

		public string GetExportName()
		{
			return m_exportName;
		}

		public string GetExportNameBase()
		{
			return m_exportNameBase;
		}

		public int GetWidth()
		{
			return m_width;
		}

		public int GetHeight()
		{
			return m_height;
		}

		public int GetPassableSubtilesAtEdge()
		{
			return m_passableSubtilesAtEdge;
		}

		public bool IsFadedAndPassableInCombat()
		{
			return m_isFadedAndPassableInCombat;
		}

		public bool IsPassable()
		{
			return m_passable;
		}

		public int GetTombGroup()
		{
			return m_tombGroup;
		}

		public LogicEffectData GetClearEffect()
		{
			return m_clearEffect;
		}

		public LogicEffectData GetPickUpEffect()
		{
			return m_pickUpEffect;
		}

		public LogicObstacleData GetSpawnObstacle()
		{
			return m_spawnObstacle;
		}

		public bool IsTombstone()
		{
			return m_isTombstone;
		}

		public int GetAppearancePeriodHours()
		{
			return m_appearancePeriodHours;
		}

		public int GetMinRespawnTimeHours()
		{
			return m_minRespawnTimeHours;
		}

		public int GetSpawnRadius()
		{
			return m_spawnRadius;
		}

		public int GetSpawnIntervalSeconds()
		{
			return m_spawnIntervalSeconds;
		}

		public int GetSpawnCount()
		{
			return m_spawnCount;
		}

		public int GetMaxSpawned()
		{
			return m_maxSpawned;
		}

		public int GetMaxLifetimeSpawns()
		{
			return m_maxLifetimeSpawns;
		}

		public int GetRedMul()
		{
			return m_redMul;
		}

		public int GetGreenMul()
		{
			return m_greenMul;
		}

		public int GetBlueMul()
		{
			return m_blueMul;
		}

		public bool IsLightsOn()
		{
			return m_lightsOn;
		}

		public int GetVillage2RespawnCount()
		{
			return m_village2RespawnCount;
		}

		/// <summary>The Builder Base stage where it grows back.</summary>
		public int GetRespawnStage()
		{
			return m_respawnStage;
		}

		public int GetVariationCount()
		{
			return m_variationCount;
		}

		public bool IsTallGrass()
		{
			return m_tallGrass;
		}

		public bool IsJumpable()
		{
			return m_jumpable;
		}

		public bool IsWater()
		{
			return m_isWater;
		}

		public bool IsTallGrassSpawnPoint()
		{
			return m_tallGrassSpawnPoint;
		}

		public int GetLootHighlightPercentage()
		{
			return m_lootHighlightPercentage;
		}

		public string GetHighlightExportName()
		{
			return m_highlightExportName;
		}

		/// <summary>How much of the loot the player gets each time.</summary>
		public int GetCollectLootOnSelect()
		{
			return m_collectLootOnSelect;
		}

		public bool IsBonusGembox()
		{
			return GetName() == "Bonus Gembox";
		}
	}
}