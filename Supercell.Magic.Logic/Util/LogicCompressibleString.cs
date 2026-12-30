using System;

using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Util
{
	public class LogicCompressibleString
	{
		private string s_stringValue;
		private byte[] m_compressedData;
		private int i_compressedLength;

		public void Destruct()
		{
			s_stringValue = null;
			m_compressedData = null;
			i_compressedLength = 0;
		}

		public void Decode(ByteStream stream)
		{
			if (stream.ReadBoolean())
			{
				i_compressedLength = stream.ReadBytesLength();
				m_compressedData = stream.ReadBytes(i_compressedLength, 900000);
			}
			else
			{
				s_stringValue = stream.ReadString(900000);
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			if (i_compressedLength > 0)
			{
				encoder.WriteBoolean(true);
				encoder.WriteBytes(m_compressedData, i_compressedLength);
			}
			else
			{
				encoder.WriteBoolean(false);
				encoder.WriteString(s_stringValue);
			}
		}

		public string Get()
		{
			return s_stringValue;
		}

		public void Set(string value)
		{
			Set(value, null);
		}

		public void Set(byte[] compressedBytes)
		{
			Set(null, compressedBytes);
		}

		public void Set(string value, byte[] compressedBytes)
		{
			s_stringValue = value;
			m_compressedData = null;
			i_compressedLength = compressedBytes?.Length ?? 0;

			if (i_compressedLength > 0)
			{
				m_compressedData = new byte[i_compressedLength];
				Buffer.BlockCopy(compressedBytes, 0, m_compressedData, 0, i_compressedLength);
			}
		}

		public int GetCompressedLength()
		{
			return i_compressedLength;
		}

		public bool IsCompressed()
		{
			return s_stringValue == null && i_compressedLength > 0;
		}

		public byte[] GetCompressed()
		{
			return m_compressedData;
		}

		public byte[] RemoveCompressed()
		{
			byte[] tmp = m_compressedData;
			m_compressedData = null;
			i_compressedLength = 0;
			return tmp;
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			if (s_stringValue != null)
			{
				jsonObject.Put("s", new LogicJSONString(s_stringValue));
			}

			if (m_compressedData != null)
			{
				jsonObject.Put("c", new LogicJSONString(Convert.ToBase64String(m_compressedData, 0, i_compressedLength)));
			}

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			LogicJSONString sString = jsonObject.GetJSONString("s");

			if (sString != null)
			{
				s_stringValue = sString.GetStringValue();
			}

			LogicJSONString cString = jsonObject.GetJSONString("c");

			if (cString != null)
			{
				m_compressedData = Convert.FromBase64String(cString.GetStringValue());
				i_compressedLength = m_compressedData.Length;
			}
		}
	}
}