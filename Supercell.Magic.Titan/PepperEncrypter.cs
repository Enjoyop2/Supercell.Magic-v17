namespace Supercell.Magic.Titan
{
    using System;
    using Supercell.Magic.Titan.Crypto;

    // Advance the nonce by two before each packet.
    public class PepperEncrypter : StreamEncrypter
    {
        private const int NONCE_STEP = 2;

        private byte[] m_key;
        private byte[] m_nonce;

        public PepperEncrypter(byte[] key, byte[] nonce)
        {
            if (key.Length != CryptoSecretBox.KEY_SIZE)
                throw new ArgumentException("The key must have " + CryptoSecretBox.KEY_SIZE + " bytes.", nameof(key));
            if (nonce.Length != CryptoSecretBox.NONCE_SIZE)
                throw new ArgumentException("The nonce must have " + CryptoSecretBox.NONCE_SIZE + " bytes.", nameof(nonce));

            this.m_key = (byte[]) key.Clone();
            this.m_nonce = (byte[]) nonce.Clone();
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_key = null;
            this.m_nonce = null;
        }

        public override int Decrypt(byte[] input, byte[] output, int length)
        {
            this.NextNonce();
            return CryptoSecretBox.Decrypt(input, output, length, this.m_nonce, this.m_key);
        }

        public override int Encrypt(byte[] input, byte[] output, int length)
        {
            this.NextNonce();
            return CryptoSecretBox.Encrypt(input, output, length, this.m_nonce, this.m_key);
        }

        public override int GetOverheadEncryption()
        {
            return CryptoSecretBox.OVERHEAD;
        }

        private void NextNonce()
        {
            int carry = PepperEncrypter.NONCE_STEP;

            for (int i = 0; i < this.m_nonce.Length; i++)
            {
                carry += this.m_nonce[i];
                this.m_nonce[i] = (byte) carry;
                carry >>= 8;
            }
        }
    }
}
