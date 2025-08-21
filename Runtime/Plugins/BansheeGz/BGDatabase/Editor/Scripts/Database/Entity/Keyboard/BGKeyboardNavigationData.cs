/*
<copyright file="BGKeyboardNavigationData.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// holds 2d data about control IDs for field editors 
    /// </summary>
    public class BGKeyboardNavigationData<T>
    {
        private const int MinCapacity = 16;
        private T[,] array;

        public int Rows { get; private set; }

        public int Columns { get; private set; }

        public BGKeyboardNavigationData()
        {
            Rows = 0;
            Columns = 0;
            array = new T[MinCapacity, MinCapacity];
        }

        public T this[int row, int column]
        {
            get => array[row, column];
            set
            {
                EnsureCapacity(row, column);
                array[row, column] = value;
            }
        }

        private void EnsureCapacity(int row, int column)
        {
            if (row >= Rows) Rows = row + 1;
            if (column >= Columns) Columns = column + 1;

            var oldRowsCapacity = array.GetLength(0);
            var oldColumnCapacity = array.GetLength(1);
            if (oldRowsCapacity > row && oldColumnCapacity > column) return;
            
            var newRows = GetNewCapacity(row, oldRowsCapacity);
            var newColumns = GetNewCapacity(column, oldColumnCapacity);
            var newArray = new T[newRows, newColumns];
            for (var i = 0; i < oldRowsCapacity; i++)
            {
                for (var j = 0; j < oldColumnCapacity; j++) newArray[i, j] = array[i, j];
            }
            array = newArray;
            Rows = Mathf.Max(Rows, row + 1);
            Columns = Mathf.Max(Columns, column + 1);
        }

        private int GetNewCapacity(int newCapacity, int currentCapacity)
        {
            //this is a naive implementation, but it should work ok in our particular case
            if (currentCapacity <= newCapacity)
            {
                currentCapacity *= 2;
                while (currentCapacity <= newCapacity) currentCapacity *= 2;
            }
            return currentCapacity;
        }
    }
}