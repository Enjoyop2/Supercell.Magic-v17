using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicBoomboxData : LogicData
	{
		private string s_baseURL;
		private string s_baseURLStage;
		private string s_newsURL;
		private string s_newsManifestURL;
		private string s_communityURL;
		private string s_communityManifestURL;
		private string s_esportsURL;
		private string s_esportsManifestURL;

		private string[] as_allowedDomains;
		private string[] as_allowedUrls;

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

		public string GetBaseURL()
		{
			return s_baseURL;
		}

		public string GetBaseURLStage()
		{
			return s_baseURLStage;
		}

		public string GetNewsURL()
		{
			return s_newsURL;
		}

		public string GetNewsManifestURL()
		{
			return s_newsManifestURL;
		}

		public string GetCommunityURL()
		{
			return s_communityURL;
		}

		public string GetCommunityManifestURL()
		{
			return s_communityManifestURL;
		}

		public string GetEsportsURL()
		{
			return s_esportsURL;
		}

		public string GetEsportsManifestURL()
		{
			return s_esportsManifestURL;
		}
	}
}