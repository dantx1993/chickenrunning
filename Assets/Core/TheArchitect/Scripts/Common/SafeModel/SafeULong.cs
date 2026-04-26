using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeULong : IEquatable<SafeULong>, IFormattable, IComparable<SafeULong>, IComparable<ulong>, IComparable
    {
        private const ulong DEFAULT_VALUE = 0;
        private readonly ulong currentKey;
        private ulong value;

        public SafeULong(ulong _value = 0)
        {
            do
            {
                currentKey = (ulong)new Random().Next(1, int.MaxValue);
            }
            while (currentKey == 0UL);
            value = _value ^ currentKey;
        }

        public ulong GetValue() => value ^ currentKey;

        public void SetValue(ulong _value) => value = _value ^ currentKey;

        public ulong GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeULong other && Equals(other);

        public bool Equals(SafeULong other) => (long)currentKey == (long)other.currentKey ? (long)value == (long)other.value : (long)GetValue() == (long)other.GetValue();

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeULong other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(ulong other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeULong(ulong value) => new SafeULong(value);

        public static implicit operator ulong(SafeULong value) => value.GetValue();

        public static SafeULong operator ++(SafeULong input)
        {
            ulong num = input.GetValue();
            input.SetValue(num + 1UL);
            return input;
        }

        public static SafeULong operator --(SafeULong input)
        {
            ulong num = input.GetValue();
            input.SetValue(num - 1UL);
            return input;
        }
    }
}
