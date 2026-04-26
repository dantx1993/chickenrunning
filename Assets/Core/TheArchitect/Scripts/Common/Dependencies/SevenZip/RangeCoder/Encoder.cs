using System.IO;

namespace TheArchitect.Dependencies.SevenZip.Compression.RangeCoder
{
    internal class Encoder
    {
        public const uint kTopValue = 16777216;
        private Stream _stream;
        private uint _cacheSize;
        private byte _cache;
        private long _startPosition;

        public ulong Low;
        public uint Range;

        public void SetStream(Stream stream) => _stream = stream;

        public void ReleaseStream() => _stream = null;

        public void Init()
        {
            _startPosition = _stream.Position;
            Low = 0UL;
            Range = uint.MaxValue;
            _cacheSize = 1U;
            _cache = (byte)0;
        }

        public void FlushData()
        {
            for (int index = 0; index < 5; ++index)
                ShiftLow();
        }

        public void FlushStream() => _stream.Flush();

        public void CloseStream() => _stream.Close();

        public void Encode(uint start, uint size, uint total)
        {
            Low += start * (Range /= total);
            Range *= size;
            while (Range < 16777216U)
            {
                Range <<= 8;
                ShiftLow();
            }
        }

        public void ShiftLow()
        {
            if ((uint)Low < 4278190080U || (uint)(Low >> 32) == 1U)
            {
                byte num = _cache;
                do
                {
                    _stream.WriteByte((byte)(num + (Low >> 32)));
                    num = byte.MaxValue;
                }
                while (--_cacheSize > 0U);
                _cache = (byte)((uint)Low >> 24);
            }
            ++_cacheSize;
            Low <<= 8;
        }

        public void EncodeDirectBits(uint v, int numTotalBits)
        {
            for (int index = numTotalBits - 1; index >= 0; --index)
            {
                Range >>= 1;
                if (((int)(v >> index) & 1) == 1)
                    Low += Range;
                if (Range < 16777216U)
                {
                    Range <<= 8;
                    ShiftLow();
                }
            }
        }

        public void EncodeBit(uint size0, int numTotalBits, uint symbol)
        {
            uint num = (Range >> numTotalBits) * size0;
            if (symbol == 0U)
            {
                Range = num;
            }
            else
            {
                Low += num;
                Range -= num;
            }
            while (Range < 16777216U)
            {
                Range <<= 8;
                ShiftLow();
            }
        }

        public long GetProcessedSizeAdd() => _cacheSize + _stream.Position - _startPosition + 4L;
    }
}
