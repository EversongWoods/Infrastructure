/*
<copyright file="BGPaneDs.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGPaneDs : BGView
    {
        protected BGDataSourceModel model;
        private GUIStyle errorStyle;

        public void Init(BGDataSourceModel model)
        {
            this.model = model;
        }

        public class DSAttribute : BGAttribute
        {
            public Type DataSourceType;
        }
        
        protected static DefaultView GetJsonView(BGDataSource ds)
        {
            var json = "";
            var scrollView2 = new BGScrollView.DefaultScrollView(() =>
            {
                json = EditorGUILayout.TextArea(json, BGStyle.Editor_textArea, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            }, false, false);

            return new DefaultView(() =>
            {
                // BGEditorUtility.HelpBox("View data source configuration in JSON format. It also let you update parameters from JSON string", MessageType.Info);
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Parameters in JSON format (readonly). To update- press ->");
                    var pressed = BGEditorUtility.Button("Open update window", 142);
                    GUILayout.FlexibleSpace();
                    if (!pressed) return;
                    json = ds.ConfigToString();
                    BGPopup.Popup("Update datasource parameters", 600, 300, popup =>
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            BGEditorUtility.Label("Paste JSON formatted string and press ->");
                            var button = BGEditorUtility.Button("Update!", 80);
                            GUILayout.FlexibleSpace();
                            if (!button) return;
                            ds.ConfigFromString(json);
                            BGSettingsEditor.FireChange();
                            popup.Close();
                        });
                        scrollView2.Gui();
                    });
                });
                EditorGUILayout.TextArea(ds.ConfigToString(), BGStyle.Editor_textArea, GUILayout.ExpandWidth(true), GUILayout.Height(200));
            });
        }

    }
}