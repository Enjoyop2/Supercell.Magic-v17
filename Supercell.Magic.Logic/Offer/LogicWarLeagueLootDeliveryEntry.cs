namespace Supercell.Magic.Logic.Offer
{
    /// <summary>The medals of a clan war league.</summary>
    public sealed class LogicWarLeagueLootDeliveryEntry : LogicResourcesDeliveryEntry
    {
        public override int GetDeliveryEntryType()
        {
            return 1;
        }
    }
}
