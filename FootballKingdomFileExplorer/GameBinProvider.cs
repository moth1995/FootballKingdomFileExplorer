using System;
using System.IO;

namespace FootballKingdomFileExplorer
{
    public sealed class GameBinProvider
    {
        private readonly byte[] _data;

        public byte[] Data { get { return _data; } }
        public long Length { get { return _data != null ? _data.LongLength : 0; } }

        public GameBinProvider(string path)
        {
            if (string.IsNullOrEmpty(path))
                throw new ArgumentException("path");

            _data = File.ReadAllBytes(path);
        }

        public byte[] ReadBytes(long offset, int count)
        {
            if (_data == null) return null;
            if (offset < 0) return null;
            if (count < 0) return null;
            if (offset + (long)count > _data.LongLength) return null;

            byte[] outBuf = new byte[count];
            Buffer.BlockCopy(_data, (int)offset, outBuf, 0, count);
            return outBuf;
        }

        public uint ReadUInt32LE(long offset)
        {
            int o = (int)offset;
            return (uint)(_data[o] | (_data[o + 1] << 8) | (_data[o + 2] << 16) | (_data[o + 3] << 24));
        }
    }
}

