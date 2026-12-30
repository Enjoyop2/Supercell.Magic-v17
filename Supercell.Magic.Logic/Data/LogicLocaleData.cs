using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicLocaleData : LogicData
	{
		private string s_fileName;
		private string s_localizedName;
		private string s_usedSystemFont;
		private string s_helpshiftSDKLanguage;
		private string s_helpshiftSDKLanguageAndroid;
		private string s_forcedFontName;
		private string s_selfHelpUrl;
		private string s_boomboxLocaleNews;
		private string s_boomboxLocaleNewsStage;
		private string s_boomboxLocaleCommunity;
		private string s_boomboxLocaleCommunityStage;
		private string s_boomboxLocaleEsports;
		private string s_boomboxLocaleEsportsStage;
		private string s_tournamentHubUrl;
		private string s_tournamentHubStagingUrl;
		private string s_chestDropChancesUrl;
		private string s_helpshiftLanguageTagOverride;

		private int i_sortOrder;

		private bool b_hasEvenSpaceCharacters;
		private bool b_isRTL;
		private bool b_testLanguage;
		private bool b_boomboxEnabled;

		private LogicArrayList<LogicLocaleData> m_testExcludes;

		public LogicLocaleData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicLocaleData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			s_fileName = GetValue("FileName", 0);
			s_localizedName = GetValue("LocalizedName", 0);
			b_hasEvenSpaceCharacters = GetBooleanValue("HasEvenSpaceCharacters", 0);
			b_isRTL = GetBooleanValue("isRTL", 0);
			s_usedSystemFont = GetValue("UsedSystemFont", 0);
			s_helpshiftSDKLanguage = GetValue("HelpshiftSDKLanguage", 0);
			s_helpshiftSDKLanguageAndroid = GetValue("HelpshiftSDKLanguageAndroid", 0);
			i_sortOrder = GetIntegerValue("SortOrder", 0);
			b_testLanguage = GetBooleanValue("TestLanguage", 0);
			b_boomboxEnabled = GetBooleanValue("BoomboxEnabled", 0);
			s_forcedFontName = GetValue("ForcedFontName", 0);
			s_selfHelpUrl = GetValue("SelfHelpUrl", 0);
			s_boomboxLocaleNews = GetValue("BoomboxLocaleNews", 0);
			s_boomboxLocaleNewsStage = GetValue("BoomboxLocaleNewsStage", 0);
			s_boomboxLocaleCommunity = GetValue("BoomboxLocaleCommunity", 0);
			s_boomboxLocaleCommunityStage = GetValue("BoomboxLocaleCommunityStage", 0);
			s_boomboxLocaleEsports = GetValue("BoomboxLocaleEsports", 0);
			s_boomboxLocaleEsportsStage = GetValue("BoomboxLocaleEsportsStage", 0);
			s_tournamentHubUrl = GetValue("TournamentHubUrl", 0);
			s_tournamentHubStagingUrl = GetValue("TournamentHubStagingUrl", 0);
			s_chestDropChancesUrl = GetValue("ChestDropChancesUrl", 0);
			s_helpshiftLanguageTagOverride = GetValue("HelpshiftLanguageTagOverride", 0);

			if (s_helpshiftLanguageTagOverride.Length == 0)
			{
				s_helpshiftLanguageTagOverride = GetName().ToLowerInvariant();
			}

			m_testExcludes = new LogicArrayList<LogicLocaleData>();

			for (int i = 0; i < GetArraySize("TestExcludes"); i++)
			{
				LogicLocaleData locale = LogicDataTables.GetLocaleByName(GetValue("TestExcludes", i), null);

				if (locale != null)
				{
					m_testExcludes.Add(locale);
				}
			}
		}

		public string GetFileName()
		{
			return s_fileName;
		}

		public string GetLocalizedName()
		{
			return s_localizedName;
		}

		public bool IsHasEvenSpaceCharacters()
		{
			return b_hasEvenSpaceCharacters;
		}

		public bool IsRTL()
		{
			return b_isRTL;
		}

		public string GetUsedSystemFont()
		{
			return s_usedSystemFont;
		}

		public string GetHelpshiftSDKLanguage()
		{
			return s_helpshiftSDKLanguage;
		}

		public string GetHelpshiftSDKLanguageAndroid()
		{
			return s_helpshiftSDKLanguageAndroid;
		}

		public int GetSortOrder()
		{
			return i_sortOrder;
		}

		public bool IsTestLanguage()
		{
			return b_testLanguage;
		}

		public bool IsBoomboxEnabled()
		{
			return b_boomboxEnabled;
		}

		public string GetForcedFontName()
		{
			return s_forcedFontName;
		}

		public string GetSelfHelpUrl()
		{
			return s_selfHelpUrl;
		}

		public string GetBoomboxLocaleNews()
		{
			return s_boomboxLocaleNews;
		}

		public string GetBoomboxLocaleNewsStage()
		{
			return s_boomboxLocaleNewsStage;
		}

		public string GetBoomboxLocaleCommunity()
		{
			return s_boomboxLocaleCommunity;
		}

		public string GetBoomboxLocaleCommunityStage()
		{
			return s_boomboxLocaleCommunityStage;
		}

		public string GetBoomboxLocaleEsports()
		{
			return s_boomboxLocaleEsports;
		}

		public string GetBoomboxLocaleEsportsStage()
		{
			return s_boomboxLocaleEsportsStage;
		}

		public string GetTournamentHubUrl()
		{
			return s_tournamentHubUrl;
		}

		public string GetTournamentHubStagingUrl()
		{
			return s_tournamentHubStagingUrl;
		}

		public string GetChestDropChancesUrl()
		{
			return s_chestDropChancesUrl;
		}

		public string GetHelpshiftLanguageTagOverride()
		{
			return s_helpshiftLanguageTagOverride;
		}

		public LogicArrayList<LogicLocaleData> GetTestExcludes()
		{
			return m_testExcludes;
		}
	}
}