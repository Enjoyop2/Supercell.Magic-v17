namespace Supercell.Magic.Servers.Core.Network.Message.Session.Change
{
    // Stream already reserved clan donations.
    public sealed class SelfDonatedUnitAvatarChange : AllianceUnitAddedAvatarChange
    {
        public override AvatarChangeType GetAvatarChangeType() => AvatarChangeType.SELF_DONATED_UNIT;
    }
}
