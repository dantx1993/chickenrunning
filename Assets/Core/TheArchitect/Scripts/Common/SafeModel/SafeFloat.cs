using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeFloat : IEquatable<SafeFloat>, IFormattable, IComparable<SafeFloat>, IComparable<float>, IComparable
    {
        private const float DEFAULT_VALUE = 0.0f;
        private readonly float offset;
        private float value;

        public SafeFloat(float _value = 0.0f)
        {
            do
            {
                offset = new Random().Next(-10000, 10000);
            }
            while ((double)Math.Abs(offset) < 1.40129846432482E-45);
            value = _value + offset;
        }

        public float GetValue() => value - offset;

        public void SetValue(float _value) => value = _value + offset;

        public float GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeFloat other && Equals(other);

        public bool Equals(SafeFloat other) => GetValue().Equals(other.GetValue());

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeFloat other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(float other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeFloat(float value) => new SafeFloat(value);

        public static implicit operator float(SafeFloat value) => value.GetValue();

        public static SafeFloat operator ++(SafeFloat input)
        {
            float num = input.GetValue();
            input.SetValue(num + 1f);
            return input;
        }

        public static SafeFloat operator --(SafeFloat input)
        {
            float num = input.GetValue();
            input.SetValue(num - 1f);
            return input;
        }
    }
}
