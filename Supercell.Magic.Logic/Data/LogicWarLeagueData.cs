using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public sealed class LogicWarLeagueData : LogicData
	{
		private bool b_promoteEnabled;
		private bool b_demoteEnabled;
		private int i_warWinBonusStars;
		private int i_leagueWinReward;
		private int i_leaguePosRewardEffect;
		private int i_bonusMedalReward;
		private int i_minNumMedalBonuses;
		private int i_numPromotions;
		private int i_numDemotions;
		private int i_seedA;
		private int i_seedB;
		private int i_promoteDemoteDesignBracketSize;
		private bool b_allowFirstWarSizeOnly;
		private bool b_leaderboard;
		private bool b_preventSpectating;
		private string s_tidShort;
		private string s_smallIconExportName;
		private int i_tier;
		private string s_mapTopExportName;
		private string s_mapMidExportName;
		private string s_mapBottomExportName;
		private string s_mapDecoLayerExportName;
		private string s_mapWarDecoLayerExportName;
		private string s_mapEnvDecoLayerExportName;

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

		public bool GetPromoteEnabled()
		{
			return b_promoteEnabled;
		}

		public bool GetDemoteEnabled()
		{
			return b_demoteEnabled;
		}

		public int GetWarWinBonusStars()
		{
			return i_warWinBonusStars;
		}

		public int GetLeagueWinReward()
		{
			return i_leagueWinReward;
		}

		public int GetLeaguePosRewardEffect()
		{
			return i_leaguePosRewardEffect;
		}

		public int GetBonusMedalReward()
		{
			return i_bonusMedalReward;
		}

		public int GetMinNumMedalBonuses()
		{
			return i_minNumMedalBonuses;
		}

		public int GetNumPromotions()
		{
			return i_numPromotions;
		}

		public int GetNumDemotions()
		{
			return i_numDemotions;
		}

		public int GetSeedA()
		{
			return i_seedA;
		}

		public int GetSeedB()
		{
			return i_seedB;
		}

		public int GetPromoteDemoteDesignBracketSize()
		{
			return i_promoteDemoteDesignBracketSize;
		}

		public bool GetAllowFirstWarSizeOnly()
		{
			return b_allowFirstWarSizeOnly;
		}

		public bool GetLeaderboard()
		{
			return b_leaderboard;
		}

		public bool GetPreventSpectating()
		{
			return b_preventSpectating;
		}

		public string GetTIDShort()
		{
			return s_tidShort;
		}

		public string GetSmallIconExportName()
		{
			return s_smallIconExportName;
		}

		public int GetTier()
		{
			return i_tier;
		}

		public string GetMapTopExportName()
		{
			return s_mapTopExportName;
		}

		public string GetMapMidExportName()
		{
			return s_mapMidExportName;
		}

		public string GetMapBottomExportName()
		{
			return s_mapBottomExportName;
		}

		public string GetMapDecoLayerExportName()
		{
			return s_mapDecoLayerExportName;
		}

		public string GetMapWarDecoLayerExportName()
		{
			return s_mapWarDecoLayerExportName;
		}

		public string GetMapEnvDecoLayerExportName()
		{
			return s_mapEnvDecoLayerExportName;
		}
	}
}