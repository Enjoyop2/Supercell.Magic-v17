using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public sealed class LogicWarLeagueData : LogicData
	{
		private bool
			b_promoteEnabled,
			b_demoteEnabled,
			b_allowFirstWarSizeOnly,
			b_leaderboard,
			b_preventSpectating;

		private int
			i_warWinBonusStars,
			i_leagueWinReward,
			i_leaguePosRewardEffect,
			i_bonusMedalReward,
			i_minNumMedalBonuses,
			i_numPromotions,
			i_numDemotions,
			i_seedA,
			i_seedB,
			i_promoteDemoteDesignBracketSize,
			i_tier;

		private string
			s_tidShort,
			s_smallIconExportName,
			s_mapTopExportName,
			s_mapMidExportName,
			s_mapBottomExportName,
			s_mapDecoLayerExportName,
			s_mapWarDecoLayerExportName,
			s_mapEnvDecoLayerExportName;

		public LogicWarLeagueData(CSVRow row, LogicDataTable table) : base(row, table)
		{
		}

		/// <summary>LogicWarLeagueData::createReferences (0x100AA3290).</summary>
		public override void CreateReferences()
		{
			base.CreateReferences();

			b_promoteEnabled = GetBooleanValue("PromoteEnabled", 0);
			b_demoteEnabled = GetBooleanValue("DemoteEnabled", 0);
			i_warWinBonusStars = GetIntegerValue("WarWinBonusStars", 0);
			i_leagueWinReward = GetIntegerValue("LeagueWinReward", 0);
			i_leaguePosRewardEffect = GetIntegerValue("LeaguePosRewardEffect", 0);
			i_bonusMedalReward = GetIntegerValue("BonusMedalReward", 0);
			i_minNumMedalBonuses = GetIntegerValue("MinNumMedalBonuses", 0);
			i_numPromotions = GetIntegerValue("NumPromotions", 0);
			i_numDemotions = GetIntegerValue("NumDemotions", 0);
			i_seedA = GetIntegerValue("SeedA", 0);
			i_seedB = GetIntegerValue("SeedB", 0);
			i_promoteDemoteDesignBracketSize = GetIntegerValue("PromoteDemoteDesignBracketSize", 0);
			b_allowFirstWarSizeOnly = GetBooleanValue("AllowFirstWarSizeOnly", 0);
			b_leaderboard = GetBooleanValue("Leaderboard", 0);
			b_preventSpectating = GetBooleanValue("PreventSpectating", 0);
			s_tidShort = GetValue("TIDShort", 0);
			s_smallIconExportName = GetValue("SmallIconExportName", 0);
			i_tier = GetIntegerValue("Tier", 0);
			s_mapTopExportName = GetValue("MapTopExportName", 0);
			s_mapMidExportName = GetValue("MapMidExportName", 0);
			s_mapBottomExportName = GetValue("MapBottomExportName", 0);
			s_mapDecoLayerExportName = GetValue("MapDecoLayerExportName", 0);
			s_mapWarDecoLayerExportName = GetValue("MapWarDecoLayerExportName", 0);
			s_mapEnvDecoLayerExportName = GetValue("MapEnvDecoLayerExportName", 0);
		}

		public bool GetPromoteEnabled() =>
			b_promoteEnabled;

		public bool GetDemoteEnabled() =>
			b_demoteEnabled;

		public int GetWarWinBonusStars() =>
			i_warWinBonusStars;

		public int GetLeagueWinReward() =>
			i_leagueWinReward;

		public int GetLeaguePosRewardEffect() =>
			i_leaguePosRewardEffect;

		public int GetBonusMedalReward() =>
			i_bonusMedalReward;

		public int GetMinNumMedalBonuses() =>
			i_minNumMedalBonuses;

		public int GetNumPromotions() =>
			i_numPromotions;

		public int GetNumDemotions() =>
			i_numDemotions;

		public int GetSeedA() =>
			i_seedA;

		public int GetSeedB() =>
			i_seedB;

		public int GetPromoteDemoteDesignBracketSize() =>
			i_promoteDemoteDesignBracketSize;

		public bool GetAllowFirstWarSizeOnly() =>
			b_allowFirstWarSizeOnly;

		public bool GetLeaderboard() =>
			b_leaderboard;

		public bool GetPreventSpectating() =>
			b_preventSpectating;

		public string GetTIDShort() =>
			s_tidShort;

		public string GetSmallIconExportName() =>
			s_smallIconExportName;

		public int GetTier() =>
			i_tier;

		public string GetMapTopExportName() =>
			s_mapTopExportName;

		public string GetMapMidExportName() =>
			s_mapMidExportName;

		public string GetMapBottomExportName() =>
			s_mapBottomExportName;

		public string GetMapDecoLayerExportName() =>
			s_mapDecoLayerExportName;

		public string GetMapWarDecoLayerExportName() =>
			s_mapWarDecoLayerExportName;

		public string GetMapEnvDecoLayerExportName() =>
			s_mapEnvDecoLayerExportName;
	}
}