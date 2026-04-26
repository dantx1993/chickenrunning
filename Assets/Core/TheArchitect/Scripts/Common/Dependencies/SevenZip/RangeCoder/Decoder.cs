using System.IO;

namespace TheArchitect.Dependencies.SevenZip.Compression.RangeCoder
{
    internal class Decoder
    {
        public const uint kTopValue = 16777216;
        public uint Range;
        public uint Code;
        public Stream Stream;

        public void Init(Stream stream)
        {
            Stream = stream;
            Code = 0U;
            Range = uint.MaxValue;
            for (int index = 0; index < 5; ++index)
                Code = Code << 8 | (byte)Stream.ReadByte();
        }

        public void ReleaseStream() => Stream = (Stream)null;

        public void CloseStream() => Stream.Close();

        public void Normalize()
        {
            for (; Range < 16777216U; Range <<= 8)
                Code = Code << 8 | (byte)Stream.ReadByte();
        }

        public void Normalize2()
        {
            if (Range >= 16777216U)
                return;
            Code = Code << 8 | (byte)Stream.ReadByte();
            Range <<= 8;
        }

        public uint GetThreshold(uint total) => Code / (Range /= total);

        public void Decode(uint start, uint size, uint total)
        {
            Code -= start * Range;
            Range *= size;
            Normalize();
        }

        public uint DecodeDirectBits(int numTotalBits)
        {
            uint range = Range;
            uint num1 = Code;
            uint num2 = 0;
            for (int index = numTotalBits; index > 0; --index)
            {
                range >>= 1;
                uint num3 = num1 - range >> 31;
                num1 -= range & num3 - 1U;
                num2 = (uint)((int)num2 << 1 | 1 - (int)num3);
                if (range < 16777216U)
                {
                    num1 = num1 << 8 | (byte)Stream.ReadByte();
                    range <<= 8;
                }
            }
            Range = range;
            Code = num1;
            return num2;
        }

        public uint DecodeBit(uint size0, int numTotalBits)
        {
            uint num1 = (Range >> numTotalBits) * size0;
            uint num2;
            if (Code < num1)
            {
                num2 = 0U;
                Range = num1;
            }
            else
            {
                num2 = 1U;
                Code -= num1;
                Range -= num1;
            }
            Normalize();
            return num2;
        }
    }
}
