namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Message.Scoring;

    public sealed class AllianceGamesRankingEntry : RankingEntry
    {
        public int GetValue36() => this.GetRankingValue36();
        public void SetValue36(int value) => this.SetRankingValue36(value);
    }
}
