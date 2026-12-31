namespace Supercell.Magic.Servers.Core.Database
{
    public sealed class ViewQuery
    {
        public long? PlayerId { get; init; }
        public string Country { get; init; }
        public int? RegionId { get; init; }
        public long? LeagueInstanceId { get; init; }
        public long? LeagueSeason { get; init; }
        public int? TownHallLevel { get; init; }
        public bool ByLeagueTier { get; init; }
        public long? IncludeRankOf { get; init; }
        public bool LegendsOnly { get; init; }

        public string DesignDoc { get; private set; }
        public string ViewName { get; private set; }
        public bool IsDescending { get; private set; }
        public int LimitCount { get; private set; } = 200;

        public ViewQuery From(string designDoc, string viewName)
        {
            this.DesignDoc = designDoc;
            this.ViewName = viewName;
            return this;
        }

        public ViewQuery Desc()
        {
            this.IsDescending = true;
            return this;
        }

        public ViewQuery Asc()
        {
            this.IsDescending = false;
            return this;
        }

        public ViewQuery Limit(int limit)
        {
            this.LimitCount = limit;
            return this;
        }
    }
}
