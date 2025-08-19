/*
<copyright file="BGEntityTool.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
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

        private static void Body(BGEntityTool tool, Action afterProcess)
        {
            if (tool?.Meta == null || tool.Meta.IsDeleted)
            {
                BGEditorUtility.HelpBox("Please reopen this window, cause the context was lost", MessageType.Error);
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