using System.Security.Cryptography;

namespace ClientPortal_API.Utility.v1.Crypto
{
    public abstract class Cipher : CryptoUtils
    {
        /// Constructor.
        public Cipher(int keySize)
        {
            this._keySize = keySize;
        }

        /// How big a key is.  Keyless ciphers use 0.  Variable-length-key ciphers
        // also use 0.
        public int _keySize;

        /// Return how big a key is.
        public int keySize()
        {
            return _keySize;
        }

        /// Set the key from a block of bytes.
        public abstract void setKey(byte[] key);

        // Utility routines.
        /// Utility routine to set the key from a string.
        public void setKey(String keyStr)
        {
            setKey(makeKey(keyStr));
        }

        /// Utility routine to turn a string into a key of the right length.
        public byte[] makeKey(String keyStr)
        {
            byte[] key;

            if (_keySize == 0)
                key = new byte[keyStr.Length];
            else
                key = new byte[_keySize];

            int i, j;

            for (j = 0; j < key.Length; ++j)
                key[j] = 0;

            for (i = 0, j = 0; i < keyStr.Length; ++i, j = (j + 1) % key.Length)
                key[j] ^= (byte)keyStr[i];

            return key;
        }
    }
}
