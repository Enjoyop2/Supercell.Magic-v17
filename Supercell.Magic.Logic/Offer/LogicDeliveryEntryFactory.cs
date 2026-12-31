namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Titan.Debug;

    public static class LogicDeliveryEntryFactory
    {
        public static LogicDeliveryEntry CreateByType(int type)
        {
            switch (type)
            {
                case 1: return new LogicWarLeagueLootDeliveryEntry();
                case 2: return new LogicResourcesDeliveryEntry();
                case 3: return new LogicDeliverableBundleDeliveryEntry();
                case 4: return new LogicXpDeliveryEntry();
                case 5: return new LogicCapitalRaidRewardDeliveryEntry();
                case 6: return new LogicCapitalRaidDefenseRewardDeliveryEntry();
                case 7: return new LogicSpellFactoryDeliveryEntry();
                case 8: return new LogicBuilderBaseAttackLootDeliveryEntry();

                default:
                    Debugger.Warning("Unknown delivery type " + type);
                    return null;
            }
        }
    }
}
