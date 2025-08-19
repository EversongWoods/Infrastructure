/*
<copyright file="BGPaneSettingsFlowCanvas.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneSettingsFlowCanvas : BGVerticalPane, BGSettingsViewI
    {
        private readonly BGScrollView.DefaultScrollView scrollView;

        public int Order => 14;

        public string Name => "Flow Canvas";

        public BGPaneSettingsFlowCanvas()
        {
            scrollView = new BGScrollView.DefaultScrollView(() =>
            {
                //================================================================================================
                //                                              Go classes
                //================================================================================================
                GUILayout.Space(8);
                var model = BGSettingsEditor.Model.CodeGenFlowCanvas;
                BGPaneSettingsCodeGen.EditSettings(
                    "Flow Canvas nodes",
                    model, () =>
                    {
                        BGPaneSettingsCodeGen.EditSourceFile(model.SourceFile, s => model.SourceFile = s);
                        BGSettingsEditor.TextField(new GUIContent("Nodes Category", "Nodes category for Flow Canvas nodes browser"), model.UnitCategory, s => model.UnitCategory = s);
                    },
                    () =>
                    {
                        if (string.Equals(model.GeneratorClass, BGSettingsEditorModel.DefaultFlowCanvasUnitsGenerator)) return;
                        model.GeneratorClass = BGSettingsEditorModel.DefaultFlowCanvasUnitsGenerator;
                        BGSettingsEditor.FireChange();
                    });
            });

            Add(new DefaultView(() => scrollView.Gui()));
        }
    }
}