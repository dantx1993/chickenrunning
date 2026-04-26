using System.IO;

namespace TheArchitect.Dependencies.SevenZip.Compression.LZ
{
    public class OutWindow
    {
        private byte[] _buffer = null;
        private uint _pos;
        private uint _windowSize = 0;
        private uint _streamPos;
        private Stream _stream;
        public uint TrainSize = 0;

        public void Create(uint windowSize)
        {
            if ((int)_windowSize != (int)windowSize)
                _buffer = new byte[(int)windowSize];
            _windowSize = windowSize;
            _pos = 0U;
            _streamPos = 0U;
        }

        public void Init(Stream stream, bool solid)
        {
            ReleaseStream();
            _stream = stream;
            if (solid)
                return;
            _streamPos = 0U;
            _pos = 0U;
            TrainSize = 0U;
        }

        public bool Train(Stream stream)
        {
            long length = stream.Length;
            uint num1 = length < _windowSize ? (uint)length : _windowSize;
            TrainSize = num1;
            stream.Position = length - num1;
            _streamPos = _pos = 0U;
            while (num1 > 0U)
            {
                uint count = _windowSize - _pos;
                if (num1 < count)
                    count = num1;
                int num2 = stream.Read(_buffer, (int)_pos, (int)count);
                if (num2 == 0)
                    return false;
                num1 -= (uint)num2;
                _pos += (uint)num2;
                _streamPos += (uint)num2;
                if ((int)_pos == (int)_windowSize)
                    _streamPos = _pos = 0U;
            }
            return true;
        }

        public void ReleaseStream()
        {
            Flush();
            _stream = null;
        }

        public void Flush()
        {
            uint count = _pos - _streamPos;
            if (count == 0U)
                return;
            _stream.Write(_buffer, (int)_streamPos, (int)count);
            if (_pos >= _windowSize)
                _pos = 0U;
            _streamPos = _pos;
        }

        public void CopyBlock(uint distance, uint len)
        {
            uint num = (uint)((int)_pos - (int)distance - 1);
            if (num >= _windowSize)
                num += _windowSize;
            for (; len > 0U; --len)
            {
                if (num >= _windowSize)
                    num = 0U;
                _buffer[(int)_pos++] = _buffer[(int)num++];
                if (_pos >= _windowSize)
                    Flush();
            }
        }

        public void PutByte(byte b)
        {
            _buffer[(int)_pos++] = b;
            if (_pos < _windowSize)
                return;
            Flush();
        }

        public byte GetByte(uint distance)
        {
            uint index = (uint)((int)_pos - (int)distance - 1);
            if (index >= _windowSize)
                index += _windowSize;
            return _buffer[(int)index];
        }
    }
}
