using System;
using System.IO;

using TheArchitect.Dependencies.SevenZip.Compression.LZ;
using TheArchitect.Dependencies.SevenZip.Compression.RangeCoder;

namespace TheArchitect.Dependencies.SevenZip.Compression.LZMA
{
    public class Encoder : ICoder, ISetCoderProperties, IWriteCoderProperties
    {
        private const uint kIfinityPrice = 268435455;
        private static byte[] g_FastPos = new byte[2048];
        private Base.State _state = new Base.State();
        private byte _previousByte;
        private uint[] _repDistances = new uint[4];
        private const int kDefaultDictionaryLogSize = 22;
        private const uint kNumFastBytesDefault = 32;
        private const uint kNumLenSpecSymbols = 16;
        private const uint kNumOpts = 4096;
        private Optimal[] _optimum = new Optimal[4096];
        private IMatchFinder _matchFinder = (IMatchFinder)null;
        private RangeCoder.Encoder _rangeEncoder = new RangeCoder.Encoder();
        private BitEncoder[] _isMatch = new BitEncoder[192];
        private BitEncoder[] _isRep = new BitEncoder[12];
        private BitEncoder[] _isRepG0 = new BitEncoder[12];
        private BitEncoder[] _isRepG1 = new BitEncoder[12];
        private BitEncoder[] _isRepG2 = new BitEncoder[12];
        private BitEncoder[] _isRep0Long = new BitEncoder[192];
        private BitTreeEncoder[] _posSlotEncoder = new BitTreeEncoder[4];
        private BitEncoder[] _posEncoders = new BitEncoder[114];
        private BitTreeEncoder _posAlignEncoder = new BitTreeEncoder(4);
        private LenPriceTableEncoder _lenEncoder = new LenPriceTableEncoder();
        private LenPriceTableEncoder _repMatchLenEncoder = new LenPriceTableEncoder();
        private LiteralEncoder _literalEncoder = new LiteralEncoder();
        private uint[] _matchDistances = new uint[548];
        private uint _numFastBytes = 32;
        private uint _longestMatchLength;
        private uint _numDistancePairs;
        private uint _additionalOffset;
        private uint _optimumEndIndex;
        private uint _optimumCurrentIndex;
        private bool _longestMatchWasFound;
        private uint[] _posSlotPrices = new uint[256];
        private uint[] _distancesPrices = new uint[512];
        private uint[] _alignPrices = new uint[16];
        private uint _alignPriceCount;
        private uint _distTableSize = 44;
        private int _posStateBits = 2;
        private uint _posStateMask = 3;
        private int _numLiteralPosStateBits = 0;
        private int _numLiteralContextBits = 3;
        private uint _dictionarySize = 4194304;
        private uint _dictionarySizePrev = uint.MaxValue;
        private uint _numFastBytesPrev = uint.MaxValue;
        private long nowPos64;
        private bool _finished;
        private Stream _inStream;
        private EMatchFinderType _matchFinderType = EMatchFinderType.BT4;
        private bool _writeEndMark = false;
        private bool _needReleaseMFStream;
        private uint[] reps = new uint[4];
        private uint[] repLens = new uint[4];
        private const int kPropSize = 5;
        private byte[] properties = new byte[5];
        private uint[] tempPrices = new uint[128];
        private uint _matchPriceCount;
        private static string[] kMatchFinderIDs = new string[2]
        {
            "BT2",
            "BT4"
        };
        private uint _trainSize = 0;

        static Encoder()
        {
            int index1 = 2;
            g_FastPos[0] = 0;
            g_FastPos[1] = 1;
            for (byte index2 = 2; index2 < 22; ++index2)
            {
                uint num1 = (uint)(1 << (index2 >> 1) - 1);
                uint num2 = 0;
                while (num2 < num1)
                {
                    g_FastPos[index1] = index2;
                    ++num2;
                    ++index1;
                }
            }
        }

        private static uint GetPosSlot(uint pos)
        {
            if (pos < 2048U)
                return g_FastPos[(int)pos];
            return pos < 2097152U ? g_FastPos[(int)(pos >> 10)] + 20U : g_FastPos[(int)(pos >> 20)] + 40U;
        }

        private static uint GetPosSlot2(uint pos)
        {
            if (pos < 131072U)
                return g_FastPos[(int)(pos >> 6)] + 12U;
            return pos < 134217728U ? g_FastPos[(int)(pos >> 16)] + 32U : g_FastPos[(int)(pos >> 26)] + 52U;
        }

        private void BaseInit()
        {
            _state.Init();
            _previousByte = 0;
            for (uint index = 0; index < 4U; ++index)
                _repDistances[(int)index] = 0U;
        }

        private void Create()
        {
            if (_matchFinder == null)
            {
                BinTree binTree = new BinTree();
                int numHashBytes = 4;
                if (_matchFinderType == EMatchFinderType.BT2)
                    numHashBytes = 2;
                binTree.SetType(numHashBytes);
                _matchFinder = binTree;
            }
            _literalEncoder.Create(_numLiteralPosStateBits, _numLiteralContextBits);
            if ((int)_dictionarySize == (int)_dictionarySizePrev && (int)_numFastBytesPrev == (int)_numFastBytes)
                return;
            _matchFinder.Create(_dictionarySize, 4096U, _numFastBytes, 274U);
            _dictionarySizePrev = _dictionarySize;
            _numFastBytesPrev = _numFastBytes;
        }

        public Encoder()
        {
            for (int index = 0; index < 4096; ++index)
                _optimum[index] = new Optimal();
            for (int index = 0; index < 4; ++index)
                _posSlotEncoder[index] = new BitTreeEncoder(6);
        }

        private void SetWriteEndMarkerMode(bool writeEndMarker) => _writeEndMark = writeEndMarker;

        private void Init()
        {
            BaseInit();
            _rangeEncoder.Init();
            for (uint index1 = 0; index1 < 12U; ++index1)
            {
                for (uint index2 = 0; index2 <= _posStateMask; ++index2)
                {
                    uint index3 = (index1 << 4) + index2;
                    _isMatch[(int)index3].Init();
                    _isRep0Long[(int)index3].Init();
                }
                _isRep[(int)index1].Init();
                _isRepG0[(int)index1].Init();
                _isRepG1[(int)index1].Init();
                _isRepG2[(int)index1].Init();
            }
            _literalEncoder.Init();
            for (uint index = 0; index < 4U; ++index)
                _posSlotEncoder[(int)index].Init();
            for (uint index = 0; index < 114U; ++index)
                _posEncoders[(int)index].Init();
            _lenEncoder.Init((uint)(1 << _posStateBits));
            _repMatchLenEncoder.Init((uint)(1 << _posStateBits));
            _posAlignEncoder.Init();
            _longestMatchWasFound = false;
            _optimumEndIndex = 0U;
            _optimumCurrentIndex = 0U;
            _additionalOffset = 0U;
        }

