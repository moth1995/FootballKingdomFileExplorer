using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace FootballKingdomFileExplorer
{
    public static class Utils
    {
        private const int FILENAME_SIZE = 0x20;
        private const int PAGE_SHIFT = 0x0b;
        private static readonly Dictionary<char, int> xorMap = new Dictionary<char, int>()
        {
            { ')', 7 }, { '@', 5 }, { '_', 7 }, { '}', 7 }, { ']', 15 },
            { '\\', 5 }, { '^', 9 }, { '>', 9 }, { '<', 5 }, { '?', 7 },
            { '0', 5 }, { '1', 7 }, { '2', 1 }, { '3', 7 }, { '4', 5 },
            { '5', 7 }, { '6', 25 }, { '7', 7 }, { 'A', 7 }, { 'B', 1 },
            { 'C', 7 }, { 'D', 5 }, { 'E', 7 }, { 'H', 5 }, { 'I', 7 },
            { 'J', 1 }, { 'K', 7 }, { 'L', 5 }, { 'M', 7 }, { 'N', 9 },
            { 'O', 7 }, { 'P', 5 }, { 'Q', 7 }, { 'R', 1 }, { 'S', 7 },
            { 'T', 5 }, { 'U', 7 }, { 'V', 25 }, { 'W', 7 }, { '`', 5 },
            { 'a', 7 }, { 'b', 1 }, { 'c', 7 }, { 'd', 5 }, { 'e', 7 },
            { 'f', 57 }, { 'h', 5 }, { 'i', 7 }, { 'j', 1 }, { 'k', 7 },
            { 'l', 5 }, { 'm', 9 }, { 'n', 9 }, { 'o', 7 }, { 'p', 5 },
            { 'q', 7 }, { 'r', 1 }, { 's', 7 }, { 'u', 7 }, { 'v', 25 },
            { 'w', 7 }, { '\x7f', 7 }, { '|', 5 }, { '~', 9 },
        };
        public static string DecryptName(byte[] encryptedName, bool trimEnd)
        {
            char[] decryptedName = new char[encryptedName.Length];
            int i;
            for (i = 0; i < encryptedName.Length; i++)
            {
                char c = (char)encryptedName[i];
                if (xorMap.TryGetValue(c, out int xorKey))
                {
                    c = (char)(c ^ xorKey);
                }
                decryptedName[i] = c;
            }
            return trimEnd ? new string(decryptedName).TrimEnd('\0') : new string(decryptedName);
        }

        internal static GameTBL ReadGameTBL(string tblPath)
        {
            using (var fs = new FileStream(tblPath, FileMode.Open, FileAccess.Read))
            using (var reader = new BinaryReader(fs))
            {
                GameTBL gameTBL = new GameTBL
                {
                    TotalEntries = reader.ReadInt32(),
                };
                gameTBL.Entries = new FileEntry[gameTBL.TotalEntries];

                for (int i = 0; i < gameTBL.TotalEntries; i++)
                {
                    FileEntry entry = new FileEntry
                    {
                        Offset = reader.ReadUInt32() << PAGE_SHIFT,
                        Size = reader.ReadUInt32(),
                        FilesCount = reader.ReadUInt32(),
                        Name = DecryptName(reader.ReadBytes(FILENAME_SIZE), true),
                    };
                    entry.IsContainer = entry.FilesCount > 1 || IsContainerName(entry.Name);
                    gameTBL.Entries[i] = entry;
                }
                gameTBL.GameBinSize = reader.ReadUInt32() << PAGE_SHIFT;
                return gameTBL;
            }
        }
        internal static void ReadPakContainer(FileEntry entry, byte[] gameBin)
        {
            using (var ms = new MemoryStream(gameBin))
            using (var reader = new BinaryReader(ms))
            {
                Debug.WriteLine(entry.FilesCount);
                ms.Seek(entry.Offset, SeekOrigin.Begin);
                entry.FilesCount = reader.ReadUInt32();
                entry.Children = new FileEntry[entry.FilesCount];
                for (int i = 0; i < entry.FilesCount; i++)
                {
                    FileEntry childEntry = new FileEntry
                    {
                        Offset = reader.ReadUInt32() + entry.Offset,
                        Size = reader.ReadUInt32(),
                        Name = DecryptName(reader.ReadBytes(FILENAME_SIZE), true),
                        Parent = entry,
                    };
                    childEntry.IsContainer = IsContainerName(childEntry.Name);
                    entry.Children[i] = childEntry;
                }
            }
        }

        internal static void ReadStdEntry(FileEntry entry, byte[] gameBin)
        {
            using (var ms = new MemoryStream(gameBin))
            using (var reader = new BinaryReader(ms))
            {
                ms.Seek(entry.Offset, SeekOrigin.Begin);
                int count = reader.ReadInt32();
                ReadChildrenRelativeOffsets(reader, entry, count);

                for (int i = 0; i < entry.Children.Length; i++)
                {
                    if (i == entry.FilesCount - 1)
                    {
                        entry.Children[i].Size = entry.Offset + entry.Size - entry.Children[i].Offset;
                    }
                    else
                    {
                        entry.Children[i].Size = entry.Children[i + 1].Offset - entry.Children[i].Offset;
                    }
                    ms.Seek(entry.Children[i].Offset, SeekOrigin.Begin);
                    string ext = TryToGuessExt(reader.ReadUInt32());
                    string name = GetFileNameOnly(entry.Name);
                    entry.Children[i].Name = $"{name}_{i:00000}{ext}";
                }
            }
        }

        internal static void ReadNumEntry(FileEntry entry, byte[] gameBin)
        {
            using (var ms = new MemoryStream(gameBin))
            using (var reader = new BinaryReader(ms))
            {
                ms.Seek(entry.Offset, SeekOrigin.Begin);
                int count = reader.ReadInt32();
                ReadChildrenRelativeOffsets(reader, entry, count);

                for (int i = 0; i < entry.Children.Length; i++)
                {
                    if (i == entry.FilesCount - 1)
                    {
                        entry.Children[i].Size = entry.Offset + entry.Size - entry.Children[i].Offset;
                    }
                    else
                    {
                        entry.Children[i].Size = entry.Children[i + 1].Offset - entry.Children[i].Offset;
                    }
                    ms.Seek(entry.Children[i].Offset, SeekOrigin.Begin);
                    string name = GetFileNameOnly(entry.Name);
                    string ext = TryToGuessExt(reader.ReadUInt32());
                    entry.Children[i].Name = $"{name}_{i:00000}{ext}";
                }
            }
        }
        internal static void ReadPakEntry(FileEntry entry, byte[] gameBin)
        {
            using (var ms = new MemoryStream(gameBin))
            using (var reader = new BinaryReader(ms))
            {
                ms.Seek(entry.Offset, SeekOrigin.Begin);
                int count = reader.ReadInt32();
                long namesOffset = reader.ReadUInt32() + entry.Offset;

                ReadChildrenRelativeOffsets(reader, entry, count);
                CalculateChildrenSize(entry);

                ms.Seek(namesOffset, SeekOrigin.Begin);
                int bytesForNames = (int)(entry.Children[0].Offset - namesOffset);

                byte[] buf = reader.ReadBytes(bytesForNames);

                int end = Array.IndexOf(buf, (byte)0x00);
                if (end < 0) end = buf.Length;

                string text = Encoding.ASCII.GetString(buf, 0, end);

                string[] names = text.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

                for (int i = 0; i < names.Length; i++)
                {
                    if (i == names.Length - 1)
                    {
                        entry.Children[names.Length - 1].Name = names[0];
                    }
                    else
                    {
                        entry.Children[i].Name = names[i + 1];
                    }
                }
                for (int i = 0; i < entry.Children.Length; i++)
                {
                    entry.Children[i].IsContainer = IsContainerName(entry.Children[i].Name);
                }
            }
        }

        private static void CalculateChildrenSize(FileEntry entry)
        {
            for (int i = 0; i < entry.Children.Length; i++)
            {
                if (i == entry.FilesCount - 1)
                {
                    entry.Children[i].Size = entry.Offset + entry.Size - entry.Children[i].Offset;
                }
                else
                {
                    entry.Children[i].Size = entry.Children[i + 1].Offset - entry.Children[i].Offset;
                }

            }
        }
        private static void ReadChildrenRelativeOffsets(BinaryReader reader, FileEntry parent, int count)
        {
            parent.FilesCount = count;
            parent.Children = new FileEntry[count];

            for (int i = 0; i < count; i++)
            {
                FileEntry child = new FileEntry();
                child.Offset = reader.ReadUInt32() + parent.Offset;
                child.Parent = parent;
                child.IsContainer = false;
                parent.Children[i] = child;
            }
        }


        internal static void ExtractEntry(FileEntry entry, string outputPath, byte[] gameBin)
        {
            if (entry == null) return;
            if (string.IsNullOrEmpty(outputPath)) return;

            if (entry.Data == null)
            {
                byte[] data = new byte[entry.Size];
                Buffer.BlockCopy(gameBin, (int)entry.Offset, data, 0, (int)entry.Size);
                entry.Data = data;
            }

            File.WriteAllBytes(outputPath, entry.Data);
        }

        public static void ImportEntry(FileEntry entry, string importPath, byte[] gameBin)
        {
            if (entry == null)
                throw new ArgumentNullException("entry");
            if (!File.Exists(importPath))
                throw new FileNotFoundException(importPath);
            byte[] newData = File.ReadAllBytes(importPath);
            if (newData.Length > entry.Size)
            {
                throw new InvalidOperationException(
                    "The file you're trying to import is bigger than original file.\n\n" +
                    "Original: " + entry.Size + " bytes\n" +
                    "New: " + newData.Length + " bytes"
                );
            }
            Buffer.BlockCopy(
                newData,
                0,
                gameBin,
                (int)entry.Offset,
                newData.Length
                );
            int remaining = (int)entry.Size - newData.Length;
            if (remaining > 0)
            {
                Array.Clear(gameBin, (int)entry.Offset + newData.Length, remaining);
            }
            entry.Data = new byte[entry.Size];
            Buffer.BlockCopy(gameBin, (int)entry.Offset, entry.Data, 0, (int)entry.Size);
        }
        internal static string GetFileNameOnly(string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath))
                return virtualPath;

            int slash = virtualPath.LastIndexOf('/');
            int backslash = virtualPath.LastIndexOf('\\');

            int idx = Math.Max(slash, backslash);

            if (idx >= 0 && idx + 1 < virtualPath.Length)
                return virtualPath.Substring(idx + 1);

            return virtualPath;
        }

        internal static bool IsContainerName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return name.EndsWith(".pak", StringComparison.OrdinalIgnoreCase) ||
                   name.EndsWith(".std", StringComparison.OrdinalIgnoreCase) ||
                   name.EndsWith(".num", StringComparison.OrdinalIgnoreCase) ||
                   name.EndsWith(".fmd", StringComparison.OrdinalIgnoreCase) ||
                   name.EndsWith(".fhm", StringComparison.OrdinalIgnoreCase);
        }

        internal static bool IsImageFile(string name)
        {
            return !string.IsNullOrEmpty(name) &&
                   name.EndsWith(".nut", StringComparison.OrdinalIgnoreCase);
        }
        internal static bool IsAudioFile(string name)
        {
            return !string.IsNullOrEmpty(name) &&
                   name.EndsWith(".nps", StringComparison.OrdinalIgnoreCase);
        }
        internal static void ReadFileEntry(FileEntry entry, byte[] gameBin)
        {
            if (entry == null) return;
            if (entry.Data != null) return;

            byte[] data = new byte[entry.Size];
            Buffer.BlockCopy(gameBin, (int)entry.Offset, data, 0, (int)entry.Size);
            entry.Data = data;
        }

        /// <summary>
        /// This method is for guessing file extensions based on magic numbers.
        /// Useful for cases when containers like .std or .num do not store file names.
        /// </summary>
        /// <param name="probableMagic"></param>
        /// <returns>the extension or .unk</returns>
        internal static string TryToGuessExt(uint probableMagic)
        {
            switch (probableMagic)
            {
                case 0x324d4954: // TIM2
                    return ".nut";
                case 0x5044554e: // NUDP
                    return ".nud";
                case 0x4653504e: // NPFS
                    return ".nps";
                default:
                    return ".unk";
            }
        }

        internal static void ReadNPSHeader(FileEntry header, FileEntry npsBin, byte[] gameBinData, string prefix = "sound")
        {
            if (header == null || npsBin == null) return;

            using (var ms = new MemoryStream(gameBinData))
            using (var reader = new BinaryReader(ms))
            {
                ms.Seek(header.Offset, SeekOrigin.Begin);
                reader.ReadUInt32(); // unknown
                header.FilesCount = reader.ReadUInt32();
                npsBin.FilesCount = header.FilesCount;
                header.Children = new FileEntry[header.FilesCount];
                npsBin.Children = new FileEntry[header.FilesCount];
                npsBin.IsContainer = true;
                npsBin.Size = reader.ReadUInt32() << PAGE_SHIFT;
                reader.ReadUInt32(); // unknown
                for (int i = 0; i < header.FilesCount; i++)
                {
                    FileEntry childEntry = new FileEntry
                    {
                        Offset = reader.ReadUInt32() << PAGE_SHIFT,
                        Parent = npsBin,
                        IsContainer = false,
                        Name = $"{prefix}_{i:00000}.nps",
                    };
                    npsBin.Children[i] = childEntry;
                }
                CalculateChildrenSize(npsBin);
            }
        }
        public static FileEntry FindChildByName(FileEntry parent, string name)
        {
            if (parent == null || parent.Children == null) return null;

            for (int i = 0; i < parent.Children.Length; i++)
            {
                FileEntry e = parent.Children[i];
                if (e != null && e.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return e;
            }
            return null;
        }
    }
}
