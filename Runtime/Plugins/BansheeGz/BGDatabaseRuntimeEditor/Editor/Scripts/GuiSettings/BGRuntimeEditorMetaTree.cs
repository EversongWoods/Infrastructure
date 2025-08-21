/*
<copyright file="BGRuntimeEditorMetaTree.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGRuntimeEditorMetaTree : BGTreeViewMeta
    {
        private readonly BGRuntimeDatabaseEditor editor;
        private readonly BGRuntimeEditorTableSettings model;
        private readonly SerializedObject serializedObject;

        public BGRuntimeEditorMetaTree(BGRuntimeDatabaseEditor editor, SerializedObject serializedObject) : base(new TreeConfig {IncludeFields = true})
        {
            this.editor = editor;
            this.model = editor.GuiSettings;
            this.serializedObject = serializedObject;

            CustomHeader = () =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    //------------------- header
                    if (BGEditorUtility.Button("Expand All"))
                    {
                        foreach (var root in Roots) root.Collapsed = false;
                        GUIUtility.ExitGUI();
                    }

                    if (BGEditorUtility.Button("Collapse All"))
                    {
                        foreach (var root in Roots) root.Collapsed = true;
                        GUIUtility.ExitGUI();
                    }

                    GUILayout.FlexibleSpace();
                });
            };
        }

        protected override void ItemUi(BGMetaObject obj, GUIStyle guiStyle, bool isCurrent)
        {
            if (obj is BGMetaEntity)
            {
                //================================== meta
                var meta = (BGMetaEntity) obj;
                GUILayout.Label("Meta [" + meta.DisplayName + "] " + obj.Name, BGStyle.CellLB, GUILayout.ExpandWidth(true), GUILayout.Height(BGEditorUtility.MinRowHeight));

                var metaSettings = model.Get(meta.Id);
                //custom settings
                var state = metaSettings == null ? BGRuntimeEditorItemStateEnum.Enabled : metaSettings.State;
                var newState = (BGRuntimeEditorItemStateEnum) EditorGUILayout.EnumPopup(state, BGStyle.CellPopup, GUILayout.Width(200), GUILayout.Height(BGEditorUtility.MinRowHeight));
                if (state != newState)
                {
                    metaSettings = EnsureMetaSettings(metaSettings, meta.Id);
                    metaSettings.State = newState;
                    Save();
                }
            }
            else
            {
                //===================================  field
                var field = (BGField) obj;
                BGRuntimeEditorFieldSettings fieldSettings = null;
                var metaSettings = model.Get(field.MetaId);
                if (metaSettings != null) fieldSettings = metaSettings.Get(field.Id);
                GUILayout.Label("Field: [" + field.DisplayName + "] " + obj.Name, BGStyle.CellLB, GUILayout.ExpandWidth(true), GUILayout.Height(BGEditorUtility.MinRowHeight));

                var state = fieldSettings == null ? BGRuntimeEditorItemStateEnum.Enabled : fieldSettings.State;
                var newState = (BGRuntimeEditorItemStateEnum) EditorGUILayout.EnumPopup(state, BGStyle.CellPopup, GUILayout.Width(150), GUILayout.Height(BGEditorUtility.MinRowHeight));
                if (state != newState)
                {
                    if (fieldSettings == null)
                    {
                        metaSettings = EnsureMetaSettings(metaSettings, field.MetaId);
                        fieldSettings = metaSettings.Ensure(field.Id);
                    }

                    fieldSettings.State = newState;
                    Save();
                }
            }
        }

        private BGRuntimeEditorMetaSettings EnsureMetaSettings(BGRuntimeEditorMetaSettings metaSettings, BGId metaId)
        {
            return metaSettings ?? model.Ensure(metaId);
        }

        private void Save()
        {
            Undo.RecordObject(editor, "Changing config");
            var array = model.To();
            var encodedString = array == null ? null : Convert.ToBase64String(array);
            var property = serializedObject.FindProperty("guiSettingsArray");
            property.stringValue = encodedString;
            serializedObject.ApplyModifiedProperties();
            model.FireOnChange();
        }
    }
}