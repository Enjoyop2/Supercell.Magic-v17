namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;

    public class LogicForgeData : LogicData
    {
        private bool m_freeCraft;

        private int m_villageType;

        private int[] m_cost;
        private int[] m_requiredTownHallLevel;
        private int[] m_craftAmount;
        private int[] m_craftTimeSeconds;

        private LogicResourceData m_craftResource;
        private LogicResourceData m_costResource;

        public LogicForgeData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicForgeData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            int tierCount = this.m_row.GetBiggestArraySize();

            this.m_craftResource = LogicDataTables.GetResourceByName(this.GetValue("CraftResource", 0), this);
            this.m_costResource = LogicDataTables.GetResourceByName(this.GetValue("CostResource", 0), this);
            this.m_villageType = this.m_costResource != null ? this.m_costResource.GetVillageType() : 0;
            this.m_cost = new int[tierCount];
            this.m_requiredTownHallLevel = new int[tierCount];
            this.m_craftAmount = new int[tierCount];
            this.m_craftTimeSeconds = new int[tierCount];

            for (int i = 0; i < tierCount; i++)
            {
                this.m_cost[i] = this.GetClampedIntegerValue("Cost", i);
                this.m_requiredTownHallLevel[i] = this.GetClampedIntegerValue("TownHallLevel", i) - 1;
                this.m_craftAmount[i] = this.GetClampedIntegerValue("CraftAmount", i);
                this.m_craftTimeSeconds[i] = 3600 * this.GetClampedIntegerValue("CraftTimeHours", i);
            }

            this.m_freeCraft = this.m_cost[0] == 0;
        }

        public bool IsFreeCraft()
        {
            return this.m_freeCraft;
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }

        public LogicResourceData GetCraftResource()
        {
            return this.m_craftResource;
        }

        public LogicResourceData GetCostResource()
        {
            return this.m_costResource;
        }

        public int GetCost(int tier, LogicLevel level)
        {
            return LogicGamePlayUtil.CalcForgeCostWithDiscounts(this.m_cost[tier], level, tier);
        }

        public int GetTierCount()
        {
            return this.m_requiredTownHallLevel.Length;
        }

        public int GetTownHallLevel(int tier)
        {
            return this.m_requiredTownHallLevel[tier];
        }

        public int GetTier(LogicLevel level)
        {
            int townHallLevel = level.GetTownHallLevel(this.m_villageType);

            for (int i = this.m_requiredTownHallLevel.Length - 1; i >= 0; i--)
            {
                if (this.m_requiredTownHallLevel[i] <= townHallLevel)
                {
                    return i;
                }
            }

            return -1;
        }

        public int GetCraftedResourceCount(int tier)
        {
            return this.m_craftAmount[tier];
        }

        public int GetCraftingTime(int tier, LogicLevel level)
        {
            int time = this.m_craftTimeSeconds[tier];

            return this.m_freeCraft ? time : LogicGamePlayUtil.CalcForgeTimeWithDiscounts(time, level, tier);
        }
    }
}
