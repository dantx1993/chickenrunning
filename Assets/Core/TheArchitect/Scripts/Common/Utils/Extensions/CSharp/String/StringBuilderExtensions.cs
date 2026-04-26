using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TheArchitect.Extensions
{
    public static class StringBuilderExtensions
    {
        public static int IndexOf(
          this StringBuilder builder,
          char find,
          int startIndex = 0,
          bool ignoreCase = false)
        {
            if (ignoreCase)
                find = char.ToLowerInvariant(find);
            for (int index = startIndex; index < builder.Length; ++index)
            {
                char lowerInvariant = builder[index];
                if (ignoreCase)
                    lowerInvariant = char.ToLowerInvariant(lowerInvariant);
                if (lowerInvariant == find)
                    return index;
            }
            return -1;
        }

        public static int IndexOf(
          this StringBuilder builder,
          string find,
          int startIndex = 0,
          bool ignoreCase = false)
        {
            int num = builder.Length - find.Length + 1;
            for (int index1 = startIndex; index1 < num; ++index1)
            {
                if (GetCharInBuilder(index1) == GetCharInFind(0))
                {
                    int index2 = 1;
                    while (index2 < find.Length && GetCharInBuilder(index1 + index2) == GetCharInFind(index2))
                        ++index2;
                    if (index2 == find.Length)
                        return index1;
                }
            }
            return -1;

            char GetCharInBuilder(int index) => ignoreCase ? char.ToLowerInvariant(builder[index]) : builder[index];

            char GetCharInFind(int index) => ignoreCase ? char.ToLowerInvariant(find[index]) : find[index];
        }

        public static int IndexOfWhitespace(this StringBuilder builder, int startIndex = 0)
        {
            for (int index = startIndex; index < builder.Length; ++index)
            {
                if (char.IsWhiteSpace(builder[index]))
                    return index;
            }
            return -1;
        }

        public static int CountInstancesOf(this StringBuilder builder, string find)
        {
            int num1 = 0;
            int num2 = 0;
            while (num2 > -1)
            {
                num2 = builder.IndexOf(find, num2 + find.Length);
                if (num2 > -1)
                    ++num1;
            }
            return num1;
        }

        public static StringBuilder ReplaceFirst(
          this StringBuilder builder,
          string search,
          string replace,
          int startIndex = 0)
        {
            return builder.ReplaceFirst(search, replace, out int _, startIndex);
        }

        public static StringBuilder ReplaceFirst(
          this StringBuilder builder,
          string search,
          string replace,
          out int indexOfReplacementStart,
          int startIndex = 0)
        {
            indexOfReplacementStart = builder.IndexOf(search, startIndex);
            if (indexOfReplacementStart < 0)
                return builder;
            builder.Remove(indexOfReplacementStart, search.Length);
            builder.Insert(indexOfReplacementStart, replace);
            return builder;
        }

        public static StringBuilder ReplaceAny(
          this StringBuilder builder,
          char[] search,
          char replace,
          int startIndex = 0)
        {
            for (int index = startIndex; index < builder.Length; ++index)
            {
                foreach (char ch in search)
                {
                    if (builder[index] == ch)
                    {
                        builder[index] = replace;
                        break;
                    }
                }
            }
            return builder;
        }

        public static StringBuilder Prepend(this StringBuilder builder, string value) => builder.Insert(0, value);

        public static StringBuilder TrimStart(this StringBuilder builder, char remove = ' ')
        {
            while (builder.Length > 0 && builder[0] == remove)
                builder.Remove(0, 1);
            return builder;
        }

        public static StringBuilder TrimStart(
          this StringBuilder builder,
          params char[] remove)
        {
            while (builder.Length > 0 && remove.Contains(builder[0]))
                builder.Remove(0, 1);
            return builder;
        }

        public static StringBuilder TrimEnd(this StringBuilder builder, char remove = ' ')
        {
            while (builder.Length > 0 && builder[builder.Length - 1] == remove)
                builder.Remove(builder.Length - 1, 1);
            return builder;
        }

        public static StringBuilder TrimEnd(this StringBuilder builder, char[] remove)
        {
            while (builder.Length > 0 && remove.Contains(builder[builder.Length - 1]))
                builder.Remove(builder.Length - 1, 1);
            return builder;
        }

        public static StringBuilder Trim(this StringBuilder builder, char remove = ' ')
        {
            builder.TrimEnd(remove);
            builder.TrimStart(remove);
            return builder;
        }

        public static StringBuilder Trim(this StringBuilder builder, params char[] remove)
        {
            builder.TrimEnd(remove);
            builder.TrimStart(remove);
            return builder;
        }

        public static StringBuilder RemoveCharactersAtStart(
          this StringBuilder builder,
          int characterCount)
        {
            if (characterCount > builder.Length)
                throw new ArgumentException("characterCount is greater than the length of the builder");
            if (characterCount < 0)
                throw new ArgumentException("characterCount cannot be less than 0");
            builder.Remove(0, characterCount);
            return builder;
        }

        public static StringBuilder RemoveCharactersAtEnd(
          this StringBuilder builder,
          int characterCount)
        {
            if (characterCount > builder.Length)
                throw new ArgumentException("characterCount is greater than the length of the builder");
            if (characterCount < 0)
                throw new ArgumentException("characterCount cannot be less than 0");
            builder.Remove(builder.Length - characterCount, characterCount);
            return builder;
        }

        public static bool StartsWith(this StringBuilder builder, char character) => builder.Length > 0 && (int)builder[0] == (int)character;

        public static bool StartsWith(this StringBuilder builder, string substring)
        {
            if (builder.Length < substring.Length)
                return false;
            for (int index = 0; index < substring.Length; ++index)
            {
                if (builder[index] != substring[index])
                    return false;
            }
            return true;
        }

        public static string Snip(this StringBuilder builder, int startIndex, int endIndex)
        {
            if (startIndex < 0)
                throw new ArgumentException("startIndex must not be less than 0");
            if (endIndex < 0)
                throw new ArgumentException("endIndex must not be less than 0");
            if (endIndex < startIndex)
                throw new ArgumentException("endIndex must not be less than startIndex");
            if (startIndex >= builder.Length)
                throw new ArgumentOutOfRangeException("startIndex is outside the range of the string!");
            if (endIndex >= builder.Length)
                throw new ArgumentOutOfRangeException("endIndex is outside the range of the string!");
            int length = endIndex - startIndex + 1;
            return builder.ToString(startIndex, length);
        }

        public static StringBuilder InsertChain(
          this StringBuilder builder,
          int index,
          IEnumerable<string> elements)
        {
            return builder.InsertChain(index, out int _, elements);
        }

        public static StringBuilder InsertChain(
          this StringBuilder builder,
          int index,
          out int insertionEndIndex,
          IEnumerable<string> elements)
        {
            foreach (string element in elements)
            {
                builder.Insert(index, element);
                index += element.Length;
            }
            insertionEndIndex = index;
            return builder;
        }

        public static StringBuilder PrependChain(
          this StringBuilder builder,
          IEnumerable<string> elements)
        {
            return builder.InsertChain(0, elements);
        }

        public static StringBuilder PrependChain(
          this StringBuilder builder,
          out int insertionEndIndex,
          IEnumerable<string> elements)
        {
            return builder.InsertChain(0, out insertionEndIndex, elements);
        }

        public static StringBuilder AppendChain(
          this StringBuilder builder,
          IEnumerable<string> elements)
        {
            return builder.InsertChain(builder.Length, elements);
        }

        public static StringBuilder InsertChain(
          this StringBuilder builder,
          int index,
          params string[] elements)
        {
            return builder.InsertChain(index, (IEnumerable<string>)elements);
        }

        public static StringBuilder InsertChain(
          this StringBuilder builder,
          int index,
          out int insertionEndIndex,
          params string[] elements)
        {
            return builder.InsertChain(index, out insertionEndIndex, (IEnumerable<string>)elements);
        }

        public static StringBuilder PrependChain(
          this StringBuilder builder,
          params string[] elements)
        {
            return builder.InsertChain(0, elements);
        }

        public static StringBuilder PrependChain(
          this StringBuilder builder,
          out int insertionEndIndex,
          params string[] elements)
        {
            return builder.InsertChain(0, out insertionEndIndex, elements);
        }

        public static StringBuilder AppendChain(
          this StringBuilder builder,
          params string[] elements)
        {
            return builder.InsertChain(builder.Length, elements);
        }

        public static bool IsEmpty(this StringBuilder builder) => builder.Length == 0;

        public static bool IsNotEmpty(this StringBuilder builder) => builder.Length > 0;

        public static bool IsEmptyOrWhitespace(this StringBuilder builder)
        {
            if (builder.IsEmpty())
                return true;
            for (int index = 0; index < builder.Length; ++index)
            {
                if (!char.IsWhiteSpace(builder[index]))
                    return false;
            }
            return true;
        }

        public static bool IsExclusively(this StringBuilder builder, char target)
        {
            if (builder.IsEmpty())
                return false;
            for (int index = 0; index < builder.Length; ++index)
            {
                if (builder[index] != target)
                    return false;
            }
            return true;
        }

        public static int FirstIndex(this StringBuilder builder)
        {
            if (builder.Length == 0)
                throw new Exception("StringBuilder is empty, and therefore has no first index");
            return 0;
        }

        public static int LastIndex(this StringBuilder builder)
        {
            if (builder.Length == 0)
                throw new Exception("StringBuilder is empty, and therefore has no last index");
            return builder.Length - 1;
        }
    }
}
