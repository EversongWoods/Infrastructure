/*
<copyright file="BGMergeLocaleEntityChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeLocaleEntityChanged : BGMergeEntityChanged<string>
    {
        public BGMergeLocaleEntityChanged(BGMetaEntity meta, BGMetaEntity meta2, List<BGEntity> entities, List<BGEntity> entities2, BGMergeEntityChangedFilter filter = null)
            : base(meta, meta2, entities, entities2, entity => entity.Name, filter)
        {
        }
    }
}