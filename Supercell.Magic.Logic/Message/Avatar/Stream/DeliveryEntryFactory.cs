namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Logic.Offer;

    internal static class DeliveryEntryFactory
    {
        internal static LogicDeliveryEntry CreateByType(int type)
        {
            return type switch
            {
                7 => new SpellFactoryDeliveryEntry(),
                10 => new StarBonusDeliveryEntry(),
                _ => LogicDeliveryEntryFactory.CreateByType(type)
            };
        }
    }
}
