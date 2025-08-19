/*
<copyright file="BGMonoBehaviorClassesGenerator.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGMonoBehaviorClassesGenerator : BGCodeGeneratorWithSettingsA
    {
        //================================================================================================
        //                                              Fields
        //================================================================================================

        public override BGCodeGenModel Settings => BGSettingsEditor.Model.CodeGenMonoBehaviorClasses;

        public BGCodeGenMonoBehaviourModel MonoSettings => (BGCodeGenMonoBehaviourModel)Settings;
        public bool Readonly => MonoSettings.Readonly;

        public bool IsReadonly(BGField field) => Readonly || field.ReadonlyFinal;

        //================================================================================================
        //                                              Protected
        //================================================================================================

        public override string Name => "MonoBehaviour classes generator";

        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            BGEditorUtility.Throw(!Directory.Exists(MonoSettings.SourceFolder), "Folder for source files does not exist");
            BGEditorUtility.Throw(MonoSettings.UseAddonClasses && !BGRepo.I.Addons.Has<BGAddonCodeGen>(),
                "Use addon classes is turned on, however addon is disabled. Turn Use addon classes off or enable CodeGen addon and generate addon classes");
            if (MonoSettings.UseAddonClasses && !batch) CheckAddonClasses();
            base.CheckInputErrors(batch, checkCrossErrors);

            if (checkCrossErrors)
            {
                var addon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
                if (addon != null && !string.IsNullOrEmpty(addon.GeneratorClass))
                {
                    var ecGenerator = new BGExtensionClassesGenerator();
                    BGExtensionClassesGenerator.CheckPrefixesEqual(batch, ecGenerator, MonoSettings.ClassesNamePrefix, addon.ClassesNamePrefix);
                }
            }
        }

        private void CheckAddonClasses()
        {
            var codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            BGRepo.I.ForEachMeta(meta =>
            {
                meta.ForEachField(field =>
                {
                    switch (field)
                    {
                        case BGRelationI relation:
                        {
                            var metaType = codeGenAddon.GetMetaTypeWithPackage(relation.RelatedMeta.Name);
                            BGEditorUtility.Throw(BGUtil.GetType(metaType, true) == null, "You turned 'Use addon classes' parameter on, however generated addon class " + metaType +
                                                                                          " can not be found." +
                                                                                          "Please, turn off 'Use addon classes' parameter or generate addon classes first (Addons->CodeGen) ");
                            break;
                        }
                        case BGManyTablesRelationI manyTablesRelationI:
                            var metas = manyTablesRelationI.RelatedMetas;
                            foreach (var metaEntity in metas)
                            {
                                var metaType = codeGenAddon.GetMetaTypeWithPackage(metaEntity.Name);
                                BGEditorUtility.Throw(BGUtil.GetType(metaType, true) == null, "You turned 'Use addon classes' parameter on, however generated addon class " + metaType +
                                                                                              " can not be found." +
                                                                                              "Please, turn off 'Use addon classes' parameter or generate addon classes first (Addons->CodeGen) ");
                            }

                            break;
                    }
                }, field => field is BGAbstractRelationI);
            });
        }

        protected override void GenerateInternal(BGCodeGeneratorIContext context)
        {
            var isBatch = context.paths != null;
            var paths = isBatch ? context.paths : new List<string>();
            var onlyChanged = MonoSettings.OnlyChanged;
            BGRepo.I.ForEachMeta(meta =>
            {
                var builder = GetMetaBuilder(meta);
                if (MonoSettings.EnableOdin) builder.Extends = BGCodeGenMonoBehaviourModel.OdinClass;
                PostProcess(processor => processor.PostMonoClass(meta, builder));
                var path = Path.ChangeExtension(Path.Combine(MonoSettings.SourceFolder, builder.ClassName), ".cs");
                if (!onlyChanged || AssetDatabase.LoadAssetAtPath<TextAsset>(path) == null || !builder.UpToDate)
                {
                    File.WriteAllText(path, builder.ToCSharpContent());
                    paths.Add(path);
                }
            });
            if (!isBatch) BGCodeGeneratorIContext.ReImport(paths);
        }

        //================================================================================================
        //                                              Meta
        //================================================================================================
        protected BGCodeGenClass GetMetaBuilder(BGMetaEntity meta)
        {
            return new BGMonoBehaviorMeta(this, meta);
        }

        //================================================================================================
        //                                              Helper classes
        //================================================================================================

        public class FieldBuilderForExtensionAddon : Attribute
        {
            public Type[] FieldTypes;
        }

        public class FieldBuilder : Attribute
        {
            public Type[] FieldTypes;
        }
    }
}