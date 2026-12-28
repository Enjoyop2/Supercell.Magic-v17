namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    /// <summary>A league of clans in the Clan Capital.</summary>
    public class LogicCapitalLeagueData : LogicData
    {
        private int m_requiredTrophies;
        private int m_clanXP;

        private string m_leagueBannerIcon;
        private string m_leagueBannerIconNum;
        private string m_leagueBannerIconHUD;
        private string m_tidShort;

        public LogicCapitalLeagueData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCapitalLeagueData.
        }

        /// <summary>v17.360.13 LogicCapitalLeagueData::createReferences (0x1009E7BAC).</summary>
        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_requiredTrophies = this.GetIntegerValue("RequiredTrophies", 0);
            this.m_clanXP = this.GetIntegerValue("ClanXP", 0);
            this.m_leagueBannerIcon = this.GetValue("LeagueBannerIcon", 0);
            this.m_leagueBannerIconNum = this.GetValue("LeagueBannerIconNum", 0);
            this.m_leagueBannerIconHUD = this.GetValue("LeagueBannerIconHUD", 0);
            this.m_tidShort = this.GetValue("TIDShort", 0);
        }

        public int GetRequiredTrophies()
        {
            return this.m_requiredTrophies;
        }

        public int GetClanXP()
        {
            return this.m_clanXP;
        }

        public string GetLeagueBannerIcon()
        {
            return this.m_leagueBannerIcon;
        }

        public string GetLeagueBannerIconNum()
        {
            return this.m_leagueBannerIconNum;
        }

        public string GetLeagueBannerIconHUD()
        {
            return this.m_leagueBannerIconHUD;
        }

        public string GetTIDShort()
        {
            return this.m_tidShort;
        }
    }
}