        private void ReadMatchDistances(out uint lenRes, out uint numDistancePairs)
        {
            lenRes = 0U;
            numDistancePairs = _matchFinder.GetMatches(_matchDistances);
            if (numDistancePairs > 0U)
            {
                lenRes = _matchDistances[(int)numDistancePairs - 2];
                if ((int)lenRes == (int)_numFastBytes)
                    lenRes += _matchFinder.GetMatchLen((int)lenRes - 1, _matchDistances[(int)numDistancePairs - 1], 273U - lenRes);
            }
            ++_additionalOffset;
        }

        private void MovePos(uint num)
        {
            if (num <= 0U)
                return;
            _matchFinder.Skip(num);
            _additionalOffset += num;
        }

        private uint GetRepLen1Price(Base.State state, uint posState) => _isRepG0[(int)state.Index].GetPrice0() + _isRep0Long[((int)state.Index << 4) + (int)posState].GetPrice0();

        private uint GetPureRepPrice(uint repIndex, Base.State state, uint posState)
        {
            uint pureRepPrice;
            if (repIndex == 0U)
            {
                pureRepPrice = _isRepG0[(int)state.Index].GetPrice0() + _isRep0Long[((int)state.Index << 4) + (int)posState].GetPrice1();
            }
            else
            {
                uint price1 = _isRepG0[(int)state.Index].GetPrice1();
                pureRepPrice = repIndex != 1U ? price1 + _isRepG1[(int)state.Index].GetPrice1() + _isRepG2[(int)state.Index].GetPrice(repIndex - 2U) : price1 + _isRepG1[(int)state.Index].GetPrice0();
            }
            return pureRepPrice;
        }

        private uint GetRepPrice(uint repIndex, uint len, Base.State state, uint posState) => _repMatchLenEncoder.GetPrice(len - 2U, posState) + GetPureRepPrice(repIndex, state, posState);

        private uint GetPosLenPrice(uint pos, uint len, uint posState)
        {
            uint lenToPosState = Base.GetLenToPosState(len);
            return (pos >= 128U ? _posSlotPrices[((int)lenToPosState << 6) + (int)GetPosSlot2(pos)] + _alignPrices[(int)pos & 15] : _distancesPrices[(int)lenToPosState * 128 + (int)pos]) + _lenEncoder.GetPrice(len - 2U, posState);
        }

        private uint Backward(out uint backRes, uint cur)
        {
            _optimumEndIndex = cur;
            uint posPrev = _optimum[(int)cur].PosPrev;
            uint backPrev = _optimum[(int)cur].BackPrev;
            do
            {
                if (_optimum[(int)cur].Prev1IsChar)
                {
                    _optimum[(int)posPrev].MakeAsChar();
                    _optimum[(int)posPrev].PosPrev = posPrev - 1U;
                    if (_optimum[(int)cur].Prev2)
                    {
                        _optimum[(int)posPrev - 1].Prev1IsChar = false;
                        _optimum[(int)posPrev - 1].PosPrev = _optimum[(int)cur].PosPrev2;
                        _optimum[(int)posPrev - 1].BackPrev = _optimum[(int)cur].BackPrev2;
                    }
                }
                uint index = posPrev;
                uint num = backPrev;
                backPrev = _optimum[(int)index].BackPrev;
                posPrev = _optimum[(int)index].PosPrev;
                _optimum[(int)index].BackPrev = num;
                _optimum[(int)index].PosPrev = cur;
                cur = index;
            }
            while (cur > 0U);
            backRes = _optimum[0].BackPrev;
            _optimumCurrentIndex = _optimum[0].PosPrev;
            return _optimumCurrentIndex;
        }

