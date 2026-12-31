namespace Supercell.Magic.Logic.Offer
{
    public sealed class LogicCapitalRaidDefenseRewardDeliveryEntry : LogicResourcesDeliveryEntry
    {
        public LogicCapitalRaidDefenseRewardDeliveryEntry() : base(4)
        {
        }

        public override int GetDeliveryEntryType()
        {
            return 6;
        }
    }
}
