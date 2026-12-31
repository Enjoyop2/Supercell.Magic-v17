namespace Supercell.Magic.Servers.Stream
{
    using Supercell.Magic.Servers.Stream.Logic;
    using Supercell.Magic.Servers.Stream.Session;

    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Util;

    public static class ServerStream
    {
        public static DocumentDatabase AllianceDatabase { get; private set; }
        public static DocumentDatabase StreamDatabase { get; private set; }

        public static void Init()
        {
            ServerStream.AllianceDatabase = new DocumentDatabase("magic-alliances", "data");
            ServerStream.StreamDatabase = new DocumentDatabase("magic-streams", "stream");

            AllianceManager.Init();
            StreamManager.Init();
            AllianceSessionManager.Init();
            WordCensorUtil.Init();
        }
    }
}