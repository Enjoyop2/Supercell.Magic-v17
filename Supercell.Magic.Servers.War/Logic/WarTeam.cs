namespace Supercell.Magic.Servers.War.Logic
{
    using System.Collections.Generic;

    public sealed class WarTeam
    {
        public long ClanId { get; set; }
        public string Name { get; set; }
        public long EditorId { get; set; }
        public int EditingUntil { get; set; }
        public bool Locked { get; set; }
        public int Result { get; set; } = -1;
        public int Experience { get; set; }
        public int Badge { get; set; }
        public int Level { get; set; }
        public HashSet<long> LeagueRoster { get; set; }
        public List<WarParticipant> Members { get; set; } = new();
    }
}
