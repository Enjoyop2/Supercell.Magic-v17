namespace Supercell.Magic.Titan.Crypto
{
    using System;
    using System.Security.Cryptography;

    /// <summary>crypto_secretbox_xsalsa20poly1305_tweet of the client. A box is the authenticator of 16 bytes and then the encrypted data.</summary>
    public static class CryptoSecretBox
    {
        public const int KEY_SIZE = 32;
        public const int NONCE_SIZE = 24;
        public const int OVERHEAD = Poly1305.TAG_SIZE;

        private const int ZERO_BYTES = 32;
        private const int DERIVE_NONCE_SIZE = 16;

        /// <summary>Writes a box of length + OVERHEAD bytes to the output. Returns zero.</summary>
        public static int Encrypt(byte[] input, byte[] output, int length, byte[] nonce, byte[] key)
        {
            Span<byte> packetKey = stackalloc byte[CryptoSecretBox.KEY_SIZE];
            byte[] buffer = new byte[CryptoSecretBox.ZERO_BYTES + length];

            // The stream over the zero bytes in front of the data is the key of the authenticator.
            Buffer.BlockCopy(input, 0, buffer, CryptoSecretBox.ZERO_BYTES, length);
            ChaCha20.DeriveKey(packetKey, nonce, key);
            ChaCha20.Xor(buffer, nonce.AsSpan(CryptoSecretBox.DERIVE_NONCE_SIZE), packetKey);
            Poly1305.Authenticate(output, buffer.AsSpan(CryptoSecretBox.ZERO_BYTES), buffer);
            Buffer.BlockCopy(buffer, CryptoSecretBox.ZERO_BYTES, output, CryptoSecretBox.OVERHEAD, length);

            return 0;
        }

        /// <summary>Opens a box of length bytes. Returns zero, or -1 without any output when the box is not authentic.</summary>
        public static int Decrypt(byte[] input, byte[] output, int length, byte[] nonce, byte[] key)
        {
            int dataLength = length - CryptoSecretBox.OVERHEAD;

            if (dataLength < 0)
                return -1;

            Span<byte> packetKey = stackalloc byte[CryptoSecretBox.KEY_SIZE];
            Span<byte> tag = stackalloc byte[CryptoSecretBox.OVERHEAD];
            byte[] buffer = new byte[CryptoSecretBox.ZERO_BYTES + dataLength];

            Buffer.BlockCopy(input, CryptoSecretBox.OVERHEAD, buffer, CryptoSecretBox.ZERO_BYTES, dataLength);

            Span<byte> authenticatorKey = buffer.AsSpan(0, CryptoSecretBox.ZERO_BYTES);

            ChaCha20.DeriveKey(packetKey, nonce, key);
            ChaCha20.Xor(authenticatorKey, nonce.AsSpan(CryptoSecretBox.DERIVE_NONCE_SIZE), packetKey);
            Poly1305.Authenticate(tag, buffer.AsSpan(CryptoSecretBox.ZERO_BYTES), authenticatorKey);

            if (!CryptographicOperations.FixedTimeEquals(tag, input.AsSpan(0, CryptoSecretBox.OVERHEAD)))
                return -1;

            ChaCha20.Xor(buffer, nonce.AsSpan(CryptoSecretBox.DERIVE_NONCE_SIZE), packetKey);
            Buffer.BlockCopy(buffer, CryptoSecretBox.ZERO_BYTES, output, 0, dataLength);

            return 0;
        }
    }
}
