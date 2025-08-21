/*
<copyright file="BGBehaviorActionsGenerator.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorActionsGenerator : BGCodeGeneratorWithSettingsA
    {
        public override string Name => "Unity Behavior actions generator";
        public override BGCodeGenModel Settings => BGSettingsEditor.Model.CodeGenBehavior;
        public BGCodeGenBehaviorModel BehaviorSettings => (BGCodeGenBehaviorModel)Settings;
        
        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            BGEditorUtility.Throw(string.IsNullOrEmpty(BehaviorSettings.SourceFile), "Source File is not defined");
            BGEditorUtility.Throw(!Directory.Exists(Path.GetDirectoryName(BehaviorSettings.SourceFile)), "Folder for source file does not exist");
            base.CheckInputErrors(batch, checkCrossErrors);
            BGEditorUtility.Throw(BGUtil.GetType("Unity.Behavior.Action") == null,
                "Unity Behavior package is not installed. Please install Behavior package using Package Manager before generating actions.");

        }
        
        protected override void GenerateInternal(BGCodeGeneratorIContext ctx)
        {
            var classes = new BGCodeGenClasses(Settings.Package, 
                new []{ "System", "System.Collections.Generic", "Origine.BGDatabase", 
                    "UnityEngine", "Unity.Behavior", "Unity.Properties", "System.Linq" });

            classes.AddPragmaWarning(0414);

            var addonCodeGen = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            BGRepo.I.ForEachMeta(meta =>
            {
                classes.AddClass(new BGBehaviorGetByIndexV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "GetByIndex", Settings.Package, addonCodeGen)));
                classes.AddClass(new BGBehaviorGetByIdV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "GetById", Settings.Package, addonCodeGen)));
                classes.AddClass(new BGBehaviorGetByNameV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "GetByName", Settings.Package, addonCodeGen)));
                
                classes.AddClass(new BGBehaviorCountV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "Count", Settings.Package, addonCodeGen)));
                
                if (!meta.UserDefinedReadonly)
                {
                    classes.AddClass(new BGBehaviorSetByIndexV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "SetByIndex", Settings.Package, addonCodeGen)));
                    classes.AddClass(new BGBehaviorSetByIdV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "SetById", Settings.Package, addonCodeGen)));
                    classes.AddClass(new BGBehaviorSetByNameV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "SetByName", Settings.Package, addonCodeGen)));
                    if (BGPlaymakerActionsGenerator.IsMetaCreateDeleteSupported(meta))
                    {
                        classes.AddClass(new BGBehaviorCreateV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "Create", Settings.Package, addonCodeGen)));
                        classes.AddClass(new BGBehaviorDeleteV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "Delete", Settings.Package, addonCodeGen)));
                    }
                }
                meta.ForEachKey(key => classes.AddClass(new BGBehaviorGetByKeyV1(new BGBehaviorMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, BehaviorSettings.ActionsCategory + "/" + meta.Name, "GetByKey" + key.Name, Settings.Package, addonCodeGen), key)));
                //what about indexes?????
            });


            File.WriteAllText(BehaviorSettings.SourceFile, classes.ToCSharpContent());
            if (ctx.paths == null) AssetDatabase.ImportAsset(BehaviorSettings.SourceFile);
            else ctx.paths.Add(BehaviorSettings.SourceFile);
        }
    }
}