using System.IO;
namespace FootballKingdomFileExplorer
{
    public enum TM2ColorType : byte
    {
        UNDEFINED,
        A1B5G5R5,
        X8B8G8R8,
        A8B8G8R8,
        INDEXED_4BPP,
        INDEXED_8BPP,
    }

    public class TM2Picture
    {
        public int totalSize;
        public int clutSize;
        public int ImageSize;
        public short headerSize;
        public short clutColorsCount;

        public byte pictureFormat;
        public byte mimpapCount;
        public TM2ColorType clutColorType;
        public TM2ColorType imageColorType;
        public short width;
        public short height;
        public long gstexRegister1;

        public long gstexRegister2;
        public int gsFalgsRegister;
        public int gsClutregister;

        public TM2Picture(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            using (BinaryReader br = new BinaryReader(ms))
            {
                totalSize = br.ReadInt32();
                clutSize = br.ReadInt32();
                ImageSize = br.ReadInt32();
                headerSize = br.ReadInt16();
                clutColorsCount = br.ReadInt16();
                pictureFormat = br.ReadByte();
                mimpapCount = br.ReadByte();
                clutColorType = (TM2ColorType)br.ReadByte();
                imageColorType = (TM2ColorType)br.ReadByte();
                width = br.ReadInt16();
                height = br.ReadInt16();
                gstexRegister1 = br.ReadInt64();
                gstexRegister2 = br.ReadInt64();
                gsFalgsRegister = br.ReadInt32();
                gsClutregister = br.ReadInt32();
            }
        }
    }
}