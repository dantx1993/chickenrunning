using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeSByte :
      IEquatable<SafeSByte>,
      IFormattable,
      IComparable<SafeSByte>,
      IComparable<sbyte>,
      IComparable
    {
        private const sbyte DEFAULT_VALUE = 0;
        private readonly sbyte currentKey;
        private sbyte value;

        public SafeSByte(sbyte _value = 0)
        {
            do
            {
                currentKey = (sbyte)new Random().Next(sbyte.MinValue, sbyte.MaxValue);
            }
            while (currentKey == 0);
            value = (sbyte)(_value ^ currentKey);
        }

        public sbyte GetValue() => (sbyte)(value ^ currentKey);

        public void SetValue(sbyte _value) => value = (sbyte)(_value ^ currentKey);

        public sbyte GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeSByte other && Equals(other);

        public bool Equals(SafeSByte other) => currentKey == other.currentKey ? value == other.value : GetValue() == other.GetValue();

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeSByte other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(sbyte other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeSByte(sbyte value) => new SafeSByte(value);

        public static implicit operator sbyte(SafeSByte value) => value.GetValue();

        public static SafeSByte operator ++(SafeSByte input)
        {
            sbyte num = input.GetValue();
            input.SetValue((sbyte)(num + 1));
            return input;
        }

        public static SafeSByte operator --(SafeSByte input)
        {
            sbyte num = input.GetValue();
            input.SetValue((sbyte)(num - 1));
            return input;
        }
    }
}
