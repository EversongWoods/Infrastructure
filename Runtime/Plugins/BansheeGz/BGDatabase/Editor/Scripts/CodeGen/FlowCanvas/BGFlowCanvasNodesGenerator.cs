/*
<copyright file="BGFlowCanvasNodesGenerator.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFlowCanvasNodesGenerator : BGCodeGeneratorWithSettingsA
    {
        public override string Name => "Flow Canvas nodes generator";

        public override BGCodeGenModel Settings => BGSettingsEditor.Model.CodeGenFlowCanvas;

        public BGCodeGenFlowCanvasModel FlowCanvasSettings => (BGCodeGenFlowCanvasModel)Settings;

        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            BGEditorUtility.Throw(string.IsNullOrEmpty(FlowCanvasSettings.SourceFile), "Source File is not defined");
            BGEditorUtility.Throw(!Directory.Exists(Path.GetDirectoryName(FlowCanvasSettings.SourceFile)), "Folder for source file does not exist");
            BGEditorUtility.Throw(BGUtil.GetType("FlowCanvas.Nodes.SimplexNode") == null,
                "FlowCanvas asset is not installed. Please install FlowCanvas asset before generating nodes.");

            base.CheckInputErrors(batch, checkCrossErrors);
        }

        protected override void GenerateInternal(BGCodeGeneratorIContext ctx)
        {
            var classes = new BGCodeGenClasses(Settings.Package, new []{"System", "System.Collections.Generic", "Origine.BGDatabase", "UnityEngine",
                /*"NodeCanvas.Framework",*/ "FlowCanvas", /*"FlowCanvas.Nodes", */ /*"ParadoxNotion", */"ParadoxNotion.Design"});
            classes.AddPragmaWarning(0414);

            var addonCodeGen = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            BGRepo.I.ForEachMeta(meta =>
            {
                var context = new BGFlowCanvasMetaAV1.BuildContext(1, meta, GetFieldName, GetMetaClass, FlowCanvasSettings.UnitCategory, addonCodeGen);

                classes.AddClass(new BGFlowCanvasGetByIdV1(context));
                classes.AddClass(new BGFlowCanvasGetByIndexV1(context));
                classes.AddClass(new BGFlowCanvasGetByNameV1(context));
                classes.AddClass(new BGFlowCanvasCountV1(context));
                if (!meta.UserDefinedReadonly)
                {
                    classes.AddClass(new BGFlowCanvasSetByIdV1(context));
                    classes.AddClass(new BGFlowCanvasSetByIndexV1(context));
                    classes.AddClass(new BGFlowCanvasSetByNameV1(context));
                    if (BGPlaymakerActionsGenerator.IsMetaCreateDeleteSupported(meta))
                    {
                        classes.AddClass(new BGFlowCanvasCreateV1(context));
                        classes.AddClass(new BGFlowCanvasDeleteV1(context));
                    }
                }
                meta.ForEachKey(key => classes.AddClass(new BGFlowCanvasGetByKeyV1(context, key)));
                meta.ForEachIndex(index => classes.AddClass(new BGFlowCanvasFindByIndexV1(context, index)));
            });
            BGRepo.I.ForEachView(view =>
            {
                var context = new BGFlowCanvasViewAV1.BuildContext(1, view, GetFieldName, GetMetaClass, FlowCanvasSettings.UnitCategory);
                classes.AddClass(new BGFlowCanvasViewSetV1(context));
                classes.AddClass(new BGFlowCanvasViewGetV1(context));
            });

            File.WriteAllText(FlowCanvasSettings.SourceFile, classes.ToCSharpContent());
            if (ctx.paths == null) AssetDatabase.ImportAsset(FlowCanvasSettings.SourceFile);
            else ctx.paths.Add(FlowCanvasSettings.SourceFile);
        }
    }
}