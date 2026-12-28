namespace Supercell.Magic.Servers.War.Logic
{
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;

    public sealed class WarReward
    {
        public int Gold { get; set; }
        public int Elixir { get; set; }
        public int DarkElixir { get; set; }
        public int CommonOre { get; set; }
        public int RareOre { get; set; }
        public int EpicOre { get; set; }

        public static WarReward Prize(int townHallLevel)
        {
            LogicTownhallLevelData row = LogicDataTables.GetTownHallLevel(townHallLevel);
            return new WarReward
            {
                Gold = row.GetWarPrizeResourceCap(), Elixir = row.GetWarPrizeResourceCap(),
                DarkElixir = row.GetWarPrizeDarkElixirCap(), CommonOre = row.GetWarPrizeCommonOreCap(),
                RareOre = row.GetWarPrizeRareOreCap(), EpicOre = row.GetWarPrizeEpicOreCap()
            };
        }

        internal void AddPrize(int townHallLevel, int result, int allianceLevel, int[] multipliers = null)
        {
            WarReward prize = Prize(townHallLevel);
            LogicGlobals globals = LogicDataTables.GetGlobals();
            int resources = result switch
            {
                1 => globals.GetAllianceWarLootBonusPercentWin(),
                0 => globals.GetAllianceWarLootBonusPercentLose(),
                _ => globals.GetAllianceWarLootBonusPercentDraw()
            };
            string suffix = result == 1 ? "WIN" : result == 0 ? "LOSE" : "DRAW";
            int ores = LogicDataTables.GetGlobalByName("ALLIANCE_WAR_ORE_LOOT_BONUS_PERCENT_" + suffix, null).GetNumberValue();
            if (multipliers != null)
            {
                int index = result == 1 ? 0 : result == 2 ? 1 : 2;
                resources *= multipliers[index];
                ores *= multipliers[index + 3];
            }
            int perk = allianceLevel > 0 ? LogicDataTables.GetAllianceLevel(allianceLevel).GetWarLootMultiplierPercent() : 100;
            int Award(int amount) => (int)((long)amount * resources * perk / 10000);

            this.Gold += Award(prize.Gold);
            this.Elixir += Award(prize.Elixir);
            this.DarkElixir += Award(prize.DarkElixir);
            this.CommonOre += prize.CommonOre * ores / 100;
            this.RareOre += prize.RareOre * ores / 100;
            this.EpicOre += prize.EpicOre * ores / 100;
        }

        public LogicWarLootAwardedCommand Command(long id, bool friendly)
        {
            LogicWarLootAwardedCommand command = new LogicWarLootAwardedCommand();
            command.SetGoldCount(this.Gold);
            command.SetElixirCount(this.Elixir);
            command.SetDarkElixirCount(this.DarkElixir);
            command.SetCommonOreCount(this.CommonOre);
            command.SetRareOreCount(this.RareOre);
            command.SetEpicOreCount(this.EpicOre);
            command.SetArrangedWar(friendly ? 1 : 0);
            command.SetWarInstanceId(id);
            return command;
        }
    }
}
