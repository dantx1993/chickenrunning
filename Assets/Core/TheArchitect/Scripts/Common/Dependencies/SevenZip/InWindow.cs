using System.IO;

namespace TheArchitect.Dependencies.SevenZip.Compression.LZ
{
    public class InWindow
    {
        public byte[] _bufferBase = null;
        private Stream _stream;
        private uint _posLimit;
        private bool _streamEndWasReached;
        private uint _pointerToLastSafePosition;
        public uint _bufferOffset;
        public uint _blockSize;
        public uint _pos;
        private uint _keepSizeBefore;
        private uint _keepSizeAfter;
        public uint _streamPos;

        public void MoveBlock()
        {
            uint num1 = _bufferOffset + _pos - _keepSizeBefore;
            if (num1 > 0U)
                --num1;
            uint num2 = _bufferOffset + _streamPos - num1;
            for (uint index = 0; index < num2; ++index)
                _bufferBase[(int)index] = _bufferBase[(int)num1 + (int)index];
            _bufferOffset -= num1;
        }

        public virtual void ReadBlock()
        {
            if (_streamEndWasReached)
                return;
            while (true)
            {
                int count = -(int)_bufferOffset + (int)_blockSize - (int)_streamPos;
                if (count != 0)
                {
                    int num = _stream.Read(_bufferBase, (int)_bufferOffset + (int)_streamPos, count);
                    if (num != 0)
                    {
                        _streamPos += (uint)num;
                        if (_streamPos >= _pos + _keepSizeAfter)
                            _posLimit = _streamPos - _keepSizeAfter;
                    }
                    else
                        goto label_4;
                }
                else
                    break;
            }
            return;
        label_4:
            _posLimit = _streamPos;
            if (_bufferOffset + _posLimit > _pointerToLastSafePosition)
                _posLimit = _pointerToLastSafePosition - _bufferOffset;
            _streamEndWasReached = true;
        }

        private void Free() => _bufferBase = (byte[])null;

        public void Create(uint keepSizeBefore, uint keepSizeAfter, uint keepSizeReserv)
        {
            _keepSizeBefore = keepSizeBefore;
            _keepSizeAfter = keepSizeAfter;
            uint num = keepSizeBefore + keepSizeAfter + keepSizeReserv;
            if (_bufferBase == null || (int)_blockSize != (int)num)
            {
                Free();
                _blockSize = num;
                _bufferBase = new byte[(int)_blockSize];
            }
            _pointerToLastSafePosition = _blockSize - keepSizeAfter;
        }

        public void SetStream(Stream stream) => _stream = stream;

        public void ReleaseStream() => _stream = null;

        public void Init()
        {
            _bufferOffset = 0U;
            _pos = 0U;
            _streamPos = 0U;
            _streamEndWasReached = false;
            ReadBlock();
        }

        public void MovePos()
        {
            ++_pos;
            if (_pos <= _posLimit)
                return;
            if (_bufferOffset + _pos > _pointerToLastSafePosition)
                MoveBlock();
            ReadBlock();
        }

        public byte GetIndexByte(int index) => _bufferBase[_bufferOffset + _pos + index];

        public uint GetMatchLen(int index, uint distance, uint limit)
        {
            if (_streamEndWasReached && _pos + index + limit > _streamPos)
                limit = _streamPos - (uint)(_pos + (ulong)index);
            ++distance;
            uint num = (uint)((int)_bufferOffset + (int)_pos + index);
            uint matchLen = 0;
            while (matchLen < limit && _bufferBase[(int)num + (int)matchLen] == _bufferBase[(int)num + (int)matchLen - (int)distance])
                ++matchLen;
            return matchLen;
        }

        public uint GetNumAvailableBytes() => _streamPos - _pos;

        public void ReduceOffsets(int subValue)
        {
            _bufferOffset += (uint)subValue;
            _posLimit -= (uint)subValue;
            _pos -= (uint)subValue;
            _streamPos -= (uint)subValue;
        }
    }
}
