/*
<copyright file="BGCodeGeneratorSO.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGCodeGeneratorSO
    {
        public const string BaseClassName = "BGScriptableObjectA";
        public const string Id = "_id";

        public void Generate(BGDsSO dataSource)
        {
            var error = dataSource.Error;
            if (error != null) throw new Exception(error);
            var classes = new List<BGCodeGenClass>();

            //base class
            if (BGUtil.GetType(BaseClassName) == null)
            {
                var baseClass = new BGCodeGenClass(BaseClassName)
                {
                    Imports = new[] { "UnityEngine" },
                    Extends = "ScriptableObject",
                    IsPartial = true,
                    IsAbstract = true,
                };
                baseClass.Add(new BGCodeGenClass.Field
                {
                    Name = Id,
                    Type = "string",
                    IsPublic = true,
                });
                classes.Add(baseClass);
            }

            //repo
            var repoModel = new BGRepoModelSO(new BGLogger(), dataSource, null, null, false);
            repoModel.ForEachMeta(metaModel =>
            {
                var meta = metaModel.Meta;
                var clazz = new BGCodeGenClass(metaModel.ClassName)
                {
                    Extends = BaseClassName,
                    IsPartial = true,
                };
                if (!string.IsNullOrEmpty(dataSource.MenuItem))
                {
                    clazz.Add(new BGCodeGenClass.Attribute("UnityEngine.CreateAssetMenu")
                    {
                        Name2Value = new Dictionary<string, string>
                        {
                            { "fileName", BGCodeGeneratorA.AsString(meta.Name) },
                            { "menuName", BGCodeGeneratorA.AsString(dataSource.MenuItem + "/" + meta.Name) },
                        }
                    });
                }

                classes.Add(clazz);

                var metaSettings = dataSource.Settings.GetMetaSettings(metaModel.Meta.Id);
                metaModel.ForEachField(fieldModel =>
                {
                    var fieldGen = new BGCodeGenClass.Field
                    {
                        Name = fieldModel.Field.Name,
                        Type = fieldModel.GetFieldTypeName(),
                        IsPublic = true,
                    };

                    if (fieldModel.Field.Name == BGFieldEntityName.NameFieldName && fieldModel.Field is BGFieldEntityName) fieldGen.IsNew = true;

                    var fieldSettings = metaSettings?.GetFieldSettings(fieldModel.Field.Id);
                    if (fieldSettings != null && !string.IsNullOrWhiteSpace(fieldSettings.ExName))
                        fieldGen.Add(new BGCodeGenClass.Attribute("UnityEngine.Serialization.FormerlySerializedAs", "\"" + fieldSettings.ExName.Trim() + "\""));

                    clazz.Add(fieldGen);
                });
                BGReverseRelationsSO.GenerateReverseRelations(dataSource, clazz, meta);
            });

            //write
            var folder = dataSource.RealSourcesFolder;
            foreach (var clazz in classes)
            {
                var path = Path.Combine(folder, Path.ChangeExtension(clazz.ClassName, "cs"));
                File.WriteAllText(path, clazz.ToCSharpContent());
                AssetDatabase.ImportAsset(BGEditorUtility.GetRelativePath(path));
            }
        }


    }
}