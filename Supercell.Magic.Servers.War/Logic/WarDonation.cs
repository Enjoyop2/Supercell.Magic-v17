namespace Supercell.Magic.Servers.War.Logic
{
    public sealed class WarDonation
    {
        public long DonorId { get; set; }
        public long Token { get; set; }
        public int Expires { get; set; }
        public int UnitId { get; set; }
        public int Level { get; set; }
    }
}
