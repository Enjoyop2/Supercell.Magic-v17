using System;
using System.Numerics;

using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Titan.Util
{
	public class LogicBitList
	{
		private int[] m_words;
		private int m_setBitCount;

		public LogicBitList(int bitCount)
		{
			m_words = new int[LogicBitList.GetWordCount(bitCount)];
		}

		private static int GetWordCount(int bitCount)
		{
			return (bitCount + 31) >> 5;
		}

		public bool Get(int index)
		{
			return ((m_words[index >> 5] >> index) & 1) != 0;
		}

		public void Set(int index, bool value)
		{
			if (Get(index) != value)
			{
				m_words[index >> 5] ^= 1 << index;
				m_setBitCount += value ? 1 : -1;
			}
		}

		public int GetSetBitCount()
		{
			return m_setBitCount;
		}

		public void Encode(ChecksumEncoder encoder)
		{
			for (int i = 0; i < m_words.Length; i++)
			{
				encoder.WriteInt(m_words[i]);
			}
		}

		public void Decode(ByteStream stream)
		{
			for (int i = 0; i < m_words.Length; i++)
			{
				m_words[i] = stream.ReadInt();
			}

			CountSetBits();
		}

		public LogicJSONObject WriteToJSON()
		{
			LogicJSONArray wordArray = new LogicJSONArray(m_words.Length);

			for (int i = 0; i < m_words.Length; i++)
			{
				wordArray.Add(new LogicJSONNumber(m_words[i]));
			}

			LogicJSONObject jsonObject = new LogicJSONObject();
			jsonObject.Put("bits", wordArray);
			return jsonObject;
		}

		public void ReadFromJSON(LogicJSONObject jsonObject, int bitCount)
		{
			if (jsonObject == null)
			{
				return;
			}

			LogicJSONArray wordArray = jsonObject.GetJSONArray("bits");
			m_words = new int[LogicBitList.GetWordCount(bitCount)];

			for (int i = 0; wordArray != null && i < wordArray.Size() && i < m_words.Length; i++)
			{
				m_words[i] = wordArray.Get(i) is LogicJSONNumber word ? word.GetIntValue() : 0;
			}

			CountSetBits();
		}

		private void CountSetBits()
		{
			m_setBitCount = 0;

			for (int i = 0; i < m_words.Length; i++)
			{
				m_setBitCount += BitOperations.PopCount((uint)m_words[i]);
			}
		}
	}
}