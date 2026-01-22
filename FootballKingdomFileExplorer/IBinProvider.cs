namespace FootballKingdomFileExplorer
{
    public interface IBinProvider
    {
        string Key { get; }
        string Path { get; }
        byte[] Data { get; }
        long Length { get; }

        byte[] ReadBytes(long offset, int count);
        void WriteBytes(long offset, byte[] src, int srcOffset, int count);
        void Save();
    }
}
