namespace Supercell.Magic.Servers.War.Logic
{
    using System.Collections.Generic;

    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance.War;

    public sealed class WarParticipant
    {
        public long ClanId { get; set; }
        public long AvatarId { get; set; }
        public string Name { get; set; }
        public int TownHallLevel { get; set; }
        public int CastleLevel { get; set; }
        public int CastleCapacity { get; set; }
        public int Strength { get; set; }
        public WarReward Reward { get; set; } = new();
        public string Notes { get; set; }
        public long EditorId { get; set; }
        public List<long> Calls { get; set; } = new();
        public string Snapshot { get; set; }
        public List<WarDonation> Reservations { get; set; } = new();
        public List<WarDonation> Donations { get; set; } = new();

        public AllianceWarMemberEntry Castle()
        {
            AllianceWarMemberEntry entry = new AllianceWarMemberEntry();
            entry.SetAvatarId(this.AvatarId);
            entry.SetCastleLevel(this.CastleLevel);
            entry.SetCastleTotalCapacity(this.CastleCapacity);
            foreach (WarDonation donation in this.Donations)
                entry.AddDonation(donation.DonorId, (LogicCharacterData)LogicDataTables.GetDataById(donation.UnitId), donation.Level);
            return entry;
        }
    }
}
