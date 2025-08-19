/*
<copyright file="BGRepoWindowCodeGen.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public struct BGRepoWindowCodeGen
    {
        public BGRepoWindowCodeGen(BGRepoWindow window)
        {
            if (!BGRepo.Ok) return;

            var codeGenExt = false;
            var codeGenMB = false;
            var codeGenMT = false;
            var codeGenBolt = false;
            var codeGenPlaymaker = false;
            var codeGenFlowCanvas = false;

            var codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
            if (codeGenAddon != null && !string.IsNullOrEmpty(codeGenAddon.GeneratorClass) && !string.IsNullOrEmpty(codeGenAddon.SourceFile)) codeGenExt = true;

            if (BGSettingsEditor.Ok && BGSettingsEditor.Model != null)
            {
                codeGenMB = BGSettingsEditor.Model.CodeGenMonoBehaviorClasses != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenMonoBehaviorClasses.SourceFolder) &&
                            !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenMonoBehaviorClasses.GeneratorClass);
                codeGenMT = BGRepo.I.Addons.Has<BGAddonMT>() && BGSettingsEditor.Model.CodeGenMT != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenMT.SourceFile) &&
                            !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenMT.GeneratorClass);

                codeGenBolt = BGSettingsEditor.Model.CodeGenBolt != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenBolt.SourceFile) &&
                              !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenBolt.GeneratorClass);

                codeGenPlaymaker = BGSettingsEditor.Model.CodeGenPlaymaker != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenPlaymaker.SourceFile) &&
                                   !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenPlaymaker.GeneratorClass);

                codeGenFlowCanvas = BGSettingsEditor.Model.CodeGenFlowCanvas != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenFlowCanvas.SourceFile) &&
                                    !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenFlowCanvas.GeneratorClass);
            }

            if (!codeGenExt && !codeGenMB && !codeGenMT && !codeGenBolt && !codeGenPlaymaker && !codeGenFlowCanvas) return;

            var tooltipBuilder = new StringBuilder("Generate classes for");
            var count = 1;
            if (codeGenExt) Append(tooltipBuilder, "CodeGenAddon", ref count);
            if (codeGenMB) Append(tooltipBuilder, "MonoBehaviourExtensionClasses", ref count);
            if (codeGenMT) Append(tooltipBuilder, "MultiThreading", ref count);
            if (codeGenBolt) Append(tooltipBuilder, "VisualScripting (ex-Bolt)", ref count);
            if (codeGenPlaymaker) Append(tooltipBuilder, "Playmaker", ref count);
            if (codeGenFlowCanvas) Append(tooltipBuilder, "FlowCanvas", ref count);

            if (!BGEditorUtility.Button(new GUIContent("CodeGen", tooltipBuilder.ToString()), 67)) return;

            BGEditorUtility.ExitIf(window.RepoChanged, "Please, save database before generating classes");
            BGEditorUtility.ExitIf(window.SettingsChanged, "Please, save settings before generating classes");


            BGCodeGeneratorI lastGenerator = null;
            BGEditorUtility.CatchException(() =>
            {
                var ctx = new BGCodeGeneratorIContext(new List<string>());
                if (codeGenExt) Generate(ref lastGenerator, codeGenAddon.GeneratorClass, ctx);
                if (codeGenMB) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenMonoBehaviorClasses.GeneratorClass, ctx);
                if (codeGenMT) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenMT.GeneratorClass, ctx);
                if (codeGenBolt) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenBolt.GeneratorClass, ctx);
                if (codeGenPlaymaker) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenPlaymaker.GeneratorClass, ctx);
                if (codeGenFlowCanvas) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenFlowCanvas.GeneratorClass, ctx);
                ctx.ReImport();

                BGEditorUtility.ExitOk("Generated ok!");
            }, null, e => lastGenerator == null ? e.Message : '[' + lastGenerator.Name + "] error: " + e.Message);
        }

        private static void Append(StringBuilder tooltipBuilder, string name, ref int count)
        {
            tooltipBuilder.Append(Environment.NewLine).Append(count++).Append(')').Append(name);
        }

        private static void Generate(ref BGCodeGeneratorI lastGenerator, string generatorClass, BGCodeGeneratorIContext context)
        {
            lastGenerator = null;
            var codeGenerator = BGUtil.Create<BGCodeGeneratorI>(generatorClass, false);
            BGEditorUtility.ExitIf(codeGenerator == null, "Can not create code generator $: it should implement BGCodeGeneratorI interface", generatorClass);
            lastGenerator = codeGenerator;
            codeGenerator.Generate(context);
        }
    }
}