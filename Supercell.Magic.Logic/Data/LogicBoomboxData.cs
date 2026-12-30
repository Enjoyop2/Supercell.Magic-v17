using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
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

			m_allowedDomains = new string[GetArraySize("AllowedDomains")];

			for (int i = 0; i < m_allowedDomains.Length; i++)
			{
				m_allowedDomains[i] = GetValue("AllowedDomains", i);
			}

			m_allowedUrls = new string[GetArraySize("AllowedUrls")];

			for (int i = 0; i < m_allowedUrls.Length; i++)
			{
				m_allowedUrls[i] = GetValue("AllowedUrls", i);
			}

			m_baseURL = GetValue("BaseURL", 0);
			m_baseURLStage = GetValue("BaseURLStage", 0);
			m_newsURL = GetValue("NewsURL", 0);
			m_newsManifestURL = GetValue("NewsManifestURL", 0);
			m_communityURL = GetValue("CommunityURL", 0);
			m_communityManifestURL = GetValue("CommunityManifestURL", 0);
			m_esportsURL = GetValue("EsportsURL", 0);
			m_esportsManifestURL = GetValue("EsportsManifestURL", 0);
		}

		public string GetBaseURL()
		{
			return m_baseURL;
		}

		public string GetBaseURLStage()
		{
			return m_baseURLStage;
		}

		public string GetNewsURL()
		{
			return m_newsURL;
		}

		public string GetNewsManifestURL()
		{
			return m_newsManifestURL;
		}

		public string GetCommunityURL()
		{
			return m_communityURL;
		}

		public string GetCommunityManifestURL()
		{
			return m_communityManifestURL;
		}

		public string GetEsportsURL()
		{
			return m_esportsURL;
		}

		public string GetEsportsManifestURL()
		{
			return m_esportsManifestURL;
		}
	}
}