        private uint GetOptimum(uint position, out uint backRes)
        {
            if ((int)_optimumEndIndex != (int)_optimumCurrentIndex)
            {
                uint optimum = _optimum[(int)_optimumCurrentIndex].PosPrev - _optimumCurrentIndex;
                backRes = _optimum[(int)_optimumCurrentIndex].BackPrev;
                _optimumCurrentIndex = _optimum[(int)_optimumCurrentIndex].PosPrev;
                return optimum;
            }
            _optimumCurrentIndex = _optimumEndIndex = 0U;
            uint lenRes1;
            uint numDistancePairs;
            if (!_longestMatchWasFound)
            {
                ReadMatchDistances(out lenRes1, out numDistancePairs);
            }
            else
            {
                lenRes1 = _longestMatchLength;
                numDistancePairs = _numDistancePairs;
                _longestMatchWasFound = false;
            }
            uint num1 = _matchFinder.GetNumAvailableBytes() + 1U;
            if (num1 < 2U)
            {
                backRes = uint.MaxValue;
                return 1;
            }
            if (num1 > 273U)
                ;
            uint index1 = 0;
            for (uint index2 = 0; index2 < 4U; ++index2)
            {
                reps[(int)index2] = _repDistances[(int)index2];
                repLens[(int)index2] = _matchFinder.GetMatchLen(-1, reps[(int)index2], 273U);
                if (repLens[(int)index2] > repLens[(int)index1])
                    index1 = index2;
            }
            if (repLens[(int)index1] >= _numFastBytes)
            {
                backRes = index1;
                uint repLen = repLens[(int)index1];
                MovePos(repLen - 1U);
                return repLen;
            }
            if (lenRes1 >= _numFastBytes)
            {
                backRes = _matchDistances[(int)numDistancePairs - 1] + 4U;
                MovePos(lenRes1 - 1U);
                return lenRes1;
            }
            byte indexByte1 = _matchFinder.GetIndexByte(-1);
            byte indexByte2 = _matchFinder.GetIndexByte(-(int)_repDistances[0] - 1 - 1);
            if (lenRes1 < 2U && indexByte1 != indexByte2 && repLens[(int)index1] < 2U)
            {
                backRes = uint.MaxValue;
                return 1;
            }
            _optimum[0].State = _state;
            uint posState1 = position & _posStateMask;
            _optimum[1].Price = _isMatch[((int)_state.Index << 4) + (int)posState1].GetPrice0() + _literalEncoder.GetSubCoder(position, _previousByte).GetPrice(!_state.IsCharState(), indexByte2, indexByte1);
            _optimum[1].MakeAsChar();
            uint price1 = _isMatch[((int)_state.Index << 4) + (int)posState1].GetPrice1();
            uint num2 = price1 + _isRep[(int)_state.Index].GetPrice1();
            if (indexByte2 == indexByte1)
            {
                uint num3 = num2 + GetRepLen1Price(_state, posState1);
                if (num3 < _optimum[1].Price)
                {
                    _optimum[1].Price = num3;
                    _optimum[1].MakeAsShortRep();
                }
            }
            uint num4 = lenRes1 >= repLens[(int)index1] ? lenRes1 : repLens[(int)index1];
            if (num4 < 2U)
            {
                backRes = _optimum[1].BackPrev;
                return 1;
            }
            _optimum[1].PosPrev = 0U;
            _optimum[0].Backs0 = reps[0];
            _optimum[0].Backs1 = reps[1];
            _optimum[0].Backs2 = reps[2];
            _optimum[0].Backs3 = reps[3];
            uint num5 = num4;
            do
            {
                _optimum[(int)num5--].Price = 268435455U;
            }
            while (num5 >= 2U);
            for (uint repIndex = 0; repIndex < 4U; ++repIndex)
            {
                uint repLen = repLens[(int)repIndex];
                if (repLen >= 2U)
                {
                    uint num6 = num2 + GetPureRepPrice(repIndex, _state, posState1);
                    do
                    {
                        uint num7 = num6 + _repMatchLenEncoder.GetPrice(repLen - 2U, posState1);
                        Optimal optimal = _optimum[(int)repLen];
                        if (num7 < optimal.Price)
                        {
                            optimal.Price = num7;
                            optimal.PosPrev = 0U;
                            optimal.BackPrev = repIndex;
                            optimal.Prev1IsChar = false;
                        }
                    }
                    while (--repLen >= 2U);
                }
            }
            uint num8 = price1 + _isRep[(int)_state.Index].GetPrice0();
            uint len = repLens[0] >= 2U ? repLens[0] + 1U : 2U;
            if (len <= lenRes1)
            {
                uint index3 = 0;
                while (len > _matchDistances[(int)index3])
                    index3 += 2U;
                while (true)
                {
                    uint matchDistance = _matchDistances[(int)index3 + 1];
                    uint num9 = num8 + GetPosLenPrice(matchDistance, len, posState1);
                    Optimal optimal = _optimum[(int)len];
                    if (num9 < optimal.Price)
                    {
                        optimal.Price = num9;
                        optimal.PosPrev = 0U;
                        optimal.BackPrev = matchDistance + 4U;
                        optimal.Prev1IsChar = false;
                    }
                    if ((int)len == (int)_matchDistances[(int)index3])
                    {
                        index3 += 2U;
                        if ((int)index3 == (int)numDistancePairs)
                            break;
                    }
                    ++len;
                }
            }
            uint cur = 0;
            uint lenRes2;
            while (true)
            {
                Base.State state1;
                byte indexByte3;
                byte indexByte4;
                uint posState2;
                LiteralEncoder.Encoder2 subCoder;
                uint num10;
                bool flag;
                uint num11;
                uint num12;
                uint num13;
                uint limit1;
                do
                {
                    ++cur;
                    if ((int)cur != (int)num4)
                    {
                        ReadMatchDistances(out lenRes2, out numDistancePairs);
                        if (lenRes2 < _numFastBytes)
                        {
                            ++position;
                            uint index4 = _optimum[(int)cur].PosPrev;
                            if (_optimum[(int)cur].Prev1IsChar)
                            {
                                --index4;
                                if (_optimum[(int)cur].Prev2)
                                {
                                    state1 = _optimum[(int)_optimum[(int)cur].PosPrev2].State;
                                    if (_optimum[(int)cur].BackPrev2 < 4U)
                                        state1.UpdateRep();
                                    else
                                        state1.UpdateMatch();
                                }
                                else
                                    state1 = _optimum[(int)index4].State;
                                state1.UpdateChar();
                            }
                            else
                                state1 = _optimum[(int)index4].State;
                            if ((int)index4 == (int)cur - 1)
                            {
                                if (_optimum[(int)cur].IsShortRep())
                                    state1.UpdateShortRep();
                                else
                                    state1.UpdateChar();
                            }
                            else
                            {
                                uint num14;
                                if (_optimum[(int)cur].Prev1IsChar && _optimum[(int)cur].Prev2)
                                {
                                    index4 = _optimum[(int)cur].PosPrev2;
                                    num14 = _optimum[(int)cur].BackPrev2;
                                    state1.UpdateRep();
                                }
                                else
                                {
                                    num14 = _optimum[(int)cur].BackPrev;
                                    if (num14 < 4U)
                                        state1.UpdateRep();
                                    else
                                        state1.UpdateMatch();
                                }
                                Optimal optimal = _optimum[(int)index4];
                                if (num14 < 4U)
                                {
                                    switch (num14)
                                    {
                                        case 0:
                                            reps[0] = optimal.Backs0;
                                            reps[1] = optimal.Backs1;
                                            reps[2] = optimal.Backs2;
                                            reps[3] = optimal.Backs3;
                                            break;
                                        case 1:
                                            reps[0] = optimal.Backs1;
                                            reps[1] = optimal.Backs0;
                                            reps[2] = optimal.Backs2;
                                            reps[3] = optimal.Backs3;
                                            break;
                                        case 2:
                                            reps[0] = optimal.Backs2;
                                            reps[1] = optimal.Backs0;
                                            reps[2] = optimal.Backs1;
                                            reps[3] = optimal.Backs3;
                                            break;
                                        default:
                                            reps[0] = optimal.Backs3;
                                            reps[1] = optimal.Backs0;
                                            reps[2] = optimal.Backs1;
                                            reps[3] = optimal.Backs2;
                                            break;
                                    }
                                }
                                else
                                {
                                    reps[0] = num14 - 4U;
                                    reps[1] = optimal.Backs0;
                                    reps[2] = optimal.Backs1;
                                    reps[3] = optimal.Backs2;
                                }
                            }
                            _optimum[(int)cur].State = state1;
                            _optimum[(int)cur].Backs0 = reps[0];
                            _optimum[(int)cur].Backs1 = reps[1];
                            _optimum[(int)cur].Backs2 = reps[2];
                            _optimum[(int)cur].Backs3 = reps[3];
                            uint price2 = _optimum[(int)cur].Price;
                            indexByte3 = _matchFinder.GetIndexByte(-1);
                            indexByte4 = _matchFinder.GetIndexByte(-(int)reps[0] - 1 - 1);
                            posState2 = position & _posStateMask;
                            int num15 = (int)price2 + (int)_isMatch[((int)state1.Index << 4) + (int)posState2].GetPrice0();
                            subCoder = _literalEncoder.GetSubCoder(position, _matchFinder.GetIndexByte(-2));
                            int price3 = (int)subCoder.GetPrice(!state1.IsCharState(), indexByte4, indexByte3);
                            num10 = (uint)(num15 + price3);
                            Optimal optimal1 = _optimum[(int)cur + 1];
                            flag = false;
                            if (num10 < optimal1.Price)
                            {
                                optimal1.Price = num10;
                                optimal1.PosPrev = cur;
                                optimal1.MakeAsChar();
                                flag = true;
                            }
                            num11 = price2 + _isMatch[((int)state1.Index << 4) + (int)posState2].GetPrice1();
                            num12 = num11 + _isRep[(int)state1.Index].GetPrice1();
                            if (indexByte4 == indexByte3 && (optimal1.PosPrev >= cur || optimal1.BackPrev > 0U))
                            {
                                uint num16 = num12 + GetRepLen1Price(state1, posState2);
                                if (num16 <= optimal1.Price)
                                {
                                    optimal1.Price = num16;
                                    optimal1.PosPrev = cur;
                                    optimal1.MakeAsShortRep();
                                    flag = true;
                                }
                            }
                            uint val2 = _matchFinder.GetNumAvailableBytes() + 1U;
                            num13 = Math.Min(4095U - cur, val2);
                            limit1 = num13;
                        }
                        else
                            goto label_48;
                    }
                    else
                        goto label_46;
                }
                while (limit1 < 2U);
                if (limit1 > _numFastBytes)
                    limit1 = _numFastBytes;
                if (!flag && indexByte4 != indexByte3)
                {
                    uint matchLen = _matchFinder.GetMatchLen(0, reps[0], Math.Min(num13 - 1U, _numFastBytes));
                    if (matchLen >= 2U)
                    {
                        Base.State state2 = state1;
                        state2.UpdateChar();
                        uint posState3 = position + 1U & _posStateMask;
                        uint num17 = num10 + _isMatch[((int)state2.Index << 4) + (int)posState3].GetPrice1() + _isRep[(int)state2.Index].GetPrice1();
                        uint index5 = cur + 1U + matchLen;
                        while (num4 < index5)
                            _optimum[(int)++num4].Price = 268435455U;
                        uint num18 = num17 + GetRepPrice(0U, matchLen, state2, posState3);
                        Optimal optimal = _optimum[(int)index5];
                        if (num18 < optimal.Price)
                        {
                            optimal.Price = num18;
                            optimal.PosPrev = cur + 1U;
                            optimal.BackPrev = 0U;
                            optimal.Prev1IsChar = true;
                            optimal.Prev2 = false;
                        }
                    }
                }
                uint num19 = 2;
                for (uint repIndex = 0; repIndex < 4U; ++repIndex)
                {
                    uint matchLen1 = _matchFinder.GetMatchLen(-1, reps[(int)repIndex], limit1);
                    if (matchLen1 >= 2U)
                    {
                        uint num20 = matchLen1;
                        do
                        {
                            while (num4 < cur + matchLen1)
                                _optimum[(int)++num4].Price = 268435455U;
                            uint num21 = num12 + GetRepPrice(repIndex, matchLen1, state1, posState2);
                            Optimal optimal = _optimum[(int)cur + (int)matchLen1];
                            if (num21 < optimal.Price)
                            {
                                optimal.Price = num21;
                                optimal.PosPrev = cur;
                                optimal.BackPrev = repIndex;
                                optimal.Prev1IsChar = false;
                            }
                        }
                        while (--matchLen1 >= 2U);
                        uint num22 = num20;
                        if (repIndex == 0U)
                            num19 = num22 + 1U;
                        if (num22 < num13)
                        {
                            uint limit2 = Math.Min(num13 - 1U - num22, _numFastBytes);
                            uint matchLen2 = _matchFinder.GetMatchLen((int)num22, reps[(int)repIndex], limit2);
                            if (matchLen2 >= 2U)
                            {
                                Base.State state3 = state1;
                                state3.UpdateRep();
                                uint num23 = position + num22 & _posStateMask;
                                int num24 = (int)num12 + (int)GetRepPrice(repIndex, num22, state1, posState2) + (int)_isMatch[((int)state3.Index << 4) + (int)num23].GetPrice0();
                                subCoder = _literalEncoder.GetSubCoder(position + num22, _matchFinder.GetIndexByte((int)num22 - 1 - 1));
                                int price = (int)subCoder.GetPrice(true, _matchFinder.GetIndexByte((int)num22 - 1 - ((int)reps[(int)repIndex] + 1)), _matchFinder.GetIndexByte((int)num22 - 1));
                                uint num25 = (uint)(num24 + price);
                                state3.UpdateChar();
                                uint posState4 = (uint)((int)position + (int)num22 + 1) & _posStateMask;
                                uint num26 = num25 + _isMatch[((int)state3.Index << 4) + (int)posState4].GetPrice1() + _isRep[(int)state3.Index].GetPrice1();
                                uint num27 = num22 + 1U + matchLen2;
                                while (num4 < cur + num27)
                                    _optimum[(int)++num4].Price = 268435455U;
                                uint num28 = num26 + GetRepPrice(0U, matchLen2, state3, posState4);
                                Optimal optimal = _optimum[(int)cur + (int)num27];
                                if (num28 < optimal.Price)
                                {
                                    optimal.Price = num28;
                                    optimal.PosPrev = (uint)((int)cur + (int)num22 + 1);
                                    optimal.BackPrev = 0U;
                                    optimal.Prev1IsChar = true;
                                    optimal.Prev2 = true;
                                    optimal.PosPrev2 = cur;
                                    optimal.BackPrev2 = repIndex;
                                }
                            }
                        }
                    }
                }
                if (lenRes2 > limit1)
                {
                    lenRes2 = limit1;
                    uint index6 = 0;
                    while (lenRes2 > _matchDistances[(int)index6])
                        index6 += 2U;
                    _matchDistances[(int)index6] = lenRes2;
                    numDistancePairs = index6 + 2U;
                }
                if (lenRes2 >= num19)
                {
                    uint num29 = num11 + _isRep[(int)state1.Index].GetPrice0();
                    while (num4 < cur + lenRes2)
                        _optimum[(int)++num4].Price = 268435455U;
                    uint index7 = 0;
                    while (num19 > _matchDistances[(int)index7])
                        index7 += 2U;
                    uint num30 = num19;
                    while (true)
                    {
                        uint matchDistance = _matchDistances[(int)index7 + 1];
                        uint num31 = num29 + GetPosLenPrice(matchDistance, num30, posState2);
                        Optimal optimal2 = _optimum[(int)cur + (int)num30];
                        if (num31 < optimal2.Price)
                        {
                            optimal2.Price = num31;
                            optimal2.PosPrev = cur;
                            optimal2.BackPrev = matchDistance + 4U;
                            optimal2.Prev1IsChar = false;
                        }
                        if ((int)num30 == (int)_matchDistances[(int)index7])
                        {
                            if (num30 < num13)
                            {
                                uint limit3 = Math.Min(num13 - 1U - num30, _numFastBytes);
                                uint matchLen = _matchFinder.GetMatchLen((int)num30, matchDistance, limit3);
                                if (matchLen >= 2U)
                                {
                                    Base.State state4 = state1;
                                    state4.UpdateMatch();
                                    uint num32 = position + num30 & _posStateMask;
                                    int num33 = (int)num31 + (int)_isMatch[((int)state4.Index << 4) + (int)num32].GetPrice0();
                                    subCoder = _literalEncoder.GetSubCoder(position + num30, _matchFinder.GetIndexByte((int)num30 - 1 - 1));
                                    int price = (int)subCoder.GetPrice(true, _matchFinder.GetIndexByte((int)num30 - ((int)matchDistance + 1) - 1), _matchFinder.GetIndexByte((int)num30 - 1));
                                    uint num34 = (uint)(num33 + price);
                                    state4.UpdateChar();
                                    uint posState5 = (uint)((int)position + (int)num30 + 1) & _posStateMask;
                                    uint num35 = num34 + _isMatch[((int)state4.Index << 4) + (int)posState5].GetPrice1() + _isRep[(int)state4.Index].GetPrice1();
                                    uint num36 = num30 + 1U + matchLen;
                                    while (num4 < cur + num36)
                                        _optimum[(int)++num4].Price = 268435455U;
                                    uint num37 = num35 + GetRepPrice(0U, matchLen, state4, posState5);
                                    Optimal optimal3 = _optimum[(int)cur + (int)num36];
                                    if (num37 < optimal3.Price)
                                    {
                                        optimal3.Price = num37;
                                        optimal3.PosPrev = (uint)((int)cur + (int)num30 + 1);
                                        optimal3.BackPrev = 0U;
                                        optimal3.Prev1IsChar = true;
                                        optimal3.Prev2 = true;
                                        optimal3.PosPrev2 = cur;
                                        optimal3.BackPrev2 = matchDistance + 4U;
                                    }
                                }
                            }
                            index7 += 2U;
                            if ((int)index7 == (int)numDistancePairs)
                                break;
                        }
                        ++num30;
                    }
                }
            }
        label_46:
            return Backward(out backRes, cur);
        label_48:
            _numDistancePairs = numDistancePairs;
            _longestMatchLength = lenRes2;
            _longestMatchWasFound = true;
            return Backward(out backRes, cur);
        }

