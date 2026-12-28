namespace Supercell.Magic.Logic.Calendar
{
    /// <summary>What an event takes off a time and a cost. The native name of the base class is not known.</summary>
    public abstract class LogicDiscountConf
    {
        public abstract int GetDiscountPercentageTime();
        public abstract int GetDiscountPercentageCost();
    }
}
