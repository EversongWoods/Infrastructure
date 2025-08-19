using System;

namespace Origine.LiteDB
{
    internal static class StringExtensions
    {
        public static bool IsNullOrWhiteSpace(this string str) => string.IsNullOrWhiteSpace(str);
        public static bool IsNullOrEmpty(this string str) => string.IsNullOrEmpty(str);
    }
}