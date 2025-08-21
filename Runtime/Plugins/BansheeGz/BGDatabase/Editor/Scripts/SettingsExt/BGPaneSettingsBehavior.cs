/*
<copyright file="BGPaneSettingsBolt.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneSettingsBehavior : BGVerticalPane, BGSettingsViewI
    {
        public int Order => 10;

        public string Name => "CodeGen: Unity 6 Behavior";
        private readonly BGScrollView.DefaultScrollView scrollView;

        public BGPaneSettingsBehavior()
        {
            scrollView = new BGScrollView.DefaultScrollView(() =>
            {
                GUILayout.Space(8);
                var model = BGSettingsEditor.Model.CodeGenBehavior;
                BGPaneSettingsCodeGen.EditSettings(
                    "Unity Behavior",
                    model, () =>
                    {
                        BGPaneSettingsCodeGen.EditSourceFile(model.SourceFile, s => model.SourceFile = s);
                        BGSettingsEditor.TextField(new GUIContent("Base category", "Category for generated actions"), model.ActionsCategory, s => model.ActionsCategory = s);
                    },
                    () =>
                    {
                        if (string.Equals(model.GeneratorClass, BGSettingsEditorModel.DefaultBehaviorGenerator)) return;
                        model.GeneratorClass = BGSettingsEditorModel.DefaultBehaviorGenerator;
                        BGSettingsEditor.FireChange();
                    }, () =>
                    {
                        if(BGEditorUtility.Button(new GUIContent("Help", "Open help page in your browser"))) Application.OpenURL("https://www.Origine.com/BGDatabase/ThirdParty/Behavior");
                    });
            });

            Add(new DefaultView(() => scrollView.Gui()));
        }
    }
}