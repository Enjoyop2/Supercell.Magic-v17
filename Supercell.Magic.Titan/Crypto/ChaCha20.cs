namespace Supercell.Magic.Titan.Crypto
{
    using System;
    using System.Buffers.Binary;
    using System.Numerics;

    /// <summary>
    /// The stream cipher of the client. Its symbols say "xsalsa20", but the code is ChaCha with fewer rounds than the standard:
    /// 18 to derive the key of a packet (0x1001BEAF8) and 16 for the stream (crypto_stream_chacha20_xor).
    /// </summary>
    public static class ChaCha20
    {
        private const int BLOCK_SIZE = 64;
        private const int DERIVE_ROUNDS = 18;
        private const int STREAM_ROUNDS = 16;

        /// <summary>Derives the key of a packet from the first 16 bytes of its nonce (HChaCha).</summary>
        public static void DeriveKey(Span<byte> output, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> key)
        {
            Span<uint> state = stackalloc uint[16];

            ChaCha20.InitState(state, key);

            for (int i = 0; i < 4; i++)
                state[12 + i] = BinaryPrimitives.ReadUInt32LittleEndian(nonce.Slice(i * 4));

            ChaCha20.Permute(state, ChaCha20.DERIVE_ROUNDS);

            for (int i = 0; i < 4; i++)
            {
                BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(i * 4), state[i]);
                BinaryPrimitives.WriteUInt32LittleEndian(output.Slice(16 + i * 4), state[12 + i]);
            }
        }

        /// <summary>Encrypts or decrypts the data in place. The nonce has 8 bytes and the block counter starts at zero.</summary>
        public static void Xor(Span<byte> data, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> key)
        {
            Span<uint> state = stackalloc uint[16];
            Span<uint> block = stackalloc uint[16];
            Span<byte> stream = stackalloc byte[ChaCha20.BLOCK_SIZE];

            ChaCha20.InitState(state, key);

            state[14] = BinaryPrimitives.ReadUInt32LittleEndian(nonce);
            state[15] = BinaryPrimitives.ReadUInt32LittleEndian(nonce.Slice(4));

            while (data.Length > 0)
            {
                state.CopyTo(block);
                ChaCha20.Permute(block, ChaCha20.STREAM_ROUNDS);

                for (int i = 0; i < 16; i++)
                    BinaryPrimitives.WriteUInt32LittleEndian(stream.Slice(i * 4), block[i] + state[i]);

                int count = Math.Min(ChaCha20.BLOCK_SIZE, data.Length);

                for (int i = 0; i < count; i++)
                    data[i] ^= stream[i];

                data = data.Slice(count);

                if (++state[12] == 0)
                    state[13] += 1;
            }
        }

        private static void InitState(Span<uint> state, ReadOnlySpan<byte> key)
        {
            state.Clear();

            // "expand 32-byte k"
            state[0] = 0x61707865;
            state[1] = 0x3320646E;
            state[2] = 0x79622D32;
            state[3] = 0x6B206574;

            for (int i = 0; i < 8; i++)
                state[4 + i] = BinaryPrimitives.ReadUInt32LittleEndian(key.Slice(i * 4));
        }

        private static void Permute(Span<uint> x, int rounds)
        {
            for (int i = 0; i < rounds; i += 2)
            {
                ChaCha20.QuarterRound(ref x[0], ref x[4], ref x[8], ref x[12]);
                ChaCha20.QuarterRound(ref x[1], ref x[5], ref x[9], ref x[13]);
                ChaCha20.QuarterRound(ref x[2], ref x[6], ref x[10], ref x[14]);
                ChaCha20.QuarterRound(ref x[3], ref x[7], ref x[11], ref x[15]);
                ChaCha20.QuarterRound(ref x[0], ref x[5], ref x[10], ref x[15]);
                ChaCha20.QuarterRound(ref x[1], ref x[6], ref x[11], ref x[12]);
                ChaCha20.QuarterRound(ref x[2], ref x[7], ref x[8], ref x[13]);
                ChaCha20.QuarterRound(ref x[3], ref x[4], ref x[9], ref x[14]);
            }
        }

        private static void QuarterRound(ref uint a, ref uint b, ref uint c, ref uint d)
        {
            a += b;
            d = BitOperations.RotateLeft(d ^ a, 16);
            c += d;
            b = BitOperations.RotateLeft(b ^ c, 12);
            a += b;
            d = BitOperations.RotateLeft(d ^ a, 8);
            c += d;
            b = BitOperations.RotateLeft(b ^ c, 7);
        }
    }
}