        private bool ChangePair(uint smallDist, uint bigDist) => smallDist < 33554432U && bigDist >= smallDist << 7;

        private void WriteEndMarker(uint posState)
        {
            if (!_writeEndMark)
                return;
            _isMatch[((int)_state.Index << 4) + (int)posState].Encode(_rangeEncoder, 1U);
            _isRep[(int)_state.Index].Encode(_rangeEncoder, 0U);
            _state.UpdateMatch();
            uint len = 2;
            _lenEncoder.Encode(_rangeEncoder, len - 2U, posState);
            uint symbol = 63;
            _posSlotEncoder[(int)Base.GetLenToPosState(len)].Encode(_rangeEncoder, symbol);
            int num1 = 30;
            uint num2 = (uint)((1 << num1) - 1);
            _rangeEncoder.EncodeDirectBits(num2 >> 4, num1 - 4);
            _posAlignEncoder.ReverseEncode(_rangeEncoder, num2 & 15U);
        }

        private void Flush(uint nowPos)
        {
            ReleaseMFStream();
            WriteEndMarker(nowPos & _posStateMask);
            _rangeEncoder.FlushData();
            _rangeEncoder.FlushStream();
        }

        public void CodeOneBlock(out long inSize, out long outSize, out bool finished)
        {
            inSize = 0L;
            outSize = 0L;
            finished = true;
            if (_inStream != null)
            {
                _matchFinder.SetStream(_inStream);
                _matchFinder.Init();
                _needReleaseMFStream = true;
                _inStream = null;
                if (_trainSize > 0U)
                    _matchFinder.Skip(_trainSize);
            }
            if (_finished)
                return;
            _finished = true;
            long nowPos64 = this.nowPos64;
            if (nowPos64 == 0L)
            {
                if (_matchFinder.GetNumAvailableBytes() == 0U)
                {
                    Flush((uint)nowPos64);
                    return;
                }
                ReadMatchDistances(out uint _, out uint _);
                _isMatch[((int)_state.Index << 4) + (int)((uint)nowPos64 & _posStateMask)].Encode(_rangeEncoder, 0U);
                _state.UpdateChar();
                byte indexByte = _matchFinder.GetIndexByte(-(int)_additionalOffset);
                _literalEncoder.GetSubCoder((uint)nowPos64, _previousByte).Encode(_rangeEncoder, indexByte);
                _previousByte = indexByte;
                --_additionalOffset;
                ++nowPos64;
            }
            if (_matchFinder.GetNumAvailableBytes() == 0U)
            {
                Flush((uint)nowPos64);
            }
            else
            {
                while (true)
                {
                    uint backRes;
                    uint optimum = GetOptimum((uint)nowPos64, out backRes);
                    uint posState = (uint)nowPos64 & _posStateMask;
                    uint index1 = (_state.Index << 4) + posState;
                    if (optimum == 1U && backRes == uint.MaxValue)
                    {
                        _isMatch[(int)index1].Encode(_rangeEncoder, 0U);
                        byte indexByte1 = _matchFinder.GetIndexByte(-(int)_additionalOffset);
                        LiteralEncoder.Encoder2 subCoder = _literalEncoder.GetSubCoder((uint)nowPos64, _previousByte);
                        if (!_state.IsCharState())
                        {
                            byte indexByte2 = _matchFinder.GetIndexByte(-(int)_repDistances[0] - 1 - (int)_additionalOffset);
                            subCoder.EncodeMatched(_rangeEncoder, indexByte2, indexByte1);
                        }
                        else
                            subCoder.Encode(_rangeEncoder, indexByte1);
                        _previousByte = indexByte1;
                        _state.UpdateChar();
                    }
                    else
                    {
                        _isMatch[(int)index1].Encode(_rangeEncoder, 1U);
                        if (backRes < 4U)
                        {
                            _isRep[(int)_state.Index].Encode(_rangeEncoder, 1U);
                            if (backRes == 0U)
                            {
                                _isRepG0[(int)_state.Index].Encode(_rangeEncoder, 0U);
                                if (optimum == 1U)
                                    _isRep0Long[(int)index1].Encode(_rangeEncoder, 0U);
                                else
                                    _isRep0Long[(int)index1].Encode(_rangeEncoder, 1U);
                            }
                            else
                            {
                                _isRepG0[(int)_state.Index].Encode(_rangeEncoder, 1U);
                                if (backRes == 1U)
                                {
                                    _isRepG1[(int)_state.Index].Encode(_rangeEncoder, 0U);
                                }
                                else
                                {
                                    _isRepG1[(int)_state.Index].Encode(_rangeEncoder, 1U);
                                    _isRepG2[(int)_state.Index].Encode(_rangeEncoder, backRes - 2U);
                                }
                            }
                            if (optimum == 1U)
                            {
                                _state.UpdateShortRep();
                            }
                            else
                            {
                                _repMatchLenEncoder.Encode(_rangeEncoder, optimum - 2U, posState);
                                _state.UpdateRep();
                            }
                            uint repDistance = _repDistances[(int)backRes];
                            if (backRes > 0U)
                            {
                                for (uint index2 = backRes; index2 >= 1U; --index2)
                                    _repDistances[(int)index2] = _repDistances[(int)index2 - 1];
                                _repDistances[0] = repDistance;
                            }
                        }
                        else
                        {
                            _isRep[(int)_state.Index].Encode(_rangeEncoder, 0U);
                            _state.UpdateMatch();
                            _lenEncoder.Encode(_rangeEncoder, optimum - 2U, posState);
                            backRes -= 4U;
                            uint posSlot = GetPosSlot(backRes);
                            _posSlotEncoder[(int)Base.GetLenToPosState(optimum)].Encode(_rangeEncoder, posSlot);
                            if (posSlot >= 4U)
                            {
                                int NumBitLevels = (int)(posSlot >> 1) - 1;
                                uint num = (uint)((2 | (int)posSlot & 1) << NumBitLevels);
                                uint symbol = backRes - num;
                                if (posSlot < 14U)
                                {
                                    BitTreeEncoder.ReverseEncode(_posEncoders, (uint)((int)num - (int)posSlot - 1), _rangeEncoder, NumBitLevels, symbol);
                                }
                                else
                                {
                                    _rangeEncoder.EncodeDirectBits(symbol >> 4, NumBitLevels - 4);
                                    _posAlignEncoder.ReverseEncode(_rangeEncoder, symbol & 15U);
                                    ++_alignPriceCount;
                                }
                            }
                            uint num1 = backRes;
                            for (uint index3 = 3; index3 >= 1U; --index3)
                                _repDistances[(int)index3] = _repDistances[(int)index3 - 1];
                            _repDistances[0] = num1;
                            ++_matchPriceCount;
                        }
                        _previousByte = _matchFinder.GetIndexByte((int)optimum - 1 - (int)_additionalOffset);
                    }
                    _additionalOffset -= optimum;
                    nowPos64 += optimum;
                    if (_additionalOffset == 0U)
                    {
                        if (_matchPriceCount >= 128U)
                            FillDistancesPrices();
                        if (_alignPriceCount >= 16U)
                            FillAlignPrices();
                        inSize = nowPos64;
                        outSize = _rangeEncoder.GetProcessedSizeAdd();
                        if (_matchFinder.GetNumAvailableBytes() != 0U)
                        {
                            if (nowPos64 - nowPos64 >= 4096L)
                                goto label_50;
                        }
                        else
                            break;
                    }
                }
                Flush((uint)nowPos64);
                return;
            label_50:
                _finished = false;
                finished = false;
            }
        }

