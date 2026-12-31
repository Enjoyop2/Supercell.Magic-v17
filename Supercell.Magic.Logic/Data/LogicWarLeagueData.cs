namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicWarLeagueData : LogicData
    {
        private bool m_promoteEnabled;
        private bool m_demoteEnabled;
        private int m_warWinBonusStars;
        private int m_leagueWinReward;
        private int m_leaguePosRewardEffect;
        private int m_bonusMedalReward;
        private int m_minNumMedalBonuses;
        private int m_numPromotions;
        private int m_numDemotions;
        private int m_seedA;
        private int m_seedB;
        private int m_promoteDemoteDesignBracketSize;
        private bool m_allowFirstWarSizeOnly;
        private bool m_leaderboard;
        private bool m_preventSpectating;
        private string m_tidShort;
        private string m_smallIconExportName;
        private int m_tier;
        private string m_mapTopExportName;
        private string m_mapMidExportName;
        private string m_mapBottomExportName;
        private string m_mapDecoLayerExportName;
        private string m_mapWarDecoLayerExportName;
        private string m_mapEnvDecoLayerExportName;
        private LogicBattleModifierData m_battleModifier;

        public LogicWarLeagueData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_promoteEnabled = this.GetBooleanValue("PromoteEnabled", 0);
            this.m_demoteEnabled = this.GetBooleanValue("DemoteEnabled", 0);
            this.m_warWinBonusStars = this.GetIntegerValue("WarWinBonusStars", 0);
            this.m_leagueWinReward = this.GetIntegerValue("LeagueWinReward", 0);
            this.m_leaguePosRewardEffect = this.GetIntegerValue("LeaguePosRewardEffect", 0);
            this.m_bonusMedalReward = this.GetIntegerValue("BonusMedalReward", 0);
            this.m_minNumMedalBonuses = this.GetIntegerValue("MinNumMedalBonuses", 0);
            this.m_numPromotions = this.GetIntegerValue("NumPromotions", 0);
            this.m_numDemotions = this.GetIntegerValue("NumDemotions", 0);
            this.m_seedA = this.GetIntegerValue("SeedA", 0);
            this.m_seedB = this.GetIntegerValue("SeedB", 0);
            this.m_promoteDemoteDesignBracketSize = this.GetIntegerValue("PromoteDemoteDesignBracketSize", 0);
            this.m_allowFirstWarSizeOnly = this.GetBooleanValue("AllowFirstWarSizeOnly", 0);
            this.m_leaderboard = this.GetBooleanValue("Leaderboard", 0);
            this.m_preventSpectating = this.GetBooleanValue("PreventSpectating", 0);
            this.m_tidShort = this.GetValue("TIDShort", 0);
            this.m_smallIconExportName = this.GetValue("SmallIconExportName", 0);
            this.m_tier = this.GetIntegerValue("Tier", 0);
            this.m_mapTopExportName = this.GetValue("MapTopExportName", 0);
            this.m_mapMidExportName = this.GetValue("MapMidExportName", 0);
            this.m_mapBottomExportName = this.GetValue("MapBottomExportName", 0);
            this.m_mapDecoLayerExportName = this.GetValue("MapDecoLayerExportName", 0);
            this.m_mapWarDecoLayerExportName = this.GetValue("MapWarDecoLayerExportName", 0);
            this.m_mapEnvDecoLayerExportName = this.GetValue("MapEnvDecoLayerExportName", 0);
            this.m_battleModifier = (LogicBattleModifierData) LogicDataTables.GetTable(LogicDataType.BATTLE_MODIFIER)
                .GetDataByName(this.GetValue("BattleModifier", 0), this);
        }

        public bool GetPromoteEnabled()
        {
            return this.m_promoteEnabled;
        }

        public bool GetDemoteEnabled()
        {
            return this.m_demoteEnabled;
        }

        public int GetWarWinBonusStars()
        {
            return this.m_warWinBonusStars;
        }

        public int GetLeagueWinReward()
        {
            return this.m_leagueWinReward;
        }

        public int GetLeaguePosRewardEffect()
        {
            return this.m_leaguePosRewardEffect;
        }

        public int GetBonusMedalReward()
        {
            return this.m_bonusMedalReward;
        }

        public int GetMinNumMedalBonuses()
        {
            return this.m_minNumMedalBonuses;
        }

        public int GetNumPromotions()
        {
            return this.m_numPromotions;
        }

        public int GetNumDemotions()
        {
            return this.m_numDemotions;
        }

        public int GetSeedA()
        {
            return this.m_seedA;
        }

        public int GetSeedB()
        {
            return this.m_seedB;
        }

        public int GetPromoteDemoteDesignBracketSize()
        {
            return this.m_promoteDemoteDesignBracketSize;
        }

        public bool GetAllowFirstWarSizeOnly()
        {
            return this.m_allowFirstWarSizeOnly;
        }

        public bool GetLeaderboard()
        {
            return this.m_leaderboard;
        }

        public bool GetPreventSpectating()
        {
            return this.m_preventSpectating;
        }

        public string GetTIDShort()
        {
            return this.m_tidShort;
        }

        public string GetSmallIconExportName()
        {
            return this.m_smallIconExportName;
        }

        public int GetTier()
        {
            return this.m_tier;
        }

        public string GetMapTopExportName()
        {
            return this.m_mapTopExportName;
        }

        public string GetMapMidExportName()
        {
            return this.m_mapMidExportName;
        }

        public string GetMapBottomExportName()
        {
            return this.m_mapBottomExportName;
        }

        public string GetMapDecoLayerExportName()
        {
            return this.m_mapDecoLayerExportName;
        }

        public string GetMapWarDecoLayerExportName()
        {
            return this.m_mapWarDecoLayerExportName;
        }

        public string GetMapEnvDecoLayerExportName()
        {
            return this.m_mapEnvDecoLayerExportName;
        }

        public LogicBattleModifierData GetBattleModifier() => this.m_battleModifier;
    }
}
