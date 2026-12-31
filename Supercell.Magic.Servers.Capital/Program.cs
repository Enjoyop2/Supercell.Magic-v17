namespace Supercell.Magic.Servers.Capital
{
    using System;
    using Supercell.Magic.Servers.Capital.Network.Message;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Util;

    internal class Program
    {
        private static void Main(string[] args)
        {
            ServerCore.Init(ServerCore.CAPITAL, args);
            ServerCapital.Init();
            ServerCore.Start(new CapitalMessageManager());

            Console.Title = string.Format("{0} - {1}", ServerUtil.GetServerName(ServerCore.Type), ServerCore.Id);
        }
    }
}