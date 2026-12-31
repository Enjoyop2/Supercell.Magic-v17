namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicBoomboxData : LogicData
    {
        private string m_baseURL;
        private string m_baseURLStage;
        private string m_newsURL;
        private string m_newsManifestURL;
        private string m_communityURL;
        private string m_communityManifestURL;
        private string m_esportsURL;
        private string m_esportsManifestURL;

        private string[] m_allowedDomains;
        private string[] m_allowedUrls;

        public LogicBoomboxData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicBoomboxData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_allowedDomains = new string[this.GetArraySize("AllowedDomains")];

            for (int i = 0; i < this.m_allowedDomains.Length; i++)
            {
                this.m_allowedDomains[i] = this.GetValue("AllowedDomains", i);
            }

            this.m_allowedUrls = new string[this.GetArraySize("AllowedUrls")];

            for (int i = 0; i < this.m_allowedUrls.Length; i++)
            {
                this.m_allowedUrls[i] = this.GetValue("AllowedUrls", i);
            }

            this.m_baseURL = this.GetValue("BaseURL", 0);
            this.m_baseURLStage = this.GetValue("BaseURLStage", 0);
            this.m_newsURL = this.GetValue("NewsURL", 0);
            this.m_newsManifestURL = this.GetValue("NewsManifestURL", 0);
            this.m_communityURL = this.GetValue("CommunityURL", 0);
            this.m_communityManifestURL = this.GetValue("CommunityManifestURL", 0);
            this.m_esportsURL = this.GetValue("EsportsURL", 0);
            this.m_esportsManifestURL = this.GetValue("EsportsManifestURL", 0);
        }

        public string GetBaseURL()
        {
            return this.m_baseURL;
        }

        public string GetBaseURLStage()
        {
            return this.m_baseURLStage;
        }

        public string GetNewsURL()
        {
            return this.m_newsURL;
        }

        public string GetNewsManifestURL()
        {
            return this.m_newsManifestURL;
        }

        public string GetCommunityURL()
        {
            return this.m_communityURL;
        }

        public string GetCommunityManifestURL()
        {
            return this.m_communityManifestURL;
        }

        public string GetEsportsURL()
        {
            return this.m_esportsURL;
        }

        public string GetEsportsManifestURL()
        {
            return this.m_esportsManifestURL;
        }

        public string GetFullscreenBaseURL() => GetValue("FullscreenBaseURL", 0);
        public string GetFullscreenBaseURLStage() => GetValue("FullscreenBaseURLStage", 0);
        public string GetFullscreenNewsURL() => GetValue("FullscreenNewsURL", 0);
        public string GetFullscreenManifestURL() => GetValue("FullscreenManifestURL", 0);
    }
}