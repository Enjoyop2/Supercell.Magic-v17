namespace Supercell.Magic.Logic.Util
{
    using System;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Math;

    public static class WarLeagueResultUtil
    {
        /// <summary>WarLeagueResultUtil::isWinner (0x100CDD270).</summary>
        public static bool IsWinner(int stars, int destruction, int opponentStars, int opponentDestruction)
        {
            return stars > opponentStars || stars == opponentStars && destruction > opponentDestruction;
        }

        /// <summary>WarLeagueResultUtil::getWarLeagueDataByType (0x100CDD33C).</summary>
        public static LogicWarLeagueData GetWarLeagueDataByType(int leagueType)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR_LEAGUE);
            return (LogicWarLeagueData) table.GetItemAt(LogicMath.Clamp(leagueType, 0, table.GetItemCount() - 1));
        }

        /// <summary>WarLeagueResultUtil::shouldPromote (0x100CDD28C). Destruction is passed but unused.</summary>
        public static bool ShouldPromote(int leagueType, int bracketSize, int rank, int stars, int destruction, int numPromotions)
        {
            if (bracketSize < 1 || rank < 1 || rank > bracketSize)
                return false;

            LogicWarLeagueData league = GetWarLeagueDataByType(leagueType);
            return league != null && league.GetPromoteEnabled() && stars != 0 && rank <= numPromotions;
        }

        /// <summary>WarLeagueResultUtil::shouldDemote (0x100CDD380). Destruction is passed but unused.</summary>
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

        /// <summary>WarLeagueResultUtil::getMedalsReward (0x100CDD46C).</summary>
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
