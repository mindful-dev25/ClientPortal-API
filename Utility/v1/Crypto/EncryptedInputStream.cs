using Microsoft.Extensions.Logging;
using System.IO;

namespace ClientPortal_API.Utility.v1.Crypto
{
    public class EncryptedInputStream : Stream
    {
        // The basic block cipher to use.
        private BlockCipher? blockCipher = null;

        // The stream cipher to use.
        //private StreamCipher streamCipher = null;

        // The cipher to use.
        private Cipher cipher;

        // The CBC block cipher to use.
        private CbcBlockCipher? cbcBlockCipher = null;
       
        // Number of bytes in a block.
        private int blockSize;

        // Number of bytes available for ciphertext in a block.
        private int cryptoSize;

        // Block of bytes to be decrypted.
        private byte[] cipherText;

        // Block of bytes that have been decrypted.
        private byte[] clearText;

        // How many valid bytes are in the cipherText block.
        private int byteCount;

        // How many decrypted bytes have been read.
        private int bytesRead;

        Stream _in;

        /// Constructor for block ciphers.
        // @param blockCipher The cipher to use, e.g. DesCipher, IdeaCipher
        // @param in The raw input stream that we will be decrypting.
        public EncryptedInputStream(BlockCipher blockCipher, Stream inputStream)
        {
            this._in = inputStream;
            this.blockCipher = blockCipher;
            this.blockSize = blockCipher.blockSize();
            cbcBlockCipher = new CbcBlockCipher(blockCipher);
            this.cryptoSize = blockSize;

            cipherText = new byte[blockSize];
            clearText = new byte[blockSize];

            byteCount = 0;
            bytesRead = 0;

            this.cipher = blockCipher;
        }

        private bool inited = false;
        private void init()
        {

            if (!inited)
            {

                inited = true;

                if (blockCipher != null)
                {

                    // Read the IV from the stream and set it.

                    byte[] iv = new byte[blockSize];

                    int r = _in.Read(iv, 0, blockSize);

                    if (r == -1 || r != blockSize)

                        throw new IOException("truncated initialization vector");

                    cbcBlockCipher?.setIv(iv);

                }

            }

        }

        /// Set the key.
        public void setKey(String keyStr)
        {
            cipher.setKey(keyStr);
        }

        // Whether we are currently decrypting input or not.
        private bool decrypting = true;

        public override bool CanRead => _in.CanRead;

        public override bool CanSeek => _in.CanSeek;

        public override bool CanWrite => _in.CanWrite;

        public override long Length => _in.Length;

        public override long Position { get => _in.Position; set => _in.Position = value; }

        /// Decrypting can be enabled or disabled temporarily.
        public void setDecrypting(bool decrypting)
        {
            if (this.decrypting && !decrypting) {
               // !!! do something about unread decrypted bytes?
            }
            this.decrypting = decrypting;
        }

        // Read an encrypted block.  Returns -1 on EOF.
        private int getBlock()
        {
            int r = _in.Read(cipherText, 0, blockSize);
            if (r == 0)
                return -1;
            if (r != blockSize)
                throw new IOException("truncated ciphertext block");
            // Decrypt the block.

            cbcBlockCipher?.decrypt(cipherText, 0, clearText, 0);

            // Get the byte count.

            byteCount = _in.ReadByte();//in.read();

            if (byteCount == -1)

                throw new IOException("missing ciphertext bytecount");

            if (byteCount == 0 || byteCount > cryptoSize)

                throw new IOException("invalid ciphertext bytecount");

            bytesRead = 0;

            return byteCount;
        }



        /// Read a byte of data.
        // @return -1 on EOF.
        public int read()
        {
            init();

            if (decrypting)
            {
                if (blockCipher != null)
                {
                    if (bytesRead >= byteCount)
                        if (getBlock() == -1)
                            return -1;
                    return clearText[bytesRead++] & 0xff;

                }
                else throw new Exception("StreamCipher not supported.");
            }
            else
            {
                // Not decrypting.
                return _in.ReadByte();
            }
        }

        /// Read into an array of bytes.  This is a fixed version
        // of java.io.InputStream.read(byte[], int, int).  The
        // standard version catches and ignores IOExceptions from
        // below; this version sends them on to the caller.

        public int read(byte[] b, int off, int len)
        {
            init();

            if (decrypting)
            {
                if (blockCipher != null)

                    // It would be tricky to optimize this to decrypt whole blocks.
                    //return OWDUtilities.read(this, b, off, len);
                    return _in.Read(b, off, len);

                else
                    throw new Exception("StreamCipher not supported.");
            }
            else
                return _in.Read(b, off, len);
        }

        public override void Flush()
        {
            _in.Flush();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return _in.Read(buffer, offset, count);
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            return _in.Seek(offset, origin);
        }

        public override void SetLength(long value)
        {
            _in.SetLength(value);
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            _in.Write(buffer, offset, count);
        }
    }
}
