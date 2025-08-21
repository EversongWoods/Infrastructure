/*
<copyright file="BGEntityTool.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGEntityTool
    {
        public abstract string Title { get; }
        public abstract string Description { get; }
        protected abstract Vector2 Size { get; }

        protected BGMetaEntity Meta { get; private set; }
        protected BGEntity Owner { get; private set; }
        protected BGEntitySelection Selection { get; private set; }

        private EditorWindow window;

        protected virtual bool RequireWindow => false;

        public abstract void Ui();
        public abstract void DoIt();

        public virtual bool IsEnabled(BGMetaEntity meta) => true;
        public void Open(BGEntitySelection selection, BGMetaEntity meta, BGEntity owner, Vector2 mousePos)
        {
            var tool = (BGEntityTool)Activator.CreateInstance(GetType());
            tool.Selection = selection;
            tool.Meta = meta;
            tool.Owner = owner;
            if (tool.RequireWindow)
            {
                var instance = ScriptableObject.CreateInstance<ToolsWindow>();
                tool.window = instance;
                instance.Tool = tool;
                instance.Show();
            }
            else
                BGPopup.Popup(tool.Title, tool.Size.x, tool.Size.y, popup =>
                {
                    tool.window = popup;
                    Body(tool, popup.Close);
                }, null, () => mousePos);
        }

        protected void Repaint()
        {
            if (window != null) window.Repaint();
        }

        protected void ShowError(string message) => BGEditorUtility.HelpBox(message, MessageType.Error);

        protected static void ShowField(BGMetaEntity meta, BGField field, Action<BGField> onFieldSelect, Predicate<BGField> filter, string fieldName = "Field", int labelWidth=120)
        {
            BGEditorUtility.Horizontal(() =>
            {
                if (!string.IsNullOrEmpty(fieldName)) BGEditorUtility.Label(fieldName, GUILayout.Width(120));
                if (GUILayout.Button(field == null ? "None" : field.Name, field == null ? BGStyle.ButtonError : BGStyle.Button))
                {
                    var listView = new BGFBFieldsList(meta, field == null ? null : new BGDBField.FieldPath(field, null), filter);
                    listView.OnSelect = f =>
                    {
                        onFieldSelect(f == null ? null : f.TargetField);
                        listView.Close();
                    };
                    BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                }
            });
        }

        private static void Body(BGEntityTool tool, Action afterProcess)
        {
            if (tool?.Meta == null || tool.Meta.IsDeleted)
            {
                BGEditorUtility.HelpBox("Please reopen this window because the context was lost", MessageType.Error);
                return;
            }

            BGEditorUtility.HelpBox(tool.Description, MessageType.Info);
            tool.Ui();
            GUILayout.Space(8);
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.FlexibleSpace();
                if (BGEditorUtility.Button("Run", 120))
                {
                    BGEditorUtility.CatchException(tool.DoIt);
                    afterProcess?.Invoke();
                }
            });
            GUILayout.FlexibleSpace();
        }

        [Obfuscation(Exclude = true, ApplyToMembers = true)]
        public class ToolsWindow : EditorWindow
        {
            private BGEntityTool tool;

            internal BGEntityTool Tool
            {
                get => tool;
                set
                {
                    tool = value;
                    if (tool != null) titleContent = new GUIContent(tool.Title);
                }
            }

            private void OnGUI()
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    Body(tool, null);
                });
            }
        }
    }
}