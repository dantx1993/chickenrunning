using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace TheArchitect.Extensions
{
    public static class CollectionExtensions
    {
        public static T PickRandom<T>(this IList<T> list, int[] exceptIndexs = null) => list.PickRandom(out int _, exceptIndexs);

        public static T PickRandom<T>(this IList<T> list, out int index, int[] exceptIndexs = null)
        {
            index = -1;
            if (list == null || list.Count <= 0)
                return default;
            if (list.Count == 1)
                return list[0];
            Random random = new((int)DateTime.Now.Ticks);
            do
            {
                index = random.Next(0, list.Count);
            }
            while (exceptIndexs != null && exceptIndexs.Contains(index));
            return list[index];
        }

        public static T PopFirst<T>(this IList<T> t)
        {
            T obj = t[0];
            t.RemoveAt(0);
            return obj;
        }

        public static T PopLast<T>(this IList<T> t)
        {
            T obj = t[t.Count - 1];
            t.RemoveAt(t.Count - 1);
            return obj;
        }

        public static List<T> ConvertToList<T>(this Array items, Func<object, T> mapFunction)
        {
            if (items == null || mapFunction == null)
                return new List<T>();
            List<T> list = new();
            for (int index = 0; index < items.Length; ++index)
            {
                T obj = mapFunction(items.GetValue(index));
                if (obj != null)
                    list.Add(obj);
            }
            return list;
        }

        public static T[] ConvertTo<T>(this Array items)
        {
            T[] objArray = new T[items.Length];
            TypeConverter converter1 = TypeDescriptor.GetConverter(typeof(T));
            if (converter1.CanConvertFrom(items.GetValue(0).GetType()))
            {
                for (int index = 0; index < items.Length; ++index)
                    objArray[index] = (T)converter1.ConvertFrom(items.GetValue(index));
            }
            else
            {
                TypeConverter converter2 = TypeDescriptor.GetConverter(items.GetValue(0).GetType());
                if (!converter2.CanConvertTo(typeof(T)))
                    throw new NotSupportedException();
                for (int index = 0; index < items.Length; ++index)
                    objArray[index] = (T)converter2.ConvertTo(items.GetValue(index), typeof(T));
            }
            return objArray;
        }

        // Shuffle a list with Fisher-Yates Shuffle Algorithm
        public static T[] Shuffle<T>(this T[] items)
        {
            Random random = new((int)DateTime.Now.Ticks);
            for (int index1 = items.Length - 1; index1 > 0; --index1)
            {
                int index2 = random.Next(0, index1 - 1);
                T obj = items[index1];
                items[index1] = items[index2];
                items[index2] = obj;
            }
            return items;
        }

        public static void Shuffle<T>(this IList<T> list)
        {
            Random rng = new();
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (list[n], list[k]) = (list[k], list[n]);
            }
        }

        public static TList With<TList, T>(this TList list, T item) where TList : IList<T>, new()
        {
            TList list1 = new();
            foreach (T obj in list)
                list1.Add(obj);
            list1.Add(item);
            return list1;
        }

        public static TList Without<TList, T>(this TList list, T item) where TList : IList<T>, new()
        {
            TList list1 = new();
            foreach (T obj in list.Where(n => !n.Equals(item)))
                list1.Add(obj);
            return list1;
        }

        public static IList<T> Clone<T>(this IList<T> listToClone) where T : ICloneable => listToClone.Select(item => (T)item.Clone()).ToList();

        public static bool IsEmpty<TSource>(this IEnumerable<TSource> source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            return !source.Any();
        }

        public static bool IsNullOrEmpty<TSource>(this IEnumerable<TSource> source) => source == null || !source.Any();

        public static bool IsNotEmpty<TSource>(this IEnumerable<TSource> source) => source != null ? source.Any() : throw new ArgumentNullException(nameof(source));

        public static bool IsNotNullAndNotEmpty<TSource>(this IEnumerable<TSource> source) => source != null && source.Any();

        public static IEnumerable<TSource> Recover<TSource>(this IEnumerable<TSource> source) => source ?? Enumerable.Empty<TSource>();
    }
}