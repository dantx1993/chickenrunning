namespace TheArchitect.Dependencies.SevenZip
{
    internal class CRC
    {
        public static readonly uint[] Table = new uint[256];
        private uint _value = uint.MaxValue;

        static CRC()
        {
            for (uint index1 = 0; index1 < 256U; ++index1)
            {
                uint num = index1;
                for (int index2 = 0; index2 < 8; ++index2)
                {
                    if ((num & 1U) > 0U)
                        num = num >> 1 ^ 3988292384U;
                    else
                        num >>= 1;
                }
                Table[(int)index1] = num;
            }
        }

        public void Init() => _value = uint.MaxValue;

        public void UpdateByte(byte b) => _value = Table[(byte)_value ^ b] ^ _value >> 8;

        public void Update(byte[] data, uint offset, uint size)
        {
            for (uint index = 0; index < size; ++index)
                _value = Table[(byte)_value ^ data[(int)offset + (int)index]] ^ _value >> 8;
        }

        public uint GetDigest() => _value ^ uint.MaxValue;

        private static uint CalculateDigest(byte[] data, uint offset, uint size)
        {
            CRC crc = new CRC();
            crc.Update(data, offset, size);
            return crc.GetDigest();
        }

        private static bool VerifyDigest(uint digest, byte[] data, uint offset, uint size) => (int)CalculateDigest(data, offset, size) == (int)digest;
    }
}
