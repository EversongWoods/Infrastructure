/*
<copyright file="BGException.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Basic exception class
    /// </summary>
    public partial class BGException : Exception
    {
        public BGException(string message, params object[] args) : base(BGUtil.Format(message, args))
        {
        }

        /// <summary>
        /// Throw an exception if condition is true
        /// </summary>
        public static void ThrowIf(bool condition, string message, params object[] path)
        {
            if (!condition) return;
            throw new BGException(message, path);
        }
    }
}