/*
<copyright file="BGRepoModelSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGRepoModelSO
    {
        private readonly Dictionary<BGId, MetaModel> id2MetaModel = new Dictionary<BGId, MetaModel>();
        public BGDsSO DataSource { get; }

        public BGRepoModelSO(BGLogger logger, BGDsSO dataSource, Func<BGId, bool> isMetaIncluded, Func<BGField, bool> isFieldIncluded, bool fetchType)
        {
            DataSource = dataSource;
            logger.Section("Processing meta model", () =>
            {
                BGRepo.I.ForEachMeta(meta =>
                {
                    if (!dataSource.Settings.IsMetaIncluded(meta.Id) || (isMetaIncluded!=null && !isMetaIncluded(meta.Id)))
                    {
                        logger.AppendWarning("meta $ is not included, skipping...", meta.Name);
                        return;
                    }

                    id2MetaModel.Add(meta.Id, new MetaModel(this, dataSource, meta, fetchType));
                });

                foreach (var pair in id2MetaModel) pair.Value.FillFieldModels(logger, isMetaIncluded, isFieldIncluded);
            });
        }

        public MetaModel Get(BGId metaId) => BGUtil.Get(id2MetaModel, metaId);
        public bool IsMetaIncluded(BGId metaId) => id2MetaModel.ContainsKey(metaId);

        public void ForEachMeta(Action<MetaModel> action)
        {
            foreach (var pair in id2MetaModel) action(pair.Value);
        }

        public class MetaModel
        {
            private readonly Dictionary<BGId, FieldModel> id2FieldModel = new Dictionary<BGId, FieldModel>();
            public Type Type { get; }
            public FieldInfo IdField;
            private readonly bool fetchType;
            public string ClassName { get; }

            public BGMetaEntity Meta { get; }

            public BGRepoModelSO RepoModel { get; }

            public MetaModel(BGRepoModelSO repoModel, BGDsSO dataSource, BGMetaEntity meta, bool fetchType)
            {
                this.fetchType = fetchType;
                Meta = meta;
                RepoModel = repoModel;
                ClassName = dataSource.GetClassName(meta);

                if (fetchType)
                {
                    Type = BGUtil.GetType(ClassName);
                    if (Type == null)
                        throw new Exception($"Can not find {ClassName} class for meta {meta.Name}. Please open your data source page " +
                                            $"and generate C# source files for scriptable objects");
                    IdField = Type.GetField(BGCodeGeneratorSO.Id, BindingFlags.Instance | BindingFlags.Public);
                    if (IdField == null)
                        throw new Exception($"Can not find {BGCodeGeneratorSO.Id} field in class {Type.FullName} for meta {meta.Name}. " +
                                            $"Please open your data source page and generate C# source files for scriptable objects");
                    if (IdField.FieldType != typeof(string))
                        throw new Exception($"{BGCodeGeneratorSO.Id} field in class {Type.FullName} for meta {meta.Name} should be of type string. " +
                                            $"Please open your data source page and generate C# source files for scriptable objects");
                }
            }

            internal void FillFieldModels(BGLogger logger, Func<BGId, bool> isMetaIncluded, Func<BGField, bool> isFieldIncluded)
            {
                Meta.ForEachField(field =>
                {
                    var error= RepoModel.DataSource.Settings.IsFieldIncluded(field, isMetaIncluded);
                    if (error != null)
                    {
                        logger.AppendWarning("Field $ is skipped, the reason is: $", field.FullName, error);
                        return;
                    }
                    if (isFieldIncluded != null && !isFieldIncluded(field))
                    {
                        logger.AppendWarning("Field $ is skipped, the reason is: field is not included", field.FullName);
                        return;
                    }
                    id2FieldModel.Add(field.Id, BGRepoModelSOFieldProvider.GetFieldModel(this, field, fetchType));
                });
            }

            public void ForEachField(Action<FieldModel> action)
            {
                foreach (var pair in id2FieldModel) action(pair.Value);
            }

            public bool TryGetId(ScriptableObject asset, out BGId id) => BGId.TryParse((string)IdField.GetValue(asset), out id);

            public void SetId(ScriptableObject asset, BGId id) => IdField.SetValue(asset, id.ToString());
            public override string ToString() => Meta.ToString();
        }

        public class FieldModel
        {
            public FieldInfo FieldInfo { get; }
            protected MetaModel MetaModel { get; }
            public BGField Field { get; }

            public FieldModel(MetaModel metaModel, BGField field, bool fetchTypes)
            {
                MetaModel = metaModel;
                Field = field;
                if (fetchTypes)
                {
                    FieldInfo = metaModel.Type.GetField(Field.Name, BindingFlags.Instance | BindingFlags.Public);
                    if (FieldInfo == null)
                        throw new Exception($"Can not find {Field.Name} field in class {metaModel.Type.FullName} " +
                                            $"for meta {Field.MetaName}. Please open your data source page " +
                                            $"and generate C# source files for scriptable objects");

                    var type = GetFieldType();
                    if (FieldInfo.FieldType != type)
                        throw new Exception($"Field {Field.Name} in class {metaModel.Type.FullName} " +
                                            $"for meta {Field.MetaName} have different value type." +
                                            $"Expected {type.FullName}, actual {FieldInfo.FieldType.FullName}." +
                                            $". Please open your data source page " +
                                            $"and generate C# source files for scriptable objects");
                }
            }

            public override string ToString() => Field.ToString();

            public virtual string GetFieldTypeName() => BGCodeGeneratorA.GetValueType(Field.ValueType);
            protected virtual Type GetFieldType() => Field.ValueType;

            //db -> scriptableobject
            public virtual void Copy(BGField field, int entityIndex, ScriptableObject asset, BGAssetsModelSO assetsModel)
                => FieldInfo.SetValue(asset, field.GetValue(entityIndex));

            //scriptableobject -> db
            public virtual void Copy(ScriptableObject asset, BGField field, int entityIndex) => field.SetValue(entityIndex, FieldInfo.GetValue(asset));
        }
    }
}