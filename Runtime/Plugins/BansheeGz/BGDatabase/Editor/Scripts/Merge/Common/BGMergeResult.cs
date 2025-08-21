/*
<copyright file="BGMergeResult.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeResult
    {
        public readonly List<BGMergeModelA> changes = new List<BGMergeModelA>();
        public readonly List<BGMergeConflictA> conflicts = new List<BGMergeConflictA>();
        public readonly List<BGMergeConflictA> priorityConflicts = new List<BGMergeConflictA>();
        public readonly List<BGMergeModelA> localChanges = new List<BGMergeModelA>();
        public BGMergeResult()
        {
        }

        public BGMergeResult(List<BGMergeModelA> changes) => this.changes = changes;

        public BGMergeResult(List<BGMergeModelA> changes, List<BGMergeConflictA> conflicts) : this(changes) => this.conflicts = conflicts;


        public void Add(BGMergeModelA change) => changes.Add(change);

        public void AddConflict(BGMergeConflictA conflict)
        {
            if (conflict.PriorityConflict) priorityConflicts.Add(conflict);
            else conflicts.Add(conflict);
        }

        public void AddLocal(BGMergeModelA change) => localChanges.Add(change);
        
        /*
        public void AddConflicts(ICollection<BGMergeConflictEntityChanged> conflicts)
        {
            if (conflicts == null) return;
            this.conflicts.AddRange(conflicts);
        }
    */
        public void SortChanges() => changes.Sort((m1, m2) => m1.Order.CompareTo(m2.Order));
    }
}