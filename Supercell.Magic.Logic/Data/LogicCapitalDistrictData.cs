using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>A district of the Clan Capital.</summary>
	public class LogicCapitalDistrictData : LogicData
	{
		private const int DISTRICT_SIZE_IN_TILES = 50;

		private bool b_assignHouseOwners;

		private int
			i_unlockLevel,
			i_layer,
			i_wallCostMultiplier;

		private string s_json;

		private LogicVillageBackgroundData m_villageBackground;
		private LogicVillageBackgroundData m_raidVillageBackground;

		private LogicArrayList<int> m_requiredCapitalHallLevels;
		private LogicCompoundArea m_deployArea;
		private LogicArrayList<LogicVector2> m_roadConnections;

		public LogicCapitalDistrictData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCapitalDistrictData.
		}

		/// <summary>v17.360.13 LogicCapitalDistrictData::createReferences (0x1009E655C) and createReferencesCustom (0x1009E6030).</summary>
		public override void CreateReferences()
		{
			base.CreateReferences();

			i_unlockLevel = LogicMath.Max(GetIntegerValue("UnlockLevel", 0), 1) - 1;
			i_layer = GetIntegerValue("Layer", 0);
			s_json = GetValue("Json", 0);
			i_wallCostMultiplier = GetIntegerValue("WallCostMultiplier", 0);
			m_villageBackground = LogicDataTables.GetVillageBackgroundByName(GetValue("VillageBackground", 0), this);
			m_raidVillageBackground = LogicDataTables.GetVillageBackgroundByName(GetValue("RaidVillageBackground", 0), this);
			b_assignHouseOwners = GetBooleanValue("AssignHouseOwners", 0);

			int levelCount = GetArraySize("RequiredCapitalHallLevels");
			m_requiredCapitalHallLevels = new LogicArrayList<int>(levelCount);

			for (int i = 0; i < levelCount; i++)
			{
				m_requiredCapitalHallLevels.Add(LogicMath.Max(GetIntegerValue("RequiredCapitalHallLevels", i), 1) - 1);
			}

			int areaCount = GetArraySize("DeployAreaX");
			m_deployArea = areaCount >= 1 ? new LogicCompoundArea() : null;

			for (int i = 0; i < areaCount; i++)
			{
				m_deployArea.AddArea(GetIntegerValue("DeployAreaX", i), GetIntegerValue("DeployAreaY", i),
										  GetIntegerValue("DeployAreaWidth", i), GetIntegerValue("DeployAreaHeight", i));
			}

			int roadCount = GetArraySize("RoadConnectionX");
			m_roadConnections = new LogicArrayList<LogicVector2>(roadCount);

			for (int i = 0; i < roadCount; i++)
			{
				int x = GetIntegerValue("RoadConnectionX", i);
				int y = GetIntegerValue("RoadConnectionY", i);

				if ((uint)x < LogicCapitalDistrictData.DISTRICT_SIZE_IN_TILES && (uint)y < LogicCapitalDistrictData.DISTRICT_SIZE_IN_TILES)
				{
					m_roadConnections.Add(new LogicVector2(x, y));
				}
			}
		}

		/// <summary>v17.360.13 LogicCapitalDistrictData::getDistrictByName.</summary>
		public static LogicCapitalDistrictData GetDistrictByName(string name, LogicData data) =>
			(LogicCapitalDistrictData)LogicDataTables.GetDataByName(name, (int)LogicDataType.CAPITAL_DISTRICT, data);

		/// <summary>v17.360.13 LogicCapitalDistrictData::getRequiredCapitalHallLevel (0x1009E6018).</summary>
		public int GetRequiredCapitalHallLevel(int districtHallLevel) =>
			m_requiredCapitalHallLevels[districtHallLevel];

		public int GetUnlockLevel() =>
			i_unlockLevel;

		public int GetLayer() =>
			i_layer;

		public string GetJson() =>
			s_json;

		public int GetWallCostMultiplier() =>
			i_wallCostMultiplier;

		public bool IsAssignHouseOwners() =>
			b_assignHouseOwners;

		public LogicVillageBackgroundData GetVillageBackground() =>
			m_villageBackground;

		public LogicVillageBackgroundData GetRaidVillageBackground() =>
			m_raidVillageBackground;

		public LogicCompoundArea GetDeployArea() =>
			m_deployArea;

		public LogicArrayList<LogicVector2> GetRoadConnections() =>
			m_roadConnections;
	}
}