using System;
using System.IO;
using TheArchitect.Dependencies.SevenZip.Compression.LZMA;

namespace TheArchitect.Dependencies.SevenZip
{
    public static class UI
    {
        public static void CompressMemoryStream(ref MemoryStream inStream, ref MemoryStream outStream, int compressionLevel)
        {
            int num1 = 1 << compressionLevel;
            int num2 = 2;
            int num3 = 3;
            int num4 = 0;
            int num5 = 2;
            int maxValue = byte.MaxValue;
            string str = "bt4";
            bool flag = false;
            CoderPropID[] propIDs = new CoderPropID[8]
            {
                CoderPropID.DictionarySize,
                CoderPropID.PosStateBits,
                CoderPropID.LitContextBits,
                CoderPropID.LitPosBits,
                CoderPropID.Algorithm,
                CoderPropID.NumFastBytes,
                CoderPropID.MatchFinder,
                CoderPropID.EndMarker
            };
            object[] properties = new object[8]
            {
                num1,
                num2,
                num3,
                num4,
                num5,
                maxValue,
                str,
                flag
            };
            Encoder encoder = new Encoder();
            encoder.SetCoderProperties(propIDs, properties);
            encoder.WriteCoderProperties(outStream);
            long num6 = !flag ? inStream.Length : -1L;
            for (int index = 0; index < 8; ++index)
                outStream.WriteByte((byte)(num6 >> 8 * index));
            encoder.Code(inStream, outStream, inStream.Length, 0L, null);
            outStream.Seek(0L, SeekOrigin.Begin);
        }

        public static void DecompressMemoryStream(ref MemoryStream inStream, ref MemoryStream outStream)
        {
            byte[] numArray = new byte[5];
            if (inStream.Read(numArray, 0, 5) != 5)
                throw new Exception("input .lzma is too short");
            Decoder decoder = new Decoder();
            decoder.SetDecoderProperties(numArray);
            long outSize = 0;
            for (int index = 0; index < 8; ++index)
            {
                int num = inStream.ReadByte();
                if (num < 0)
                    throw new Exception("Can't Read 1");
                outSize |= (long)(byte)num << 8 * index;
            }
            long inSize = inStream.Length - inStream.Position;
            decoder.Code(inStream, outStream, inSize, outSize, null);
            outStream.Seek(0L, SeekOrigin.Begin);
        }
    }
}