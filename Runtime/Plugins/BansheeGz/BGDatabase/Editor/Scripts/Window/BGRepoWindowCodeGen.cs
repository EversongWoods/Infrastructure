/*
<copyright file="BGRepoWindowCodeGen.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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

            var codeGenExt = IsGeneratingForCodeGenAddon;
            var codeGenMB = false;
            var codeGenMT = false;
            var codeGenBolt = false;
            var codeGenPlaymaker = false;
            var codeGenFlowCanvas = false;
            var codeGenBehavior = false;
            if (BGSettingsEditor.Ok && BGSettingsEditor.Model != null)
            {
                codeGenMB = IsGeneratingForMonoBehavior;
                codeGenMT = IsGeneratingForMT;
                codeGenBolt = IsGeneratingForBolt;
                codeGenPlaymaker = IsGeneratingForPlaymaker;
                codeGenFlowCanvas = IsGeneratingForFlowCanvas;
                codeGenBehavior = IsGeneratingForBehaviour;
            }

            if (!codeGenExt && !codeGenMB && !codeGenMT && !codeGenBolt && !codeGenPlaymaker && !codeGenFlowCanvas && !codeGenBehavior) return;

            var tooltipBuilder = new StringBuilder("Generate classes for");
            var count = 1;
            if (codeGenExt) Append(tooltipBuilder, "CodeGenAddon", ref count);
            if (codeGenMB) Append(tooltipBuilder, "MonoBehaviourExtensionClasses", ref count);
            if (codeGenMT) Append(tooltipBuilder, "MultiThreading", ref count);
            if (codeGenBolt) Append(tooltipBuilder, "VisualScripting (ex-Bolt)", ref count);
            if (codeGenPlaymaker) Append(tooltipBuilder, "Playmaker", ref count);
            if (codeGenFlowCanvas) Append(tooltipBuilder, "FlowCanvas", ref count);
            if (codeGenBehavior) Append(tooltipBuilder, "Behavior", ref count);

            if (!BGEditorUtility.Button(new GUIContent("CodeGen", tooltipBuilder.ToString()), 69)) return;

            BGEditorUtility.ExitIf(window.RepoChanged, "Please save database before generating classes");
            BGEditorUtility.ExitIf(window.SettingsChanged, "Please save settings before generating classes");


            BGCodeGeneratorI lastGenerator = null;
            BGEditorUtility.CatchException(() =>
            {
                CheckConflicts();
                var ctx = new BGCodeGeneratorIContext(new List<string>());
                if (codeGenExt) Generate(ref lastGenerator, BGRepo.I.Addons.Get<BGAddonCodeGen>().GeneratorClass, ctx);
                if (codeGenMB) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenMonoBehaviorClasses.GeneratorClass, ctx);
                if (codeGenMT) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenMT.GeneratorClass, ctx);
                if (codeGenBolt) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenBolt.GeneratorClass, ctx);
                if (codeGenPlaymaker) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenPlaymaker.GeneratorClass, ctx);
                if (codeGenFlowCanvas) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenFlowCanvas.GeneratorClass, ctx);
                if (codeGenBehavior) Generate(ref lastGenerator, BGSettingsEditor.Model.CodeGenBehavior.GeneratorClass, ctx);
                ctx.ReImport();

                BGEditorUtility.ExitOk("Generated ok!");
            }, null, e => lastGenerator == null ? e.Message : '[' + lastGenerator.Name + "] error: " + e.Message);
        }

        private static void Append(StringBuilder tooltipBuilder, string name, ref int count) => tooltipBuilder.Append(Environment.NewLine).Append(count++).Append(')').Append(name);

        private static void Generate(ref BGCodeGeneratorI lastGenerator, string generatorClass, BGCodeGeneratorIContext context)
        {
            lastGenerator = null;
            var codeGenerator = BGUtil.Create<BGCodeGeneratorI>(generatorClass, false);
            BGEditorUtility.ExitIf(codeGenerator == null, "Can not create code generator $: it should implement BGCodeGeneratorI interface", generatorClass);
            lastGenerator = codeGenerator;
            codeGenerator.Generate(context);
        }

        public static bool IsGeneratingForCodeGenAddon
        {
            get
            {
                var codeGenAddon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
                if (codeGenAddon == null) return false;
                return !string.IsNullOrEmpty(codeGenAddon.GeneratorClass) && !string.IsNullOrEmpty(codeGenAddon.SourceFile);
            }
        }

        public static bool IsGeneratingForMonoBehavior =>
            BGSettingsEditor.Model.CodeGenMonoBehaviorClasses != null
            && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenMonoBehaviorClasses.SourceFolder) &&
            !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenMonoBehaviorClasses.GeneratorClass);

        public static bool IsGeneratingForMT =>
            BGRepo.I.Addons.Has<BGAddonMT>() && BGSettingsEditor.Model.CodeGenMT != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenMT.SourceFile) &&
            !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenMT.GeneratorClass);

        public static bool IsGeneratingForBolt =>
            BGSettingsEditor.Model.CodeGenBolt != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenBolt.SourceFile) &&
            !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenBolt.GeneratorClass);

        public static bool IsGeneratingForPlaymaker =>
            BGSettingsEditor.Model.CodeGenPlaymaker != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenPlaymaker.SourceFile) &&
            !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenPlaymaker.GeneratorClass);

        public static bool IsGeneratingForFlowCanvas =>
            BGSettingsEditor.Model.CodeGenFlowCanvas != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenFlowCanvas.SourceFile) &&
            !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenFlowCanvas.GeneratorClass);

        public static bool IsGeneratingForBehaviour =>
            BGSettingsEditor.Model.CodeGenBehavior != null && !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenBehavior.SourceFile) &&
            !string.IsNullOrEmpty(BGSettingsEditor.Model.CodeGenBehavior.GeneratorClass);

        public static void CheckConflicts()
        {
            var namespaceAndClassPrefix2GeneratorName = new Dictionary<Tuple<string, string>, string>();
            if (IsGeneratingForCodeGenAddon)
            {
                var addon = BGRepo.I.Addons.Get<BGAddonCodeGen>();
                AddForCheck(namespaceAndClassPrefix2GeneratorName, addon.Package, addon.ClassesNamePrefix, "CodeGen addon");
            }

            if (IsGeneratingForMonoBehavior)
                AddForCheck(namespaceAndClassPrefix2GeneratorName,
                    BGSettingsEditor.Model.CodeGenMonoBehaviorClasses.Package, BGSettingsEditor.Model.CodeGenMonoBehaviorClasses.ClassesNamePrefix, "MonoBehaviour");

            if (IsGeneratingForMT)
                AddForCheck(namespaceAndClassPrefix2GeneratorName,
                    BGSettingsEditor.Model.CodeGenMT.Package, BGSettingsEditor.Model.CodeGenMT.ClassesNamePrefix, "Multithreading");

            if (IsGeneratingForBolt)
                AddForCheck(namespaceAndClassPrefix2GeneratorName,
                    BGSettingsEditor.Model.CodeGenBolt.Package, BGSettingsEditor.Model.CodeGenBolt.ClassesNamePrefix, "Unity Visual Scripting");

            if (IsGeneratingForPlaymaker)
                AddForCheck(namespaceAndClassPrefix2GeneratorName,
                    BGSettingsEditor.Model.CodeGenPlaymaker.Package, BGSettingsEditor.Model.CodeGenPlaymaker.ClassesNamePrefix, "Playmaker");

            if (IsGeneratingForFlowCanvas)
                AddForCheck(namespaceAndClassPrefix2GeneratorName,
                    BGSettingsEditor.Model.CodeGenFlowCanvas.Package, BGSettingsEditor.Model.CodeGenFlowCanvas.ClassesNamePrefix, "FlowCanvas");

            if (IsGeneratingForBehaviour)
                AddForCheck(namespaceAndClassPrefix2GeneratorName,
                    BGSettingsEditor.Model.CodeGenBehavior.Package, BGSettingsEditor.Model.CodeGenBehavior.ClassesNamePrefix, "Unity Behavior");
        }

        private static void AddForCheck(Dictionary<Tuple<string, string>, string> namespaceAndClassPrefix2GeneratorName, string package,
            string classesPrefix, string generatorName)
        {
            var tuple = new Tuple<string, string>(package ?? "", classesPrefix ?? "");
            
            if (namespaceAndClassPrefix2GeneratorName.ContainsKey(tuple))
                throw new Exception($"Both generators for [{BGUtil.Get(namespaceAndClassPrefix2GeneratorName, tuple)}] and  [{generatorName}] " +
                                    $"use the same namespace = [{tuple.Item1}] and the class name prefix = [{tuple.Item2}]. " +
                                    $"It will lead to compilation errors. Either change the class prefix (recommended) or the namespace for one of the generators.");

            namespaceAndClassPrefix2GeneratorName.Add(tuple, generatorName);
        }
    }
}