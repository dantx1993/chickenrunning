using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeLong :
      IEquatable<SafeLong>,
      IFormattable,
      IComparable<SafeLong>,
      IComparable<long>,
      IComparable
    {
        private const long DEFAULT_VALUE = 0;
        private readonly int currentKey;
        private long value;

        public SafeLong(long _value = 0)
        {
            do
            {
                currentKey = new Random().Next(int.MinValue, int.MaxValue);
            }
            while (currentKey == 0);
            value = _value ^ currentKey;
        }

        public long GetValue() => value ^ currentKey;

        public void SetValue(long _value) => value = _value ^ currentKey;

        public long GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeLong other && Equals(other);

        public bool Equals(SafeLong other) => currentKey == other.currentKey ? value == other.value : GetValue() == other.GetValue();

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeLong other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(long other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeLong(long value) => new SafeLong(value);

        public static implicit operator long(SafeLong value) => value.GetValue();

        public static SafeLong operator ++(SafeLong input)
        {
            long num = input.GetValue();
            input.SetValue(num + 1L);
            return input;
        }

        public static SafeLong operator --(SafeLong input)
        {
            long num = input.GetValue();
            input.SetValue(num - 1L);
            return input;
        }
    }
}
