using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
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

			m_requiredTrophies = GetIntegerValue("RequiredTrophies", 0);
			m_clanXP = GetIntegerValue("ClanXP", 0);
			m_leagueBannerIcon = GetValue("LeagueBannerIcon", 0);
			m_leagueBannerIconNum = GetValue("LeagueBannerIconNum", 0);
			m_leagueBannerIconHUD = GetValue("LeagueBannerIconHUD", 0);
			m_tidShort = GetValue("TIDShort", 0);
		}

		public int GetRequiredTrophies()
		{
			return m_requiredTrophies;
		}

		public int GetClanXP()
		{
			return m_clanXP;
		}

		public string GetLeagueBannerIcon()
		{
			return m_leagueBannerIcon;
		}

		public string GetLeagueBannerIconNum()
		{
			return m_leagueBannerIconNum;
		}

		public string GetLeagueBannerIconHUD()
		{
			return m_leagueBannerIconHUD;
		}

		public string GetTIDShort()
		{
			return m_tidShort;
		}
	}
}