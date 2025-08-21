/*
<copyright file="BGFieldModelSORelationSingle.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSORelationSingle : BGRepoModelSO.FieldModel
    {
        private readonly BGRepoModelSO.MetaModel relatedModel;
        private BGFieldRelationSingleContract Relation => (BGFieldRelationSingleContract)Field;
        private Type fieldType;

        public BGFieldModelSORelationSingle(BGRepoModelSO.MetaModel metaModel, BGFieldRelationSingleContract field, bool fetchTypes) 
            : base(metaModel, (BGField)field, fetchTypes)
        {
            relatedModel = MetaModel.RepoModel.Get(Relation.ToId);
        }

        protected override Type GetFieldType() => fieldType ?? (fieldType = MetaModel.RepoModel.Get(Relation.ToId).Type);

        public override string GetFieldTypeName() => MetaModel.RepoModel.DataSource.GetClassName(Relation.To);

        public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
        {
            var relatedValue = FieldInfo.GetValue(asset);
            var relation = (BGFieldRelationSingleContract)field;
            if (relatedValue != null && relatedValue.GetType() == relatedModel.Type)
            {
                relation.SetStoredValue(entityIndex, relatedModel.TryGetId((ScriptableObject)relatedValue, out var relatedId) ? relatedId : BGId.Empty);
            }
            else relation.SetStoredValue(entityIndex, BGId.Empty);
        }

        public override void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel)
        {
            var value = ((BGFieldRelationSingleContract)field).GetStoredValue(entityIndex);
            if (value.IsEmpty) FieldInfo.SetValue(asset, null);
            else
            {
                var relatedEntityModel = assetsModel.Get(relatedModel.Meta.Id).GetEntity(value);
                FieldInfo.SetValue(asset, relatedEntityModel?.Asset);
            }
        }
    }
}