        private void ReleaseMFStream()
        {
            if (_matchFinder == null || !_needReleaseMFStream)
                return;
            _matchFinder.ReleaseStream();
            _needReleaseMFStream = false;
        }

        private void SetOutStream(Stream outStream) => _rangeEncoder.SetStream(outStream);

        private void ReleaseOutStream() => _rangeEncoder.ReleaseStream();

        private void ReleaseStreams()
        {
            ReleaseMFStream();
            ReleaseOutStream();
        }

        private void SetStreams(Stream inStream, Stream outStream, long inSize, long outSize)
        {
            _inStream = inStream;
            _finished = false;
            Create();
            SetOutStream(outStream);
            Init();
            FillDistancesPrices();
            FillAlignPrices();
            _lenEncoder.SetTableSize((uint)((int)_numFastBytes + 1 - 2));
            _lenEncoder.UpdateTables((uint)(1 << _posStateBits));
            _repMatchLenEncoder.SetTableSize((uint)((int)_numFastBytes + 1 - 2));
            _repMatchLenEncoder.UpdateTables((uint)(1 << _posStateBits));
            nowPos64 = 0L;
        }

        public void Code(
          Stream inStream,
          Stream outStream,
          long inSize,
          long outSize,
          ICodeProgress progress)
        {
            _needReleaseMFStream = false;
            try
            {
                SetStreams(inStream, outStream, inSize, outSize);
                while (true)
                {
                    long inSize1;
                    long outSize1;
                    bool finished;
                    CodeOneBlock(out inSize1, out outSize1, out finished);
                    if (!finished)
                        progress?.SetProgress(inSize1, outSize1);
                    else
                        break;
                }
            }
            finally
            {
                ReleaseStreams();
            }
        }

