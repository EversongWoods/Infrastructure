/*
<copyright file="BGRepoModelSOFieldProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public static class BGRepoModelSOFieldProvider
    {
        private static List<CustomFieldModelProvider> customFieldModelProviders;

        private static List<CustomFieldModelProvider> CustomFieldModelProviders
        {
            get
            {
                if (customFieldModelProviders != null) return customFieldModelProviders;
                customFieldModelProviders = new List<CustomFieldModelProvider>();
                var types = BGUtil.GetAllImplementations(typeof(CustomFieldModelProvider));
                foreach (var type in types) customFieldModelProviders.Add((CustomFieldModelProvider)Activator.CreateInstance(type));
                return customFieldModelProviders;
            }
        }

        internal static CustomFieldModelProvider GetCustomFieldModelProvider(Type fieldType)
        {
            foreach (var customFieldModelProvider in CustomFieldModelProviders)
            {
                if (customFieldModelProvider.IsApplicable(fieldType)) return customFieldModelProvider;
            }

            return null;
        }

        internal static BGRepoModelSO.FieldModel GetFieldModel(BGRepoModelSO.MetaModel metaModel, BGField field, bool fetchType)
        {
            BGRepoModelSO.FieldModel model;
            var modelProvider = GetCustomFieldModelProvider(field.GetType());
            if (modelProvider != null) model = modelProvider.GetFieldModel(metaModel, field, fetchType);
            else
            {
                switch (field)
                {
                    case BGFieldNested typedField:
                    {
                        model = new BGFieldModelSONested(metaModel, typedField, fetchType);
                        break;
                    }
                    case BGFieldRelationSingleContract typedField:
                    {
                        model = new BGFieldModelSORelationSingle(metaModel, typedField, fetchType);
                        break;
                    }
                    case BGFieldRelationMultipleContract typedField:
                    {
                        model = new BGFieldModelSORelationMultiple(metaModel, typedField, fetchType);
                        break;
                    }
                    case BGFieldManyRelationsSingleContract typedField:
                    {
                        model = new BGFieldModelSOManyRelationSingle(metaModel, typedField, fetchType);
                        break;
                    }
                    case BGFieldManyRelationsMultiple typedField:
                    {
                        model = new BGFieldModelSOManyRelationMultiple(metaModel, typedField, fetchType);
                        break;
                    }
                    case BGFieldUnitySpriteMultiple typedField:
                    {
                        model = new BGFieldModelSOSpritesMultiple(metaModel, typedField, fetchType);
                        break;
                    }
                    case BGFieldUnityObject f:
                    {
                        model = new BGFieldModelSOUnityObject(metaModel, f, fetchType);
                        break;
                    }
                    case BGFieldUnityScriptableObject f:
                    {
                        model = new BGFieldModelSOUnityScriptableObject(metaModel, f, fetchType);
                        break;
                    }
                    case BGAssetLoaderA.WithLoaderI _:
                    {
                        model = new BGFieldModelSOUnityAsset(metaModel, field, fetchType);
                        break;
                    }
                    case BGFieldEnumI _:
                    {
                        model = new BGFieldModelSOEnum(metaModel, field, fetchType);
                        break;
                    }
                    case BGFieldEnumList typedField:
                    {
                        model = new BGFieldModelSOEnumList(metaModel, typedField, fetchType);
                        break;
                    }
                    case BGFieldCalcI _:
                    case BGFieldCodedI _:
                    {
                        model = new BGFieldModelSOCalculated(metaModel, field, fetchType);
                        break;
                    }
                    case BGFieldListBool _:
                    case BGFieldListDouble _:
                    case BGFieldListFloat _:
                    case BGFieldListInt _:
                    case BGFieldListLong _:
                    case BGFieldListColor _:
                    case BGFieldListQuaternion _:
                    case BGFieldListVector2 _:
                    case BGFieldListVector3 _:
                    case BGFieldListVector4 _:
                    {
                        model = new BGFieldModelSOList(metaModel, field, fetchType);
                        break;
                    }
                    default:
                    {
                        model = new BGRepoModelSO.FieldModel(metaModel, field, fetchType);
                        break;
                    }
                }
            }

            return model;
        }
        
        public static string IsFieldSupported(Func<BGId, bool> isMetaIncluded, BGField field)
        {
            switch (field)
            {
                //not supported by Unity
                case BGFieldHashtable _:
                case BGFieldGuid _:
                case BGFieldRay _:
                case BGFieldRay2d _:
                case BGFieldListGuid _:
                case BGFieldDecimalContract _:
                case BGStructNullableI _:
                // requires BGDatabase API
                case BGFieldReferenceToUnityObject _:
                case BGFieldReferenceToUnityObjectList _:
                case BGFieldReferenceToEntityGo _:
                case BGFieldReferenceToEntityGoList _:
                case BGFieldReferenceListMV _:
                case BGFieldId _:
                case BGFieldCalcAction _:
                {
                    return "Not supported";
                }
                case BGFieldEntityName _:
                {
                    if(field.Meta.EmptyName) return "Name is empty";
                    break;
                }
                case BGFieldNested rel:
                {
                    if (!isMetaIncluded(rel.NestedMetaId)) return "Related meta is not included";
                    break;
                }
                case BGRelationI rel:
                {
                    if (!isMetaIncluded(rel.ToId)) return "Related meta is not included";
                    break;
                }
                case BGManyTablesRelationI rel:
                {
                    foreach (var toId in rel.ToIds)
                    {
                        if (!isMetaIncluded(toId)) return "One of related metas is not included";
                    }
                    break;
                }
            }
            return null;
        }


        public interface CustomFieldModelProvider
        {
            BGRepoModelSO.FieldModel GetFieldModel(BGRepoModelSO.MetaModel metaModel, BGField field, bool fetchType);
            bool IsApplicable(Type fieldType);
        }
    }
}