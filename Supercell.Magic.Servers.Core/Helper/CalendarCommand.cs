namespace Supercell.Magic.Servers.Core.Helper
{
    using System.Runtime.CompilerServices;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Util;

    // v17 exposes the compressed payload only through the native codec.
    public static class CalendarCommand
    {
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_compressedEvents")]
        private static extern ref LogicCompressedString Events(LogicUpdateCalendarEventsCommand command);
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_compressedData")]
        private static extern ref byte[] Data(LogicCompressedString value);
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_compressedLength")]
        private static extern ref int Length(LogicCompressedString value);

        public static void Set(LogicUpdateCalendarEventsCommand command, byte[] bytes)
        {
            var compressed = new LogicCompressedString();
            Data(compressed) = bytes;
            Length(compressed) = bytes.Length;
            Events(command) = compressed;
        }

        public static string Read(LogicUpdateCalendarEventsCommand command) => Events(command)?.Uncompress();
    }
}
