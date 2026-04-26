using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeDecimal : IEquatable<SafeDecimal>, IFormattable, IComparable<SafeDecimal>, IComparable<decimal>, IComparable
    {
        private const decimal DEFAULT_VALUE = 0M;
        private readonly decimal offset;
        private decimal value;

        public SafeDecimal(decimal _value = 0M)
        {
            do
            {
                offset = new Random().Next(int.MinValue, int.MaxValue);
            }
            while (offset == 0M);
            value = _value + offset;
        }

        public decimal GetValue() => value - offset;

        public void SetValue(decimal _value) => value = _value + offset;

        public decimal GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeDecimal other && Equals(other);

        public bool Equals(SafeDecimal other) => GetValue().Equals(other.GetValue());

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeDecimal other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(decimal other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeDecimal(decimal value) => new SafeDecimal(value);

        public static implicit operator decimal(SafeDecimal value) => value.GetValue();

        public static SafeDecimal operator ++(SafeDecimal input)
        {
            decimal num = input.GetValue();
            input.SetValue(num + 1M);
            return input;
        }

        public static SafeDecimal operator --(SafeDecimal input)
        {
            decimal num = input.GetValue();
            input.SetValue(num - 1M);
            return input;
        }
    }
}
