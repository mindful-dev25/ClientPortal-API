using Microsoft.Extensions.Logging;
using System.IO;
using System.Security.Cryptography;

namespace ClientPortal_API.Utility.v1.Crypto
{
    public class EncryptedOutputStream : System.IO.Stream
    {
        // The basic block cipher to use.
        private BlockCipher? blockCipher = null;

        // The stream cipher to use.
        //private StreamCipher streamCipher = null;

        // The cipher to use.
        private Cipher cipher;

        // The CBC block cipher to use.
        private CbcBlockCipher cbcBlockCipher;

        // Number of bytes in a block.
        private int blockSize;

        // Number of bytes available for ciphertext in a block.
        private int cryptoSize;

        // Block of bytes to be encrypted.
        private byte[] clearText;

        // Block of bytes that have been encrypted.
        private byte[] cipherText;

        // How many valid bytes are in the clearText block.
        private int byteCount;

        private Stream _os;

        /// Constructor for block ciphers.

        // @param blockCipher The cipher to use, e.g. DesCipher, IdeaCipher

        // @param out The raw output stream that we will be encrypting to.

        public EncryptedOutputStream(BlockCipher blockCipher, Stream os)
        {

            this._os = os;
            this.blockCipher = blockCipher;

            this.blockSize = blockCipher.blockSize();

            cbcBlockCipher = new CbcBlockCipher(blockCipher);

            cryptoSize = blockSize;

            clearText = new byte[blockSize];

            cipherText = new byte[blockSize];

            byteCount = 0;

            this.cipher = blockCipher;

            // Set a random IV and send it.

            os.Write(cbcBlockCipher.setRandomIv(), 0, blockSize);

        }

        /// Set the key.
        public void setKey(String keyStr)
        {
            cipher.setKey(keyStr);
        }

        // Whether we are currently encrypting output or not.
        private bool encrypting = true;

        /// Encrypting can be enabled or disabled temporarily.
        public void setEncrypting(bool encrypting)
        {
            if (this.encrypting && !encrypting)
                _os.Flush();

            this.encrypting = encrypting;
        }

        static System.Security.Cryptography.RandomNumberGenerator random = RandomNumberGenerator.Create();

        public override bool CanRead => _os.CanRead;

        public override bool CanSeek => _os.CanSeek;

        public override bool CanWrite => _os.CanWrite;

        public override long Length => _os.Length;

        public override long Position { get => _os.Position; set => _os.Position = value; }

        private void sendBlock()
        {

            var bytes = new byte[sizeof(int)];
            // Fill up the block with random bytes, if necessary.

            for (int i = byteCount; i < cryptoSize; ++i)
            {
                random.GetNonZeroBytes(bytes);
                var rnd = BitConverter.ToInt32(bytes) % 256;
                clearText[i] = (byte)(rnd);
            }

            // Encrypt it.
            cbcBlockCipher.encrypt(clearText, 0, cipherText, 0);

            // Send the block.
            _os.Write(cipherText, 0, blockSize);

            // Write out a count of valid bytes.
            _os.WriteByte((byte)byteCount);
            byteCount = 0;
        }

        /// Write a byte.
        public void Write(int b)
        {
            if (encrypting)
            {
                if (blockCipher != null)
                {
                    clearText[byteCount++] = (byte)b;
                    if (byteCount >= cryptoSize)
                        sendBlock();
                }
            }
            else
                // Not encrypting.
                _os.WriteByte((byte)b);
        }

        /// Write some bytes.
        public override void Write(byte[] b, int off, int len)
        {
            if (encrypting)
            {
                if (blockCipher != null)
                {
                    for (int i = off; i < off + len; ++i)
                    {

                        clearText[byteCount++] = b[i];

                        if (byteCount >= cryptoSize)
                            sendBlock();
                    }

                }
                else throw new Exception("Stream cipher not supported.");
            }
            else
                // Not encrypting.
                _os.Write(b, off, len);
        }

        /// Flush the stream.  This will write any buffered output bytes.
        public override void Flush()
        {

            if (encrypting && blockCipher != null && byteCount != 0)
                sendBlock();

            _os.Flush();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return _os.Read(buffer, offset, count);
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            return _os.Seek(offset, origin);
        }

        public override void SetLength(long value)
        {
            _os.SetLength(value);
        }
    }
}