        public void WriteCoderProperties(Stream outStream)
        {
            properties[0] = (byte)((_posStateBits * 5 + _numLiteralPosStateBits) * 9 + _numLiteralContextBits);
            for (int index = 0; index < 4; ++index)
                properties[1 + index] = (byte)(_dictionarySize >> 8 * index & (uint)byte.MaxValue);
            outStream.Write(properties, 0, 5);
        }

        private void FillDistancesPrices()
        {
            for (uint pos = 4; pos < 128U; ++pos)
            {
                uint posSlot = GetPosSlot(pos);
                int NumBitLevels = (int)(posSlot >> 1) - 1;
                uint num = (uint)((2 | (int)posSlot & 1) << NumBitLevels);
                tempPrices[(int)pos] = BitTreeEncoder.ReverseGetPrice(_posEncoders, (uint)((int)num - (int)posSlot - 1), NumBitLevels, pos - num);
            }
            for (uint index1 = 0; index1 < 4U; ++index1)
            {
                BitTreeEncoder bitTreeEncoder = _posSlotEncoder[(int)index1];
                uint num1 = index1 << 6;
                for (uint symbol = 0; symbol < _distTableSize; ++symbol)
                    _posSlotPrices[(int)num1 + (int)symbol] = bitTreeEncoder.GetPrice(symbol);
                for (uint index2 = 14; index2 < _distTableSize; ++index2)
                    _posSlotPrices[(int)num1 + (int)index2] += (uint)((int)(index2 >> 1) - 1 - 4 << 6);
                uint num2 = index1 * 128U;
                uint pos;
                for (pos = 0U; pos < 4U; ++pos)
                    _distancesPrices[(int)num2 + (int)pos] = _posSlotPrices[(int)num1 + (int)pos];
                for (; pos < 128U; ++pos)
                    _distancesPrices[(int)num2 + (int)pos] = _posSlotPrices[(int)num1 + (int)GetPosSlot(pos)] + tempPrices[(int)pos];
            }
            _matchPriceCount = 0U;
        }

