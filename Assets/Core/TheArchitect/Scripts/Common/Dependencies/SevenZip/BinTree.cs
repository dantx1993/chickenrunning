using System;
using System.IO;

namespace TheArchitect.Dependencies.SevenZip.Compression.LZ
{
    public class BinTree : InWindow, IMatchFinder, IInWindowStream
    {
        private uint _cyclicBufferPos;
        private uint _cyclicBufferSize = 0;
        private uint _matchMaxLen;
        private uint[] _son;
        private uint[] _hash;
        private uint _cutValue = byte.MaxValue;
        private uint _hashMask;
        private uint _hashSizeSum = 0;
        private bool HASH_ARRAY = true;
        private const uint kHash2Size = 1024;
        private const uint kHash3Size = 65536;
        private const uint kBT2HashSize = 65536;
        private const uint kStartMaxLen = 1;
        private const uint kHash3Offset = 1024;
        private const uint kEmptyHashValue = 0;
        private const uint kMaxValForNormalize = 2147483647;
        private uint kNumHashDirectBytes = 0;
        private uint kMinMatchCheck = 4;
        private uint kFixHashSize = 66560;

        public void SetType(int numHashBytes)
        {
            HASH_ARRAY = numHashBytes > 2;
            if (HASH_ARRAY)
            {
                kNumHashDirectBytes = 0U;
                kMinMatchCheck = 4U;
                kFixHashSize = 66560U;
            }
            else
            {
                kNumHashDirectBytes = 2U;
                kMinMatchCheck = 3U;
                kFixHashSize = 0U;
            }
        }

        public new void SetStream(Stream stream) => base.SetStream(stream);

        public new void ReleaseStream() => base.ReleaseStream();

        public new void Init()
        {
            base.Init();
            for (uint index = 0; index < _hashSizeSum; ++index)
                _hash[(int)index] = 0U;
            _cyclicBufferPos = 0U;
            ReduceOffsets(-1);
        }

        public new void MovePos()
        {
            if (++_cyclicBufferPos >= _cyclicBufferSize)
                _cyclicBufferPos = 0U;
            base.MovePos();
            if (_pos != int.MaxValue)
                return;
            Normalize();
        }

        public new byte GetIndexByte(int index) => base.GetIndexByte(index);

        public new uint GetMatchLen(int index, uint distance, uint limit) => base.GetMatchLen(index, distance, limit);

        public new uint GetNumAvailableBytes() => base.GetNumAvailableBytes();

        public void Create(
          uint historySize,
          uint keepAddBufferBefore,
          uint matchMaxLen,
          uint keepAddBufferAfter)
        {
            if (historySize > 2147483391U)
                throw new Exception();
            _cutValue = 16U + (matchMaxLen >> 1);
            uint keepSizeReserv = (historySize + keepAddBufferBefore + matchMaxLen + keepAddBufferAfter) / 2U + 256U;
            Create(historySize + keepAddBufferBefore, matchMaxLen + keepAddBufferAfter, keepSizeReserv);
            _matchMaxLen = matchMaxLen;
            uint num1 = historySize + 1U;
            if ((int)_cyclicBufferSize != (int)num1)
                _son = new uint[(int)(_cyclicBufferSize = num1) * 2];
            uint num2 = 65536;
            if (HASH_ARRAY)
            {
                uint num3 = historySize - 1U;
                uint num4 = num3 | num3 >> 1;
                uint num5 = num4 | num4 >> 2;
                uint num6 = num5 | num5 >> 4;
                uint num7 = (num6 | num6 >> 8) >> 1 | ushort.MaxValue;
                if (num7 > 16777216U)
                    num7 >>= 1;
                _hashMask = num7;
                num2 = num7 + 1U + kFixHashSize;
            }
            if ((int)num2 == (int)_hashSizeSum)
                return;
            _hash = new uint[(int)(_hashSizeSum = num2)];
        }

