namespace Supercell.Magic.Servers.Stream.Session.Message
{
    /// <summary>
    ///     Why a player does not come into a clan, in the numbers of the client (MessageManager::receiveMessage, 0x10064B360). It shows nothing for others.
    /// </summary>
    public enum AllianceInvitationFailure
    {
        GENERIC = 0,
        NO_RIGHTS = 2,
        NO_CASTLE = 3,
        ALREADY_IN_ALLIANCE = 4,
        ALREADY_HAS_AN_INVITE = 5,
        HAS_TOO_MANY_INVITES = 6
    }
}
