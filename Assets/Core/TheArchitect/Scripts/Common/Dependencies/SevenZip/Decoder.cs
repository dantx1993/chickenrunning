using System;
using System.IO;

using TheArchitect.Dependencies.SevenZip.Compression.LZ;
using TheArchitect.Dependencies.SevenZip.Compression.RangeCoder;

namespace TheArchitect.Dependencies.SevenZip.Compression.LZMA
{
    public class Decoder : ICoder, ISetDecoderProperties
    {
        private OutWindow m_OutWindow = new OutWindow();
        private RangeCoder.Decoder m_RangeDecoder = new RangeCoder.Decoder();
        private BitDecoder[] m_IsMatchDecoders = new BitDecoder[192];
        private BitDecoder[] m_IsRepDecoders = new BitDecoder[12];
        private BitDecoder[] m_IsRepG0Decoders = new BitDecoder[12];
        private BitDecoder[] m_IsRepG1Decoders = new BitDecoder[12];
        private BitDecoder[] m_IsRepG2Decoders = new BitDecoder[12];
        private BitDecoder[] m_IsRep0LongDecoders = new BitDecoder[192];
        private BitTreeDecoder[] m_PosSlotDecoder = new BitTreeDecoder[4];
        private BitDecoder[] m_PosDecoders = new BitDecoder[114];
        private BitTreeDecoder m_PosAlignDecoder = new BitTreeDecoder(4);
        private LenDecoder m_LenDecoder = new LenDecoder();
        private LenDecoder m_RepLenDecoder = new LenDecoder();
        private LiteralDecoder m_LiteralDecoder = new LiteralDecoder();
        private uint m_DictionarySize;
        private uint m_DictionarySizeCheck;
        private uint m_PosStateMask;
        private bool _solid = false;

        public Decoder()
        {
            m_DictionarySize = uint.MaxValue;
            for (int index = 0; index < 4; ++index)
                m_PosSlotDecoder[index] = new BitTreeDecoder(6);
        }

        private void SetDictionarySize(uint dictionarySize)
        {
            if ((int)m_DictionarySize == (int)dictionarySize)
                return;
            m_DictionarySize = dictionarySize;
            m_DictionarySizeCheck = Math.Max(m_DictionarySize, 1U);
            m_OutWindow.Create(Math.Max(m_DictionarySizeCheck, 4096U));
        }

        private void SetLiteralProperties(int lp, int lc)
        {
            if (lp > 8)
                throw new InvalidParamException();
            if (lc > 8)
                throw new InvalidParamException();
            m_LiteralDecoder.Create(lp, lc);
        }

        private void SetPosBitsProperties(int pb)
        {
            if (pb > 4)
                throw new InvalidParamException();
            uint numPosStates = (uint)(1 << pb);
            m_LenDecoder.Create(numPosStates);
            m_RepLenDecoder.Create(numPosStates);
            m_PosStateMask = numPosStates - 1U;
        }

        private void Init(Stream inStream, Stream outStream)
        {
            m_RangeDecoder.Init(inStream);
            m_OutWindow.Init(outStream, _solid);
            for (uint index1 = 0; index1 < 12U; ++index1)
            {
                for (uint index2 = 0; index2 <= m_PosStateMask; ++index2)
                {
                    uint index3 = (index1 << 4) + index2;
                    m_IsMatchDecoders[(int)index3].Init();
                    m_IsRep0LongDecoders[(int)index3].Init();
                }
                m_IsRepDecoders[(int)index1].Init();
                m_IsRepG0Decoders[(int)index1].Init();
                m_IsRepG1Decoders[(int)index1].Init();
                m_IsRepG2Decoders[(int)index1].Init();
            }
            m_LiteralDecoder.Init();
            for (uint index = 0; index < 4U; ++index)
                m_PosSlotDecoder[(int)index].Init();
            for (uint index = 0; index < 114U; ++index)
                m_PosDecoders[(int)index].Init();
            m_LenDecoder.Init();
            m_RepLenDecoder.Init();
            m_PosAlignDecoder.Init();
        }

