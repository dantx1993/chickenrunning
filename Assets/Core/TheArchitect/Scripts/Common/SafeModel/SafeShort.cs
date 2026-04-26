using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeShort : IEquatable<SafeShort>, IFormattable, IComparable<SafeShort>, IComparable<short>, IComparable
    {
        private const short DEFAULT_VALUE = 0;
        private readonly short currentKey;
        private short value;

        public SafeShort(short _value = 0)
        {
            do
            {
                currentKey = (short)new Random().Next(short.MinValue, short.MaxValue);
            }
            while (currentKey == 0);
            value = (short)(_value ^ currentKey);
        }

        public short GetValue() => (short)(value ^ currentKey);

        public void SetValue(short _value) => value = (short)(_value ^ currentKey);

        public short GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeShort other && Equals(other);

        public bool Equals(SafeShort other) => currentKey == other.currentKey ? value == other.value : GetValue() == other.GetValue();

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeShort other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(short other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeShort(short value) => new SafeShort(value);

        public static implicit operator short(SafeShort value) => value.GetValue();

        public static SafeShort operator ++(SafeShort input)
        {
            short num = input.GetValue();
            input.SetValue((short)(num + 1));
            return input;
        }

        public static SafeShort operator --(SafeShort input)
        {
            short num = input.GetValue();
            input.SetValue((short)(num - 1));
            return input;
        }
    }
}
