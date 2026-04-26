using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeInt : IEquatable<SafeInt>, IFormattable, IComparable<SafeInt>, IComparable<int>, IComparable
    {
        private const int DEFAULT_VALUE = 0;
        private readonly int currentKey;
        private int value;

        public SafeInt(int _value = 0)
        {
            do
            {
                currentKey = new Random().Next(int.MinValue, int.MaxValue);
            }
            while (currentKey == 0);
            value = _value ^ currentKey;
        }

        public int GetValue() => value ^ currentKey;

        public void SetValue(int _value) => value = _value ^ currentKey;

        public int GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeInt other && Equals(other);

        public bool Equals(SafeInt other) => currentKey == other.currentKey ? value == other.value : GetValue() == other.GetValue();

        public int CompareTo(int other) => GetValue().CompareTo(other);

        public int CompareTo(SafeInt other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeInt(int value) => new SafeInt(value);

        public static implicit operator int(SafeInt value) => value.GetValue();

        public static implicit operator SafeFloat(SafeInt value) => (SafeFloat)value.GetValue();

        public static implicit operator SafeDouble(SafeInt value) => (SafeDouble)value.GetValue();

        public static implicit operator SafeUInt(SafeInt value) => (SafeUInt)(uint)value.GetValue();

        public static implicit operator SafeDecimal(SafeInt value) => (SafeDecimal)(Decimal)value.GetValue();

        public static SafeInt operator ++(SafeInt input)
        {
            int num = input.GetValue();
            input.SetValue(num + 1);
            return input;
        }

        public static SafeInt operator --(SafeInt input)
        {
            int num = input.GetValue();
            input.SetValue(num - 1);
            return input;
        }
    }
}
