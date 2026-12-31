namespace Supercell.Magic.Servers.Capital
{
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;

    public static class ServerCapital
    {
        private static DocumentDatabase s_clans;
        private static DocumentDatabase s_players;

        public static void Init()
        {
            s_clans = new DocumentDatabase("magic-alliances", "data");
            s_players = new DocumentDatabase("magic-players", "game");
        }

        internal static AllianceDocument Clan(long id)
        {
            var result = s_clans.Get(id).GetAwaiter().GetResult();
            return result.Success ? ServerDocument.Load<AllianceDocument>(result.Value) : null;
        }

        internal static GameDocument Player(long id)
        {
            var result = s_players.Get(id).GetAwaiter().GetResult();
            return result.Success ? ServerDocument.Load<GameDocument>(result.Value) : null;
        }
    }
}
