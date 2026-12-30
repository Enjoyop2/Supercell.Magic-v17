using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicVillagerApprenticeData: a helper of the village who boosts one upgrade, or trades resources.</summary>
	public class LogicVillagerApprenticeData : LogicData
	{
		public const int TYPE_BUILDER = 1;
		public const int TYPE_RESEARCHER = 2;
		public const int TYPE_ALCHEMIST = 3;

		private int i_type;
		private LogicResourceData m_costResource;

		private int[] ai_requiredTownHallLevel;
		private int[] ai_cost;
		private int[] ai_boostMultiplier;
		private int[] ai_boostTimeSeconds;
		private int[] ai_maxSourceResourceMultiplier;
		private int[] ai_resourceConvertionMultiplier;

		private LogicArrayList<LogicResourceData> m_sourceResources;
		private LogicArrayList<LogicResourceData> m_targetResources;
		private LogicArrayList<int> m_maxSourceResource;
		private LogicArrayList<int> m_maxTargetResource;

		public LogicVillagerApprenticeData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicVillagerApprenticeData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int levelCount = m_row.GetBiggestArraySize();

			m_costResource = LogicDataTables.GetResourceByName(GetValue("CostResource", 0), this);
			ai_requiredTownHallLevel = new int[levelCount];
			ai_cost = new int[levelCount];
			ai_boostMultiplier = new int[levelCount];
			ai_boostTimeSeconds = new int[levelCount];
			ai_maxSourceResourceMultiplier = new int[levelCount];
			ai_resourceConvertionMultiplier = new int[levelCount];

			for (int i = 0; i < levelCount; i++)
			{
				ai_requiredTownHallLevel[i] = GetClampedIntegerValue("RequiredTownHallLevel", i) - 1;
				ai_cost[i] = GetClampedIntegerValue("Cost", i);
				ai_maxSourceResourceMultiplier[i] = GetClampedIntegerValue("MaxSourceResourceMultiplier", i);
				ai_resourceConvertionMultiplier[i] = GetClampedIntegerValue("ResourceConvertionMultiplier", i);
				ai_boostMultiplier[i] = GetClampedIntegerValue("BoostMultiplier", i);
				ai_boostTimeSeconds[i] = GetClampedIntegerValue("BoostTimeSeconds", i);
			}

			m_sourceResources = GetResources("SourceResource");
			m_targetResources = GetResources("TargetResource");
			m_maxSourceResource = GetNumbers("MaxSourceResource");
			m_maxTargetResource = GetNumbers("MaxTargetResource");

			switch (GetValue("Type", 0))
			{
				case "BUILDER":
					i_type = LogicVillagerApprenticeData.TYPE_BUILDER;
					break;
				case "RESEARCHER":
					i_type = LogicVillagerApprenticeData.TYPE_RESEARCHER;
					break;
				case "ALCHEMIST":
					i_type = LogicVillagerApprenticeData.TYPE_ALCHEMIST;
					break;
			}
		}

		private LogicArrayList<LogicResourceData> GetResources(string column)
		{
			LogicArrayList<LogicResourceData> resources = new LogicArrayList<LogicResourceData>();

			foreach (string resourceName in GetValue(column, 0).Split(';', StringSplitOptions.RemoveEmptyEntries))
			{
				resources.Add(LogicDataTables.GetResourceByName(resourceName, this));
			}

			return resources;
		}

		private LogicArrayList<int> GetNumbers(string column)
		{
			LogicArrayList<int> numbers = new LogicArrayList<int>();

			foreach (string number in GetValue(column, 0).Split(';', StringSplitOptions.RemoveEmptyEntries))
			{
				numbers.Add(int.Parse(number));
			}

			return numbers;
		}

		public int GetApprenticeType()
		{
			return i_type;
		}

		public int GetLevelCount()
		{
			return ai_boostMultiplier.Length;
		}

		public LogicResourceData GetCostResource()
		{
			return m_costResource;
		}

		public int GetRequiredTownHallLevel(int level)
		{
			return ai_requiredTownHallLevel[level];
		}

		public int GetCost(int level)
		{
			return ai_cost[level];
		}

		public int GetBoostMultiplier(int level)
		{
			return ai_boostMultiplier[level];
		}

		public int GetBoostTimeSeconds(int level)
		{
			return ai_boostTimeSeconds[level];
		}

		public int GetMaxSourceResourceMultiplier(int level)
		{
			return ai_maxSourceResourceMultiplier[level];
		}

		public int GetResourceConvertionMultiplier(int level)
		{
			return ai_resourceConvertionMultiplier[level];
		}

		/// <summary>How much of a resource the first level can take in one trade, 0 for a resource that it does not take.</summary>
		public int GetMaxSourceResourceBase(LogicResourceData data)
		{
			int index = m_sourceResources.IndexOf(data);
			return index != -1 ? m_maxSourceResource[index] : 0;
		}

		/// <summary>How much of a resource the first level can make in one trade, 0 for a resource that it does not make.</summary>
		public int GetMaxTargetResourceBase(LogicResourceData data)
		{
			int index = m_targetResources.IndexOf(data);
			return index != -1 ? m_maxTargetResource[index] : 0;
		}

		public LogicArrayList<LogicResourceData> GetSourceResources()
		{
			return m_sourceResources;
		}
	}
}