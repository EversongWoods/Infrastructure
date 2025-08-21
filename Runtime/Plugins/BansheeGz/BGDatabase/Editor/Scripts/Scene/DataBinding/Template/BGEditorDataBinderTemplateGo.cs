/*
<copyright file="BGEditorDataBinderTemplateGo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGDataBinderTemplateGo))]
    public class BGEditorDataBinderTemplateGo : BGEditorDataBinderSingleGoA<BGDBTemplate>
    {
        private BGDataBinderTemplateGo dataBinderTemplateGo;

        protected override Type TargetType => typeof(string);

        protected override void OnEnableInternal()
        {
            base.OnEnableInternal();
            dataBinderTemplateGo = (BGDataBinderTemplateGo)target;
        }

        protected override void InspectorResult()
        {
            using (BGUsingEditor.DisableGUI(true))
            {
                var val = (string)dataBinderTemplateGo.ValueToBind;
                if (dataBinderTemplateGo.Error == null) EditorGUILayout.TextArea(val, BGStyle.Editor_textArea);
                else BGEditorUtility.HelpBox(dataBinderTemplateGo.Error, MessageType.Error);
            }
        }

        protected override void InspectorSource()
        {
            //Live update
            BGEditorUtility.EditorToggle("Live Update", dataBinderTemplateGo.LiveUpdate, value =>
            {
                Undo.RecordObject(dataBinderTemplateGo, "liveUpdate change");
                dataBinderTemplateGo.LiveUpdate = value;
            });

            //------------------------- Template
            var newTemplate = EditorGUILayout.TextArea(dataBinderTemplateGo.Template, BGStyle.Editor_textArea, GUILayout.MinHeight(44));
            if (newTemplate != dataBinderTemplateGo.Template)
            {
                Undo.RecordObject(dataBinderTemplateGo, "template change");
                dataBinderTemplateGo.Template = newTemplate;
                if (dataBinderTemplateGo.LiveUpdate && EditorApplication.isPlaying) dataBinderTemplateGo.Bind();

                GUIUtility.ExitGUI();
            }
        }

        protected override void InspectorTarget()
        {
        }
    }
}