using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeUShort : IEquatable<SafeUShort>, IFormattable, IComparable<SafeUShort>, IComparable<ushort>, IComparable
    {
        private const ushort DEFAULT_VALUE = 0;
        private readonly ushort currentKey;
        private ushort value;

        public SafeUShort(ushort _value = 0)
        {
            do
            {
                currentKey = (ushort)new Random().Next(1, ushort.MaxValue);
            }
            while (currentKey == 0);
            value = (ushort)(_value ^ (uint)currentKey);
        }

        public ushort GetValue() => (ushort)(value ^ (uint)currentKey);

        public void SetValue(ushort _value) => value = (ushort)(_value ^ (uint)currentKey);

        public ushort GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeUShort other && Equals(other);

        public bool Equals(SafeUShort other) => currentKey == other.currentKey ? value == other.value : GetValue() == other.GetValue();

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeUShort other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(ushort other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeUShort(ushort value) => new SafeUShort(value);

        public static implicit operator ushort(SafeUShort value) => value.GetValue();

        public static SafeUShort operator ++(SafeUShort input)
        {
            ushort num = input.GetValue();
            input.SetValue((ushort)(num + 1U));
            return input;
        }

        public static SafeUShort operator --(SafeUShort input)
        {
            ushort num = input.GetValue();
            input.SetValue((ushort)(num - 1U));
            return input;
        }
    }
}
