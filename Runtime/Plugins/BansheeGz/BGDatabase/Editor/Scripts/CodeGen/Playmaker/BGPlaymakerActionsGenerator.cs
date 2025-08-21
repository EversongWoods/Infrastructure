/*
<copyright file="BGPlaymakerActionsGenerator.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    
    public class BGPlaymakerActionsGenerator : BGCodeGeneratorWithSettingsA
    {
        public static bool IsMetaCreateDeleteSupported(BGMetaEntity meta) => BGLocalizationEditorUglyHacks.PlaymakerIsSupported(meta);

        //================================================================================================
        //                                              Fields
        //================================================================================================

        public override string Name => "Playmaker actions generator";

        public override BGCodeGenModel Settings => BGSettingsEditor.Model.CodeGenPlaymaker;

        public BGCodeGenPlaymakerModel RepoSettings => (BGCodeGenPlaymakerModel)Settings;

        public string SourceFile => BGEditorUtility.GetAbsolutePath(RepoSettings.SourceFile);
        public bool UseCodeGenAddon => addonCodeGen?.IsUsingCustomStorage == true && RepoSettings.UseAddonClasses;
        public bool UseCodeGenAddonOptimization(BGField field) => UseCodeGenAddon && BGExtensionClassesOptimizationFactory.SupportsCustomField(field);
        public bool UseCodeGenAddonOptimizationForSetter(BGField field) => UseCodeGenAddon && BGExtensionClassesOptimizationFactory.SupportsCustomField(field) && !addonCodeGen.ReadOnly;
        //================================================================================================
        //                                              Protected
        //================================================================================================

        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            BGEditorUtility.Throw(string.IsNullOrEmpty(RepoSettings.SourceFile), "Source File is not defined");
            BGEditorUtility.Throw(!Directory.Exists(Path.GetDirectoryName(SourceFile)), "Folder for source file does not exist");
            BGEditorUtility.Throw(
                !RepoSettings.GenerateCount &&
                !RepoSettings.GenerateGetById &&
                !RepoSettings.GenerateGetByIndex &&
                !RepoSettings.GenerateGetByName &&
                !RepoSettings.GenerateSetById &&
                !RepoSettings.GenerateSetByIndex &&
                !RepoSettings.GenerateSetByName &&
                !RepoSettings.GenerateCreate &&
                !RepoSettings.GenerateDelete,
                "You did not choose any actions to generate");
            base.CheckInputErrors(batch, checkCrossErrors);
        }

        internal BGAddonCodeGen addonCodeGen;

        protected override void GenerateInternal(BGCodeGeneratorIContext context)
        {
            var classes = new BGCodeGenClasses(Settings.Package,
                new[]
                {
                    "System", "System.Collections.Generic", "Origine.BGDatabase", "HutongGames.PlayMaker.Actions", "HutongGames.PlayMaker", "UnityEngine"
                })
            {
                IfDirective = "PLAYMAKER"
            };
            classes.AddPragmaWarning(0414);

            addonCodeGen = BGRepo.I.Addons.Get<BGAddonCodeGen>(); 
            BGRepo.I.ForEachMeta(meta =>
            {
                if (RepoSettings.GenerateGetById) classes.AddClass(new BGPlaymakerActionGetById(meta,this));
                if (RepoSettings.GenerateSetById && !meta.UserDefinedReadonly) classes.AddClass(new BGPlaymakerActionSetById(meta,this));

                if (RepoSettings.GenerateGetByIndex) classes.AddClass(new BGPlaymakerActionGetByIndex(meta,this));
                if (RepoSettings.GenerateSetByIndex && !meta.UserDefinedReadonly) classes.AddClass(new BGPlaymakerActionSetByIndex(meta,this));

                if (RepoSettings.GenerateGetByName) classes.AddClass(new BGPlaymakerActionGetByName(meta,this));
                if (RepoSettings.GenerateSetByName && !meta.UserDefinedReadonly) classes.AddClass(new BGPlaymakerActionSetByName(meta,this));

                if (RepoSettings.GenerateCount) classes.AddClass(new BGPlaymakerActionCount(meta,this));
                if (RepoSettings.GenerateCreate && !meta.UserDefinedReadonly && IsMetaCreateDeleteSupported(meta)) classes.AddClass(new BGPlaymakerActionCreate(meta,this));

                if (RepoSettings.GenerateDelete && !meta.UserDefinedReadonly && IsMetaCreateDeleteSupported(meta)) classes.AddClass(new BGPlaymakerActionDelete(meta,this));

                meta.ForEachKey(key => classes.AddClass(new BGPlaymakerGetByKey(this, key)), BGPlaymakerGetByKey.IsSupported);
                meta.ForEachIndex(index => classes.AddClass(new BGPlaymakerFindByIndex(this, index)), BGPlaymakerFindByIndex.IsSupported);
            });

            File.WriteAllText(SourceFile, classes.ToCSharpContent());

            if (context.paths == null) AssetDatabase.ImportAsset(RepoSettings.SourceFile);
            else context.paths.Add(RepoSettings.SourceFile);
        }
    }
}