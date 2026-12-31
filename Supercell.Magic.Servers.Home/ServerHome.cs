namespace Supercell.Magic.Servers.Home
{
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Home.Cluster;
    using Supercell.Magic.Servers.Home.Logic;

    public static class ServerHome
    {
        public static void Init()
        {
            HomeResourceManager.Init();
            WordCensorUtil.Init();
            GameModeClusterManager.Init();
        }
    }
}