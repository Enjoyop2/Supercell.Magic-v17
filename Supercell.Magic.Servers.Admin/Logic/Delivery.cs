namespace Supercell.Magic.Servers.Admin.Logic
{
    public sealed class Delivery
    {
        public string Kind { get; set; }
        public int Item { get; set; }
        public long Amount { get; set; } = 1;
        public string Name { get; set; }
    }
}
