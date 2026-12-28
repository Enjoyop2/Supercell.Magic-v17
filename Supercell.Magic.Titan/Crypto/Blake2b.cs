namespace Supercell.Magic.Titan.Crypto
{
    using System;
    using System.Buffers.Binary;
    using System.Numerics;

    /// <summary>BLAKE2b without a key: blake2b_init, blake2b_update and blake2b_final of the client.</summary>
    public class Blake2b
    {
        private const int BLOCK_SIZE = 128;
        private const int ROUNDS = 12;
        private const int MAX_HASH_SIZE = 64;

        private static readonly ulong[] IV =
        {
            0x6A09E667F3BCC908, 0xBB67AE8584CAA73B, 0x3C6EF372FE94F82B, 0xA54FF53A5F1D36F1,
            0x510E527FADE682D1, 0x9B05688C2B3E6C1F, 0x1F83D9ABFB41BD6B, 0x5BE0CD19137E2179
        };

        private static readonly byte[][] SIGMA =
        {
            new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 },
            new byte[] { 14, 10, 4, 8, 9, 15, 13, 6, 1, 12, 0, 2, 11, 7, 5, 3 },
            new byte[] { 11, 8, 12, 0, 5, 2, 15, 13, 10, 14, 3, 6, 7, 1, 9, 4 },
            new byte[] { 7, 9, 3, 1, 13, 12, 11, 14, 2, 6, 5, 10, 4, 0, 15, 8 },
            new byte[] { 9, 0, 5, 7, 2, 4, 10, 15, 14, 1, 11, 12, 6, 8, 3, 13 },
            new byte[] { 2, 12, 6, 10, 0, 11, 8, 3, 4, 13, 7, 5, 15, 14, 1, 9 },
            new byte[] { 12, 5, 1, 15, 14, 13, 4, 10, 0, 7, 6, 3, 9, 2, 8, 11 },
            new byte[] { 13, 11, 7, 14, 12, 1, 3, 9, 5, 0, 15, 4, 8, 6, 2, 10 },
            new byte[] { 6, 15, 14, 9, 11, 3, 0, 8, 12, 2, 13, 7, 1, 4, 10, 5 },
            new byte[] { 10, 2, 8, 4, 7, 6, 1, 5, 15, 11, 9, 14, 3, 12, 13, 0 }
        };

        private readonly int m_hashSize;
        private readonly ulong[] m_hash;
        private readonly byte[] m_block;

        private int m_blockLength;
        private ulong m_length;

        public Blake2b(int hashSize)
        {
            if (hashSize < 1 || hashSize > Blake2b.MAX_HASH_SIZE)
                throw new ArgumentOutOfRangeException(nameof(hashSize));

            this.m_hashSize = hashSize;
            this.m_hash = (ulong[]) Blake2b.IV.Clone();
            this.m_hash[0] ^= 0x01010000UL ^ (ulong) hashSize;
            this.m_block = new byte[Blake2b.BLOCK_SIZE];
        }

        public void Update(ReadOnlySpan<byte> data)
        {
            while (data.Length > 0)
            {
                // The last block is compressed by Final, so a full block waits here for more data.
                if (this.m_blockLength == Blake2b.BLOCK_SIZE)
                {
                    this.Compress(false);
                    this.m_blockLength = 0;
                }

                int count = Math.Min(Blake2b.BLOCK_SIZE - this.m_blockLength, data.Length);

                data.Slice(0, count).CopyTo(this.m_block.AsSpan(this.m_blockLength));
                data = data.Slice(count);

                this.m_blockLength += count;
                this.m_length += (ulong) count;
            }
        }

        public byte[] Final()
        {
            Array.Clear(this.m_block, this.m_blockLength, Blake2b.BLOCK_SIZE - this.m_blockLength);
            this.Compress(true);

            Span<byte> hash = stackalloc byte[Blake2b.MAX_HASH_SIZE];

            for (int i = 0; i < this.m_hash.Length; i++)
                BinaryPrimitives.WriteUInt64LittleEndian(hash.Slice(i * 8), this.m_hash[i]);

            return hash.Slice(0, this.m_hashSize).ToArray();
        }

        private void Compress(bool last)
        {
            Span<ulong> m = stackalloc ulong[16];
            Span<ulong> v = stackalloc ulong[16];

            for (int i = 0; i < 16; i++)
                m[i] = BinaryPrimitives.ReadUInt64LittleEndian(this.m_block.AsSpan(i * 8));

            this.m_hash.CopyTo(v);
            Blake2b.IV.CopyTo(v.Slice(8));

            v[12] ^= this.m_length;

            if (last)
                v[14] = ~v[14];

            for (int i = 0; i < Blake2b.ROUNDS; i++)
            {
                byte[] s = Blake2b.SIGMA[i % Blake2b.SIGMA.Length];

                Blake2b.Mix(ref v[0], ref v[4], ref v[8], ref v[12], m[s[0]], m[s[1]]);
                Blake2b.Mix(ref v[1], ref v[5], ref v[9], ref v[13], m[s[2]], m[s[3]]);
                Blake2b.Mix(ref v[2], ref v[6], ref v[10], ref v[14], m[s[4]], m[s[5]]);
                Blake2b.Mix(ref v[3], ref v[7], ref v[11], ref v[15], m[s[6]], m[s[7]]);
                Blake2b.Mix(ref v[0], ref v[5], ref v[10], ref v[15], m[s[8]], m[s[9]]);
                Blake2b.Mix(ref v[1], ref v[6], ref v[11], ref v[12], m[s[10]], m[s[11]]);
                Blake2b.Mix(ref v[2], ref v[7], ref v[8], ref v[13], m[s[12]], m[s[13]]);
                Blake2b.Mix(ref v[3], ref v[4], ref v[9], ref v[14], m[s[14]], m[s[15]]);
            }

            for (int i = 0; i < this.m_hash.Length; i++)
                this.m_hash[i] ^= v[i] ^ v[i + 8];
        }

        private static void Mix(ref ulong a, ref ulong b, ref ulong c, ref ulong d, ulong x, ulong y)
        {
            a += b + x;
            d = BitOperations.RotateRight(d ^ a, 32);
            c += d;
            b = BitOperations.RotateRight(b ^ c, 24);
            a += b + y;
            d = BitOperations.RotateRight(d ^ a, 16);
            c += d;
            b = BitOperations.RotateRight(b ^ c, 63);
        }
    }
}
