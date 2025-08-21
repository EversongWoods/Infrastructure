/*
<copyright file="BGFieldModelSOManyRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOManyRelationSingle : BGRepoModelSO.FieldModel
    {
        private readonly Dictionary<Type, BGRepoModelSO.MetaModel> type2Model = new Dictionary<Type, BGRepoModelSO.MetaModel>();
        private BGFieldManyRelationsSingleContract Relation => (BGFieldManyRelationsSingleContract)Field;
        private Type fieldType;

        public BGFieldModelSOManyRelationSingle(BGRepoModelSO.MetaModel metaModel, BGFieldManyRelationsSingleContract field, bool fetchTypes) 
            : base(metaModel, (BGField)field, fetchTypes)
        {
            if (fetchTypes)
            {
                foreach (var model in Relation.ToIds.Select(metaModel.RepoModel.Get)) type2Model[model.Type] = model;
            }
        }

        protected override Type GetFieldType() => fieldType ?? (fieldType=BGUtil.GetType(BGCodeGeneratorSO.BaseClassName));

        public override string GetFieldTypeName() => BGCodeGeneratorSO.BaseClassName;

        public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
        {
            var relation = (BGFieldManyRelationsSingleContract)field;
            var relatedValue = FieldInfo.GetValue(asset);
            if (relatedValue != null)
            {
                var relatedModel = BGUtil.Get(type2Model, relatedValue.GetType());
                relation.SetStoredValue(entityIndex, relatedModel.TryGetId((ScriptableObject)relatedValue, out var relatedId) 
                    ? new BGRowRef(relatedModel.Meta.Id, relatedId) : BGRowRef.Empty);
            }
            else relation.SetStoredValue(entityIndex, BGRowRef.Empty);
        }

        public override void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel)
        {
            var value = ((BGFieldManyRelationsSingleContract)field).GetStoredValue(entityIndex);
            if (value.IsEmpty) FieldInfo.SetValue(asset, null);
            else
            {
                var relatedModel = assetsModel.Get(value.MetaId);
                var relatedEntityModel = relatedModel.GetEntity(value.EntityId);
                FieldInfo.SetValue(asset, relatedEntityModel?.Asset);
            }
        }
    }
}