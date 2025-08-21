/*
<copyright file="BGTableSelectionByIndex.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;

namespace Origine.BGDatabase.Editor
{
    internal class BGTableSelectionByIndex : BGTableSelectionA<object>
    {
        private readonly Func<int> countProvider;
        private readonly BitArray selected;
        public bool InsideTableGui = false;
        public int CurrentRow;

        public BGTableSelectionByIndex(Func<int> countProvider)
        {
            this.countProvider = countProvider;
            selected = new BitArray(countProvider());
        }

        public override int Count
        {
            get
            {
                var count = 0;
                for (var i = 0; i < selected.Count; i++)
                {
                    if (selected.Get(i)) count++;
                }

                return count;
            }
        }

        public override void Clear() => selected.Length = 0;

        public override bool Add(object obj)
        {
            CheckInsideTableGui();
            selected.Set(CurrentRow, true);
            return true;
        }

        public override bool Remove(object obj)
        {
            CheckInsideTableGui();
            selected.Set(CurrentRow, false);
            return true;
        }

        public override bool IsSelected(object obj)
        {
            CheckInsideTableGui();
            return selected.Get(CurrentRow);
        }

        private void CheckInsideTableGui()
        {
            if (!InsideTableGui) throw new Exception("incorrect BGTableSelectionByIndex usage- not inside table gui");
        }

        public void Comply()
        {
            var count = countProvider();
            if (count > selected.Count) selected.Length = count;
        }

        public void RemoveAt(int currentRow)
        {
            for (var i = currentRow; i < selected.Count - 1; i++) selected[i] = selected[i + 1];
            selected.Length -= 1;
        }

        public void Swap(int i1, int i2) => (selected[i1], selected[i2]) = (selected[i2], selected[i1]);

        public bool Get(int i)
        {
            if (i < 0 || i >= selected.Count)
            {
                var t = 0;
            }
                
            return selected[i];
        }

        public void DeselectAll()
        {
            for (var i = 0; i < selected.Count; i++) selected[i] = false;
        }
    }
}