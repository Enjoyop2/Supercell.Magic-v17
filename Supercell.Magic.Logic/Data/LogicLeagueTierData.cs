namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicLeagueTierData : LogicData
    {
        private LogicBattleModifierData m_battleModifier;

        public LogicLeagueTierData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_battleModifier = (LogicBattleModifierData) LogicDataTables.GetTable(LogicDataType.BATTLE_MODIFIER).GetDataByName(this.GetValue("BattleModifier", 0), this);
        }

        public string GetTIDShort() => this.GetValue("TIDShort", 0);
        public string GetTIDLeague() => this.GetValue("TIDLeague", 0);
        public string GetIconSWF() => this.GetValue("IconSWF", 0);
        public string GetLeagueBannerIcon() => this.GetValue("LeagueBannerIcon", 0);
        public string GetLeagueBannerIconNum() => this.GetValue("LeagueBannerIconNum", 0);
        public string GetLeagueBannerIconHUD() => this.GetValue("LeagueBannerIconHUD", 0);
        public int GetDivision() => this.GetIntegerValue("Division", 0);
        public int GetGoldReward(int index) => this.GetClampedIntegerValue("GoldReward", index);
        public int GetElixirReward(int index) => this.GetClampedIntegerValue("ElixirReward", index);
        public int GetDarkElixirReward(int index) => this.GetClampedIntegerValue("DarkElixirReward", index);
        public int GetGroupSizeMin() => this.GetIntegerValue("GroupSizeMin", 0);
        public int GetGroupSizeMax() => this.GetIntegerValue("GroupSizeMax", 0);
        public int GetCandidateCountMin() => this.GetIntegerValue("CandidateCountMin", 0);
        public int GetCandidateCountMinInit() => this.GetIntegerValue("CandidateCountMinInit", 0);
        public int GetDemotePercentage() => this.GetIntegerValue("DemotePercentage", 0);
        public int GetPromotePercentage() => this.GetIntegerValue("PromotePercentage", 0);
        public bool GetDemoteEnabled() => this.GetBooleanValue("DemoteEnabled", 0);
        public bool GetPromoteEnabled() => this.GetBooleanValue("PromoteEnabled", 0);
        public int GetMatchmakingPenaltyStrengthDifference() => this.GetIntegerValue("MatchmakingPenaltyStrengthDifference", 0);
        public int GetMatchmakingPenaltyDefenseCountDifference() => this.GetIntegerValue("MatchmakingPenaltyDefenseCountDifference", 0);
        public int GetMatchmakingPenaltyPreviouslyAttacked() => this.GetIntegerValue("MatchmakingPenaltyPreviouslyAttacked", 0);
        public int GetMatchmakingPenaltyClanMember() => this.GetIntegerValue("MatchmakingPenaltyClanMember", 0);
        public int GetTH(int index) => this.GetClampedIntegerValue("TH", index);
        public int GetMaxLootGold(int index) => this.GetClampedIntegerValue("MaxLootGold", index);
        public int GetMaxLootElixir(int index) => this.GetClampedIntegerValue("MaxLootElixir", index);
        public int GetMaxLootDarkElixir(int index) => this.GetClampedIntegerValue("MaxLootDarkElixir", index);

        public int GetMaxLoot(LogicResourceData data, int townHallLevel)
        {
            for (int i = this.GetArraySize("TH") - 1; i >= 0; i--)
            {
                if (this.GetIntegerValue("TH", i) - 1 == townHallLevel)
                {
                    if (data == LogicDataTables.GetGoldData())
                    {
                        return this.GetMaxLootGold(i);
                    }

                    if (data == LogicDataTables.GetElixirData())
                    {
                        return this.GetMaxLootElixir(i);
                    }

                    return data == LogicDataTables.GetDarkElixirData() ? this.GetMaxLootDarkElixir(i) : 0;
                }
            }

            return 0;
        }

        public int GetMaxBattleCount() => this.GetIntegerValue("MaxBattleCount", 0);
        public LogicBattleModifierData GetBattleModifier() => this.m_battleModifier;
        public int GetTrophyFloor() => this.GetIntegerValue("TrophyFloor", 0);
        public int GetTopClanScore() => this.GetIntegerValue("TopClanScore", 0);
        public int GetMaxRankedPrestige() => this.GetIntegerValue("MaxRankedPrestige", 0);
    }
}
