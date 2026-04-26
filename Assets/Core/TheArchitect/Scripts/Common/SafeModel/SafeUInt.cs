using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeUInt : IEquatable<SafeUInt>, IFormattable, IComparable<SafeUInt>, IComparable<uint>, IComparable
    {
        private const uint DEFAULT_VALUE = 0;
        private readonly uint currentKey;
        private uint value;

        public SafeUInt(uint _value = 0)
        {
            do
            {
                currentKey = (uint)new Random().Next(1, int.MaxValue);
            }
            while (currentKey == 0U);
            value = _value ^ currentKey;
        }

        public uint GetValue() => value ^ currentKey;

        public void SetValue(uint _value) => value = _value ^ currentKey;

        public uint GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeUInt other && Equals(other);

        public bool Equals(SafeUInt other) => (int)currentKey == (int)other.currentKey ? (int)value == (int)other.value : (int)GetValue() == (int)other.GetValue();

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeUInt other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(uint other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeUInt(uint value) => new SafeUInt(value);

        public static implicit operator uint(SafeUInt value) => value.GetValue();

        public static SafeUInt operator ++(SafeUInt input)
        {
            uint num = input.GetValue();
            input.SetValue(num + 1U);
            return input;
        }

        public static SafeUInt operator --(SafeUInt input)
        {
            uint num = input.GetValue();
            input.SetValue(num - 1U);
            return input;
        }
    }
}
