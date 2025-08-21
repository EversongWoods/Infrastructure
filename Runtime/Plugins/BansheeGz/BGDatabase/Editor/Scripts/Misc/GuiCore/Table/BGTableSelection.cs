/*
<copyright file="BGTableSelection.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGTableSelection : BGTableSelectionA<BGObject>
    {

        protected readonly HashSet<BGId> selected = new HashSet<BGId>();

        public HashSet<BGId> Selected => selected;

        public override int Count => selected.Count;

        public override void Clear()
        {
            selected.Clear();
            FireSelectionChangedEvent();
        }

        public override  bool Add(BGObject obj) => selected.Add(obj.Id);

        public override  bool Remove(BGObject obj) => selected.Remove(obj.Id);

        public override bool IsSelected(BGObject obj) => selected.Count != 0 && selected.Contains(obj.Id);
        
        protected bool Move(bool up, Func<BGId, BGIndexableI> getIndex, Func<int> count, Action<int,int> swap)
        {
            if (selected.Count == 0) return false;
            var indexes = new List<int>(selected.Count);
            var min = int.MaxValue;
            var max = -1;
            foreach (var id in selected)
            {
                var entity = getIndex(id);
                if (entity == null) continue;

                if (min > entity.Index) min = entity.Index;
                if (max < entity.Index) max = entity.Index;
                indexes.Add(entity.Index);
            }

            if (indexes.Count == 0) return false;

            BGEditorUtility.ExitIf(up && min == 0, "Can not move: you reached the top");
            BGEditorUtility.ExitIf(!up && max == count() - 1, "Can not move: you reached the bottom");

            BGEditorUtility.ResetHotControl();

            indexes.Sort();
            if (!up) indexes.Reverse();

            foreach (var index in indexes) swap(index, up ? index - 1 : index + 1);
            return true;
        }

    }
}