namespace Supercell.Magic.Servers.War
{
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.War.Logic;

    public static class ServerWar
    {
        private static DocumentDatabase s_clans;
        private static DocumentDatabase s_players;
        public static WarStore Wars { get; private set; }

        public static void Init()
        {
            Wars = new WarStore();
            s_clans = new DocumentDatabase("magic-alliances", "data");
            s_players = new DocumentDatabase("magic-players", "game");
        }

        public static AllianceDocument GetClan(long id)
        {
            var result = s_clans.Get(id).GetAwaiter().GetResult();
            return result.Success ? ServerDocument.Load<AllianceDocument>(result.Value) : null;
        }

        internal static AllianceDocument GetPlayerClan(long avatarId)
        {
            var result = s_players.Get(avatarId).GetAwaiter().GetResult();
            if (!result.Success)
                return null;

            var player = ServerDocument.Load<GameDocument>(result.Value).LogicClientAvatar;
            return player.IsInAlliance() ? GetClan(player.GetAllianceId()) : null;
        }
    }
}
