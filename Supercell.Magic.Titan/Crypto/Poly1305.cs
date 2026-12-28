namespace Supercell.Magic.Titan.Crypto
{
    using System;
    using System.Buffers.Binary;

    /// <summary>The Poly1305 authenticator (0x1001B51C0 of the client) with five limbs of 26 bits.</summary>
    public static class Poly1305
    {
        public const int TAG_SIZE = 16;

        private const int BLOCK_SIZE = 16;
        private const ulong MASK = 0x3FFFFFF;

        public static void Authenticate(Span<byte> tag, ReadOnlySpan<byte> message, ReadOnlySpan<byte> key)
        {
            ulong r0 = Poly1305.Read(key, 0) & 0x3FFFFFF;
            ulong r1 = (Poly1305.Read(key, 3) >> 2) & 0x3FFFF03;
            ulong r2 = (Poly1305.Read(key, 6) >> 4) & 0x3FFC0FF;
            ulong r3 = (Poly1305.Read(key, 9) >> 6) & 0x3F03FFF;
            ulong r4 = (Poly1305.Read(key, 12) >> 8) & 0x00FFFFF;

            ulong s1 = r1 * 5;
            ulong s2 = r2 * 5;
            ulong s3 = r3 * 5;
            ulong s4 = r4 * 5;

            ulong h0 = 0;
            ulong h1 = 0;
            ulong h2 = 0;
            ulong h3 = 0;
            ulong h4 = 0;

            Span<byte> block = stackalloc byte[Poly1305.BLOCK_SIZE];

            while (message.Length > 0)
            {
                int count = Math.Min(Poly1305.BLOCK_SIZE, message.Length);
                ulong highBit = 1 << 24;

                block.Clear();
                message.Slice(0, count).CopyTo(block);

                if (count < Poly1305.BLOCK_SIZE)
                {
                    block[count] = 1;
                    highBit = 0;
                }

                h0 += Poly1305.Read(block, 0) & Poly1305.MASK;
                h1 += (Poly1305.Read(block, 3) >> 2) & Poly1305.MASK;
                h2 += (Poly1305.Read(block, 6) >> 4) & Poly1305.MASK;
                h3 += Poly1305.Read(block, 9) >> 6;
                h4 += (Poly1305.Read(block, 12) >> 8) | highBit;

                ulong d0 = h0 * r0 + h1 * s4 + h2 * s3 + h3 * s2 + h4 * s1;
                ulong d1 = h0 * r1 + h1 * r0 + h2 * s4 + h3 * s3 + h4 * s2;
                ulong d2 = h0 * r2 + h1 * r1 + h2 * r0 + h3 * s4 + h4 * s3;
                ulong d3 = h0 * r3 + h1 * r2 + h2 * r1 + h3 * r0 + h4 * s4;
                ulong d4 = h0 * r4 + h1 * r3 + h2 * r2 + h3 * r1 + h4 * r0;

                d1 += d0 >> 26;
                d2 += d1 >> 26;
                d3 += d2 >> 26;
                d4 += d3 >> 26;

                h0 = (d0 & Poly1305.MASK) + (d4 >> 26) * 5;
                h1 = (d1 & Poly1305.MASK) + (h0 >> 26);
                h0 &= Poly1305.MASK;
                h2 = d2 & Poly1305.MASK;
                h3 = d3 & Poly1305.MASK;
                h4 = d4 & Poly1305.MASK;

                message = message.Slice(count);
            }

            h2 += h1 >> 26;
            h1 &= Poly1305.MASK;
            h3 += h2 >> 26;
            h2 &= Poly1305.MASK;
            h4 += h3 >> 26;
            h3 &= Poly1305.MASK;
            h0 += (h4 >> 26) * 5;
            h4 &= Poly1305.MASK;
            h1 += h0 >> 26;
            h0 &= Poly1305.MASK;

            // g = h - (2^130 - 5), taken without a branch when h is not smaller than the prime.
            ulong g0 = h0 + 5;
            ulong g1 = h1 + (g0 >> 26);
            ulong g2 = h2 + (g1 >> 26);
            ulong g3 = h3 + (g2 >> 26);
            ulong g4 = h4 + (g3 >> 26) - (1UL << 26);
            ulong useG = (g4 >> 63) - 1;

            h0 = (h0 & ~useG) | (g0 & Poly1305.MASK & useG);
            h1 = (h1 & ~useG) | (g1 & Poly1305.MASK & useG);
            h2 = (h2 & ~useG) | (g2 & Poly1305.MASK & useG);
            h3 = (h3 & ~useG) | (g3 & Poly1305.MASK & useG);
            h4 = (h4 & ~useG) | (g4 & useG);

            ulong carry = ((h0 | (h1 << 26)) & 0xFFFFFFFF) + Poly1305.Read(key, 16);
            BinaryPrimitives.WriteUInt32LittleEndian(tag, (uint) carry);
            carry = (((h1 >> 6) | (h2 << 20)) & 0xFFFFFFFF) + Poly1305.Read(key, 20) + (carry >> 32);
            BinaryPrimitives.WriteUInt32LittleEndian(tag.Slice(4), (uint) carry);
            carry = (((h2 >> 12) | (h3 << 14)) & 0xFFFFFFFF) + Poly1305.Read(key, 24) + (carry >> 32);
            BinaryPrimitives.WriteUInt32LittleEndian(tag.Slice(8), (uint) carry);
            carry = (((h3 >> 18) | (h4 << 8)) & 0xFFFFFFFF) + Poly1305.Read(key, 28) + (carry >> 32);
            BinaryPrimitives.WriteUInt32LittleEndian(tag.Slice(12), (uint) carry);
        }

        private static ulong Read(ReadOnlySpan<byte> data, int offset)
        {
            return BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset));
        }
    }
}
