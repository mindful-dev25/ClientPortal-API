namespace ClientPortal_API.Utility.v1.Crypto
{
    public abstract class BlockCipher : Cipher
    {

        /// Constructor.
        public BlockCipher(int keySize, int blockSize) : base(keySize)
        {
            this._blockSize = blockSize;
        }

        /// How big a block is.
        public int _blockSize;

        /// Return how big a block is.
        public int blockSize()
        {
            return _blockSize;
        }

        /// Encrypt a block of bytes.
        public abstract void encrypt(byte[] clearText, int clearOff, byte[] cipherText, int cipherOff);

        /// Decrypt a block of bytes.
        public abstract void decrypt(byte[] cipherText, int cipherOff, byte[] clearText, int clearOff);

        /// Encrypt a block of bytes.
        public void encrypt(byte[] clearText, byte[] cipherText)
        {
            encrypt(clearText, 0, cipherText, 0);
        }

        /// Decrypt a block of bytes.
        public void decrypt(byte[] cipherText, byte[] clearText)
        {
            decrypt(cipherText, 0, clearText, 0);
        }
    }
}
