namespace TheArchitect.Dependencies.SevenZip.Compression.RangeCoder
{
    internal struct BitTreeEncoder
    {
        private BitEncoder[] Models;
        private int NumBitLevels;

        public BitTreeEncoder(int numBitLevels)
        {
            NumBitLevels = numBitLevels;
            Models = new BitEncoder[1 << numBitLevels];
        }

        public void Init()
        {
            for (uint index = 1; (long)index < (long)(1 << NumBitLevels); ++index)
                Models[(int)index].Init();
        }

        public void Encode(Encoder rangeEncoder, uint symbol)
        {
            uint index = 1;
            int numBitLevels = NumBitLevels;
            while (numBitLevels > 0)
            {
                --numBitLevels;
                uint symbol1 = symbol >> numBitLevels & 1U;
                Models[(int)index].Encode(rangeEncoder, symbol1);
                index = index << 1 | symbol1;
            }
        }

        public void ReverseEncode(Encoder rangeEncoder, uint symbol)
        {
            uint index1 = 1;
            for (uint index2 = 0; index2 < NumBitLevels; ++index2)
            {
                uint symbol1 = symbol & 1U;
                Models[(int)index1].Encode(rangeEncoder, symbol1);
                index1 = index1 << 1 | symbol1;
                symbol >>= 1;
            }
        }

        public uint GetPrice(uint symbol)
        {
            uint price = 0;
            uint index = 1;
            int numBitLevels = NumBitLevels;
            while (numBitLevels > 0)
            {
                --numBitLevels;
                uint symbol1 = symbol >> numBitLevels & 1U;
                price += Models[(int)index].GetPrice(symbol1);
                index = (index << 1) + symbol1;
            }
            return price;
        }

        public uint ReverseGetPrice(uint symbol)
        {
            uint price = 0;
            uint index = 1;
            for (int numBitLevels = NumBitLevels; numBitLevels > 0; --numBitLevels)
            {
                uint symbol1 = symbol & 1U;
                symbol >>= 1;
                price += Models[(int)index].GetPrice(symbol1);
                index = index << 1 | symbol1;
            }
            return price;
        }

        public static uint ReverseGetPrice(
          BitEncoder[] Models,
          uint startIndex,
          int NumBitLevels,
          uint symbol)
        {
            uint price = 0;
            uint num = 1;
            for (int index = NumBitLevels; index > 0; --index)
            {
                uint symbol1 = symbol & 1U;
                symbol >>= 1;
                price += Models[(int)startIndex + (int)num].GetPrice(symbol1);
                num = num << 1 | symbol1;
            }
            return price;
        }

        public static void ReverseEncode(
          BitEncoder[] Models,
          uint startIndex,
          Encoder rangeEncoder,
          int NumBitLevels,
          uint symbol)
        {
            uint num = 1;
            for (int index = 0; index < NumBitLevels; ++index)
            {
                uint symbol1 = symbol & 1U;
                Models[(int)startIndex + (int)num].Encode(rangeEncoder, symbol1);
                num = num << 1 | symbol1;
                symbol >>= 1;
            }
        }
    }
}
