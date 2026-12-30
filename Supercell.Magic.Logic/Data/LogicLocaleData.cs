using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicLocaleData : LogicData
	{
		private bool
			b_hasEvenSpaceCharacters,
			b_isRTL,
			b_testLanguage,
			b_boomboxEnabled;

		private int i_sortOrder;

		private string
			s_fileName,
			s_localizedName,
			s_usedSystemFont,
			s_helpshiftSDKLanguage,
			s_helpshiftSDKLanguageAndroid,
			s_forcedFontName,
			s_selfHelpUrl,
			s_boomboxLocaleNews,
			s_boomboxLocaleNewsStage,
			s_boomboxLocaleCommunity,
			s_boomboxLocaleCommunityStage,
			s_boomboxLocaleEsports,
			s_boomboxLocaleEsportsStage,
			s_tournamentHubUrl,
			s_tournamentHubStagingUrl,
			s_chestDropChancesUrl,
			s_helpshiftLanguageTagOverride;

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

		public string GetFileName() =>
			s_fileName;

		public string GetLocalizedName() =>
			s_localizedName;

		public bool IsHasEvenSpaceCharacters() =>
			b_hasEvenSpaceCharacters;

		public bool IsRTL() =>
			b_isRTL;

		public string GetUsedSystemFont() =>
			s_usedSystemFont;

		public string GetHelpshiftSDKLanguage() =>
			s_helpshiftSDKLanguage;

		public string GetHelpshiftSDKLanguageAndroid() =>
			s_helpshiftSDKLanguageAndroid;

		public int GetSortOrder() =>
			i_sortOrder;

		public bool IsTestLanguage() =>
			b_testLanguage;

		public bool IsBoomboxEnabled() =>
			b_boomboxEnabled;

		public string GetForcedFontName() =>
			s_forcedFontName;

		public string GetSelfHelpUrl() =>
			s_selfHelpUrl;

		public string GetBoomboxLocaleNews() =>
			s_boomboxLocaleNews;

		public string GetBoomboxLocaleNewsStage() =>
			s_boomboxLocaleNewsStage;

		public string GetBoomboxLocaleCommunity() =>
			s_boomboxLocaleCommunity;

		public string GetBoomboxLocaleCommunityStage() =>
			s_boomboxLocaleCommunityStage;

		public string GetBoomboxLocaleEsports() =>
			s_boomboxLocaleEsports;

		public string GetBoomboxLocaleEsportsStage() =>
			s_boomboxLocaleEsportsStage;

		public string GetTournamentHubUrl() =>
			s_tournamentHubUrl;

		public string GetTournamentHubStagingUrl() =>
			s_tournamentHubStagingUrl;

		public string GetChestDropChancesUrl() =>
			s_chestDropChancesUrl;

		public string GetHelpshiftLanguageTagOverride() =>
			s_helpshiftLanguageTagOverride;

		public LogicArrayList<LogicLocaleData> GetTestExcludes() =>
			m_testExcludes;
	}
}