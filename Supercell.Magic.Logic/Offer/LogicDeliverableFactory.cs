namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Titan.Debug;

    public static class LogicDeliverableFactory
    {
        public static LogicDeliverable CreateByType(int type)
        {
            switch (type)
            {
                case 1: return new LogicDeliverableResource();
                case 2: return new LogicDeliverableBuilding();
                case 3: return new LogicDeliverableDeco();
                case 4: return new LogicDeliverableSpecial();
                case 5: return new LogicDeliverableBundle();
                case 6: return new LogicDeliverableClanGift();
                case 7: return new LogicDeliverableScaledResource();

                case 8: return new LogicDeliverableBooster();
                case 9: return new LogicDeliverableSkin();
                case 10: return new LogicDeliverablePremiumPass();
                case 14: return new LogicDeliverableEventPass();
                case 18: return new LogicDeliverableEventPassMini();
                case 11: return new LogicDeliverableDiamonds();
                case 12: return new LogicDeliverableVillageBackground();
                case 13: return new LogicDeliverableBuildingPart();
                case 15: return new LogicDeliverableCharacterItem();
                case 17: return new LogicDeliverableVillagerApprentice();
                case 19: return new LogicDeliverableConsumable();
                case 20: return new LogicDeliverableRandomRewardBox();
                case 21: return new LogicDeliverableRewardBox();
                case 22: return new LogicDeliverableStarterPass();

                default:
                    Debugger.Warning("Unknown delivery type " + type);
                    return null;
            }
        }
    }
}