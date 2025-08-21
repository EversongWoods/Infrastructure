/*
<copyright file="BGReverseRelationsSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    public static class BGReverseRelationsSO
    {
        public static void GenerateReverseRelations(BGDsSO dataSource, BGCodeGenClass clazz, BGMetaEntity meta)
        {
            ForEachField(dataSource, meta, null, null, field =>
            {
                var fieldName = BGExtensionClassesMeta.GetPropertyNameForInboundRelation(field);

                var reverseRelationField = new BGCodeGenClass.Field
                {
                    Name = fieldName,
                    Type = "System.Collections.Generic.List<" + dataSource.GetClassName(field.Meta) + ">",
                    IsPublic = true,
                };
                clazz.Add(reverseRelationField);
            });
        }

        private static void ForEachField(BGDsSO dataSource, BGMetaEntity meta,
            Func<BGId, bool> isMetaIncluded, Func<BGField, bool> isFieldIncluded,
            Action<BGField> action)
        {
            if (!dataSource.IncludeReverseRelations) return;
            var relations = meta.RelationsInbound;
            foreach (var relation in relations)
            {
                if (relation is BGFieldNested) continue;
                if (relation is BGFieldRelationSingleContract rel && BGMetaNested.IsNestedRelation(rel)) continue;
                var field = (BGField)relation;
                if (!dataSource.Settings.IsMetaIncluded(field.MetaId)) continue;
                if (isMetaIncluded != null && !isMetaIncluded(field.MetaId)) continue;
                if (dataSource.Settings.IsFieldIncluded(field) != null) continue;
                if (isFieldIncluded != null && !isFieldIncluded(field)) continue;
                action(field);
            }
        }

        public static MetaModel GetReverseRelationModel(BGAssetsModelSO.MetaModel model,
            Func<BGId, bool> isMetaIncluded, Func<BGField, bool> isFieldIncluded)
        {
            var fieldModels = new List<FieldModel>();
            ForEachField(model.RepoModel.RepoModel.DataSource, model.Meta, isMetaIncluded, isFieldIncluded, field =>
            {
                var fieldName = BGExtensionClassesMeta.GetPropertyNameForInboundRelation(field);
                var fieldInfo = model.Model.Type.GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
                if (fieldInfo == null)
                    throw new Exception($"Can not find field with name {fieldName} in type {model.Model.Type.FullName} for " +
                                        $"reverse relation {field.FullName}. " +
                                        $"Please open your data source page and generate C# source files for scriptable objects");
                
                fieldModels.Add(new FieldModel(model.RepoModel.Get(field.MetaId), BGRepo.I.GetMeta(field.MetaId).GetField(field.Id), fieldInfo));
            });
            return fieldModels.Count == 0 ? null : new MetaModel(fieldModels);
        }

        public class MetaModel
        {
            private readonly List<FieldModel> fieldModels;
            public MetaModel(List<FieldModel> fieldModels) => this.fieldModels = fieldModels;

            public void Export(BGAssetsModelSO.EntityModel entityModel)
            {
                foreach (var fieldModel in fieldModels) fieldModel.Copy(entityModel);
            }
        }

        public class FieldModel
        {
            private readonly BGField field;
            private readonly FieldInfo FieldInfo;
            private readonly BGAssetsModelSO.MetaModel metaModel;

            public FieldModel(BGAssetsModelSO.MetaModel model, BGField field, FieldInfo fieldInfo)
            {
                this.field = field;
                FieldInfo = fieldInfo;
                metaModel = model;
                if (metaModel == null) throw new Exception($"Can not find meta mode for meta {field.MetaName}");
            }

            public void Copy(BGAssetsModelSO.EntityModel entityModel)
            {
                var entities = ((BGAbstractRelationI)field).GetRelatedIn(entityModel.Entity.Id);
                var result = (IList)Activator.CreateInstance(FieldInfo.FieldType);
                foreach (var entity in entities)
                {
                    var relatedEntityModel = metaModel.GetEntity(entity.Id);
                    result.Add(relatedEntityModel.Asset);
                }

                FieldInfo.SetValue(entityModel.Asset, result);
            }
        }
    }
}