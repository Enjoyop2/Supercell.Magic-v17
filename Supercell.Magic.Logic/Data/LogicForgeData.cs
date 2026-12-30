using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicForgeData: something that the forge makes. Its tiers follow the Town Hall.</summary>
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

			int tierCount = m_row.GetBiggestArraySize();

			m_craftResource = LogicDataTables.GetResourceByName(GetValue("CraftResource", 0), this);
			m_costResource = LogicDataTables.GetResourceByName(GetValue("CostResource", 0), this);
			m_villageType = m_costResource != null ? m_costResource.GetVillageType() : 0;
			m_cost = new int[tierCount];
			m_requiredTownHallLevel = new int[tierCount];
			m_craftAmount = new int[tierCount];
			m_craftTimeSeconds = new int[tierCount];

			for (int i = 0; i < tierCount; i++)
			{
				m_cost[i] = GetClampedIntegerValue("Cost", i);
				m_requiredTownHallLevel[i] = GetClampedIntegerValue("TownHallLevel", i) - 1;
				m_craftAmount[i] = GetClampedIntegerValue("CraftAmount", i);
				m_craftTimeSeconds[i] = 3600 * GetClampedIntegerValue("CraftTimeHours", i);
			}

			m_freeCraft = m_cost[0] == 0;
		}

		public bool IsFreeCraft()
		{
			return m_freeCraft;
		}

		/// <summary>The village of the Town Hall that decides about the tier.</summary>
		public int GetVillageType()
		{
			return m_villageType;
		}

		public LogicResourceData GetCraftResource()
		{
			return m_craftResource;
		}

		public LogicResourceData GetCostResource()
		{
			return m_costResource;
		}

		public int GetCost(int tier, LogicLevel level)
		{
			return LogicGamePlayUtil.CalcForgeCostWithDiscounts(m_cost[tier], level, tier);
		}

		public int GetTierCount()
		{
			return m_requiredTownHallLevel.Length;
		}

		public int GetTownHallLevel(int tier)
		{
			return m_requiredTownHallLevel[tier];
		}

		/// <summary>The best tier that the home can make, or -1.</summary>
		public int GetTier(LogicLevel level)
		{
			int townHallLevel = level.GetTownHallLevel(m_villageType);

			for (int i = m_requiredTownHallLevel.Length - 1; i >= 0; i--)
			{
				if (m_requiredTownHallLevel[i] <= townHallLevel)
				{
					return i;
				}
			}

			return -1;
		}

		public int GetCraftedResourceCount(int tier)
		{
			return m_craftAmount[tier];
		}

		/// <summary>The time of a new job with the discounts of the home. Without a level it is the time from the data.</summary>
		public int GetCraftingTime(int tier, LogicLevel level)
		{
			int time = m_craftTimeSeconds[tier];
			LogicAvatar homeOwnerAvatar = level?.GetHomeOwnerAvatar();

			if (m_freeCraft || homeOwnerAvatar == null)
			{
				return time;
			}

			int discount = level.GetCalendar().GetBuilderUpgradeTimeDiscount() + (level.GetCalendar().GetForgeDiscountConf(tier)?.GetDiscountPercentageTime() ?? 0);
			int perks = homeOwnerAvatar.GetVariableByName("PassPerkBuildingBoost") + homeOwnerAvatar.GetVariableByName("ProgressTrackEventBuildingBoost");
			int percent = LogicMath.Min((10000 - (100 - perks) * (100 - discount)) / 100, 100);

			if (percent < 1)
			{
				return time;
			}

			time -= percent * time / 100;

			if (time > 86400)
			{
				return time / 3600 * 3600;
			}

			return time > 1200 ? time / 600 * 600 : time;
		}
	}
}