/*
<copyright file="BGMergeLocalizationEntityChanged.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeLocalizationEntityChanged : BGMergeEntityChanged<BGId>
    {
        public BGMergeLocalizationEntityChanged(BGMetaLocalizationA meta, BGMetaLocalizationA meta2, List<BGEntity> entities, List<BGEntity> entities2) : base(meta, meta2, entities, entities2,
            entity => entity.Id)
        {
            getMatchingField = (m, field) => m.GetField(field.Name, false);
        }
    }
}