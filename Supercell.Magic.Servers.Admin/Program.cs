namespace Supercell.Magic.Servers.Admin
{
    using System;
    using Microsoft.AspNetCore;
    using Microsoft.AspNetCore.Hosting;
    using Supercell.Magic.Servers.Admin.Logic;
    using Supercell.Magic.Servers.Admin.Network.Message;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Settings;

    public class Program
    {
        public static IWebHostBuilder CreateWebHostBuilder(string[] args)
        {
            string urls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS");
            if (string.IsNullOrWhiteSpace(urls))
                urls = "http://127.0.0.1:5050";

            return WebHost.CreateDefaultBuilder(args)
                          .UseSetting("forwardedHeaders_enabled", "false")
                          .UseWebRoot(System.IO.Path.Combine(AppContext.BaseDirectory, "wwwroot"))
                          .UseUrls(urls)
                          .UseStartup<Startup>();
        }

        public static void Main(string[] args)
        {
            ServerCore.Init(0, args);
            ServerAdmin.Init();
            ServerCore.Start(new AdminMessageManager());

            if (EnvironmentSettings.Environment.Equals("prod", StringComparison.InvariantCultureIgnoreCase))
                ServerStatus.SetStatus(ServerStatusType.MAINTENANCE, 0, 0);

            Program.CreateWebHostBuilder(args).Build().Run();
        }
    }
}