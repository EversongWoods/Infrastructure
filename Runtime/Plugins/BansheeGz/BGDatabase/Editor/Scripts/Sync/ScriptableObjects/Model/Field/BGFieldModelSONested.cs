/*
<copyright file="BGFieldModelSONested.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSONested : BGRepoModelSO.FieldModel
    {
        private BGFieldNested Nested => (BGFieldNested)Field;
        private Type fieldType;
        private readonly BGRepoModelSO.MetaModel relatedModel;

        public BGFieldModelSONested(BGRepoModelSO.MetaModel metaModel, BGFieldNested field, bool fetchType)
            : base(metaModel, field, fetchType)
        {
            relatedModel = metaModel.RepoModel.Get(field.ToId);
        }

        protected override Type GetFieldType() => fieldType ?? (fieldType = typeof(List<>).MakeGenericType(new[] { MetaModel.RepoModel.Get(Nested.NestedMetaId).Type }));

        public override string GetFieldTypeName() => "System.Collections.Generic.List<" + MetaModel.RepoModel.DataSource.GetClassName(Nested.NestedMeta) + ">";

        public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
        {
            //no action required
        }

        public override void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel)
        {
            var value = ((BGFieldNested)field)[entityIndex];
            if (value == null || value.Count == 0) FieldInfo.SetValue(asset, null);
            else
            {
                var relatedMetaModel = assetsModel.Get(relatedModel.Meta.Id);
                var list = (IList)Activator.CreateInstance(GetFieldType());
                foreach (var entity in value)
                {
                    var relatedEntityModel = relatedMetaModel.GetEntity(entity.Id);
                    if (relatedEntityModel == null) continue;
                    list.Add(relatedEntityModel.Asset);
                }
                FieldInfo.SetValue(asset, list);
            }
        }
    }
}