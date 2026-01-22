using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace FootballKingdomFileExplorer
{
    public class TM2
    {
        public int magic;
        public byte fileFormatRevision;
        public byte format;
        public short pictureCount;
        public int reserved1;
        public int reserved2;
        public TM2Picture[] pictures;
        private byte[] buffer;

        public TM2(byte[] data)
        {
            buffer = data;
            using (MemoryStream ms = new MemoryStream(data))
            using (BinaryReader br = new BinaryReader(ms))
            {
                magic = br.ReadInt32();
                fileFormatRevision = br.ReadByte();
                format = br.ReadByte();
                pictureCount = br.ReadInt16();
                reserved1 = br.ReadInt32();
                reserved2 = br.ReadInt32();
                pictures = new TM2Picture[pictureCount];
                LoadTM2Pictures(ms.Position);
            }
        }

        private void LoadTM2Pictures(long pos)
        {
            if (pictureCount <= 0 || pictures == null)
                return;

            using (MemoryStream ms = new MemoryStream(buffer))
            using (BinaryReader br = new BinaryReader(ms))
            {
                for (int i = 0; i < pictureCount; i++)
                {
                    ms.Seek(pos, SeekOrigin.Begin);
                    pictures[i] = new TM2Picture(br.ReadBytes(0x30));
                    pos += pictures[i].totalSize;
                }
            }
        }

        private long GetPictureOffset(int pictureId)
        {
            long offset = 0x10; //always starts here
            while (pictureId-- > 0)
                offset += pictures[pictureId].totalSize;

            return offset;
        }

        public Bitmap DecodeImage(int pictureId)
        {
            long pos = GetPictureOffset(pictureId);
            TM2Picture pic = pictures[pictureId];
            int w = pic.width;
            int h = pic.height;
            if (w <= 0 || h <= 0)
                return null;

            byte[] imageData;
            byte[] clutData;

            using (MemoryStream ms = new MemoryStream(buffer))
            using (BinaryReader br = new BinaryReader(ms))
            {
                ms.Seek(pos + pic.headerSize, SeekOrigin.Begin);

                imageData = br.ReadBytes(pic.ImageSize);
                clutData = br.ReadBytes(pic.clutSize);

            }
            int[] palette = null;
            if (pic.imageColorType == TM2ColorType.INDEXED_4BPP ||
                pic.imageColorType == TM2ColorType.INDEXED_8BPP)
            {
                palette = BuildPaletteARGB(pic, clutData);
                if (palette == null || palette.Length == 0)
                    return null;
            }

            byte[] bgra = new byte[w * h * 4];

            if (pic.imageColorType == TM2ColorType.A1B5G5R5)
            {
                Decode_A1B5G5R5_ToBGRA(imageData, bgra, w, h);
            }
            else if (pic.imageColorType == TM2ColorType.X8B8G8R8)
            {
                Decode_X8B8G8R8_ToBGRA(imageData, bgra, w, h);
            }
            else if (pic.imageColorType == TM2ColorType.A8B8G8R8)
            {
                Decode_A8B8G8R8_ToBGRA(imageData, bgra, w, h);
            }
            else if (pic.imageColorType == TM2ColorType.INDEXED_8BPP)
            {
                Decode_INDEX8_ToBGRA(imageData, bgra, w, h, palette);
            }
            else if (pic.imageColorType == TM2ColorType.INDEXED_4BPP)
            {
                Decode_INDEX4_ToBGRA(imageData, bgra, w, h, palette);
            }
            else
            {
                return null;
            }

            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                int dstStride = bd.Stride;
                IntPtr dst = bd.Scan0;

                if (dstStride == w * 4)
                {
                    Marshal.Copy(bgra, 0, dst, bgra.Length);
                }
                else
                {
                    int rowBytes = w * 4;
                    for (int y = 0; y < h; y++)
                    {
                        Marshal.Copy(bgra, y * rowBytes, new IntPtr(dst.ToInt64() + (long)y * dstStride), rowBytes);
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(bd);
            }

            return bmp;
        }
        private static int[] BuildPaletteARGB(TM2Picture pic, byte[] clutData)
        {
            if (clutData == null || clutData.Length == 0)
                return null;

            int bpc = BytesPerColor(pic.clutColorType);
            if (bpc <= 0)
                return null;

            int count = clutData.Length / bpc;
            if (count <= 0)
                return null;

            int[] pal = new int[count];

            int p = 0;
            for (int i = 0; i < count; i++)
            {
                pal[i] = ReadColorARGB(pic.clutColorType, clutData, p);
                p += bpc;
            }
            return pal;
        }
        private static int BytesPerColor(TM2ColorType t)
        {
            if (t == TM2ColorType.A1B5G5R5) return 2;
            if (t == TM2ColorType.X8B8G8R8) return 3;
            if (t == TM2ColorType.A8B8G8R8) return 4;
            return 0;
        }

        private static int ReadColorARGB(TM2ColorType t, byte[] data, int ofs)
        {
            if (t == TM2ColorType.A1B5G5R5)
            {
                ushort v = (ushort)(data[ofs] | (data[ofs + 1] << 8));

                int a = ((v & 0x8000) != 0) ? 255 : 0;
                int b5 = (v >> 10) & 0x1F;
                int g5 = (v >> 5) & 0x1F;
                int r5 = (v >> 0) & 0x1F;

                int r = (r5 << 3) | (r5 >> 2);
                int g = (g5 << 3) | (g5 >> 2);
                int b = (b5 << 3) | (b5 >> 2);

                return (a << 24) | (r << 16) | (g << 8) | b;
            }

            if (t == TM2ColorType.X8B8G8R8)
            {
                int r = data[ofs + 0];
                int g = data[ofs + 1];
                int b = data[ofs + 2];
                int a = 255;
                return (a << 24) | (r << 16) | (g << 8) | b;
            }

            if (t == TM2ColorType.A8B8G8R8)
            {
                int r = data[ofs + 0];
                int g = data[ofs + 1];
                int b = data[ofs + 2];
                int a = data[ofs + 3];
                return (a << 24) | (r << 16) | (g << 8) | b;
            }

            return unchecked((int)0xFFFF00FF);
        }

        private static void Decode_A1B5G5R5_ToBGRA(byte[] src, byte[] dstBGRA, int w, int h)
        {
            int pixels = w * h;
            int srcPos = 0;
            int dstPos = 0;

            for (int i = 0; i < pixels; i++)
            {
                if (srcPos + 1 >= src.Length) break;

                ushort v = (ushort)(src[srcPos] | (src[srcPos + 1] << 8));
                srcPos += 2;

                int a = ((v & 0x8000) != 0) ? 255 : 0;
                int b5 = (v >> 10) & 0x1F;
                int g5 = (v >> 5) & 0x1F;
                int r5 = (v >> 0) & 0x1F;

                byte r = (byte)((r5 << 3) | (r5 >> 2));
                byte g = (byte)((g5 << 3) | (g5 >> 2));
                byte b = (byte)((b5 << 3) | (b5 >> 2));
                byte aa = (byte)a;

                dstBGRA[dstPos + 0] = b;
                dstBGRA[dstPos + 1] = g;
                dstBGRA[dstPos + 2] = r;
                dstBGRA[dstPos + 3] = aa;
                dstPos += 4;
            }
        }

        private static void Decode_X8B8G8R8_ToBGRA(byte[] src, byte[] dstBGRA, int w, int h)
        {
            int pixels = w * h;
            int srcPos = 0;
            int dstPos = 0;

            for (int i = 0; i < pixels; i++)
            {
                if (srcPos + 3 >= src.Length) break;

                byte r = src[srcPos + 0];
                byte g = src[srcPos + 1];
                byte b = src[srcPos + 2];
                byte a = 255;

                srcPos += 4;

                dstBGRA[dstPos + 0] = b;
                dstBGRA[dstPos + 1] = g;
                dstBGRA[dstPos + 2] = r;
                dstBGRA[dstPos + 3] = a;
                dstPos += 4;
            }
        }

        private static void Decode_A8B8G8R8_ToBGRA(byte[] src, byte[] dstBGRA, int w, int h)
        {
            int pixels = w * h;
            int srcPos = 0;
            int dstPos = 0;

            for (int i = 0; i < pixels; i++)
            {
                if (srcPos + 3 >= src.Length) break;

                byte r = src[srcPos + 0];
                byte g = src[srcPos + 1];
                byte b = src[srcPos + 2];
                byte a = src[srcPos + 3];

                srcPos += 4;

                dstBGRA[dstPos + 0] = b;
                dstBGRA[dstPos + 1] = g;
                dstBGRA[dstPos + 2] = r;
                dstBGRA[dstPos + 3] = a;
                dstPos += 4;
            }
        }
        private static void Decode_INDEX8_ToBGRA(byte[] src, byte[] dstBGRA, int w, int h, int[] palARGB)
        {
            int pixels = w * h;
            int srcPos = 0;
            int dstPos = 0;

            for (int i = 0; i < pixels; i++)
            {
                if (srcPos >= src.Length) break;

                int idx = src[srcPos++];
                int c = palARGB[idx];

                dstBGRA[dstPos + 0] = (byte)(c & 0xFF);
                dstBGRA[dstPos + 1] = (byte)((c >> 8) & 0xFF);
                dstBGRA[dstPos + 2] = (byte)((c >> 16) & 0xFF);
                dstBGRA[dstPos + 3] = (byte)((c >> 24) & 0xFF);
                dstPos += 4;
            }
        }

        public static void Convert4BPPto8BPP(byte[] src4bpp, byte[] dst8bpp, int w, int h)
        {
            int bufferByteSize = (w * h + 1) / 2;
            for (int i = 0; i < bufferByteSize; i++)
            {
                byte b = src4bpp[i];
                byte nybbleLow = (byte)(b & 0xF);
                byte nybbleHigh = (byte)(b >> 4);
                dst8bpp[i * 2] = nybbleLow;
                dst8bpp[i * 2 + 1] = nybbleHigh;
            }
        }

        private static void Decode_INDEX4_ToBGRA(byte[] src, byte[] dstBGRA, int w, int h, int[] palARGB)
        {
            int pixels = w * h;

            byte[] src8bpp = new byte[pixels];

            Convert4BPPto8BPP(src, src8bpp, w, h);

            Decode_INDEX8_ToBGRA(src8bpp, dstBGRA, w, h, palARGB);
        }
    }
}
