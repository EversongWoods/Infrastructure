using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace System
{
    public static class CollectionExtensions
    {
        readonly static Dictionary<Type, object> EmptyLists = new();

        public static IList<T> Empty<T>()
        {
            if (!EmptyLists.ContainsKey(typeof(T)))
                EmptyLists.Add(typeof(T), new List<T>());
            return (IList<T>)EmptyLists[typeof(T)];
        }

        public static T First<T>(this IList<T> arr)
        {
            if (arr.Count > 0) return arr[0];
            else return default; 
        }

        public static T Last<T>(this IList<T> arr)
        {
            if (arr.Count > 0) return arr[arr.Count - 1];
            else return default;
        }

        public static void Replace<Tkey, TValue>(this IDictionary<Tkey, TValue> dict, Tkey k, TValue v)
        {
            if (dict.ContainsKey(k))
            {
                dict.Remove(k);
                dict.Add(k, v);
            }
        }
        public static void AddOrReplace<Tkey, TValue>(this IDictionary<Tkey, TValue> dict, Tkey k, TValue v)
        {
            if (dict.ContainsKey(k)) dict.Remove(k);
            dict.Add(k, v);
        }

        public static T[] Reverse<T>(this T[] arr)
        {
            Array.Reverse(arr);
            return arr;
        }

        public static T Random<T>(this IList<T> arr, int startIndex = 0)
        {
            var random = new Random(Guid.NewGuid().GetHashCode());
            if (arr.Count <= 0) return default(T);
            var rand = random.Next(startIndex, arr.Count);
            return arr[rand];
        }

        public static T RandomReadOnly<T>(this IReadOnlyList<T> arr, int startIndex = 0)
        {
            var random = new Random(Guid.NewGuid().GetHashCode());
            if (arr.Count <= 0) return default(T);
            var rand = random.Next(startIndex, arr.Count);
            return arr[rand];
        }

        public static void Foreach<Tkey, TValue>(this IDictionary<Tkey, TValue> dict, Action<Tkey, TValue> action)
        {
            foreach (var pair in dict)
            {
                if (action == null) return;
                action(pair.Key, pair.Value);
            }
        }

        public static void Foreach<Tkey, TValue>(this IDictionary<Tkey, TValue> dict, Func<KeyValuePair<Tkey, TValue>, bool> action)
        {
            foreach (var pair in dict)
            {
                if (action == null) return;
                if (!action(pair)) break;
            }
        }

        public static void Foreach<T>(this IEnumerable<T> arr, Action<T> action)
        {
            if (action == null) return;
            foreach (var t in arr) action(t);
        }

        public static void Foreach<T>(this IEnumerable<T> arr, Func<T, bool> action)
        {
            if (action == null) return;
            foreach (var t in arr) if (!action(t)) break;
        }

        public static T FindFirstOrDefault<T>(this IEnumerable<T> arr, Predicate<T> predicate = null)
        {
            foreach (var a in arr)
            {
                if (predicate == null) return a;
                if (predicate(a)) return a;
            }
            return default;
        }

        public static IEnumerable<T> FindAll<T>(this IEnumerable<T> arr, Predicate<T> predicate = null)
        {
            foreach (var a in arr)
            {
                if (!predicate(a)) continue;
                yield return a;
            }
        }

        /// <summary>
        ///  将集合转化为字符串并且按照分隔符分开
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToArrayString<T>(this IEnumerable<T> collection, char separator = ' ')
        {
            var str = string.Empty;
            foreach (var item in collection) str += item.ToString() + separator;
            return str;
        }

        public static string ToArrayString<T>(this IEnumerable<T> collection, Func<T, string> toString, char separator = ' ')
        {
            var str = string.Empty;
            foreach (var item in collection) str += toString(item) + separator;
            return str;
        }

        readonly static Regex varNameRegex = new Regex("[^\\w]");

        /// <summary>
        /// 将字符串转换为标准命名符号
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string ToCodeSymbol(this string name)
        {
            var varName = varNameRegex.Replace(name, "");
            return Regex.IsMatch(name, "^[0-9]")
                ? "_" + varName
                : varName;
        }
    }
}

namespace System
{
    public static class EnumExtensions
    {
        public static int Int(this Enum value)
        {
            return (int)Enum.ToObject(value.GetType(), value);
        }

        public static bool Contains(this Enum left, Enum right)
        {
            var lv = left.Int();
            var rv = right.Int();
            return (lv & rv) == rv;
        }

        public static TEnum ToEnum<TEnum>(this int value)
        {
            return (TEnum)Enum.ToObject(typeof(TEnum), value);
        }
    }

    public static class StringExtensions
    {
        public static string TitleCase(this string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return str;
            return str.Substring(0, 1).ToUpperInvariant() + str.Substring(1);
        }
    }
}
