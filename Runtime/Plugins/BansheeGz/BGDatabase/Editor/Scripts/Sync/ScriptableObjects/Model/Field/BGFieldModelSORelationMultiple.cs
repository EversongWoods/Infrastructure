/*
<copyright file="BGFieldModelSORelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSORelationMultiple : BGRepoModelSO.FieldModel
    {
        private readonly BGRepoModelSO.MetaModel relatedModel;
        private BGFieldRelationMultipleContract Relation => (BGFieldRelationMultipleContract)Field;
        private Type fieldType;

        public BGFieldModelSORelationMultiple(BGRepoModelSO.MetaModel metaModel, BGFieldRelationMultipleContract field, bool fetchTypes) 
            : base(metaModel, (BGField)field, fetchTypes)
        {
            relatedModel = metaModel.RepoModel.Get(Relation.ToId);
        }

        protected override Type GetFieldType() => fieldType ?? (fieldType = typeof(List<>).MakeGenericType(new[] { MetaModel.RepoModel.Get(Relation.ToId).Type }));

        public override string GetFieldTypeName() => "System.Collections.Generic.List<" + MetaModel.RepoModel.DataSource.GetClassName(Relation.To) + ">";

        public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
        {
            var relatedValue = FieldInfo.GetValue(asset);
            var relation = (BGFieldRelationMultipleContract)field;
            if (relatedValue is IList list && list.Count > 0)
            {
                var value = new List<BGId>();
                foreach (var item in list)
                {
                    if (item == null) continue;
                    if (relatedModel.TryGetId((ScriptableObject)item, out var relatedId)) value.Add(relatedId);
                }

                relation.SetStoredValue(entityIndex, value);
            }
            else relation.SetStoredValue(entityIndex, null);
        }

        public override void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel)
        {
            var value = ((BGFieldRelationMultipleContract)field).GetStoredValue(entityIndex);
            if (value == null || value.Count == 0) FieldInfo.SetValue(asset, null);
            else
            {
                var relatedMetaModel = assetsModel.Get(relatedModel.Meta.Id);
                var list = (IList)Activator.CreateInstance(GetFieldType());
                foreach (var id in value)
                {
                    var relatedEntityModel = relatedMetaModel.GetEntity(id);
                    if (relatedEntityModel == null) continue;
                    list.Add(relatedEntityModel.Asset);
                }
                FieldInfo.SetValue(asset, list);
            }
        }
    }
}