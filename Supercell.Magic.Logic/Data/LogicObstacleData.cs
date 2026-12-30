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

		private string s_exportName;
		private string s_exportNameBase;
		private string s_highlightExportName;

		private bool b_passable;
		private bool b_isFadedAndPassableInCombat;
		private bool b_isBuildable;
		private bool b_isTombstone;
		private bool b_legacyLootCart;
		private bool b_lightsOn;
		private bool b_tallGrass;
		private bool b_tallGrassSpawnPoint;
		private bool b_jumpable;
		private bool b_isWater;

		private int i_lootCount;
		private int i_clearCost;
		private int i_clearTimeSecs;
		private int i_fadeTimeMs;
		private int i_respawnWeight;
		private int i_lootMultiplierVersion2;
		private int i_width;
		private int i_height;
		private int i_passableSubtilesAtEdge;
		private int i_tombGroup;
		private int i_appearancePeriodHours;
		private int i_minRespawnTimeHours;
		private int i_spawnRadius;
		private int i_spawnIntervalSeconds;
		private int i_spawnCount;
		private int i_maxSpawned;
		private int i_maxLifetimeSpawns;
		private int i_redMul;
		private int i_greenMul;
		private int i_blueMul;
		private int i_village2RespawnCount;
		private int i_respawnStage;
		private int i_variationCount;
		private int i_lootHighlightPercentage;
		private int i_collectLootOnSelect;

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

		public int GetRespawnWeight()
		{
			return i_respawnWeight;
		}

		public int GetClearTime()
		{
			return i_clearTimeSecs;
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
			return i_lootCount;
		}

		public int GetClearCost()
		{
			return i_clearCost;
		}

		public int GetLootMultiplierVersion2()
		{
			return i_lootMultiplierVersion2;
		}

		public int GetFadeTimeMs()
		{
			return i_fadeTimeMs;
		}

		public bool IsBuildable()
		{
			return b_isBuildable;
		}

		public bool IsLegacyLootCart()
		{
			return b_legacyLootCart;
		}

		public string GetExportName()
		{
			return s_exportName;
		}

		public string GetExportNameBase()
		{
			return s_exportNameBase;
		}

		public int GetWidth()
		{
			return i_width;
		}

		public int GetHeight()
		{
			return i_height;
		}

		public int GetPassableSubtilesAtEdge()
		{
			return i_passableSubtilesAtEdge;
		}

		public bool IsFadedAndPassableInCombat()
		{
			return b_isFadedAndPassableInCombat;
		}

		public bool IsPassable()
		{
			return b_passable;
		}

		public int GetTombGroup()
		{
			return i_tombGroup;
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
			return b_isTombstone;
		}

		public int GetAppearancePeriodHours()
		{
			return i_appearancePeriodHours;
		}

		public int GetMinRespawnTimeHours()
		{
			return i_minRespawnTimeHours;
		}

		public int GetSpawnRadius()
		{
			return i_spawnRadius;
		}

		public int GetSpawnIntervalSeconds()
		{
			return i_spawnIntervalSeconds;
		}

		public int GetSpawnCount()
		{
			return i_spawnCount;
		}

		public int GetMaxSpawned()
		{
			return i_maxSpawned;
		}

		public int GetMaxLifetimeSpawns()
		{
			return i_maxLifetimeSpawns;
		}

		public int GetRedMul()
		{
			return i_redMul;
		}

		public int GetGreenMul()
		{
			return i_greenMul;
		}

		public int GetBlueMul()
		{
			return i_blueMul;
		}

		public bool IsLightsOn()
		{
			return b_lightsOn;
		}

		public int GetVillage2RespawnCount()
		{
			return i_village2RespawnCount;
		}

		/// <summary>The Builder Base stage where it grows back.</summary>
		public int GetRespawnStage()
		{
			return i_respawnStage;
		}

		public int GetVariationCount()
		{
			return i_variationCount;
		}

		public bool IsTallGrass()
		{
			return b_tallGrass;
		}

		public bool IsJumpable()
		{
			return b_jumpable;
		}

		public bool IsWater()
		{
			return b_isWater;
		}

		public bool IsTallGrassSpawnPoint()
		{
			return b_tallGrassSpawnPoint;
		}

		public int GetLootHighlightPercentage()
		{
			return i_lootHighlightPercentage;
		}

		public string GetHighlightExportName()
		{
			return s_highlightExportName;
		}

		/// <summary>How much of the loot the player gets each time.</summary>
		public int GetCollectLootOnSelect()
		{
			return i_collectLootOnSelect;
		}

		public bool IsBonusGembox()
		{
			return GetName() == "Bonus Gembox";
		}
	}
}