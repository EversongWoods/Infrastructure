/*
<copyright file="BGFieldModelSOManyRelationMultiple.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOManyRelationMultiple : BGRepoModelSO.FieldModel
    {
        private readonly Dictionary<Type, BGRepoModelSO.MetaModel> type2Model = new Dictionary<Type, BGRepoModelSO.MetaModel>();
        private Type fieldType;

        private BGFieldManyRelationsMultiple Relation => (BGFieldManyRelationsMultiple)Field;

        public BGFieldModelSOManyRelationMultiple(BGRepoModelSO.MetaModel metaModel, BGFieldManyRelationsMultiple field, bool fetchTypes)
            : base(metaModel, field, fetchTypes)
        {
            if (fetchTypes)
            {
                foreach (var model in Relation.ToIds.Select(metaModel.RepoModel.Get)) type2Model[model.Type] = model;
            }
        }

        protected override Type GetFieldType() => fieldType ?? (fieldType = typeof(List<>).MakeGenericType(new[] { BGUtil.GetType(BGCodeGeneratorSO.BaseClassName) }));

        public override string GetFieldTypeName() => "System.Collections.Generic.List<" + BGCodeGeneratorSO.BaseClassName + ">";

        public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
        {
            var relation = ((BGFieldManyRelationsMultiple)field);
            var relatedValue = FieldInfo.GetValue(asset);
            if (relatedValue is IList list && list.Count > 0)
            {
                var value = new List<BGRowRef>();
                foreach (var item in list)
                {
                    if (item == null) continue;
                    var relatedModel = BGUtil.Get(type2Model, item.GetType());
                    if (relatedModel.TryGetId((ScriptableObject)item, out var relatedId))
                        value.Add(new BGRowRef(relatedModel.Meta.Id, relatedId));
                }

                relation.SetStoredValue(entityIndex, value);
            }
            else relation.SetStoredValue(entityIndex, null);
        }

        public override void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel)
        {
            var value = ((BGFieldManyRelationsMultiple)field).GetStoredValue(entityIndex);
            if (value == null || value.Count == 0) FieldInfo.SetValue(asset, null);
            else
            {
                var list = (IList)Activator.CreateInstance(GetFieldType());
                foreach (var item in value)
                {
                    var relatedModel = assetsModel.Get(item.MetaId);
                    var relatedEntityModel = relatedModel.GetEntity(item.EntityId);
                    if (relatedEntityModel == null) continue;
                    list.Add(relatedEntityModel.Asset);
                }

                FieldInfo.SetValue(asset, list);
            }
        }
    }
}