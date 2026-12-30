using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicBoomboxData : LogicData
	{
		private string
			s_baseURL,
			s_baseURLStage,
			s_newsURL,
			s_newsManifestURL,
			s_communityURL,
			s_communityManifestURL,
			s_esportsURL,
			s_esportsManifestURL;

		private string[]
			as_allowedDomains,
			as_allowedUrls;

		public LogicBoomboxData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBoomboxData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			as_allowedDomains = new string[GetArraySize("AllowedDomains")];

			for (int i = 0; i < as_allowedDomains.Length; i++)
			{
				as_allowedDomains[i] = GetValue("AllowedDomains", i);
			}

			as_allowedUrls = new string[GetArraySize("AllowedUrls")];

			for (int i = 0; i < as_allowedUrls.Length; i++)
			{
				as_allowedUrls[i] = GetValue("AllowedUrls", i);
			}

			s_baseURL = GetValue("BaseURL", 0);
			s_baseURLStage = GetValue("BaseURLStage", 0);
			s_newsURL = GetValue("NewsURL", 0);
			s_newsManifestURL = GetValue("NewsManifestURL", 0);
			s_communityURL = GetValue("CommunityURL", 0);
			s_communityManifestURL = GetValue("CommunityManifestURL", 0);
			s_esportsURL = GetValue("EsportsURL", 0);
			s_esportsManifestURL = GetValue("EsportsManifestURL", 0);
		}

		public string GetBaseURL() =>
			s_baseURL;

		public string GetBaseURLStage() =>
			s_baseURLStage;

		public string GetNewsURL() =>
			s_newsURL;

		public string GetNewsManifestURL() =>
			s_newsManifestURL;

		public string GetCommunityURL() =>
			s_communityURL;

		public string GetCommunityManifestURL() =>
			s_communityManifestURL;

		public string GetEsportsURL() =>
			s_esportsURL;

		public string GetEsportsManifestURL() =>
			s_esportsManifestURL;
	}
}