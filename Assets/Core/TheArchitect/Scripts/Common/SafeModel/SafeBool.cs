using System;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public struct SafeBool : IEquatable<SafeBool>, IComparable<SafeBool>, IComparable<bool>, IComparable
    {
        private const bool DEFAULT_VALUE = false;
        private readonly byte currentKey;
        private int value;

        public SafeBool(bool _value = false)
        {
            do
            {
                currentKey = (byte)new Random().Next(1, 233);
            }
            while (currentKey == 0);
            value = (_value ? 136 : 783) ^ currentKey;
        }

        public bool GetValue() => (value ^ currentKey) == 136;

        public void SetValue(int _value) => value = _value ^ currentKey;

        public int GetEncrypted() => value;

        public static bool IsValue(int encrypted, byte currentKey) => (encrypted ^ currentKey) == 136;

        public override bool Equals(object obj) => obj is SafeBool other && Equals(other);

        public bool Equals(SafeBool other) => currentKey == other.currentKey ? value == other.value : GetValue() == other.GetValue();

        public int CompareTo(SafeBool other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(bool other) => GetValue().CompareTo(other);

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue().ToString();

        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        public static implicit operator SafeBool(bool value) => new SafeBool(value);

        public static implicit operator bool(SafeBool value) => value.GetValue();
    }
}
