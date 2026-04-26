using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeByte : IEquatable<SafeByte>, IFormattable, IComparable<SafeByte>, IComparable<byte>, IComparable
    {
        private const int DEFAULT_VALUE = 0;
        private readonly byte currentKey;
        private byte value;

        public SafeByte(byte _value = 0)
        {
            do
            {
                currentKey = (byte)new Random().Next(1, byte.MaxValue);
            }
            while (currentKey == 0);
            value = (byte)(_value ^ (uint)currentKey);
        }

        public byte GetValue() => (byte)(value ^ (uint)currentKey);

        public void SetValue(byte _value) => value = (byte)(_value ^ (uint)currentKey);

        public byte GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeByte other && Equals(other);

        public bool Equals(SafeByte other) => currentKey == other.currentKey ? value == other.value : GetValue() == other.GetValue();

        public int CompareTo(SafeByte other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(byte other) => GetValue().CompareTo(other);

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeByte(byte value) => new SafeByte(value);

        public static implicit operator byte(SafeByte value) => value.GetValue();

        public static SafeByte operator ++(SafeByte input)
        {
            byte num = input.GetValue();
            input.SetValue((byte)(num + 1U));
            return input;
        }

        public static SafeByte operator --(SafeByte input)
        {
            byte num = input.GetValue();
            input.SetValue((byte)(num - 1U));
            return input;
        }
    }
}
