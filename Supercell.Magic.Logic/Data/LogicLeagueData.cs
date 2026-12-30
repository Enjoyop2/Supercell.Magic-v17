using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicLeagueData : LogicData
	{
		private string s_leagueBannerIcon;
		private string s_leagueBannerIconNum;
		private string s_leagueBannerIconHUD;

		private int i_goldReward;
		private int i_elixirReward;
		private int i_darkElixirReward;
		private int i_goldRewardStarBonus;
		private int i_elixirRewardStarBonus;
		private int i_darkElixirRewardStarBonus;
		private int i_commonOreRewardStarBonus;
		private int i_rareOreRewardStarBonus;
		private int i_epicOreRewardStarBonus;
		private int i_placementLimitLow;
		private int i_placementLimitHigh;
		private int i_demoteLimit;
		private int i_promoteLimit;
		private int i_allocateAmount;
		private int i_saverCount;
		private int i_villageGuardInMins;
		private int i_shieldReductionInHours;

		private int[] ai_bucketPlacementRangeLow;
		private int[] ai_bucketPlacementRangeHigh;
		private int[] ai_bucketPlacementSoftLimit;
		private int[] ai_bucketPlacementHardLimit;

		private bool b_useStarBonus;
		private bool b_ignoredByServer;
		private bool b_demoteEnabled;
		private bool b_promoteEnabled;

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

		public int GetBucketPlacementRangeLow(int index)
		{
			return ai_bucketPlacementRangeLow[index];
		}

		public int GetBucketPlacementRangeHigh(int index)
		{
			return ai_bucketPlacementRangeHigh[index];
		}

		public int GetBucketPlacementSoftLimit(int index)
		{
			return ai_bucketPlacementSoftLimit[index];
		}

		public int GetBucketPlacementHardLimit(int index)
		{
			return ai_bucketPlacementHardLimit[index];
		}

		public string GetLeagueBannerIcon()
		{
			return s_leagueBannerIcon;
		}

		public string GetLeagueBannerIconNum()
		{
			return s_leagueBannerIconNum;
		}

		public string GetLeagueBannerIconHUD()
		{
			return s_leagueBannerIconHUD;
		}

		public int GetGoldReward()
		{
			return i_goldReward;
		}

		public int GetElixirReward()
		{
			return i_elixirReward;
		}

		public int GetDarkElixirReward()
		{
			return i_darkElixirReward;
		}

		public bool IsUseStarBonus()
		{
			return b_useStarBonus;
		}

		public int GetGoldRewardStarBonus()
		{
			return i_goldRewardStarBonus;
		}

		public int GetElixirRewardStarBonus()
		{
			return i_elixirRewardStarBonus;
		}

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

		public int GetDarkElixirRewardStarBonus()
		{
			return i_darkElixirRewardStarBonus;
		}

		public int GetPlacementLimitLow()
		{
			return i_placementLimitLow;
		}

		public int GetPlacementLimitHigh()
		{
			return i_placementLimitHigh;
		}

		public int GetDemoteLimit()
		{
			return i_demoteLimit;
		}

		public int GetPromoteLimit()
		{
			return i_promoteLimit;
		}

		public bool IsIgnoredByServer()
		{
			return b_ignoredByServer;
		}

		public bool IsDemoteEnabled()
		{
			return b_demoteEnabled;
		}

		public bool IsPromoteEnabled()
		{
			return b_promoteEnabled;
		}

		public int GetAllocateAmount()
		{
			return i_allocateAmount;
		}

		public int GetSaverCount()
		{
			return i_saverCount;
		}

		public int GetVillageGuardInMins()
		{
			return i_villageGuardInMins;
		}

		public int GetShieldReductionInHours()
		{
			return i_shieldReductionInHours;
		}
	}
}