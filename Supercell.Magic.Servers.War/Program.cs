namespace Supercell.Magic.Servers.War
{
    using System;
    using Supercell.Magic.Servers.War.Network.Message;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Util;

    internal class Program
    {
        private static void Main(string[] args)
        {
            ServerCore.Init(ServerCore.WAR, args);
            ServerWar.Init();
            ServerCore.Start(new WarMessageManager());

            Console.Title = string.Format("{0} - {1}", ServerUtil.GetServerName(ServerCore.Type), ServerCore.Id);
        }
    }
}