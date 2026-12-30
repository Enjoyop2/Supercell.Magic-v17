using Supercell.Magic.Servers.Core.Util;
using Supercell.Magic.Servers.Home.Cluster;
using Supercell.Magic.Servers.Home.Logic;

namespace Supercell.Magic.Servers.Home
{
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