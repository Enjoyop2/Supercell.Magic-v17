namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    public class DeviceLinkedStreamEntry : AvatarStreamEntry
    {
        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return AvatarStreamEntryType.DEVICE_LINKED;
        }
    }
}
