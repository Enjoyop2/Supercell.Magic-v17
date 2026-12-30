using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicLeagueData : LogicData
	{
		private bool
			b_useStarBonus,
			b_ignoredByServer,
			b_demoteEnabled,
			b_promoteEnabled;

		private int
			i_goldReward,
			i_elixirReward,
			i_darkElixirReward,
			i_goldRewardStarBonus,
			i_elixirRewardStarBonus,
			i_darkElixirRewardStarBonus,
			i_commonOreRewardStarBonus,
			i_rareOreRewardStarBonus,
			i_epicOreRewardStarBonus,
			i_placementLimitLow,
			i_placementLimitHigh,
			i_demoteLimit,
			i_promoteLimit,
			i_allocateAmount,
			i_saverCount,
			i_villageGuardInMins,
			i_shieldReductionInHours;

		private string
			s_leagueBannerIcon,
			s_leagueBannerIconNum,
			s_leagueBannerIconHUD;

		private int[]
			ai_bucketPlacementRangeLow,
			ai_bucketPlacementRangeHigh,
			ai_bucketPlacementSoftLimit,
			ai_bucketPlacementHardLimit;

		public LogicLeagueData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicLeagueData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			s_leagueBannerIcon = GetValue("LeagueBannerIcon", 0);
			s_leagueBannerIconNum = GetValue("LeagueBannerIconNum", 0);
			s_leagueBannerIconHUD = GetValue("LeagueBannerIconHUD", 0);
			i_goldReward = GetIntegerValue("GoldReward", 0);
			i_elixirReward = GetIntegerValue("ElixirReward", 0);
			i_darkElixirReward = GetIntegerValue("DarkElixirReward", 0);
			b_useStarBonus = GetBooleanValue("UseStarBonus", 0);
			i_goldRewardStarBonus = GetIntegerValue("GoldRewardStarBonus", 0);
			i_elixirRewardStarBonus = GetIntegerValue("ElixirRewardStarBonus", 0);
			i_darkElixirRewardStarBonus = GetIntegerValue("DarkElixirRewardStarBonus", 0);
			i_commonOreRewardStarBonus = GetIntegerValue("CommonOreRewardStarBonus", 0);
			i_rareOreRewardStarBonus = GetIntegerValue("RareOreRewardStarBonus", 0);
			i_epicOreRewardStarBonus = GetIntegerValue("EpicOreRewardStarBonus", 0);
			i_placementLimitLow = GetIntegerValue("PlacementLimitLow", 0);
			i_placementLimitHigh = GetIntegerValue("PlacementLimitHigh", 0);
			i_demoteLimit = GetIntegerValue("DemoteLimit", 0);
			i_promoteLimit = GetIntegerValue("PromoteLimit", 0);
			b_ignoredByServer = GetBooleanValue("IgnoredByServer", 0);
			b_demoteEnabled = GetBooleanValue("DemoteEnabled", 0);
			b_promoteEnabled = GetBooleanValue("PromoteEnabled", 0);
			i_allocateAmount = GetIntegerValue("AllocateAmount", 0);
			i_saverCount = GetIntegerValue("SaverCount", 0);
			i_villageGuardInMins = GetIntegerValue("VillageGuardInMins", 0);
			i_shieldReductionInHours = GetIntegerValue("ShieldReductionInHours", 0);

			int size = m_row.GetBiggestArraySize();

			ai_bucketPlacementRangeLow = new int[size];
			ai_bucketPlacementRangeHigh = new int[size];
			ai_bucketPlacementSoftLimit = new int[size];
			ai_bucketPlacementHardLimit = new int[size];

			for (int i = 0; i < size; i++)
			{
				ai_bucketPlacementRangeLow[i] = GetIntegerValue("BucketPlacementRangeLow", i);
				ai_bucketPlacementRangeHigh[i] = GetIntegerValue("BucketPlacementRangeHigh", i);
				ai_bucketPlacementSoftLimit[i] = GetIntegerValue("BucketPlacementSoftLimit", i);
				ai_bucketPlacementHardLimit[i] = GetIntegerValue("BucketPlacementHardLimit", i);
			}
		}

		public int GetBucketPlacementRangeLow(int index) =>
			ai_bucketPlacementRangeLow[index];

		public int GetBucketPlacementRangeHigh(int index) =>
			ai_bucketPlacementRangeHigh[index];

		public int GetBucketPlacementSoftLimit(int index) =>
			ai_bucketPlacementSoftLimit[index];

		public int GetBucketPlacementHardLimit(int index) =>
			ai_bucketPlacementHardLimit[index];

		public string GetLeagueBannerIcon() =>
			s_leagueBannerIcon;

		public string GetLeagueBannerIconNum() =>
			s_leagueBannerIconNum;

		public string GetLeagueBannerIconHUD() =>
			s_leagueBannerIconHUD;

		public int GetGoldReward() =>
			i_goldReward;

		public int GetElixirReward() =>
			i_elixirReward;

		public int GetDarkElixirReward() =>
			i_darkElixirReward;

		public bool IsUseStarBonus() =>
			b_useStarBonus;

		public int GetGoldRewardStarBonus() =>
			i_goldRewardStarBonus;

		public int GetElixirRewardStarBonus() =>
			i_elixirRewardStarBonus;

		public void GetStarBonusRewardResources(LogicArrayList<LogicDataSlot> resources, int multiplier)
		{
			LogicResourceData[] resourceDatas =
			{
				LogicDataTables.GetWarGoldData(), LogicDataTables.GetWarElixirData(), LogicDataTables.GetWarDarkElixirData(),
				LogicDataTables.GetCommonOreData(), LogicDataTables.GetRareOreData(), LogicDataTables.GetEpicOreData()
			};
			int[] counts =
			{
				i_goldRewardStarBonus, i_elixirRewardStarBonus, i_darkElixirRewardStarBonus,
				i_commonOreRewardStarBonus, i_rareOreRewardStarBonus, i_epicOreRewardStarBonus
			};

			resources.Clear();

			for (int i = 0; i < counts.Length; i++)
			{
				if (counts[i] >= 1)
				{
					resources.Add(new LogicDataSlot(resourceDatas[i], counts[i] * multiplier));
				}
			}
		}

		public int GetDarkElixirRewardStarBonus() =>
			i_darkElixirRewardStarBonus;

		public int GetPlacementLimitLow() =>
			i_placementLimitLow;

		public int GetPlacementLimitHigh() =>
			i_placementLimitHigh;

		public int GetDemoteLimit() =>
			i_demoteLimit;

		public int GetPromoteLimit() =>
			i_promoteLimit;

		public bool IsIgnoredByServer() =>
			b_ignoredByServer;

		public bool IsDemoteEnabled() =>
			b_demoteEnabled;

		public bool IsPromoteEnabled() =>
			b_promoteEnabled;

		public int GetAllocateAmount() =>
			i_allocateAmount;

		public int GetSaverCount() =>
			i_saverCount;

		public int GetVillageGuardInMins() =>
			i_villageGuardInMins;

		public int GetShieldReductionInHours() =>
			i_shieldReductionInHours;
	}
}