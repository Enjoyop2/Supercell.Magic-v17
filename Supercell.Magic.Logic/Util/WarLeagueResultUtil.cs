namespace Supercell.Magic.Logic.Util
{
    using System;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Math;

    public static class WarLeagueResultUtil
    {
        public static bool IsWinner(int stars, int destruction, int opponentStars, int opponentDestruction)
        {
            return stars > opponentStars || stars == opponentStars && destruction > opponentDestruction;
        }

        public static LogicWarLeagueData GetWarLeagueDataByType(int leagueType)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR_LEAGUE);
            return (LogicWarLeagueData) table.GetItemAt(LogicMath.Clamp(leagueType, 0, table.GetItemCount() - 1));
        }

        public static bool ShouldPromote(int leagueType, int bracketSize, int rank, int stars, int destruction, int numPromotions)
        {
            if (bracketSize < 1 || rank < 1 || rank > bracketSize)
                return false;

            LogicWarLeagueData league = GetWarLeagueDataByType(leagueType);
            return league != null && league.GetPromoteEnabled() && stars != 0 && rank <= numPromotions;
        }

        public static bool ShouldDemote(int leagueType, int bracketSize, int rank, int stars, int destruction, int numDemotions)
        {
            if (bracketSize < 1 || rank < 1 || rank > bracketSize)
                return false;

            LogicWarLeagueData league = GetWarLeagueDataByType(leagueType);
            if (league == null || !league.GetDemoteEnabled())
                return false;

            if (stars == 0)
                return true;

            int missing = LogicMath.Max(0, league.GetPromoteDemoteDesignBracketSize() - bracketSize);
            return rank > bracketSize - LogicMath.Max(0, numDemotions - missing);
        }

        public static int GetMedalsReward(int leagueType, int rank, int stars)
        {
            LogicWarLeagueData league = GetWarLeagueDataByType(leagueType);
            if (league == null)
                return 0;

            int reward = league.GetLeagueWinReward() - league.GetLeaguePosRewardEffect() * (rank - 1);
            if (stars > 7)
                return reward;

            float factor = MathF.FusedMultiplyAdd(stars, 0.1f, 0.2f);
            return (int) MathF.FusedMultiplyAdd(reward, factor, 0.5f);
        }
    }
}
