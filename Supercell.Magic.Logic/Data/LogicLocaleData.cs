using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicLocaleData : LogicData
	{
		private string m_fileName;
		private string m_localizedName;
		private string m_usedSystemFont;
		private string m_helpshiftSDKLanguage;
		private string m_helpshiftSDKLanguageAndroid;
		private string m_forcedFontName;
		private string m_selfHelpUrl;
		private string m_boomboxLocaleNews;
		private string m_boomboxLocaleNewsStage;
		private string m_boomboxLocaleCommunity;
		private string m_boomboxLocaleCommunityStage;
		private string m_boomboxLocaleEsports;
		private string m_boomboxLocaleEsportsStage;
		private string m_tournamentHubUrl;
		private string m_tournamentHubStagingUrl;
		private string m_chestDropChancesUrl;
		private string m_helpshiftLanguageTagOverride;

		private int m_sortOrder;

		private bool m_hasEvenSpaceCharacters;
		private bool m_isRTL;
		private bool m_testLanguage;
		private bool m_boomboxEnabled;

		private LogicArrayList<LogicLocaleData> m_testExcludes;

		public LogicLocaleData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicLocaleData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_fileName = GetValue("FileName", 0);
			m_localizedName = GetValue("LocalizedName", 0);
			m_hasEvenSpaceCharacters = GetBooleanValue("HasEvenSpaceCharacters", 0);
			m_isRTL = GetBooleanValue("isRTL", 0);
			m_usedSystemFont = GetValue("UsedSystemFont", 0);
			m_helpshiftSDKLanguage = GetValue("HelpshiftSDKLanguage", 0);
			m_helpshiftSDKLanguageAndroid = GetValue("HelpshiftSDKLanguageAndroid", 0);
			m_sortOrder = GetIntegerValue("SortOrder", 0);
			m_testLanguage = GetBooleanValue("TestLanguage", 0);
			m_boomboxEnabled = GetBooleanValue("BoomboxEnabled", 0);
			m_forcedFontName = GetValue("ForcedFontName", 0);
			m_selfHelpUrl = GetValue("SelfHelpUrl", 0);
			m_boomboxLocaleNews = GetValue("BoomboxLocaleNews", 0);
			m_boomboxLocaleNewsStage = GetValue("BoomboxLocaleNewsStage", 0);
			m_boomboxLocaleCommunity = GetValue("BoomboxLocaleCommunity", 0);
			m_boomboxLocaleCommunityStage = GetValue("BoomboxLocaleCommunityStage", 0);
			m_boomboxLocaleEsports = GetValue("BoomboxLocaleEsports", 0);
			m_boomboxLocaleEsportsStage = GetValue("BoomboxLocaleEsportsStage", 0);
			m_tournamentHubUrl = GetValue("TournamentHubUrl", 0);
			m_tournamentHubStagingUrl = GetValue("TournamentHubStagingUrl", 0);
			m_chestDropChancesUrl = GetValue("ChestDropChancesUrl", 0);
			m_helpshiftLanguageTagOverride = GetValue("HelpshiftLanguageTagOverride", 0);

			if (m_helpshiftLanguageTagOverride.Length == 0)
			{
				m_helpshiftLanguageTagOverride = GetName().ToLowerInvariant();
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
			return m_fileName;
		}

		public string GetLocalizedName()
		{
			return m_localizedName;
		}

		public bool IsHasEvenSpaceCharacters()
		{
			return m_hasEvenSpaceCharacters;
		}

		public bool IsRTL()
		{
			return m_isRTL;
		}

		public string GetUsedSystemFont()
		{
			return m_usedSystemFont;
		}

		public string GetHelpshiftSDKLanguage()
		{
			return m_helpshiftSDKLanguage;
		}

		public string GetHelpshiftSDKLanguageAndroid()
		{
			return m_helpshiftSDKLanguageAndroid;
		}

		public int GetSortOrder()
		{
			return m_sortOrder;
		}

		public bool IsTestLanguage()
		{
			return m_testLanguage;
		}

		public bool IsBoomboxEnabled()
		{
			return m_boomboxEnabled;
		}

		public string GetForcedFontName()
		{
			return m_forcedFontName;
		}

		public string GetSelfHelpUrl()
		{
			return m_selfHelpUrl;
		}

		public string GetBoomboxLocaleNews()
		{
			return m_boomboxLocaleNews;
		}

		public string GetBoomboxLocaleNewsStage()
		{
			return m_boomboxLocaleNewsStage;
		}

		public string GetBoomboxLocaleCommunity()
		{
			return m_boomboxLocaleCommunity;
		}

		public string GetBoomboxLocaleCommunityStage()
		{
			return m_boomboxLocaleCommunityStage;
		}

		public string GetBoomboxLocaleEsports()
		{
			return m_boomboxLocaleEsports;
		}

		public string GetBoomboxLocaleEsportsStage()
		{
			return m_boomboxLocaleEsportsStage;
		}

		public string GetTournamentHubUrl()
		{
			return m_tournamentHubUrl;
		}

		public string GetTournamentHubStagingUrl()
		{
			return m_tournamentHubStagingUrl;
		}

		public string GetChestDropChancesUrl()
		{
			return m_chestDropChancesUrl;
		}

		public string GetHelpshiftLanguageTagOverride()
		{
			return m_helpshiftLanguageTagOverride;
		}

		public LogicArrayList<LogicLocaleData> GetTestExcludes()
		{
			return m_testExcludes;
		}
	}
}