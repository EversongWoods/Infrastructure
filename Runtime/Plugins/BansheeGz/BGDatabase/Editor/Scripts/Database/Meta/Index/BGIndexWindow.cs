/*
<copyright file="BGIndexWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGIndexWindow : EditorWindow
    {
        private BGMetaEntity meta;
        private BGIndex index;
        private string indexName;
        private BGField field;
        private readonly BGTableFocusController.TransferFocus transferFocus = new BGTableFocusController.TransferFocus();

        public static void Open(BGMetaEntity meta, BGIndex index)
        {
            var window = GetWindow<BGIndexWindow>(true, "BGIndex", true);
            window.Init(meta, index);
            var screenPoint = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            window.ShowAsDropDown(new Rect(screenPoint.x, screenPoint.y, 2, 2), new Vector2(360, 140));
        }

        private void Init(BGMetaEntity meta, BGIndex index)
        {
            titleContent = new GUIContent("BGIndex");
            this.meta = meta;
            this.index = index;
            if (index != null)
            {
                indexName = index.Name;
                field = index.Field;
            }
            else indexName = "NewIndex";
        }

        private void OnGUI()
        {
            try
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    if (meta == null || meta.IsDeleted || (index?.IsDeleted == true))
                        BGEditorUtility.HelpBox("Please reopen this window because the context was lost", MessageType.Info);
                    else ShowGui();
                });
            }
            catch (ExitGUIException)
            {
                Repaint();
                throw;
            }
        }

        private void ShowGui()
        {
            transferFocus.Start();
            indexName = EditorGUILayout.TextField("Index name", indexName, BGStyle.Editor_textField, GUILayout.ExpandWidth(true));
            transferFocus.End();
            BGObjectWithNameList<BGField>.ShowSelectButton("Field", "Fields",
                () => meta.FindFields(null, BGIndex.IsFieldSupportedAsIndex), field, m => field = m);

            var error = GetError();
            if (!string.IsNullOrEmpty(error)) GUILayout.Label(error, BGStyle.Attention);
            else
            {
                if (!BGEditorUtility.Button(index == null ? "Create" : "Update")) return;

                BGEditorUtility.CatchException(() =>
                {
                    if (index == null)
                    {
                        new BGIndex(indexName, field);
                    }
                    else
                    {
                        if (!string.Equals(indexName, index.Name)) index.Name = indexName;
                        index.Field = field;
                    }

                    Close();
                });
            }
        }

        private string GetError()
        {
            string error = null;
            if (string.IsNullOrEmpty(indexName)) error = "Enter the name";
            else if (field == null) error = "Select the field";
            else
                try
                {
                    if (index == null)
                    {
                        meta.CheckFieldName(indexName);
                        BGUtil.CheckNameForNewMetaObjectWithException(indexName);
                    }
                }
                catch (Exception e)
                {
                    error = e.Message;
                }

            if (error == null)
            {
                error = BGMetaObject.CheckName(indexName);
                if (error == null)
                {
                    var existingKey = meta.GetIndex(indexName, false);
                    if (existingKey != null && (index == null || !Equals(index, existingKey))) error = $"Index with name {indexName} already exists";
                    else if (meta.HasField(indexName)) error = $"Field with name {indexName} already exists";
                    else if (meta.HasKey(indexName)) error = $"Key with name {indexName} already exists";
                }
            }

            return error;
        }
    }
}