/*
<copyright file="BGMergeEntityChangedFilterDefault.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeEntityChangedFilterDefault : BGMergeEntityChangedFilter
    {
        private readonly BGMergeConflictEntitiesChanged conflicts;
        private readonly HashSet<Tuple<BGId, BGId>> targets = new HashSet<Tuple<BGId, BGId>>();

        public BGMergeEntityChangedFilterDefault(BGMergeConflictEntitiesChanged conflicts)
        {
            this.conflicts = conflicts;
        }

        public bool IsIgnored(BGId fieldId, BGId entityId) => !targets.Contains(Tuple.Create(fieldId, entityId)) || IsConflict(fieldId, entityId);

        public bool IsConflict(BGId fieldId, BGId entityId) => conflicts.IsConflict(fieldId, entityId);

        public void AddTarget(BGId fieldId, BGId entityId) => targets.Add(Tuple.Create<BGId, BGId>(fieldId, entityId));
    }
}