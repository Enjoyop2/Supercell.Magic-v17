namespace Supercell.Magic.Logic.Offer
{
    /// <summary>The raid medals of a defended clan capital.</summary>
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
