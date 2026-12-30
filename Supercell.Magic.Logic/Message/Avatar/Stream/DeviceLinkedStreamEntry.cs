namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class DeviceLinkedStreamEntry : AvatarStreamEntry
	{
		public override AvatarStreamEntryType GetStreamEntryType() =>
			AvatarStreamEntryType.DEVICE_LINKED;
	}
}