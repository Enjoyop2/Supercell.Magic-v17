namespace Supercell.Magic.Servers.Core.Capital
{
    using Supercell.Magic.Logic;

    public sealed class CapitalAttack
    {
        public long Player { get; set; }
        public string Name { get; set; }
        public long Replay { get; set; }
        public int District { get; set; }
        public int Start { get; set; }
        public int Stars { get; set; }
        public int Damage { get; set; }
        public int Gold { get; set; }
        public bool Destroyed { get; set; }

        /// <summary>Major, minor and content version of the game that recorded the replay. The first raids were saved without it.</summary>
        public int[] ReplayVersion { get; set; }

        public static int[] CurrentVersion => new[] { LogicVersion.MAJOR_VERSION, LogicVersion.MINOR_VERSION, ResourceManager.GetContentVersion() };

        public bool IsExpired(int now) => now - Start >= 300;
    }
}
