using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>A league of clans in the Clan Capital.</summary>
	public class LogicCapitalLeagueData : LogicData
	{
		private int
			i_requiredTrophies,
			i_clanXP;

		private string
			s_leagueBannerIcon,
			s_leagueBannerIconNum,
			s_leagueBannerIconHUD,
			s_tidShort;

		public LogicCapitalLeagueData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCapitalLeagueData.
		}

		/// <summary>v17.360.13 LogicCapitalLeagueData::createReferences (0x1009E7BAC).</summary>
		public override void CreateReferences()
		{
			base.CreateReferences();

			i_requiredTrophies = GetIntegerValue("RequiredTrophies", 0);
			i_clanXP = GetIntegerValue("ClanXP", 0);
			s_leagueBannerIcon = GetValue("LeagueBannerIcon", 0);
			s_leagueBannerIconNum = GetValue("LeagueBannerIconNum", 0);
			s_leagueBannerIconHUD = GetValue("LeagueBannerIconHUD", 0);
			s_tidShort = GetValue("TIDShort", 0);
		}

		public int GetRequiredTrophies() =>
			i_requiredTrophies;

		public int GetClanXP() =>
			i_clanXP;

		public string GetLeagueBannerIcon() =>
			s_leagueBannerIcon;

		public string GetLeagueBannerIconNum() =>
			s_leagueBannerIconNum;

		public string GetLeagueBannerIconHUD() =>
			s_leagueBannerIconHUD;

		public string GetTIDShort() =>
			s_tidShort;
	}
}