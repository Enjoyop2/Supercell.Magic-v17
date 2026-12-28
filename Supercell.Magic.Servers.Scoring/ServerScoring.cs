namespace Supercell.Magic.Servers.Scoring
{
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Scoring.Logic;

    public static class ServerScoring
    {
        public static DocumentDatabase GameDatabase { get; private set; }
        public static DocumentDatabase AllianceDatabase { get; private set; }
        public static DocumentDatabase SeasonDatabase { get; private set; }

        public static void Init()
        {
            ServerScoring.GameDatabase = new DocumentDatabase("magic-players", "game");
            ServerScoring.AllianceDatabase = new DocumentDatabase("magic-alliances", "data");
            ServerScoring.SeasonDatabase = new DocumentDatabase("magic-seasons", "season");

            ScoringManager.Init();
        }
    }
}