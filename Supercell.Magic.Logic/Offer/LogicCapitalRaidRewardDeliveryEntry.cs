namespace Supercell.Magic.Logic.Offer
{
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
