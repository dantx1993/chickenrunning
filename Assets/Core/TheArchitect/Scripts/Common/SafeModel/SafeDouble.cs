using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeDouble : IEquatable<SafeDouble>, IFormattable, IComparable<SafeDouble>, IComparable<double>, IComparable
    {
        private const double DEFAULT_VALUE = 0.0;
        private readonly double offset;
        private double value;

        public SafeDouble(double _value = 0.0)
        {
            do
            {
                Random random = new Random();
                offset = random.NextDouble() * random.Next(100, int.MaxValue);
            }
            while (Math.Abs(offset) < double.Epsilon);
            value = _value + offset;
        }

        public double GetValue() => value - offset;

        public void SetValue(double _value) => value = _value + offset;

        public double GetEncrypted() => value;

        public override bool Equals(object obj) => obj is SafeDouble other && Equals(other);

        public bool Equals(SafeDouble other) => GetValue().Equals(other.GetValue());

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeDouble other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(double other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(string format) => GetValue().ToString(format);

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public string ToString(string format, IFormatProvider formatProvider) => GetValue().ToString(format, formatProvider);

        public static implicit operator SafeDouble(double value) => new SafeDouble(value);

        public static implicit operator double(SafeDouble value) => value.GetValue();

        public static SafeDouble operator ++(SafeDouble input)
        {
            double num = input.GetValue();
            input.SetValue(num + 1.0);
            return input;
        }

        public static SafeDouble operator --(SafeDouble input)
        {
            double num = input.GetValue();
            input.SetValue(num - 1.0);
            return input;
        }
    }
}
