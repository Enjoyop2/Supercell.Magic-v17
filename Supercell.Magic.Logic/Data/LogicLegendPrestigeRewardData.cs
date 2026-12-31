namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicLegendPrestigeRewardData : LogicData
    {
        public LogicLegendPrestigeRewardData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public int GetMinRank() => this.GetIntegerValue("MinRank", 0);
        public int GetPrestigeReward() => this.GetIntegerValue("PrestigeReward", 0);
    }
}
