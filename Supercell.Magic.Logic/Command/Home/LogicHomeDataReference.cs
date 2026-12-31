namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;

    internal static class LogicHomeDataReference
    {
        // Decoding can precede table loading.
        internal static bool IsValid(int globalId, int table = -1)
        {
            int index = GlobalID.GetClassID(globalId) - 1;
            if ((uint) index >= LogicDataTables.TABLE_COUNT || index == 90 || index == 111 || table >= 0 && index != table)
                return false;

            return LogicDataTables.GetTable((LogicDataType) index) == null || LogicDataTables.GetDataById(globalId) != null;
        }
    }
}
