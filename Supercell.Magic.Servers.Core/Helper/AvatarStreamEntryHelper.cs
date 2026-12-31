namespace Supercell.Magic.Servers.Core.Helper
{
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public static class AvatarStreamEntryHelper
    {
        public static void Encode(ByteStream stream, AvatarStreamEntry entry)
        {
            if (entry.GetId() == null)
                entry.SetId(new LogicLong());

            entry.Encode(stream);
        }
    }
}
