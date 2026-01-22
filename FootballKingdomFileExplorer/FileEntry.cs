namespace FootballKingdomFileExplorer
{
    public class FileEntry
    {
        public int Id { get; set; }
        public long Offset { get; set; }
        public long Size { get; set; }
        public long FilesCount { get; set; }
        public string Name { get; set; }
        public bool IsContainer { get; set; }
        public byte[] Data { get; set; }
        public FileEntry[] Children { get; set; }
        public FileEntry Parent { get; set; }
    }
}
