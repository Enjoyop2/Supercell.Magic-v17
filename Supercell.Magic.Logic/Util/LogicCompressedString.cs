namespace Supercell.Magic.Logic.Util
{
    using System.IO;
    using System.IO.Compression;
    using System.Text;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>A string that travels only compressed: its length as little endian int, then the zlib data.</summary>
    public class LogicCompressedString
    {
        private byte[] m_compressedData;
        private int m_compressedLength;

        public LogicCompressedString()
        {
            this.m_compressedLength = -1;
        }

        public void Decode(ByteStream stream)
        {
            this.m_compressedLength = stream.ReadBytesLength();
            this.m_compressedData = stream.ReadBytes(this.m_compressedLength, 900000);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBytes(this.m_compressedData, this.m_compressedLength);
        }

        public string Uncompress()
        {
            if (this.m_compressedLength < 4)
            {
                return null;
            }

            using (MemoryStream input = new MemoryStream(this.m_compressedData, 4, this.m_compressedLength - 4))
            using (ZLibStream zlibStream = new ZLibStream(input, CompressionMode.Decompress))
            using (MemoryStream output = new MemoryStream())
            {
                try
                {
                    zlibStream.CopyTo(output);
                }
                catch (InvalidDataException)
                {
                    return null;
                }

                return Encoding.UTF8.GetString(output.GetBuffer(), 0, (int) output.Length);
            }
        }
    }
}
