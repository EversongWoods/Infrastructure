/*
<copyright file="BGMergerLocalizationModelsRemover.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMergerLocalizationModelsRemover
    {
        public void RemoveLocalizationData(bool removeMetas, bool removeLocalizedFields, List<BGMergeModelA> result)
        {
            for (var i = result.Count - 1; i >= 0; i--)
            {
                var model = result[i];
                var removeIt = removeMetas && model is BGMergeMetaA mergeMetaA && mergeMetaA.Meta is BGMetaLocalizationA;

                if (model is BGMergeFieldA mergeFieldA && mergeFieldA.Field is BGFieldLocaleI) removeIt = true;
                if (removeLocalizedFields && model is BGMergeFieldA fieldA && fieldA.Field is BGFieldLocalizedI) removeIt = true;
                if (model is BGMergeAddonA mergeAddonA && mergeAddonA.Addon is BGAddonLocalization) removeIt = true;

                if (!removeIt && IsSystemData(model)) removeIt = true;

                if (removeIt) result.RemoveAt(i);
            }
        }
        
        private bool IsSystemData(BGMergeModelA model)
        {
            //remove changes in locales/settings
            var isEntity = model is BGMergeEntityA;
            var isField = model is BGMergeFieldA;
            if (isEntity || isField)
            {
                BGMetaEntity meta = null, meta2 = null;
                if (isEntity)
                {
                    var modelTyped = (BGMergeEntityA)model;
                    meta = modelTyped.Meta;
                    meta2 = modelTyped.Meta2;
                }
                else //if (isField) <- always true
                {
                    var modelTyped = (BGMergeFieldA)model;
                    meta = modelTyped.Field.Meta;
                }

                if (BGDnaMetaLocalizationSettings.MetaName.Equals(meta.Name) || BGLocalizationDna.FieldLocales.Equals(meta.Name)) return true;
                if (meta2 != null && (BGDnaMetaLocalizationSettings.MetaName.Equals(meta2.Name) || BGLocalizationDna.FieldLocales.Equals(meta2.Name))) return true;
            }

            return false;
        }
    }
}