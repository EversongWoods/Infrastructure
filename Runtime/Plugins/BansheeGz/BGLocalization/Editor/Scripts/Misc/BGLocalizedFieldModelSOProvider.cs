using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGLocalizedFieldModelSOProvider : BGRepoModelSOFieldProvider.CustomFieldModelProvider
    {
        public BGRepoModelSO.FieldModel GetFieldModel(BGRepoModelSO.MetaModel metaModel, BGField field, bool fetchType)
            => new LocalizedFieldModel(metaModel, field, fetchType);

        public bool IsApplicable(Type fieldType) => typeof(BGFieldLocalizedI).IsAssignableFrom(fieldType);

        public class LocalizedFieldModel : BGRepoModelSO.FieldModel
        {
            private readonly BGRepoModelSO.MetaModel relatedModel;
            private BGFieldLocalizedI Relation => (BGFieldLocalizedI)Field;

            public LocalizedFieldModel(BGRepoModelSO.MetaModel metaModel, BGField field, bool fetchType)
                : base(metaModel, field, fetchType)
            {
                relatedModel = metaModel.RepoModel.Get(Relation.ToId);
            }

            protected override Type GetFieldType() => MetaModel.RepoModel.Get(Relation.ToId).Type;

            public override string GetFieldTypeName() => MetaModel.RepoModel.DataSource.GetClassName(Relation.RelatedMeta);

            public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
            {
                var relatedValue = FieldInfo.GetValue(asset);
                var relation = (BGFieldLocalizedI)field;
                if (relatedValue != null && relatedValue.GetType() == relatedModel.Type)
                {
                    relation.SetStoredValue(entityIndex, relatedModel.TryGetId((ScriptableObject)relatedValue, out var relatedId) ? relatedId : BGId.Empty);
                }
                else relation.SetStoredValue(entityIndex, BGId.Empty);
            }

            public override void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel)
            {
                var value = ((BGFieldLocalizedI)field).GetStoredValue(entityIndex);
                if (value.IsEmpty) FieldInfo.SetValue(asset, null);
                else
                {
                    var relatedEntityModel = assetsModel.Get(relatedModel.Meta.Id).GetEntity(value);
                    FieldInfo.SetValue(asset, relatedEntityModel?.Asset);
                }
            }
        }
    }
}