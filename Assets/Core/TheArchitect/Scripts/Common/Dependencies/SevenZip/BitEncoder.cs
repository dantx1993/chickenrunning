namespace TheArchitect.Dependencies.SevenZip.Compression.RangeCoder
{
    internal struct BitEncoder
    {
        public const int kNumBitModelTotalBits = 11;
        public const uint kBitModelTotal = 2048;
        private const int kNumMoveBits = 5;
        private const int kNumMoveReducingBits = 2;
        public const int kNumBitPriceShiftBits = 6;
        private uint Prob;
        private static uint[] ProbPrices = new uint[512];

        public void Init() => Prob = 1024U;

        public void UpdateModel(uint symbol)
        {
            if (symbol == 0U)
                Prob += 2048U - Prob >> 5;
            else
                Prob -= Prob >> 5;
        }

        public void Encode(Encoder encoder, uint symbol)
        {
            uint num = (encoder.Range >> 11) * Prob;
            if (symbol == 0U)
            {
                encoder.Range = num;
                Prob += 2048U - Prob >> 5;
            }
            else
            {
                encoder.Low += (ulong)num;
                encoder.Range -= num;
                Prob -= Prob >> 5;
            }
            if (encoder.Range >= 16777216U)
                return;
            encoder.Range <<= 8;
            encoder.ShiftLow();
        }

        static BitEncoder()
        {
            for (int index1 = 8; index1 >= 0; --index1)
            {
                uint num1 = (uint)(1 << 9 - index1 - 1);
                uint num2 = (uint)(1 << 9 - index1);
                for (uint index2 = num1; index2 < num2; ++index2)
                    ProbPrices[(int)index2] = (uint)(index1 << 6) + ((uint)((int)num2 - (int)index2 << 6) >> 9 - index1 - 1);
            }
        }

        public uint GetPrice(uint symbol) => ProbPrices[((Prob - symbol ^ -(int)symbol) & 2047L) >> 2];

        public uint GetPrice0() => ProbPrices[(int)(Prob >> 2)];

        public uint GetPrice1() => ProbPrices[(int)(2048U - Prob >> 2)];
    }
}
