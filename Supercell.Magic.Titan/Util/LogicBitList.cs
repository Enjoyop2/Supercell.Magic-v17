namespace Supercell.Magic.Titan.Util
{
    using System;
    using System.Numerics;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public class LogicBitList
    {
        private int[] m_words;
        private int m_setBitCount;

        public LogicBitList(int bitCount)
        {
            this.m_words = new int[LogicBitList.GetWordCount(bitCount)];
        }

        private static int GetWordCount(int bitCount)
        {
            return (bitCount + 31) >> 5;
        }

        public bool Get(int index)
        {
            return ((this.m_words[index >> 5] >> index) & 1) != 0;
        }

        public void Set(int index, bool value)
        {
            if (this.Get(index) != value)
            {
                this.m_words[index >> 5] ^= 1 << index;
                this.m_setBitCount += value ? 1 : -1;
            }
        }

        public int GetSetBitCount()
        {
            return this.m_setBitCount;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            for (int i = 0; i < this.m_words.Length; i++)
            {
                encoder.WriteInt(this.m_words[i]);
            }
        }

        public void Decode(ByteStream stream)
        {
            for (int i = 0; i < this.m_words.Length; i++)
            {
                this.m_words[i] = stream.ReadInt();
            }

            this.CountSetBits();
        }

        public LogicJSONObject WriteToJSON()
        {
            LogicJSONArray wordArray = new LogicJSONArray(this.m_words.Length);

            for (int i = 0; i < this.m_words.Length; i++)
            {
                wordArray.Add(new LogicJSONNumber(this.m_words[i]));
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
            this.m_words = new int[LogicBitList.GetWordCount(bitCount)];

            for (int i = 0; wordArray != null && i < wordArray.Size() && i < this.m_words.Length; i++)
            {
                this.m_words[i] = wordArray.Get(i) is LogicJSONNumber word ? word.GetIntValue() : 0;
            }

            this.CountSetBits();
        }

        private void CountSetBits()
        {
            this.m_setBitCount = 0;

            for (int i = 0; i < this.m_words.Length; i++)
            {
                this.m_setBitCount += BitOperations.PopCount((uint) this.m_words[i]);
            }
        }
    }
}
