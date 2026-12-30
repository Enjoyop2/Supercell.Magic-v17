using System.IO;
using System.IO.Compression;
using System.Text;

using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Util
{
	/// <summary>A string that travels only compressed: its length as little endian int, then the zlib data.</summary>
	public class LogicCompressedString
	{
		private byte[] m_compressedData;
		private int m_compressedLength;

		public LogicCompressedString()
		{
			m_compressedLength = -1;
		}

		public void Decode(ByteStream stream)
		{
			m_compressedLength = stream.ReadBytesLength();
			m_compressedData = stream.ReadBytes(m_compressedLength, 900000);
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteBytes(m_compressedData, m_compressedLength);
		}

		public string Uncompress()
		{
			if (m_compressedLength < 4)
			{
				return null;
			}

			using (MemoryStream input = new MemoryStream(m_compressedData, 4, m_compressedLength - 4))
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

				return Encoding.UTF8.GetString(output.GetBuffer(), 0, (int)output.Length);
			}
		}
	}
}