/*
<copyright file="BGStoreField.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Storage for field data 
    /// </summary>
    public partial class BGStoreField<T> : BGArrayStore<T>
    {
        /// <summary>
        /// used lazy loader
        /// </summary>
        public BGLazyLoaderFieldI Loader { get; set; }


        /// <summary>
        /// get value by entity id
        /// </summary>
        public T this[int index]
        {
            get
            {
                if (Loader != null && !Loader.LoaderMeta.IsLoaded(index)) Loader.LoaderMeta.Load(index);
                if (index >= Count) throw new Exception("Index is out of bounds, greater or equal to maxIndex, " + index + ">=" + Count);
                return Items[index];
            }
            set
            {
                if (Loader != null && !Loader.LoaderMeta.IsLoaded(index)) Loader.LoaderMeta.Load(index);
                if (index >= Count) throw new Exception("Index is out of bounds, greater or equal to maxIndex, " + index + ">=" + Count);
                Items[index] = value;
            }
        }

        /// <summary>
        /// invoke action for each value
        /// </summary>
        public void ForEachKey(Action<int> action)
        {
            var count = Count;
            var defaultValue = default(T);
            var comparer = EqualityComparer<T>.Default;
            for (var i = 0; i < count; i++)
            {
                var item = Items[i];
                if (comparer.Equals(item, defaultValue)) continue;
                action(i);
            }

            Loader?.ForEachNotLoaded(action);
        }

        /// <summary>
        /// invoke action for each value
        /// </summary>
        public void ForEachKeyValue(Action<int, T> action)
        {
            if (Loader != null)
            {
                Loader.LoaderMeta.LoadAll();
                Loader = null;
            }

            var count = Count;
            for (var i = 0; i < count; i++) action(i, Items[i]);
        }

        /// <summary>
        /// copy values to array
        /// </summary>
        public T[] CopyRawValues()
        {
            if (Loader != null)
            {
                Loader.LoaderMeta.LoadAll();
                Loader = null;
            }

            var copy = new T[Count];
            Array.Copy(Items, copy, Count);
            return copy;
        }
    }
}