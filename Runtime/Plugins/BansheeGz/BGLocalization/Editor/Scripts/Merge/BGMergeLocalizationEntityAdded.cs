/*
<copyright file="BGMergeLocalizationEntityAdded.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeLocalizationEntityAdded : BGMergeEntityAdded
    {
        public BGMergeLocalizationEntityAdded(BGMetaLocalizationA meta, BGMetaLocalizationA meta2, List<BGEntity> entities) : base(meta, meta2, entities)
        {
            getMatchingField = (m, field) => m.GetField(field.Name, false);
        }

        protected override void AfterAdd(BGEntity entity)
        {
            BGMergeLocaleA.UpdateFieldValues(entity);
        }
    }
}