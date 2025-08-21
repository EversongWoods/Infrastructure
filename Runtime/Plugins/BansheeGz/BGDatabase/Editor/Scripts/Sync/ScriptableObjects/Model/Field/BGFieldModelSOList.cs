/*
<copyright file="BGFieldModelSOList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOList : BGRepoModelSO.FieldModel
    {
        public BGFieldModelSOList(BGRepoModelSO.MetaModel metaModel, BGField field, bool fetchTypes) 
            : base(metaModel, field, fetchTypes)
        {
        }

        public override void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel)
            => Copy(field, entityIndex, FieldInfo, GetFieldType(), asset);
        
        public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
            => Copy(FieldInfo, GetFieldType(), asset, field, entityIndex);

        public static void Copy(BGField field, int entityIndex, FieldInfo fieldInfo, Type listType, ScriptableObject asset)
        {
            var value = (IList)field.GetValue(entityIndex);
            if (value == null || value.Count == 0) fieldInfo.SetValue(asset, null);
            else
            {
                var result = (IList)Activator.CreateInstance(listType);
                foreach (var item in value) result.Add(item);
                fieldInfo.SetValue(asset, result);
            }
        }

        public static void Copy(FieldInfo fieldInfo, Type listType, ScriptableObject asset, BGField field, int entityIndex)
        {
            var value = (IList)fieldInfo.GetValue(asset);
            if (value == null || value.Count == 0) field.SetValue(entityIndex, null);
            else
            {
                var result = (IList)Activator.CreateInstance(listType);
                foreach (var item in value) result.Add(item);
                field.SetValue(entityIndex, result);
            }
        }
    }
}