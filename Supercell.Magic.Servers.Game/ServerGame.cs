namespace Supercell.Magic.Servers.Game
{
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Game.Logic;
    using Supercell.Magic.Servers.Game.Logic.Live;
    using Supercell.Magic.Servers.Game.Session;

    public static class ServerGame
    {
        public static DocumentDatabase GameDatabase { get; private set; }

        public static void Init()
        {
            ServerGame.GameDatabase = new DocumentDatabase("magic-players", "game");

            GameResourceManager.Init();
            GameMatchmakingManager.Init();
            GameAvatarManager.Init();
            GameSessionManager.Init();
            LiveReplayManager.Init();
            GameBaseGenerator.Init();
            WordCensorUtil.Init();
        }
    }
}