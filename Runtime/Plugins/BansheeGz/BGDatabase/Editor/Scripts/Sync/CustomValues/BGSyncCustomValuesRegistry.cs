/*
<copyright file="BGSyncCustomRelationsValues.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGSyncCustomValuesRegistry
    {
        public static BGSyncCustomFieldValuesManager GetForExport(BGMergeSettingsEntity settings, List<string> nestedIdsFullPath,
            List<string> formulaIsByValue)
        {
            var manager = new BGSyncCustomFieldValuesManager();
            BGRepo.I.ForEachMeta(meta =>
            {
                meta.ForEachField(field =>
                {
                    if (field is BGAbstractRelationI)
                    {
                        switch (field)
                        {
                            case BGFieldManyRelationsMultiple manyRelationsMultiple:
                                if (HasNameField(manyRelationsMultiple.RelatedMetas)) manager.AddValueProvider(field.Id, new BGSyncCustomValuesMMProvider(manyRelationsMultiple));
                                break;
                            case BGFieldManyRelationsSingleContract manyRelationsSingle:
                                if (HasNameField(manyRelationsSingle.RelatedMetas)) manager.AddValueProvider(field.Id, new BGSyncCustomValuesMSProvider(manyRelationsSingle));
                                break;
                            case BGFieldRelationMultipleContract relationMultiple:
                            {
                                var nameField =  GetNameField(relationMultiple.To);
                                if (nameField != null) manager.AddValueProvider(field.Id, new BGSyncCustomValuesSMProvider(relationMultiple, nameField));
                                break;
                            }
                            case BGFieldRelationSingleContract relationSingle:
                                if (BGMetaNested.IsNestedRelation(relationSingle) && nestedIdsFullPath != null && nestedIdsFullPath.Contains(field.Id.ToString()))
                                    manager.AddValueProvider(field.Id, new BGSyncCustomValuesNestedProvider(relationSingle, GatherParentMetas(relationSingle)));
                                else
                                {
                                    var nameField =  GetNameField(relationSingle.To);
                                    if (nameField != null) manager.AddValueProvider(field.Id, new BGSyncCustomValuesSSProvider(relationSingle, nameField));
                                }
                                break;
                        }
                    }
                    else if (BGSyncUtil.IsFormulaField(field) && formulaIsByValue!=null && formulaIsByValue.Contains(field.Id.ToString()))
                    {
                        manager.AddValueProvider(field.Id, new BGSyncCustomValuesValueProvider());
                    }
                });
                
            }, meta => settings.IsMetaIncluded(meta.Id));

            return manager.HasAny ? manager : null;
        }

        public static BGSyncCustomFieldValuesManager GetForImport(BGMergeSettingsEntity settings, List<string> nestedIdsFullPath,
            List<string> formulaIsByValue)
        {
            var manager = new BGSyncCustomFieldValuesManager();
            BGRepo.I.ForEachMeta(meta =>
            {
                meta.ForEachField(field =>
                {
                    if (BGSyncUtil.IsFormulaField(field) && formulaIsByValue!=null && formulaIsByValue.Contains(field.Id.ToString()))
                    {
                        manager.AddValueParser(field.Id, new BGSyncCustomValuesEmptyProvider());
                    }
                });
                
            }, meta => settings.IsMetaIncluded(meta.Id));

            return manager.HasAny ? manager : null;
        }
        private static List<BGMetaEntity> GatherParentMetas(BGFieldRelationSingleContract relationSingle)
        {
            var meta = relationSingle.To;
            var result = new List<BGMetaEntity>();
            while (meta != null)
            {
                result.Add(meta);
                if (meta is BGMetaNestedContract nested) meta = nested.OwnerRelation.To;
                else meta = null;
            }
            return result;
        }

        private static bool HasNameField(List<BGMetaEntity> metas) => metas.Any(meta => GetNameField(meta) != null);

        public static BGField<string> GetNameField(BGMetaEntity meta)
        {
            var nameFieldId = BGSettingsEditor.Model.GetNameFieldId(meta.Id);
            if (nameFieldId.IsEmpty) return null;
            var nameField = meta.GetField(nameFieldId);
            if (nameField is BGField<string> stringField) return stringField;
            return null;
        }
    }
}