        public void Code(
          Stream inStream,
          Stream outStream,
          long inSize,
          long outSize,
          ICodeProgress progress)
        {
            Init(inStream, outStream);
            Base.State state = new Base.State();
            state.Init();
            uint distance = 0;
            uint num1 = 0;
            uint num2 = 0;
            uint num3 = 0;
            ulong pos = 0;
            ulong num4 = (ulong)outSize;
            if (pos < num4)
            {
                if (m_IsMatchDecoders[(int)state.Index << 4].Decode(m_RangeDecoder) > 0U)
                    throw new DataErrorException();
                state.UpdateChar();
                m_OutWindow.PutByte(m_LiteralDecoder.DecodeNormal(m_RangeDecoder, 0U, 0));
                ++pos;
            }
            while (pos < num4)
            {
                uint posState = (uint)pos & m_PosStateMask;
                if (m_IsMatchDecoders[((int)state.Index << 4) + (int)posState].Decode(m_RangeDecoder) == 0U)
                {
                    byte prevByte = m_OutWindow.GetByte(0U);
                    m_OutWindow.PutByte(state.IsCharState() ? m_LiteralDecoder.DecodeNormal(m_RangeDecoder, (uint)pos, prevByte) : m_LiteralDecoder.DecodeWithMatchByte(m_RangeDecoder, (uint)pos, prevByte, m_OutWindow.GetByte(distance)));
                    state.UpdateChar();
                    ++pos;
                }
                else
                {
                    uint len;
                    if (m_IsRepDecoders[(int)state.Index].Decode(m_RangeDecoder) == 1U)
                    {
                        if (m_IsRepG0Decoders[(int)state.Index].Decode(m_RangeDecoder) == 0U)
                        {
                            if (m_IsRep0LongDecoders[((int)state.Index << 4) + (int)posState].Decode(m_RangeDecoder) == 0U)
                            {
                                state.UpdateShortRep();
                                m_OutWindow.PutByte(m_OutWindow.GetByte(distance));
                                ++pos;
                                continue;
                            }
                        }
                        else
                        {
                            uint num5;
                            if (m_IsRepG1Decoders[(int)state.Index].Decode(m_RangeDecoder) == 0U)
                            {
                                num5 = num1;
                            }
                            else
                            {
                                if (m_IsRepG2Decoders[(int)state.Index].Decode(m_RangeDecoder) == 0U)
                                {
                                    num5 = num2;
                                }
                                else
                                {
                                    num5 = num3;
                                    num3 = num2;
                                }
                                num2 = num1;
                            }
                            num1 = distance;
                            distance = num5;
                        }
                        len = m_RepLenDecoder.Decode(m_RangeDecoder, posState) + 2U;
                        state.UpdateRep();
                    }
                    else
                    {
                        num3 = num2;
                        num2 = num1;
                        num1 = distance;
                        len = 2U + m_LenDecoder.Decode(m_RangeDecoder, posState);
                        state.UpdateMatch();
                        uint num6 = m_PosSlotDecoder[(int)Base.GetLenToPosState(len)].Decode(m_RangeDecoder);
                        if (num6 >= 4U)
                        {
                            int NumBitLevels = (int)(num6 >> 1) - 1;
                            uint num7 = (uint)((2 | (int)num6 & 1) << NumBitLevels);
                            distance = num6 >= 14U ? num7 + (m_RangeDecoder.DecodeDirectBits(NumBitLevels - 4) << 4) + m_PosAlignDecoder.ReverseDecode(m_RangeDecoder) : num7 + BitTreeDecoder.ReverseDecode(m_PosDecoders, (uint)((int)num7 - (int)num6 - 1), m_RangeDecoder, NumBitLevels);
                        }
                        else
                            distance = num6;
                    }
                    if (distance >= m_OutWindow.TrainSize + pos || distance >= m_DictionarySizeCheck)
                    {
                        if (distance != uint.MaxValue)
                            throw new DataErrorException();
                        break;
                    }
                    m_OutWindow.CopyBlock(distance, len);
                    pos += len;
                }
            }
            m_OutWindow.Flush();
            m_OutWindow.ReleaseStream();
            m_RangeDecoder.ReleaseStream();
        }

        public void SetDecoderProperties(byte[] properties)
        {
            if (properties.Length < 5)
                throw new InvalidParamException();
            int lc = properties[0] % 9;
            int num = properties[0] / 9;
            int lp = num % 5;
            int pb = num / 5;
            if (pb > 4)
                throw new InvalidParamException();
            uint dictionarySize = 0;
            for (int index = 0; index < 4; ++index)
                dictionarySize += (uint)properties[1 + index] << index * 8;
            SetDictionarySize(dictionarySize);
            SetLiteralProperties(lp, lc);
            SetPosBitsProperties(pb);
        }

        public bool Train(Stream stream)
        {
            _solid = true;
            return m_OutWindow.Train(stream);
        }

