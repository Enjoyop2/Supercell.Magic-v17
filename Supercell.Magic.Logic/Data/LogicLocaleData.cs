namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Util;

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

            this.m_fileName = this.GetValue("FileName", 0);
            this.m_localizedName = this.GetValue("LocalizedName", 0);
            this.m_hasEvenSpaceCharacters = this.GetBooleanValue("HasEvenSpaceCharacters", 0);
            this.m_isRTL = this.GetBooleanValue("isRTL", 0);
            this.m_usedSystemFont = this.GetValue("UsedSystemFont", 0);
            this.m_helpshiftSDKLanguage = this.GetValue("HelpshiftSDKLanguage", 0);
            this.m_helpshiftSDKLanguageAndroid = this.GetValue("HelpshiftSDKLanguageAndroid", 0);
            this.m_sortOrder = this.GetIntegerValue("SortOrder", 0);
            this.m_testLanguage = this.GetBooleanValue("TestLanguage", 0);
            this.m_boomboxEnabled = this.GetBooleanValue("BoomboxEnabled", 0);
            this.m_forcedFontName = this.GetValue("ForcedFontName", 0);
            this.m_selfHelpUrl = this.GetValue("SelfHelpUrl", 0);
            this.m_boomboxLocaleNews = this.GetValue("BoomboxLocaleNews", 0);
            this.m_boomboxLocaleNewsStage = this.GetValue("BoomboxLocaleNewsStage", 0);
            this.m_boomboxLocaleCommunity = this.GetValue("BoomboxLocaleCommunity", 0);
            this.m_boomboxLocaleCommunityStage = this.GetValue("BoomboxLocaleCommunityStage", 0);
            this.m_boomboxLocaleEsports = this.GetValue("BoomboxLocaleEsports", 0);
            this.m_boomboxLocaleEsportsStage = this.GetValue("BoomboxLocaleEsportsStage", 0);
            this.m_tournamentHubUrl = this.GetValue("TournamentHubUrl", 0);
            this.m_tournamentHubStagingUrl = this.GetValue("TournamentHubStagingUrl", 0);
            this.m_chestDropChancesUrl = this.GetValue("ChestDropChancesUrl", 0);
            this.m_helpshiftLanguageTagOverride = this.GetValue("HelpshiftLanguageTagOverride", 0);

            if (this.m_helpshiftLanguageTagOverride.Length == 0)
            {
                this.m_helpshiftLanguageTagOverride = this.GetName().ToLowerInvariant();
            }

            this.m_testExcludes = new LogicArrayList<LogicLocaleData>();

            for (int i = 0; i < this.GetArraySize("TestExcludes"); i++)
            {
                LogicLocaleData locale = LogicDataTables.GetLocaleByName(this.GetValue("TestExcludes", i), null);

                if (locale != null)
                {
                    this.m_testExcludes.Add(locale);
                }
            }
        }

        public string GetFileName()
        {
            return this.m_fileName;
        }

        public string GetLocalizedName()
        {
            return this.m_localizedName;
        }

        public bool IsHasEvenSpaceCharacters()
        {
            return this.m_hasEvenSpaceCharacters;
        }

        public bool IsRTL()
        {
            return this.m_isRTL;
        }

        public string GetUsedSystemFont()
        {
            return this.m_usedSystemFont;
        }

        public string GetHelpshiftSDKLanguage()
        {
            return this.m_helpshiftSDKLanguage;
        }

        public string GetHelpshiftSDKLanguageAndroid()
        {
            return this.m_helpshiftSDKLanguageAndroid;
        }

        public int GetSortOrder()
        {
            return this.m_sortOrder;
        }

        public bool IsTestLanguage()
        {
            return this.m_testLanguage;
        }

        public bool IsBoomboxEnabled()
        {
            return this.m_boomboxEnabled;
        }

        public string GetForcedFontName()
        {
            return this.m_forcedFontName;
        }

        public string GetSelfHelpUrl()
        {
            return this.m_selfHelpUrl;
        }

        public string GetBoomboxLocaleNews()
        {
            return this.m_boomboxLocaleNews;
        }

        public string GetBoomboxLocaleNewsStage()
        {
            return this.m_boomboxLocaleNewsStage;
        }

        public string GetBoomboxLocaleCommunity()
        {
            return this.m_boomboxLocaleCommunity;
        }

        public string GetBoomboxLocaleCommunityStage()
        {
            return this.m_boomboxLocaleCommunityStage;
        }

        public string GetBoomboxLocaleEsports()
        {
            return this.m_boomboxLocaleEsports;
        }

        public string GetBoomboxLocaleEsportsStage()
        {
            return this.m_boomboxLocaleEsportsStage;
        }

        public string GetTournamentHubUrl()
        {
            return this.m_tournamentHubUrl;
        }

        public string GetTournamentHubStagingUrl()
        {
            return this.m_tournamentHubStagingUrl;
        }

        public string GetChestDropChancesUrl()
        {
            return this.m_chestDropChancesUrl;
        }

        public string GetHelpshiftLanguageTagOverride()
        {
            return this.m_helpshiftLanguageTagOverride;
        }

        public LogicArrayList<LogicLocaleData> GetTestExcludes()
        {
            return this.m_testExcludes;
        }

        public bool GetUsesCommaDecimalSeparator() => GetBooleanValue("UsesCommaDecimalSeparator", 0);
        public string GetPercentFormat() => GetValue("PercentFormat", 0);
        public string GetCollectionItemDropChancesUrl() => GetValue("CollectionItemDropChancesUrl", 0);
        public string GetTermsOfServiceUrl() => GetValue("TermsOfServiceUrl", 0);
        public string GetPrivacyPolicyUrl() => GetValue("PrivacyPolicyUrl", 0);
    }
}