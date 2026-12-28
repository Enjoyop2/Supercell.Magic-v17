namespace Supercell.Magic.Titan.Crypto
{
    using System.Security.Cryptography;

    /// <summary>
    /// crypto_box_curve25519xsalsa20poly1305_tweet of the client. The client has the public key of the server inside of the function.
    /// Here both keys are arguments, because the server opens the box with the other half of each key pair.
    /// </summary>
    public static class CryptoBox
    {
        public const int KEY_SIZE = Curve25519.KEY_SIZE;
        public const int NONCE_SIZE = CryptoSecretBox.NONCE_SIZE;
        public const int OVERHEAD = CryptoSecretBox.OVERHEAD;

        private const int DERIVE_NONCE_SIZE = 16;

        private static readonly byte[] BASE_POINT = CryptoBox.CreateBasePoint();

        public static void KeyPair(byte[] publicKey, byte[] secretKey)
        {
            RandomNumberGenerator.Fill(secretKey);
            Curve25519.ScalarMultiply(publicKey, secretKey, CryptoBox.BASE_POINT);
        }

        public static int Encrypt(byte[] input, byte[] output, int length, byte[] nonce, byte[] publicKey, byte[] secretKey)
        {
            return CryptoSecretBox.Encrypt(input, output, length, nonce, CryptoBox.DeriveKey(publicKey, secretKey));
        }

        public static int Decrypt(byte[] input, byte[] output, int length, byte[] nonce, byte[] publicKey, byte[] secretKey)
        {
            return CryptoSecretBox.Decrypt(input, output, length, nonce, CryptoBox.DeriveKey(publicKey, secretKey));
        }

        /// <summary>
        /// The key of every box between the owners of two key pairs, in both directions. It is the slow part of a box:
        /// who has it can go on with CryptoSecretBox.
        /// </summary>
        public static byte[] DeriveKey(byte[] publicKey, byte[] secretKey)
        {
            byte[] point = new byte[Curve25519.KEY_SIZE];
            byte[] key = new byte[CryptoSecretBox.KEY_SIZE];

            Curve25519.ScalarMultiply(point, secretKey, publicKey);
            ChaCha20.DeriveKey(key, new byte[CryptoBox.DERIVE_NONCE_SIZE], point);

            return key;
        }

        private static byte[] CreateBasePoint()
        {
            byte[] point = new byte[Curve25519.KEY_SIZE];
            point[0] = 9;
            return point;
        }
    }
}
