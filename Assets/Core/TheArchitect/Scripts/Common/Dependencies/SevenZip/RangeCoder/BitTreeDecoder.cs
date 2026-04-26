namespace TheArchitect.Dependencies.SevenZip.Compression.RangeCoder
{
    internal struct BitTreeDecoder
    {
        private BitDecoder[] Models;
        private int NumBitLevels;

        public BitTreeDecoder(int numBitLevels)
        {
            NumBitLevels = numBitLevels;
            Models = new BitDecoder[1 << numBitLevels];
        }

        public void Init()
        {
            for (uint index = 1; index < 1 << NumBitLevels; ++index)
                Models[(int)index].Init();
        }

        public uint Decode(Decoder rangeDecoder)
        {
            uint index = 1;
            for (int numBitLevels = NumBitLevels; numBitLevels > 0; --numBitLevels)
                index = (index << 1) + Models[(int)index].Decode(rangeDecoder);
            return index - (uint)(1 << NumBitLevels);
        }

        public uint ReverseDecode(Decoder rangeDecoder)
        {
            uint index1 = 1;
            uint num1 = 0;
            for (int index2 = 0; index2 < NumBitLevels; ++index2)
            {
                uint num2 = Models[(int)index1].Decode(rangeDecoder);
                index1 = (index1 << 1) + num2;
                num1 |= num2 << index2;
            }
            return num1;
        }

        public static uint ReverseDecode(
          BitDecoder[] Models,
          uint startIndex,
          Decoder rangeDecoder,
          int NumBitLevels)
        {
            uint num1 = 1;
            uint num2 = 0;
            for (int index = 0; index < NumBitLevels; ++index)
            {
                uint num3 = Models[(int)startIndex + (int)num1].Decode(rangeDecoder);
                num1 = (num1 << 1) + num3;
                num2 |= num3 << index;
            }
            return num2;
        }
    }
}
