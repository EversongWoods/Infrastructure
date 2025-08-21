/*
<copyright file="BGBoltUnitsGenerator.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGBoltUnitsGenerator : BGCodeGeneratorWithSettingsA
    {
        public override string Name => "Visual Scripting  units generator";

        public override BGCodeGenModel Settings => BGSettingsEditor.Model.CodeGenBolt;

        public BGCodeGenBoltModel BoltSettings => (BGCodeGenBoltModel)Settings;

        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            BGEditorUtility.Throw(string.IsNullOrEmpty(BoltSettings.SourceFile), "Source File is not defined");
            BGEditorUtility.Throw(!Directory.Exists(Path.GetDirectoryName(BoltSettings.SourceFile)), "Folder for source file does not exist");

            var targetPlatform = BoltSettings.CalculatedTargetPlatform;
            BGEditorUtility.Throw(targetPlatform == BGCodeGenBoltModel.BoltCodeGenTarget.UnityVisualScripting && BGUtil.GetType("Unity.VisualScripting.Unit") == null,
                "You do not have 'Visual Scripting' package installed. Please install it using Unity's Package manager or change the target platform.");
            BGEditorUtility.Throw(targetPlatform == BGCodeGenBoltModel.BoltCodeGenTarget.Bolt && BGUtil.GetType("Bolt.Unit") == null && BGUtil.GetType("Ludiq.Bolt.Unit") == null,
                "You set target platform to Bolt, but you do not have Bolt installed. Please install Bolt first or change the target platform.");
            base.CheckInputErrors(batch, checkCrossErrors);
        }

        protected override void GenerateInternal(BGCodeGeneratorIContext ctx)
        {
            var targetPlatform = BoltSettings.CalculatedTargetPlatform;

            int version;
            switch (targetPlatform)
            {
                case BGCodeGenBoltModel.BoltCodeGenTarget.UnityVisualScripting:
                    version = 3;
                    break;
                case BGCodeGenBoltModel.BoltCodeGenTarget.Bolt:
                    version = BGUtil.GetType("Bolt.Unit") == null ? 2 : 1;
                    break;
                default:
                    //this should never happen!
                    throw new ArgumentOutOfRangeException("Unsupported target platform=" + (int)targetPlatform);
            }

            var classes = new BGCodeGenClasses(Settings.Package, new []{ "System", "System.Collections.Generic", "Origine.BGDatabase", "UnityEngine" });


            switch (version)
            {
                case 1:
                    classes.AddImport("Bolt");
                    classes.AddImport("Ludiq");
                    break;
                case 2:
                    classes.AddImport("Ludiq.Bolt");
                    classes.AddImport("Ludiq");
                    break;
                case 3:
                    classes.AddImport("Unity.VisualScripting");
                    break;
                default:
                    //this should never happen!
                    throw new ArgumentOutOfRangeException("Unsupported target platform version=" + version);
            }

            classes.AddPragmaWarning(0414);

            var addonCodeGen = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            BGRepo.I.ForEachMeta(meta =>
            {
                var context = new BGBoltMetaAV1.BuildContext(version, meta, GetFieldName, GetMetaClass, BoltSettings.UnitCategory, addonCodeGen);

                classes.AddClass(new BGBoltGetByIdV1(context));
                classes.AddClass(new BGBoltGetByIndexV1(context));
                classes.AddClass(new BGBoltGetByNameV1(context));
                classes.AddClass(new BGBoltCountV1(context));
                if (!meta.UserDefinedReadonly)
                {
                    classes.AddClass(new BGBoltSetByIdV1(context));
                    classes.AddClass(new BGBoltSetByIndexV1(context));
                    classes.AddClass(new BGBoltSetByNameV1(context));
                    if (BGPlaymakerActionsGenerator.IsMetaCreateDeleteSupported(meta))
                    {
                        classes.AddClass(new BGBoltCreateV1(context));
                        classes.AddClass(new BGBoltDeleteV1(context));
                    }
                }
                meta.ForEachKey(key => classes.AddClass(new BGBoltGetByKeyV1(context, key)));
                meta.ForEachIndex(index => classes.AddClass(new BGBoltFindByIndexV1(context, index)));
            });
            BGRepo.I.ForEachView(view =>
            {
                var context = new BGBoltViewAV1.BuildContext(1, view, GetFieldName, GetMetaClass, BoltSettings.UnitCategory);
                classes.AddClass(new BGBoltViewSetV1(context));
                classes.AddClass(new BGBoltViewGetV1(context));
            });

            File.WriteAllText(BoltSettings.SourceFile, classes.ToCSharpContent());
            if (ctx.paths == null) AssetDatabase.ImportAsset(BoltSettings.SourceFile);
            else ctx.paths.Add(BoltSettings.SourceFile);
        }
    }
}