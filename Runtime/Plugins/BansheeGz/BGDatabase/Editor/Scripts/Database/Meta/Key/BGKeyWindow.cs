/*
<copyright file="BGKeyWindow.cs" company="Origine">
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
    public class BGKeyWindow : EditorWindow
    {
        private const int Height = 300; 
        private BGMetaEntity meta;
        private BGKey key;
        private BGKeyFieldsTable table;
        private string keyName;
        private bool unique;

        public static void Open(BGMetaEntity meta, BGKey key)
        {
            var window = GetWindow<BGKeyWindow>(true, "Key", true);
            window.Init(meta, key);
            var screenPoint = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            window.ShowAsDropDown(new Rect(screenPoint.x, screenPoint.y, 2, 2), new Vector2(400, Height));

        }

        private void Init(BGMetaEntity meta, BGKey key)
        {
            titleContent = new GUIContent("BGKey");
            this.meta = meta;
            this.key = key;
            table = new BGKeyFieldsTable(meta, Height)
            {
                HeightProvider = () => (int)position.height
            };
            if (key != null)
            {
                keyName = key.Name;
                unique = key.IsUnique;
                table.Fields.AddRange(key.FindFields());
            }
            else
            {
                unique = false;
                keyName = "NewKey";
            }
        }

        private void OnGUI()
        {
            try
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    if (meta == null || meta.IsDeleted || (key?.IsDeleted == true))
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
            var error = GetError();
            BGEditorUtility.Horizontal(() =>
            {
                if (BGEditorUtility.Button("Revert", 100)) Close();
                BGEditorUtility.Label("Key name:", 70);
                keyName = EditorGUILayout.TextField(keyName, BGStyle.Editor_textField, GUILayout.ExpandWidth(true));
                using (BGUsingEditor.DisableGUI(error != null))
                {
                    if (BGEditorUtility.Button("Submit", 100))
                        if (Submit())
                            Close();
                }
            });
            unique = EditorGUILayout.Toggle("Is unique", unique, BGStyle.Editor_Toggle);
            if (error == null) BGEditorUtility.Label("Status: ok");
            else GUILayout.Label(error, BGStyle.Attention);
            table.Gui();
        }

        private string GetError()
        {
            string error = null;
            if (string.IsNullOrEmpty(keyName)) error = "Enter the name";
            else if (table.Fields.Count == 0) error = "Add at least one field";
            else
                try
                {
                    if (key == null)
                    {
                        meta.CheckFieldName(keyName);
                        BGUtil.CheckNameForNewMetaObjectWithException(keyName);
                    }
                }
                catch (Exception e)
                {
                    error = e.Message;
                }

            if (error == null)
            {
                error = BGMetaObject.CheckName(keyName);
                if (error == null)
                {
                    var existingKey = meta.GetKey(keyName, false);
                    if (existingKey != null && (key == null || !Equals(key, existingKey))) error = $"Key with name {keyName} already exists";
                    else if(meta.HasField(keyName)) error = $"Field with name {keyName} already exists";
                    else if(meta.HasIndex(keyName)) error = $"Index with name {keyName} already exists";
                }
            }

            return error;
        }

        private bool Submit()
        {
            var ok = true;
            BGEditorUtility.CatchException(() =>
            {
                if (key == null) new BGKey(keyName, table.Fields.ToArray()) { IsUnique = unique };
                else
                {
                    if (!string.Equals(keyName, key.Name)) key.Name = keyName;
                    if (unique != key.IsUnique) key.IsUnique = unique;
                    key.SetFields(table.Fields);
                }
            }, () => ok = false);
            return ok;
        }
    }
}