using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public sealed class LogicWarLeagueData : LogicData
	{
		private bool m_promoteEnabled;
		private bool m_demoteEnabled;
		private int m_warWinBonusStars;
		private int m_leagueWinReward;
		private int m_leaguePosRewardEffect;
		private int m_bonusMedalReward;
		private int m_minNumMedalBonuses;
		private int m_numPromotions;
		private int m_numDemotions;
		private int m_seedA;
		private int m_seedB;
		private int m_promoteDemoteDesignBracketSize;
		private bool m_allowFirstWarSizeOnly;
		private bool m_leaderboard;
		private bool m_preventSpectating;
		private string m_tidShort;
		private string m_smallIconExportName;
		private int m_tier;
		private string m_mapTopExportName;
		private string m_mapMidExportName;
		private string m_mapBottomExportName;
		private string m_mapDecoLayerExportName;
		private string m_mapWarDecoLayerExportName;
		private string m_mapEnvDecoLayerExportName;

		public LogicWarLeagueData(CSVRow row, LogicDataTable table) : base(row, table)
		{
		}

		/// <summary>LogicWarLeagueData::createReferences (0x100AA3290).</summary>
		public override void CreateReferences()
		{
			base.CreateReferences();

			m_promoteEnabled = GetBooleanValue("PromoteEnabled", 0);
			m_demoteEnabled = GetBooleanValue("DemoteEnabled", 0);
			m_warWinBonusStars = GetIntegerValue("WarWinBonusStars", 0);
			m_leagueWinReward = GetIntegerValue("LeagueWinReward", 0);
			m_leaguePosRewardEffect = GetIntegerValue("LeaguePosRewardEffect", 0);
			m_bonusMedalReward = GetIntegerValue("BonusMedalReward", 0);
			m_minNumMedalBonuses = GetIntegerValue("MinNumMedalBonuses", 0);
			m_numPromotions = GetIntegerValue("NumPromotions", 0);
			m_numDemotions = GetIntegerValue("NumDemotions", 0);
			m_seedA = GetIntegerValue("SeedA", 0);
			m_seedB = GetIntegerValue("SeedB", 0);
			m_promoteDemoteDesignBracketSize = GetIntegerValue("PromoteDemoteDesignBracketSize", 0);
			m_allowFirstWarSizeOnly = GetBooleanValue("AllowFirstWarSizeOnly", 0);
			m_leaderboard = GetBooleanValue("Leaderboard", 0);
			m_preventSpectating = GetBooleanValue("PreventSpectating", 0);
			m_tidShort = GetValue("TIDShort", 0);
			m_smallIconExportName = GetValue("SmallIconExportName", 0);
			m_tier = GetIntegerValue("Tier", 0);
			m_mapTopExportName = GetValue("MapTopExportName", 0);
			m_mapMidExportName = GetValue("MapMidExportName", 0);
			m_mapBottomExportName = GetValue("MapBottomExportName", 0);
			m_mapDecoLayerExportName = GetValue("MapDecoLayerExportName", 0);
			m_mapWarDecoLayerExportName = GetValue("MapWarDecoLayerExportName", 0);
			m_mapEnvDecoLayerExportName = GetValue("MapEnvDecoLayerExportName", 0);
		}

		public bool GetPromoteEnabled()
		{
			return m_promoteEnabled;
		}

		public bool GetDemoteEnabled()
		{
			return m_demoteEnabled;
		}

		public int GetWarWinBonusStars()
		{
			return m_warWinBonusStars;
		}

		public int GetLeagueWinReward()
		{
			return m_leagueWinReward;
		}

		public int GetLeaguePosRewardEffect()
		{
			return m_leaguePosRewardEffect;
		}

		public int GetBonusMedalReward()
		{
			return m_bonusMedalReward;
		}

		public int GetMinNumMedalBonuses()
		{
			return m_minNumMedalBonuses;
		}

		public int GetNumPromotions()
		{
			return m_numPromotions;
		}

		public int GetNumDemotions()
		{
			return m_numDemotions;
		}

		public int GetSeedA()
		{
			return m_seedA;
		}

		public int GetSeedB()
		{
			return m_seedB;
		}

		public int GetPromoteDemoteDesignBracketSize()
		{
			return m_promoteDemoteDesignBracketSize;
		}

		public bool GetAllowFirstWarSizeOnly()
		{
			return m_allowFirstWarSizeOnly;
		}

		public bool GetLeaderboard()
		{
			return m_leaderboard;
		}

		public bool GetPreventSpectating()
		{
			return m_preventSpectating;
		}

		public string GetTIDShort()
		{
			return m_tidShort;
		}

		public string GetSmallIconExportName()
		{
			return m_smallIconExportName;
		}

		public int GetTier()
		{
			return m_tier;
		}

		public string GetMapTopExportName()
		{
			return m_mapTopExportName;
		}

		public string GetMapMidExportName()
		{
			return m_mapMidExportName;
		}

		public string GetMapBottomExportName()
		{
			return m_mapBottomExportName;
		}

		public string GetMapDecoLayerExportName()
		{
			return m_mapDecoLayerExportName;
		}

		public string GetMapWarDecoLayerExportName()
		{
			return m_mapWarDecoLayerExportName;
		}

		public string GetMapEnvDecoLayerExportName()
		{
			return m_mapEnvDecoLayerExportName;
		}
	}
}