        private void FillAlignPrices()
        {
            for (uint symbol = 0; symbol < 16U; ++symbol)
                _alignPrices[(int)symbol] = _posAlignEncoder.ReverseGetPrice(symbol);
            _alignPriceCount = 0U;
        }

        private static int FindMatchFinder(string s)
        {
            for (int matchFinder = 0; matchFinder < kMatchFinderIDs.Length; ++matchFinder)
            {
                if (s == kMatchFinderIDs[matchFinder])
                    return matchFinder;
            }
            return -1;
        }

        public void SetCoderProperties(CoderPropID[] propIDs, object[] properties)
        {
            for (uint index = 0; index < properties.Length; ++index)
            {
                object property = properties[(int)index];
                switch (propIDs[(int)index])
                {
                    case CoderPropID.DictionarySize:
                        if (!(property is int num1))
                            throw new InvalidParamException();
                        _dictionarySize = num1 >= 1 && num1 <= 1073741824 ? (uint)num1 : throw new InvalidParamException();
                        int num2 = 0;
                        while (num2 < 30 && num1 > (uint)(1 << num2))
                            ++num2;
                        _distTableSize = (uint)(num2 * 2);
                        continue;
                    case CoderPropID.PosStateBits:
                        if (!(property is int num3))
                            throw new InvalidParamException();
                        _posStateBits = num3 >= 0 && num3 <= 4 ? num3 : throw new InvalidParamException();
                        _posStateMask = (uint)((1 << _posStateBits) - 1);
                        continue;
                    case CoderPropID.LitContextBits:
                        if (!(property is int num4))
                            throw new InvalidParamException();
                        _numLiteralContextBits = num4 >= 0 && num4 <= 8 ? num4 : throw new InvalidParamException();
                        continue;
                    case CoderPropID.LitPosBits:
                        if (!(property is int num5))
                            throw new InvalidParamException();
                        _numLiteralPosStateBits = num5 >= 0 && num5 <= 4 ? num5 : throw new InvalidParamException();
                        continue;
                    case CoderPropID.NumFastBytes:
                        if (!(property is int num6))
                            throw new InvalidParamException();
                        _numFastBytes = num6 >= 5 && num6 <= 273 ? (uint)num6 : throw new InvalidParamException();
                        continue;
                    case CoderPropID.MatchFinder:
                        if (!(property is string))
                            throw new InvalidParamException();
                        EMatchFinderType matchFinderType = _matchFinderType;
                        int matchFinder = FindMatchFinder(((string)property).ToUpper());
                        _matchFinderType = matchFinder >= 0 ? (EMatchFinderType)matchFinder : throw new InvalidParamException();
                        if (_matchFinder != null && matchFinderType != _matchFinderType)
                        {
                            _dictionarySizePrev = uint.MaxValue;
                            _matchFinder = null;
                            continue;
                        }
                        continue;
                    case CoderPropID.Algorithm:
                        continue;
                    case CoderPropID.EndMarker:
                        if (!(property is bool writeEndMarker))
                            throw new InvalidParamException();
                        SetWriteEndMarkerMode(writeEndMarker);
                        continue;
                    default:
                        throw new InvalidParamException();
                }
            }
        }

        public void SetTrainSize(uint trainSize) => _trainSize = trainSize;

        private enum EMatchFinderType
        {
            BT2,
            BT4,
        }

        private class LiteralEncoder
        {
            private Encoder2[] m_Coders;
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
                m_Coders = new Encoder2[(int)length];
                for (uint index = 0; index < length; ++index)
                    m_Coders[(int)index].Create();
            }

            public void Init()
            {
                uint num = (uint)(1 << m_NumPrevBits + m_NumPosBits);
                for (uint index = 0; index < num; ++index)
                    m_Coders[(int)index].Init();
            }

            public Encoder2 GetSubCoder(uint pos, byte prevByte) => m_Coders[(((int)pos & (int)m_PosMask) << m_NumPrevBits) + (prevByte >> 8 - m_NumPrevBits)];

            public struct Encoder2
            {
                private BitEncoder[] m_Encoders;

                public void Create() => m_Encoders = new BitEncoder[768];

                public void Init()
                {
                    for (int index = 0; index < 768; ++index)
                        m_Encoders[index].Init();
                }

