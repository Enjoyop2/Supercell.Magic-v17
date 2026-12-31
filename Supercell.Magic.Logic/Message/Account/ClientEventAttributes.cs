namespace Supercell.Magic.Logic.Message.Account
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Supercell.Magic.Titan.DataStream;

    public sealed class ClientEventAttributes : Dictionary<string, string>
    {
        public void Decode(ByteStream stream, int keyLimit, int valueLimit)
        {
            this.Clear();
            int count = Math.Min(stream.ReadVInt(), 32);
            for (int i = 0; i < count; i++)
            {
                string key = ReadStringReference(stream, keyLimit);
                this[key] = ReadStringReference(stream, valueLimit);
            }
        }

        public void Encode(ByteStream stream, int keyLimit, int valueLimit, bool isEventEntry = false)
        {
            int count = Math.Min(this.Count, 32);
            stream.WriteVInt(count);
            foreach (var pair in GetSortedEntries(this))
            {
                // Individual events cap the count but write every entry.
                if (!isEventEntry && count-- == 0)
                    break;

                WritePrefix(stream, pair.Key, keyLimit);
                WritePrefix(stream, pair.Value ?? string.Empty, valueLimit);
            }
        }

        // Sort full keys before truncation.
        internal static IEnumerable<KeyValuePair<string, string>> GetSortedEntries(Dictionary<string, string> entries)
        {
            return entries.OrderBy(pair => pair.Key, Comparer<string>.Create(CompareKeys));
        }

        // UTF-8 byte order follows Unicode scalar order.
        private static int CompareKeys(string left, string right)
        {
            var a = left.EnumerateRunes();
            var b = right.EnumerateRunes();
            while (true)
            {
                int x = a.MoveNext() ? a.Current.Value : 0;
                int y = b.MoveNext() ? b.Current.Value : 0;
                if (x != y || x == 0)
                    return x.CompareTo(y);
            }
        }

        internal static string ReadStringReference(ByteStream stream, int limit)
        {
            string value = stream.ReadStringReference(limit);
            int end = value.IndexOf('\0');
            return end < 0 ? value : value[..end];
        }

        // Limit in Unicode scalars, length in bytes.
        internal static void WritePrefix(ByteStream stream, string value, int limit)
        {
            int end = 0;
            foreach (Rune rune in value.EnumerateRunes())
            {
                if (rune.Value == 0 || limit-- == 0)
                    break;
                end += rune.Utf16SequenceLength;
            }

            stream.WriteStringReference(value[..end]);
        }
    }
}
