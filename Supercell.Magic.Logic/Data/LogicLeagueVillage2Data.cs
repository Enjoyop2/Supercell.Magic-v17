namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicLeagueVillage2Data : LogicData
    {
        private string m_leagueBannerIcon;
        private string m_leagueBannerIconNum;
        private string m_leagueBannerIconHUD;
        private string m_tidShort;

        private int m_trophyLimitLow;
        private int m_trophyLimitHigh;
        private int m_seasonTrophyReset;
        private int m_maxDiamondCost;
        private int m_starBonusNumStars;
        private int m_starBonusGold;
        private int m_starBonusElixir;
        private int m_goldRewardBase;
        private int m_elixirRewardBase;
        private int m_trophyLoseMultiplier;
        private int m_nextTrophyLoseMultiplier;

        private LogicArrayList<int> m_rewardStar;

        public LogicLeagueVillage2Data(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicLeagueVillage2Data.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_leagueBannerIcon = this.GetValue("LeagueBannerIcon", 0);
            this.m_leagueBannerIconNum = this.GetValue("LeagueBannerIconNum", 0);
            this.m_leagueBannerIconHUD = this.GetValue("LeagueBannerIconHUD", 0);
            this.m_tidShort = this.GetValue("TIDShort", 0);
            this.m_trophyLimitLow = this.GetIntegerValue("TrophyLimitLow", 0);
            this.m_seasonTrophyReset = this.GetIntegerValue("SeasonTrophyReset", 0);
            this.m_maxDiamondCost = this.GetIntegerValue("MaxDiamondCost", 0);
            this.m_starBonusNumStars = this.GetIntegerValue("StarBonusNumStars", 0);
            this.m_starBonusGold = this.GetIntegerValue("StarBonusGold", 0);
            this.m_starBonusElixir = this.GetIntegerValue("StarBonusElixir", 0);
            this.m_goldRewardBase = this.GetIntegerValue("GoldRewardBase", 0);
            this.m_elixirRewardBase = this.GetIntegerValue("ElixirRewardBase", 0);
            this.m_trophyLoseMultiplier = this.GetIntegerValue("TrophyLoseMultiplier", 0);
            this.m_rewardStar = new LogicArrayList<int>();

            for (int i = 1; this.m_row.GetColumnIndexByName("RewardStar" + i) != -1; i++)
            {
                this.m_rewardStar.Add(this.GetIntegerValue("RewardStar" + i, 0));
            }
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();

            int nextIndex = this.GetInstanceID() + 1;

            if (nextIndex < this.m_table.GetItemCount())
            {
                LogicLeagueVillage2Data nextLeague = (LogicLeagueVillage2Data) this.m_table.GetItemAt(nextIndex);

                this.m_trophyLimitHigh = nextLeague.m_trophyLimitLow;
                this.m_nextTrophyLoseMultiplier = nextLeague.m_trophyLoseMultiplier;
            }
            else
            {
                this.m_trophyLimitHigh = int.MaxValue;
                this.m_nextTrophyLoseMultiplier = this.m_trophyLoseMultiplier;
            }
        }

        public string GetLeagueBannerIcon() => this.m_leagueBannerIcon;
        public string GetLeagueBannerIconNum() => this.m_leagueBannerIconNum;
        public string GetLeagueBannerIconHUD() => this.m_leagueBannerIconHUD;
        public string GetTIDShort() => this.m_tidShort;

        public int GetStarBonusNumStars()
        {
            return this.m_starBonusNumStars;
        }

        public int GetStarBonusGold()
        {
            return this.m_starBonusGold;
        }

        public int GetStarBonusElixir()
        {
            return this.m_starBonusElixir;
        }

        public int GetAttackGoldReward(int stars)
        {
            int gold = this.m_goldRewardBase;

            for (int i = 0; i < LogicMath.Min(stars, this.m_rewardStar.Size()); i++)
            {
                gold += this.m_rewardStar[i];
            }

            return gold;
        }

        public int GetDefenceElixirReward(int stars)
        {
            int elixir = this.m_elixirRewardBase;

            for (int i = 0; i < LogicMath.Min(stars, this.m_rewardStar.Size()); i++)
            {
                elixir -= this.m_rewardStar[i];
            }

            return LogicMath.Max(elixir, 0);
        }

        public int GetTrophyLimitLow()
        {
            return this.m_trophyLimitLow;
        }

        public int GetTrophyLimitHigh()
        {
            return this.m_trophyLimitHigh;
        }

        public int GetTrophyLoseMultiplier()
        {
            return this.m_trophyLoseMultiplier;
        }

        public int GetNextTrophyLoseMultiplier()
        {
            return this.m_nextTrophyLoseMultiplier;
        }

        public int GetSeasonTrophyReset()
        {
            return this.m_seasonTrophyReset;
        }

        public int GetMaxDiamondCost()
        {
            return this.m_maxDiamondCost;
        }
    }
}