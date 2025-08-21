/*
<copyright file="BGUnityObjectListWindow.cs" company="Origine">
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
    public class BGUnityObjectListWindow : EditorWindow
    {
        private BGFieldUnityObjectList field;
        private BGEntity entity;
        private BGUnityObjectListTable table;
        private BGAssetLoaderA loader;

        public static void Open(BGFieldUnityObjectList field, BGEntity entity)
        {
            var window = GetWindow<BGUnityObjectListWindow>();
            window.table?.Dispose();
            window.titleContent = new GUIContent("BG:Assets list");
            window.field = field;
            window.entity = entity;
            window.loader = field.AssetLoader;
            window.table = new BGUnityObjectListTable(field, entity) { HeightProvider = () => (int)window.position.height };
            window.Show();
        }

        private void OnGUI()
        {
            try
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    if (field == null || field.IsDeleted || entity == null || entity.IsDeleted || loader != field.AssetLoader)
                        BGEditorUtility.HelpBox("Please reopen this window, because the context was lost", MessageType.Info);
                    else Gui();
                });
            }
            catch (ExitGUIException)
            {
                Repaint();
                throw;
            }
        }

        private void OnDestroy() => table?.Dispose();


        private void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Field: " + field.FullName + ", Row #" + entity.Index + " " + BGEditorUtility.GetEntityName(entity));
                GUILayout.FlexibleSpace();
                if (BGEditorUtility.Button("Close", 60)) Close();
            });
            table.Gui();
        }
    }
}