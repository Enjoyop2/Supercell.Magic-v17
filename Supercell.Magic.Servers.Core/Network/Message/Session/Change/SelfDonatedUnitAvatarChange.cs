namespace Supercell.Magic.Servers.Core.Network.Message.Session.Change
{
    // Clanmate donations have already reserved space on Stream. Only self-fills need a new reservation.
    public sealed class SelfDonatedUnitAvatarChange : AllianceUnitAddedAvatarChange
    {
        public override AvatarChangeType GetAvatarChangeType() => AvatarChangeType.SELF_DONATED_UNIT;
    }
}
