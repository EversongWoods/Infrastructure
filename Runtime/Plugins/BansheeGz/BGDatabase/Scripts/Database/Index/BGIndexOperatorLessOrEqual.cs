/*
<copyright file="BGIndexOperatorLessOrEqual.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// class for EQUAL OR LESS operator
    /// </summary>
    public class BGIndexOperatorLessOrEqual<T> : BGIndexOperatorRange<T> where T : IComparable<T>
    {
        public T Value;
        public BGIndexOperatorLessOrEqual(T value) => this.Value = value;

        /// <inheritdoc/>
        protected override BGIndexStorageItem<T> GetKeyFrom(out bool pooled, out bool inclusive)
        {
            pooled = false;
            inclusive = false;
            return BGIndexStorageItem<T>.EternityMinus;
        }

        /// <inheritdoc/>
        protected override BGIndexStorageItem<T> GetKeyTo(out bool pooled, out bool inclusive)
        {
            pooled = true;
            inclusive = true;
            var key = BGIndexStorageItem<T>.Pool.Get();
            key.key = Value;
            return key;
        }
    }
}