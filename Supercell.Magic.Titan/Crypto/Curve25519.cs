namespace Supercell.Magic.Titan.Crypto
{
    using System;

    /// <summary>The Curve25519 scalar multiplication of TweetNaCl, which the client uses: field elements of 16 limbs with 16 bits.</summary>
    public static class Curve25519
    {
        public const int KEY_SIZE = 32;

        private const int LIMBS = 16;

        private static readonly long[] A24 = { 0xDB41, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }; // 121665

        public static void ScalarMultiply(Span<byte> output, ReadOnlySpan<byte> scalar, ReadOnlySpan<byte> point)
        {
            Span<byte> z = stackalloc byte[Curve25519.KEY_SIZE];
            Span<long> x = stackalloc long[Curve25519.LIMBS];
            Span<long> a = stackalloc long[Curve25519.LIMBS];
            Span<long> b = stackalloc long[Curve25519.LIMBS];
            Span<long> c = stackalloc long[Curve25519.LIMBS];
            Span<long> d = stackalloc long[Curve25519.LIMBS];
            Span<long> e = stackalloc long[Curve25519.LIMBS];
            Span<long> f = stackalloc long[Curve25519.LIMBS];

            scalar.Slice(0, Curve25519.KEY_SIZE).CopyTo(z);
            z[0] &= 248;
            z[31] = (byte) ((z[31] & 127) | 64);

            for (int i = 0; i < Curve25519.LIMBS; i++)
                x[i] = point[2 * i] | (long) point[2 * i + 1] << 8;

            x[15] &= 0x7FFF;
            x.CopyTo(b);
            a.Clear();
            c.Clear();
            d.Clear();
            a[0] = 1;
            d[0] = 1;

            for (int i = 254; i >= 0; i--)
            {
                long bit = (z[i >> 3] >> (i & 7)) & 1;

                Curve25519.Swap(a, b, bit);
                Curve25519.Swap(c, d, bit);
                Curve25519.Add(e, a, c);
                Curve25519.Subtract(a, a, c);
                Curve25519.Add(c, b, d);
                Curve25519.Subtract(b, b, d);
                Curve25519.Multiply(d, e, e);
                Curve25519.Multiply(f, a, a);
                Curve25519.Multiply(a, c, a);
                Curve25519.Multiply(c, b, e);
                Curve25519.Add(e, a, c);
                Curve25519.Subtract(a, a, c);
                Curve25519.Multiply(b, a, a);
                Curve25519.Subtract(c, d, f);
                Curve25519.Multiply(a, c, Curve25519.A24);
                Curve25519.Add(a, a, d);
                Curve25519.Multiply(c, c, a);
                Curve25519.Multiply(a, d, f);
                Curve25519.Multiply(d, b, x);
                Curve25519.Multiply(b, e, e);
                Curve25519.Swap(a, b, bit);
                Curve25519.Swap(c, d, bit);
            }

            Curve25519.Invert(c, c);
            Curve25519.Multiply(a, a, c);
            Curve25519.Pack(output, a);
        }

        private static void Swap(Span<long> p, Span<long> q, long bit)
        {
            long mask = -bit;

            for (int i = 0; i < Curve25519.LIMBS; i++)
            {
                long t = mask & (p[i] ^ q[i]);

                p[i] ^= t;
                q[i] ^= t;
            }
        }

        private static void Add(Span<long> output, ReadOnlySpan<long> a, ReadOnlySpan<long> b)
        {
            for (int i = 0; i < Curve25519.LIMBS; i++)
                output[i] = a[i] + b[i];
        }

        private static void Subtract(Span<long> output, ReadOnlySpan<long> a, ReadOnlySpan<long> b)
        {
            for (int i = 0; i < Curve25519.LIMBS; i++)
                output[i] = a[i] - b[i];
        }

        private static void Multiply(Span<long> output, ReadOnlySpan<long> a, ReadOnlySpan<long> b)
        {
            Span<long> t = stackalloc long[2 * Curve25519.LIMBS - 1];
            t.Clear();

            for (int i = 0; i < Curve25519.LIMBS; i++)
            {
                for (int j = 0; j < Curve25519.LIMBS; j++)
                    t[i + j] += a[i] * b[j];
            }

            // 2^256 is 38 modulo the prime 2^255 - 19.
            for (int i = 0; i < Curve25519.LIMBS - 1; i++)
                t[i] += 38 * t[i + Curve25519.LIMBS];

            t.Slice(0, Curve25519.LIMBS).CopyTo(output);
            Curve25519.Carry(output);
            Curve25519.Carry(output);
        }

        private static void Carry(Span<long> value)
        {
            for (int i = 0; i < Curve25519.LIMBS; i++)
            {
                value[i] += 1L << 16;
                long carry = value[i] >> 16;

                if (i < Curve25519.LIMBS - 1)
                    value[i + 1] += carry - 1;
                else
                    value[0] += 38 * (carry - 1);

                value[i] -= carry << 16;
            }
        }

        private static void Invert(Span<long> output, ReadOnlySpan<long> value)
        {
            Span<long> t = stackalloc long[Curve25519.LIMBS];
            Span<long> v = stackalloc long[Curve25519.LIMBS];

            value.CopyTo(t);
            value.CopyTo(v);

            for (int i = 253; i >= 0; i--)
            {
                Curve25519.Multiply(t, t, t);

                if (i != 2 && i != 4)
                    Curve25519.Multiply(t, t, v);
            }

            t.CopyTo(output);
        }

        private static void Pack(Span<byte> output, ReadOnlySpan<long> value)
        {
            Span<long> t = stackalloc long[Curve25519.LIMBS];
            Span<long> m = stackalloc long[Curve25519.LIMBS];

            value.CopyTo(t);
            Curve25519.Carry(t);
            Curve25519.Carry(t);
            Curve25519.Carry(t);

            for (int j = 0; j < 2; j++)
            {
                m[0] = t[0] - 0xFFED;

                for (int i = 1; i < 15; i++)
                {
                    m[i] = t[i] - 0xFFFF - ((m[i - 1] >> 16) & 1);
                    m[i - 1] &= 0xFFFF;
                }

                m[15] = t[15] - 0x7FFF - ((m[14] >> 16) & 1);
                long borrow = (m[15] >> 16) & 1;
                m[14] &= 0xFFFF;

                Curve25519.Swap(t, m, 1 - borrow);
            }

            for (int i = 0; i < Curve25519.LIMBS; i++)
            {
                output[2 * i] = (byte) t[i];
                output[2 * i + 1] = (byte) (t[i] >> 8);
            }
        }
    }
}
