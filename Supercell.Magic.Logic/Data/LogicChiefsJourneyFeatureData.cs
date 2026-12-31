namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicChiefsJourneyFeatureData : LogicData
    {
        public LogicChiefsJourneyFeatureData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetSprite() => this.GetValue("Sprite", 0);
        public int GetDestination() => this.GetIntegerValue("Destination", 0);
        public int GetUnlockedTownHall() => this.GetIntegerValue("UnlockedTownHall", 0);
        public int GetExplicitPriority() => this.GetIntegerValue("ExplicitPriority", 0);
        public string GetLinkedData() => this.GetValue("LinkedData", 0);
    }
}