                public void Encode(RangeCoder.Encoder rangeEncoder, byte symbol)
                {
                    uint index1 = 1;
                    for (int index2 = 7; index2 >= 0; --index2)
                    {
                        uint symbol1 = (uint)(symbol >> index2 & 1);
                        m_Encoders[(int)index1].Encode(rangeEncoder, symbol1);
                        index1 = index1 << 1 | symbol1;
                    }
                }

                public void EncodeMatched(RangeCoder.Encoder rangeEncoder, byte matchByte, byte symbol)
                {
                    uint num1 = 1;
                    bool flag = true;
                    for (int index1 = 7; index1 >= 0; --index1)
                    {
                        uint symbol1 = (uint)(symbol >> index1 & 1);
                        uint index2 = num1;
                        if (flag)
                        {
                            uint num2 = (uint)(matchByte >> index1 & 1);
                            index2 += (uint)(1 + (int)num2 << 8);
                            flag = (int)num2 == (int)symbol1;
                        }
                        m_Encoders[(int)index2].Encode(rangeEncoder, symbol1);
                        num1 = num1 << 1 | symbol1;
                    }
                }

                public uint GetPrice(bool matchMode, byte matchByte, byte symbol)
                {
                    uint price = 0;
                    uint index = 1;
                    int num1 = 7;
                    if (matchMode)
                    {
                        for (; num1 >= 0; --num1)
                        {
                            uint num2 = (uint)(matchByte >> num1 & 1);
                            uint symbol1 = (uint)(symbol >> num1 & 1);
                            price += m_Encoders[(1 + (int)num2 << 8) + (int)index].GetPrice(symbol1);
                            index = index << 1 | symbol1;
                            if ((int)num2 != (int)symbol1)
                            {
                                --num1;
                                break;
                            }
                        }
                    }
                    for (; num1 >= 0; --num1)
                    {
                        uint symbol2 = (uint)((int)symbol >> num1 & 1);
                        price += m_Encoders[(int)index].GetPrice(symbol2);
                        index = index << 1 | symbol2;
                    }
                    return price;
                }
            }
        }

        private class LenEncoder
        {
            private BitEncoder _choice = new BitEncoder();
            private BitEncoder _choice2 = new BitEncoder();
            private BitTreeEncoder[] _lowCoder = new BitTreeEncoder[16];
            private BitTreeEncoder[] _midCoder = new BitTreeEncoder[16];
            private BitTreeEncoder _highCoder = new BitTreeEncoder(8);

            public LenEncoder()
            {
                for (uint index = 0; index < 16U; ++index)
                {
                    _lowCoder[(int)index] = new BitTreeEncoder(3);
                    _midCoder[(int)index] = new BitTreeEncoder(3);
                }
            }

            public void Init(uint numPosStates)
            {
                _choice.Init();
                _choice2.Init();
                for (uint index = 0; index < numPosStates; ++index)
                {
                    _lowCoder[(int)index].Init();
                    _midCoder[(int)index].Init();
                }
                _highCoder.Init();
            }

            public void Encode(RangeCoder.Encoder rangeEncoder, uint symbol, uint posState)
            {
                if (symbol < 8U)
                {
                    _choice.Encode(rangeEncoder, 0U);
                    _lowCoder[(int)posState].Encode(rangeEncoder, symbol);
                }
                else
                {
                    symbol -= 8U;
                    _choice.Encode(rangeEncoder, 1U);
                    if (symbol < 8U)
                    {
                        _choice2.Encode(rangeEncoder, 0U);
                        _midCoder[(int)posState].Encode(rangeEncoder, symbol);
                    }
                    else
                    {
                        _choice2.Encode(rangeEncoder, 1U);
                        _highCoder.Encode(rangeEncoder, symbol - 8U);
                    }
                }
            }

            public void SetPrices(uint posState, uint numSymbols, uint[] prices, uint st)
            {
                uint price0 = _choice.GetPrice0();
                uint price1 = _choice.GetPrice1();
                uint num1 = price1 + _choice2.GetPrice0();
                uint num2 = price1 + _choice2.GetPrice1();
                uint symbol;
                for (symbol = 0U; symbol < 8U; ++symbol)
                {
                    if (symbol >= numSymbols)
                        return;
                    prices[(int)st + (int)symbol] = price0 + _lowCoder[(int)posState].GetPrice(symbol);
                }
                for (; symbol < 16U; ++symbol)
                {
                    if (symbol >= numSymbols)
                        return;
                    prices[(int)st + (int)symbol] = num1 + _midCoder[(int)posState].GetPrice(symbol - 8U);
                }
                for (; symbol < numSymbols; ++symbol)
                    prices[(int)st + (int)symbol] = num2 + _highCoder.GetPrice((uint)((int)symbol - 8 - 8));
            }
        }

        private class LenPriceTableEncoder : LenEncoder
        {
            private uint[] _prices = new uint[4352];
            private uint _tableSize;
            private uint[] _counters = new uint[16];

            public void SetTableSize(uint tableSize) => _tableSize = tableSize;

            public uint GetPrice(uint symbol, uint posState) => _prices[(int)posState * 272 + (int)symbol];

            private void UpdateTable(uint posState)
            {
                SetPrices(posState, _tableSize, _prices, posState * 272U);
                _counters[(int)posState] = _tableSize;
            }

            public void UpdateTables(uint numPosStates)
            {
                for (uint posState = 0; posState < numPosStates; ++posState)
                    UpdateTable(posState);
            }

            public new void Encode(RangeCoder.Encoder rangeEncoder, uint symbol, uint posState)
            {
                base.Encode(rangeEncoder, symbol, posState);
                if (--_counters[(int)posState] != 0U)
                    return;
                UpdateTable(posState);
            }
        }

        private class Optimal
        {
            public Base.State State;
            public bool Prev1IsChar;
            public bool Prev2;
            public uint PosPrev2;
            public uint BackPrev2;
            public uint Price;
            public uint PosPrev;
            public uint BackPrev;
            public uint Backs0;
            public uint Backs1;
            public uint Backs2;
            public uint Backs3;

            public void MakeAsChar()
            {
                BackPrev = uint.MaxValue;
                Prev1IsChar = false;
            }

            public void MakeAsShortRep()
            {
                BackPrev = 0U;
                Prev1IsChar = false;
            }

            public bool IsShortRep() => BackPrev == 0U;
        }
    }
}