        public uint GetMatches(uint[] distances)
        {
            uint num1;
            if (_pos + _matchMaxLen <= _streamPos)
            {
                num1 = _matchMaxLen;
            }
            else
            {
                num1 = _streamPos - _pos;
                if (num1 < kMinMatchCheck)
                {
                    MovePos();
                    return 0;
                }
            }
            uint matches = 0;
            uint num2 = _pos > _cyclicBufferSize ? _pos - _cyclicBufferSize : 0U;
            uint index1 = _bufferOffset + _pos;
            uint num3 = 1;
            uint index2 = 0;
            uint num4 = 0;
            uint num5;
            if (HASH_ARRAY)
            {
                uint num6 = CRC.Table[_bufferBase[(int)index1]] ^ _bufferBase[(int)index1 + 1];
                index2 = num6 & 1023U;
                uint num7 = num6 ^ (uint)_bufferBase[(int)index1 + 2] << 8;
                num4 = num7 & ushort.MaxValue;
                num5 = (num7 ^ CRC.Table[(int)_bufferBase[(int)index1 + 3]] << 5) & _hashMask;
            }
            else
                num5 = _bufferBase[(int)index1] ^ (uint)_bufferBase[(int)index1 + 1] << 8;
            uint num8 = _hash[(int)kFixHashSize + (int)num5];
            if (HASH_ARRAY)
            {
                uint num9 = _hash[(int)index2];
                uint num10 = _hash[1024 + (int)num4];
                _hash[(int)index2] = _pos;
                _hash[1024 + (int)num4] = _pos;
                if (num9 > num2 && (int)_bufferBase[(int)_bufferOffset + (int)num9] == (int)_bufferBase[(int)index1])
                {
                    uint[] numArray1 = distances;
                    int index3 = (int)matches;
                    uint num11 = (uint)(index3 + 1);
                    int num12;
                    num3 = (uint)(num12 = 2);
                    numArray1[index3] = (uint)num12;
                    uint[] numArray2 = distances;
                    int index4 = (int)num11;
                    matches = (uint)(index4 + 1);
                    int num13 = (int)_pos - (int)num9 - 1;
                    numArray2[index4] = (uint)num13;
                }
                if (num10 > num2 && _bufferBase[(int)_bufferOffset + (int)num10] == _bufferBase[(int)index1])
                {
                    if ((int)num10 == (int)num9)
                        matches -= 2U;
                    uint[] numArray3 = distances;
                    int index5 = (int)matches;
                    uint num14 = (uint)(index5 + 1);
                    int num15;
                    num3 = (uint)(num15 = 3);
                    numArray3[index5] = (uint)num15;
                    uint[] numArray4 = distances;
                    int index6 = (int)num14;
                    matches = (uint)(index6 + 1);
                    int num16 = (int)_pos - (int)num10 - 1;
                    numArray4[index6] = (uint)num16;
                    num9 = num10;
                }
                if (matches != 0U && (int)num9 == (int)num8)
                {
                    matches -= 2U;
                    num3 = 1U;
                }
            }
            _hash[(int)kFixHashSize + (int)num5] = _pos;
            uint index7 = (uint)(((int)_cyclicBufferPos << 1) + 1);
            uint index8 = _cyclicBufferPos << 1;
            uint val2;
            uint val1 = val2 = kNumHashDirectBytes;
            if (kNumHashDirectBytes > 0U && num8 > num2 && _bufferBase[(int)_bufferOffset + (int)num8 + (int)kNumHashDirectBytes] != _bufferBase[(int)index1 + (int)kNumHashDirectBytes])
            {
                uint[] numArray5 = distances;
                int index9 = (int)matches;
                uint num17 = (uint)(index9 + 1);
                int numHashDirectBytes;
                num3 = (uint)(numHashDirectBytes = (int)kNumHashDirectBytes);
                numArray5[index9] = (uint)numHashDirectBytes;
                uint[] numArray6 = distances;
                int index10 = (int)num17;
                matches = (uint)(index10 + 1);
                int num18 = (int)_pos - (int)num8 - 1;
                numArray6[index10] = (uint)num18;
            }
            uint cutValue = _cutValue;
            uint index11;
            while (true)
            {
                if (num8 > num2 && cutValue-- != 0U)
                {
                    uint num19 = _pos - num8;
                    index11 = (uint)((num19 <= _cyclicBufferPos ? (int)_cyclicBufferPos - (int)num19 : (int)_cyclicBufferPos - (int)num19 + (int)_cyclicBufferSize) << 1);
                    uint num20 = _bufferOffset + num8;
                    uint num21 = Math.Min(val1, val2);
                    if (_bufferBase[(int)num20 + (int)num21] == _bufferBase[(int)index1 + (int)num21])
                    {
                        do
                            ;
                        while ((int)++num21 != (int)num1 && _bufferBase[(int)num20 + (int)num21] == _bufferBase[(int)index1 + (int)num21]);
                        if (num3 < num21)
                        {
                            uint[] numArray7 = distances;
                            int index12 = (int)matches;
                            uint num22 = (uint)(index12 + 1);
                            int num23;
                            num3 = (uint)(num23 = (int)num21);
                            numArray7[index12] = (uint)num23;
                            uint[] numArray8 = distances;
                            int index13 = (int)num22;
                            matches = (uint)(index13 + 1);
                            int num24 = (int)num19 - 1;
                            numArray8[index13] = (uint)num24;
                            if ((int)num21 == (int)num1)
                                goto label_25;
                        }
                    }
                    if (_bufferBase[(int)num20 + (int)num21] < _bufferBase[(int)index1 + (int)num21])
                    {
                        _son[(int)index8] = num8;
                        index8 = index11 + 1U;
                        num8 = _son[(int)index8];
                        val2 = num21;
                    }
                    else
                    {
                        _son[(int)index7] = num8;
                        index7 = index11;
                        num8 = _son[(int)index7];
                        val1 = num21;
                    }
                }
                else
                    break;
            }
            _son[(int)index7] = _son[(int)index8] = 0U;
            goto label_32;
        label_25:
            _son[(int)index8] = _son[(int)index11];
            _son[(int)index7] = _son[(int)index11 + 1];
        label_32:
            MovePos();
            return matches;
        }

