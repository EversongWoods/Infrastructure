/*
<copyright file="BGStoreFieldI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// This is used only to keep backward compatibility
    /// </summary>
    public interface BGStoreFieldI<T>
    {
         T this[int index] { get; set; }

         void ForEachKey(Action<int> action);

         void ForEachKeyValue(Action<int, T> action);
         T[] CopyRawValues();
         int Count { get; }
         int MinSize { set; }
         int MinCapacity { set; }
         T Get(int index);
         void DeleteAt(int index);
         void Clear();
         void Add(T item);
         void Swap(int index1, int index2);
         void MoveValues(int fromIndex, int toIndex, int numberOfElements);
    }
}