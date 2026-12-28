namespace Supercell.Magic.Logic.Message.Alliance.War.Event
{
    public static class WarStreamEntryFactory
    {
        public static WarStreamEntry CreateWarStreamEntryByType(int type)
        {
            switch (type)
            {
                case WarStreamEntry.WAR_STREAM_ENTRY_TYPE_BATTLE_REPORT:
                    return new BattleReportWarStreamEntry();
                default:
                    return null;
            }
        }
    }
}