namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    public enum AllianceEventStreamEntryType
    {
        KICKED = 1,
        ACCEPTED,
        JOINED,
        LEFT,
        PROMOTED,
        DEMOTED,
        STARTED_WAR,
        CANCELLED_WAR,
        WAR_NO_MATCH_FOUND,
        CHANGED_SETTINGS,
        CANCELLED_ARRANGED_WAR,
        NAME_CHANGED,
        STARTED_WAR_LEAGUE,
        CANCELLED_WAR_LEAGUE,
        PROMOTED_AUTOMATICALLY,
        CHANGED_SETTINGS_PLAYERS_LEFT
    }
}
