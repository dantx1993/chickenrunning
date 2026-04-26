using System;
using System.Collections.Generic;
using System.Text;

namespace TheArchitect.Model.Safe
{
    [Serializable]
    public sealed class SafeString : IEquatable<SafeString>, IComparable<SafeString>, IComparable<string>, IComparable
    {
        private readonly byte currentKey;
        private byte[] value;

        public SafeString(string _value = "")
        {
            do
            {
                currentKey = (byte)new Random().Next(1, byte.MaxValue);
            }
            while (currentKey == 0);
            value = SafeString.GetBytes(_value);
            for (int index = 0; index < value.Length; ++index)
                value[index] ^= currentKey;
        }

        public string GetValue()
        {
            List<byte> byteList = new List<byte>();
            for (int index = 0; index < value.Length; ++index)
                byteList.Add((byte)(value[index] ^ (uint)currentKey));
            return SafeString.GetString(byteList.ToArray());
        }

        public void SetValue(string _value)
        {
            value = SafeString.GetBytes(_value);
            for (int index = 0; index < value.Length; ++index)
                value[index] ^= currentKey;
        }

        public string GetEncrypted() => Encoding.UTF8.GetString(value);

        public override bool Equals(object obj) => obj is SafeString && Equals((SafeString)obj);

        public bool Equals(SafeString other) => currentKey == other.currentKey ? SafeString.ArraysEquals(value, other.value) : GetValue().Equals(other.GetValue());

        public int CompareTo(object obj) => GetValue().CompareTo(obj);

        public int CompareTo(SafeString other) => GetValue().CompareTo(other.GetValue());

        public int CompareTo(string other) => GetValue().CompareTo(other);

        public override int GetHashCode() => GetValue().GetHashCode();

        public override string ToString() => GetValue();

        public int Length => value.Length / 2;

        public static implicit operator SafeString(string value) => value == null ? null : new SafeString(value);

        public static implicit operator string(SafeString value) => value.GetValue();

        private static byte[] GetBytes(string str)
        {
            byte[] dst = new byte[str.Length * 2];
            Buffer.BlockCopy(str.ToCharArray(), 0, dst, 0, dst.Length);
            return dst;
        }

        private static string GetString(byte[] bytes)
        {
            char[] dst = new char[bytes.Length / 2];
            Buffer.BlockCopy(bytes, 0, dst, 0, bytes.Length);
            return new string(dst);
        }

        private static bool ArraysEquals(byte[] a1, byte[] a2)
        {
            if (a1 == a2)
                return true;
            if (a1 == null || a2 == null || a1.Length != a2.Length)
                return false;
            for (int index = 0; index < a1.Length; ++index)
            {
                if (a1[index] != a2[index])
                    return false;
            }
            return true;
        }
    }
}
