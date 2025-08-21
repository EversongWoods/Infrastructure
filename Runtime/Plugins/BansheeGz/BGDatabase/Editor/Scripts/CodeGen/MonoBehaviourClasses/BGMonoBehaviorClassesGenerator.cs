/*
<copyright file="BGMonoBehaviorClassesGenerator.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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
        private BGAddonCodeGen codeGenAddon;

        public BGAddonCodeGen CodeGenAddon
        {
            get
            {
                if (codeGenAddon != null) return codeGenAddon;
                codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
                return codeGenAddon;
            }
        }

        public override BGCodeGenModel Settings => BGSettingsEditor.Model.CodeGenMonoBehaviorClasses;

        public BGCodeGenMonoBehaviourModel MonoSettings => (BGCodeGenMonoBehaviourModel)Settings;
        public bool Readonly => MonoSettings.Readonly;

        public bool IsReadonly(BGField field) => Readonly || field.ReadonlyFinal;

        public override string Name => "MonoBehaviour classes generator";

        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            BGEditorUtility.Throw(!Directory.Exists(MonoSettings.SourceFolder), "Folder for source files does not exist");
            BGEditorUtility.Throw(MonoSettings.UseAddonClasses && CodeGenAddon == null,
                "Use addon classes is turned on, however addon is disabled. Turn 'Use addon classes' parameter off or enable CodeGen addon and generate addon's classes");
            if (MonoSettings.UseAddonClasses && !batch) CheckAddonClasses();
            base.CheckInputErrors(batch, checkCrossErrors);

            if (checkCrossErrors)
            {
                if (CodeGenAddon != null && !string.IsNullOrEmpty(CodeGenAddon.GeneratorClass))
                {
                    var ecGenerator = new BGExtensionClassesGenerator();
                    BGExtensionClassesGenerator.CheckPrefixesEqual(batch, ecGenerator, MonoSettings.ClassesNamePrefix, CodeGenAddon.ClassesNamePrefix);
                }
            }
        }
        //================================================================================================
        //                                              Methods
        //================================================================================================
        private void CheckAddonClasses()
        {
            BGRepo.I.ForEachMeta(meta =>
            {
                meta.ForEachField(field =>
                {
                    switch (field)
                    {
                        case BGRelationI relation:
                        {
                            var metaType = CodeGenAddon.GetMetaTypeWithPackage(relation.RelatedMeta.Name);
                            BGEditorUtility.Throw(BGUtil.GetType(metaType, true) == null, "You turned 'Use addon classes' parameter on, however generated addon class " + metaType +
                                                                                          " can not be found." +
                                                                                          "Please turn off 'Use addon classes' parameter or generate addon classes first (Addons->CodeGen) ");
                            break;
                        }
                        case BGManyTablesRelationI manyTablesRelationI:
                            var metas = manyTablesRelationI.RelatedMetas;
                            foreach (var metaEntity in metas)
                            {
                                var metaType = CodeGenAddon.GetMetaTypeWithPackage(metaEntity.Name);
                                BGEditorUtility.Throw(BGUtil.GetType(metaType, true) == null, "You turned 'Use addon classes' parameter on, however generated addon class " + metaType +
                                                                                              " can not be found." +
                                                                                              "Please turn off 'Use addon classes' parameter or generate addon classes first (Addons->CodeGen) ");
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
                var builder = GetMetaBuilder(meta, CodeGenAddon);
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

        public bool TryGetCodeGenOptimization(BGField field, out BGExtensionClassesOptimizationFactory.FieldOptimization result)
        {
            result = null;
            if (!MonoSettings.UseAddonClasses) return false;
            result = BGExtensionClassesOptimizationFactory.GetFieldOptimization(CodeGenAddon, field);
            return result!=null;
        }
        //================================================================================================
        //                                              Meta
        //================================================================================================
        protected BGCodeGenClass GetMetaBuilder(BGMetaEntity meta, BGAddonCodeGen addon) => new BGMonoBehaviorMeta(this, meta, addon);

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