/*
<copyright file="BGPaneSettingsBolt.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneSettingsBolt : BGVerticalPane, BGSettingsViewI
    {
        public int Order => 10;

        public string Name => "Visual Scripting (ex-Bolt)";


        private readonly BGScrollView.DefaultScrollView scrollView;
        private readonly BGButtonGroup target;

        public BGPaneSettingsBolt()
        {
            target = new BGButtonGroup(
                new GUIContent[]
                {
                    new GUIContent("Infer platform", "Infer platform means Bolt for Unity 2018-2020 and VisualScripting for Unity >= 2021 "),
                    new GUIContent("Unity Visual Scripting", "New Unity scripting package for Unity 2021"), new GUIContent("Bolt (legacy)", "Bolt for Unity 2018-2020")
                },
                new[] { 100, 150, 90 },
                () =>
                {
                    var model = BGSettingsEditor.Model.CodeGenBolt;
                    model.TargetPlatform = (BGCodeGenBoltModel.BoltCodeGenTarget)target.Current;
                    BGSettingsEditor.FireChange();
                }
            );

            scrollView = new BGScrollView.DefaultScrollView(() =>
            {
                //================================================================================================
                //                                              Go classes
                //================================================================================================
                GUILayout.Space(8);
                var model = BGSettingsEditor.Model.CodeGenBolt;
                BGPaneSettingsCodeGen.EditSettings(
                    "Visual Scripting units",
                    model, () =>
                    {
                        BGPaneSettingsCodeGen.EditSourceFile(model.SourceFile, s => model.SourceFile = s);
                        BGSettingsEditor.TextField(new GUIContent("Unit Category", "Unit category for Visual Scripting Units Browser"), model.UnitCategory, s => model.UnitCategory = s);
                        BGEditorUtility.Horizontal(() =>
                        {
                            BGEditorUtility.Label(new GUIContent("Target platform", "'Infer platform' means Bolt for Unity 2018-2020 and VisualScripting for Unity >= 2021"),
                                (int)EditorGUIUtility.labelWidth);
                            BGEditorUtility.Label("" + model.CalculatedTargetPlatform, 120);
                            GUILayout.Space(12);
                            target.Gui();
                            GUILayout.FlexibleSpace();
                        });
                    },
                    () =>
                    {
                        if (string.Equals(model.GeneratorClass, BGSettingsEditorModel.DefaultBoltUnitsGenerator)) return;
                        model.GeneratorClass = BGSettingsEditorModel.DefaultBoltUnitsGenerator;
                        BGSettingsEditor.FireChange();
                    });
            });

            Add(new DefaultView(() => scrollView.Gui()));
        }
    }
}