        private class LenDecoder
        {
            private BitDecoder m_Choice = new BitDecoder();
            private BitDecoder m_Choice2 = new BitDecoder();
            private BitTreeDecoder[] m_LowCoder = new BitTreeDecoder[16];
            private BitTreeDecoder[] m_MidCoder = new BitTreeDecoder[16];
            private BitTreeDecoder m_HighCoder = new BitTreeDecoder(8);
            private uint m_NumPosStates = 0;

            public void Create(uint numPosStates)
            {
                for (uint numPosStates1 = m_NumPosStates; numPosStates1 < numPosStates; ++numPosStates1)
                {
                    m_LowCoder[(int)numPosStates1] = new BitTreeDecoder(3);
                    m_MidCoder[(int)numPosStates1] = new BitTreeDecoder(3);
                }
                m_NumPosStates = numPosStates;
            }

            public void Init()
            {
                m_Choice.Init();
                for (uint index = 0; index < m_NumPosStates; ++index)
                {
                    m_LowCoder[(int)index].Init();
                    m_MidCoder[(int)index].Init();
                }
                m_Choice2.Init();
                m_HighCoder.Init();
            }

            public uint Decode(RangeCoder.Decoder rangeDecoder, uint posState)
            {
                if (m_Choice.Decode(rangeDecoder) == 0U)
                    return m_LowCoder[(int)posState].Decode(rangeDecoder);
                uint num = 8;
                return m_Choice2.Decode(rangeDecoder) != 0U ? num + 8U + m_HighCoder.Decode(rangeDecoder) : num + m_MidCoder[(int)posState].Decode(rangeDecoder);
            }
        }

        private class LiteralDecoder
        {
            private Decoder2[] m_Coders;
            private int m_NumPrevBits;
            private int m_NumPosBits;
            private uint m_PosMask;

            public void Create(int numPosBits, int numPrevBits)
            {
                if (m_Coders != null && m_NumPrevBits == numPrevBits && m_NumPosBits == numPosBits)
                    return;
                m_NumPosBits = numPosBits;
                m_PosMask = (uint)((1 << numPosBits) - 1);
                m_NumPrevBits = numPrevBits;
                uint length = (uint)(1 << m_NumPrevBits + m_NumPosBits);
                m_Coders = new Decoder2[(int)length];
                for (uint index = 0; index < length; ++index)
                    m_Coders[(int)index].Create();
            }

            public void Init()
            {
                uint num = (uint)(1 << m_NumPrevBits + m_NumPosBits);
                for (uint index = 0; index < num; ++index)
                    m_Coders[(int)index].Init();
            }

            private uint GetState(uint pos, byte prevByte) => (uint)((((int)pos & (int)m_PosMask) << m_NumPrevBits) + (prevByte >> 8 - m_NumPrevBits));

            public byte DecodeNormal(RangeCoder.Decoder rangeDecoder, uint pos, byte prevByte)
            {
                return m_Coders[(int)GetState(pos, prevByte)].DecodeNormal(rangeDecoder);
            }

            public byte DecodeWithMatchByte(
              RangeCoder.Decoder rangeDecoder,
              uint pos,
              byte prevByte,
              byte matchByte)
            {
                return m_Coders[(int)GetState(pos, prevByte)].DecodeWithMatchByte(rangeDecoder, matchByte);
            }

            private struct Decoder2
            {
                private BitDecoder[] m_Decoders;

                public void Create() => m_Decoders = new BitDecoder[768];

                public void Init()
                {
                    for (int index = 0; index < 768; ++index)
                        m_Decoders[index].Init();
                }

                public byte DecodeNormal(RangeCoder.Decoder rangeDecoder)
                {
                    uint index = 1;
                    do
                    {
                        index = index << 1 | m_Decoders[(int)index].Decode(rangeDecoder);
                    }
                    while (index < 256U);
                    return (byte)index;
                }

                public byte DecodeWithMatchByte(RangeCoder.Decoder rangeDecoder, byte matchByte)
                {
                    uint index = 1;
                    do
                    {
                        uint num1 = (uint)(matchByte >> 7 & 1);
                        matchByte <<= 1;
                        uint num2 = m_Decoders[(1 + (int)num1 << 8) + (int)index].Decode(rangeDecoder);
                        index = index << 1 | num2;
                        if ((int)num1 != (int)num2)
                        {
                            while (index < 256U)
                                index = index << 1 | m_Decoders[(int)index].Decode(rangeDecoder);
                            break;
                        }
                    }
                    while (index < 256U);
                    return (byte)index;
                }
            }
        }
    }
}
