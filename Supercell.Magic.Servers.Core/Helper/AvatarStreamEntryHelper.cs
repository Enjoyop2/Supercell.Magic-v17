namespace Supercell.Magic.Servers.Core.Helper
{
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public static class AvatarStreamEntryHelper
    {
        /// <summary>
        ///     Encodes an entry on its way to the Stream service. A new entry gets its id only when it is stored there, so until then it travels with an empty one.
        /// </summary>
        public static void Encode(ByteStream stream, AvatarStreamEntry entry)
        {
            if (entry.GetId() == null)
                entry.SetId(new LogicLong());

            entry.Encode(stream);
        }
    }
}
