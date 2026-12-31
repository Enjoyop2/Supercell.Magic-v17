namespace Supercell.Magic.Titan.Util
{
    /// <summary>The unordered set of the client. A new value comes first, but behind others if they share its bucket.</summary>
    public class LogicHashSet
    {
        private LogicArrayList<int> m_items = new LogicArrayList<int>();
        private int m_bucketCount;

        public int this[int index]
        {
            get
            {
                return this.m_items[index];
            }
        }

        public bool Add(int value)
        {
            if (this.m_items.IndexOf(value) != -1)
            {
                return false;
            }

            if (this.m_items.Size() == this.m_bucketCount)
            {
                this.Rehash();
            }

            int index = this.GetFirstIndex(this.GetBucket(value));
            this.m_items.Add(index != -1 ? index : 0, value);

            return true;
        }

        public int Size()
        {
            return this.m_items.Size();
        }

        public void Clear()
        {
            this.m_items.Clear();
        }

        // Keeps the order, but moves every value to the start of its bucket.
        private void Rehash()
        {
            LogicArrayList<int> items = this.m_items;

            this.m_items = new LogicArrayList<int>(items.Size() + 1);
            this.m_bucketCount = LogicHashSet.GetNextPrime(2 * this.m_bucketCount + 1);

            for (int i = 0; i < items.Size(); i++)
            {
                int bucket = this.GetBucket(items[i]);
                int index = i != 0 && this.GetBucket(this.m_items[i - 1]) == bucket ? -1 : this.GetFirstIndex(bucket);

                this.m_items.Add(index != -1 ? index : i, items[i]);
            }
        }

        private int GetBucket(int value)
        {
            return (int) ((ulong) value % (ulong) this.m_bucketCount);
        }

        private int GetFirstIndex(int bucket)
        {
            for (int i = 0; i < this.m_items.Size(); i++)
            {
                if (this.GetBucket(this.m_items[i]) == bucket)
                {
                    return i;
                }
            }

            return -1;
        }

        private static int GetNextPrime(int value)
        {
            for (int i = 2; i * i <= value; i++)
            {
                if (value % i == 0)
                {
                    value += 1;
                    i = 1;
                }
            }

            return value < 2 ? 2 : value;
        }
    }
}
