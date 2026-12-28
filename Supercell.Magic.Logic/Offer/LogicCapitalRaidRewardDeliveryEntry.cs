namespace Supercell.Magic.Logic.Offer
{
    /// <summary>The raid medals of an attacker.</summary>
    public sealed class LogicCapitalRaidRewardDeliveryEntry : LogicResourcesDeliveryEntry
    {
        public LogicCapitalRaidRewardDeliveryEntry() : base(4)
        {
        }

        public override int GetDeliveryEntryType()
        {
            return 5;
        }
    }
}