        public void Skip(uint num)
        {
            do
            {
                uint num1;
                if (_pos + _matchMaxLen <= _streamPos)
                {
                    num1 = _matchMaxLen;
                }
                else
                {
                    num1 = _streamPos - _pos;
                    if (num1 < kMinMatchCheck)
                    {
                        MovePos();
                        goto label_21;
                    }
                }
                uint num2 = _pos > _cyclicBufferSize ? _pos - _cyclicBufferSize : 0U;
                uint index1 = _bufferOffset + _pos;
                uint num3;
                if (HASH_ARRAY)
                {
                    uint num4 = CRC.Table[_bufferBase[(int)index1]] ^ _bufferBase[(int)index1 + 1];
                    _hash[(int)(num4 & 1023U)] = _pos;
                    uint num5 = num4 ^ (uint)_bufferBase[(int)index1 + 2] << 8;
                    _hash[1024 + (int)(num5 & ushort.MaxValue)] = _pos;
                    num3 = (num5 ^ CRC.Table[_bufferBase[(int)index1 + 3]] << 5) & _hashMask;
                }
                else
                    num3 = _bufferBase[(int)index1] ^ (uint)_bufferBase[(int)index1 + 1] << 8;
                uint num6 = _hash[(int)kFixHashSize + (int)num3];
                _hash[(int)kFixHashSize + (int)num3] = _pos;
                uint index2 = (uint)(((int)_cyclicBufferPos << 1) + 1);
                uint index3 = _cyclicBufferPos << 1;
                uint val2;
                uint val1 = val2 = kNumHashDirectBytes;
                uint cutValue = _cutValue;
                uint index4;
                while (true)
                {
                    if (num6 > num2 && cutValue-- != 0U)
                    {
                        uint num7 = _pos - num6;
                        index4 = (uint)((num7 <= _cyclicBufferPos ? (int)_cyclicBufferPos - (int)num7 : (int)_cyclicBufferPos - (int)num7 + (int)_cyclicBufferSize) << 1);
                        uint num8 = _bufferOffset + num6;
                        uint num9 = Math.Min(val1, val2);
                        if (_bufferBase[(int)num8 + (int)num9] == _bufferBase[(int)index1 + (int)num9])
                        {
                            do
                                ;
                            while ((int)++num9 != (int)num1 && _bufferBase[(int)num8 + (int)num9] == _bufferBase[(int)index1 + (int)num9]);
                            if ((int)num9 == (int)num1)
                                goto label_14;
                        }
                        if (_bufferBase[(int)num8 + (int)num9] < _bufferBase[(int)index1 + (int)num9])
                        {
                            _son[(int)index3] = num6;
                            index3 = index4 + 1U;
                            num6 = _son[(int)index3];
                            val2 = num9;
                        }
                        else
                        {
                            _son[(int)index2] = num6;
                            index2 = index4;
                            num6 = _son[(int)index2];
                            val1 = num9;
                        }
                    }
                    else
                        break;
                }
                _son[(int)index2] = _son[(int)index3] = 0U;
                goto label_20;
            label_14:
                _son[(int)index3] = _son[(int)index4];
                _son[(int)index2] = _son[(int)index4 + 1];
            label_20:
                MovePos();
            label_21:;
            }
            while (--num > 0U);
        }

        private void NormalizeLinks(uint[] items, uint numItems, uint subValue)
        {
            for (uint index = 0; index < numItems; ++index)
            {
                uint num1 = items[(int)index];
                uint num2 = num1 > subValue ? num1 - subValue : 0U;
                items[(int)index] = num2;
            }
        }

        private void Normalize()
        {
            uint subValue = _pos - _cyclicBufferSize;
            NormalizeLinks(_son, _cyclicBufferSize * 2U, subValue);
            NormalizeLinks(_hash, _hashSizeSum, subValue);
            ReduceOffsets((int)subValue);
        }

        public void SetCutValue(uint cutValue) => _cutValue = cutValue;
    }
}
