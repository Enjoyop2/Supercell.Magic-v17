namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;

    /// <summary>
    ///     v17.360.13 ILogicTraderCycle: what the trader sells now. The active free items come first, then the offers for gems,
    ///     the special offers for gems and the offers for raid medals.
    /// </summary>
    public interface ILogicTraderCycle
    {
        int GetCycleId();

        int GetItemCount();

        /// <summary>Section 1 are the special offers and section 2 the offers for raid medals.</summary>
        int GetSectionStartingIndex(int section);

        LogicData GetItem(int index);

        int GetItemCount(int index);

        int GetItemTotalAvailableBuys(int index);

        int GetItemCost(int index, int boughtCount);

        /// <returns>-1 for an item that is not free</returns>
        int GetFreeItemIndex(int index);
    }
}
