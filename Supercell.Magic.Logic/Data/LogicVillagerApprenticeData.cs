namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicVillagerApprenticeData: a helper of the village who boosts one upgrade, or trades resources.</summary>
    public class LogicVillagerApprenticeData : LogicData
    {
        public const int TYPE_BUILDER = 1;
        public const int TYPE_RESEARCHER = 2;
        public const int TYPE_ALCHEMIST = 3;

        private int m_type;
        private LogicResourceData m_costResource;

        private int[] m_requiredTownHallLevel;
        private int[] m_cost;
        private int[] m_boostMultiplier;
        private int[] m_boostTimeSeconds;
        private int[] m_maxSourceResourceMultiplier;
        private int[] m_resourceConvertionMultiplier;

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

            int levelCount = this.m_row.GetBiggestArraySize();

            this.m_costResource = LogicDataTables.GetResourceByName(this.GetValue("CostResource", 0), this);
            this.m_requiredTownHallLevel = new int[levelCount];
            this.m_cost = new int[levelCount];
            this.m_boostMultiplier = new int[levelCount];
            this.m_boostTimeSeconds = new int[levelCount];
            this.m_maxSourceResourceMultiplier = new int[levelCount];
            this.m_resourceConvertionMultiplier = new int[levelCount];

            for (int i = 0; i < levelCount; i++)
            {
                this.m_requiredTownHallLevel[i] = this.GetClampedIntegerValue("RequiredTownHallLevel", i) - 1;
                this.m_cost[i] = this.GetClampedIntegerValue("Cost", i);
                this.m_maxSourceResourceMultiplier[i] = this.GetClampedIntegerValue("MaxSourceResourceMultiplier", i);
                this.m_resourceConvertionMultiplier[i] = this.GetClampedIntegerValue("ResourceConvertionMultiplier", i);
                this.m_boostMultiplier[i] = this.GetClampedIntegerValue("BoostMultiplier", i);
                this.m_boostTimeSeconds[i] = this.GetClampedIntegerValue("BoostTimeSeconds", i);
            }

            this.m_sourceResources = this.GetResources("SourceResource");
            this.m_targetResources = this.GetResources("TargetResource");
            this.m_maxSourceResource = this.GetNumbers("MaxSourceResource");
            this.m_maxTargetResource = this.GetNumbers("MaxTargetResource");

            switch (this.GetValue("Type", 0))
            {
                case "BUILDER":
                    this.m_type = LogicVillagerApprenticeData.TYPE_BUILDER;
                    break;
                case "RESEARCHER":
                    this.m_type = LogicVillagerApprenticeData.TYPE_RESEARCHER;
                    break;
                case "ALCHEMIST":
                    this.m_type = LogicVillagerApprenticeData.TYPE_ALCHEMIST;
                    break;
            }
        }

        private LogicArrayList<LogicResourceData> GetResources(string column)
        {
            LogicArrayList<LogicResourceData> resources = new LogicArrayList<LogicResourceData>();

            foreach (string resourceName in this.GetValue(column, 0).Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                resources.Add(LogicDataTables.GetResourceByName(resourceName, this));
            }

            return resources;
        }

        private LogicArrayList<int> GetNumbers(string column)
        {
            LogicArrayList<int> numbers = new LogicArrayList<int>();

            foreach (string number in this.GetValue(column, 0).Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                numbers.Add(int.Parse(number));
            }

            return numbers;
        }

        public int GetApprenticeType()
        {
            return this.m_type;
        }

        public int GetLevelCount()
        {
            return this.m_boostMultiplier.Length;
        }

        public LogicResourceData GetCostResource()
        {
            return this.m_costResource;
        }

        public int GetRequiredTownHallLevel(int level)
        {
            return this.m_requiredTownHallLevel[level];
        }

        public int GetCost(int level)
        {
            return this.m_cost[level];
        }

        public int GetBoostMultiplier(int level)
        {
            return this.m_boostMultiplier[level];
        }

        public int GetBoostTimeSeconds(int level)
        {
            return this.m_boostTimeSeconds[level];
        }

        public int GetMaxSourceResourceMultiplier(int level)
        {
            return this.m_maxSourceResourceMultiplier[level];
        }

        public int GetResourceConvertionMultiplier(int level)
        {
            return this.m_resourceConvertionMultiplier[level];
        }

        /// <summary>How much of a resource the first level can take in one trade, 0 for a resource that it does not take.</summary>
        public int GetMaxSourceResourceBase(LogicResourceData data)
        {
            int index = this.m_sourceResources.IndexOf(data);
            return index != -1 ? this.m_maxSourceResource[index] : 0;
        }

        /// <summary>How much of a resource the first level can make in one trade, 0 for a resource that it does not make.</summary>
        public int GetMaxTargetResourceBase(LogicResourceData data)
        {
            int index = this.m_targetResources.IndexOf(data);
            return index != -1 ? this.m_maxTargetResource[index] : 0;
        }

        public LogicArrayList<LogicResourceData> GetSourceResources()
        {
            return this.m_sourceResources;
        }
    }
}
