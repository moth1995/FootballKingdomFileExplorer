using System;
using System.IO;

namespace FootballKingdomFileExplorer
{
    public sealed class BinProvider : IBinProvider
    {
        private readonly string _key;
        private readonly string _path;
        private readonly byte[] _data;

        public string Key { get { return _key; } }
        public string Path { get { return _path; } }
        public byte[] Data { get { return _data; } }
        public long Length { get { return _data.LongLength; } }

        public BinProvider(string key, string path)
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentException("key");
            if (string.IsNullOrEmpty(path)) throw new ArgumentException("path");
            _key = key;
            _path = path;
            _data = File.ReadAllBytes(path);
        }

        public byte[] ReadBytes(long offset, int count)
        {
            if (offset < 0 || count < 0) return null;
            if (offset + (long)count > _data.LongLength) return null;

            byte[] outBuf = new byte[count];
            Buffer.BlockCopy(_data, (int)offset, outBuf, 0, count);
            return outBuf;
        }

        public void WriteBytes(long offset, byte[] src, int srcOffset, int count)
        {
            if (src == null) throw new ArgumentNullException("src");
            if (offset < 0 || count < 0 || srcOffset < 0) throw new ArgumentOutOfRangeException();
            if (srcOffset + count > src.Length) throw new ArgumentOutOfRangeException();
            if (offset + (long)count > _data.LongLength) throw new ArgumentOutOfRangeException();

            Buffer.BlockCopy(src, srcOffset, _data, (int)offset, count);
        }

        public void Save()
        {
            File.WriteAllBytes(_path, _data);
        }
    }
}
