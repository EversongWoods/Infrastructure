/*
<copyright file="BGSortRowsWindow.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// Sort table rows
    /// </summary>
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGSortRowsWindow : EditorWindow
    {
        private readonly List<BGField> sortFields = new List<BGField>();

        public static void OpenSortRowsWindow()
        {
            var instance = CreateInstance<BGSortRowsWindow>();
            instance.titleContent = new GUIContent("Sort rows");
            instance.Show();
        }

        private void OnGUI() => BGEditorUtility.WindowLayout("Sort rows", Gui);

        private void OnDestroy()
        {
        }

        private void SelectionChanged() => Repaint();

        private void Gui()
        {
            BGEditorUtility.HelpBox("This utility sorts database rows by their field(s) values", MessageType.Info);
            string error = null;
            var table = BGEntitySelection.RetrieveFromActiveTable(ref error, SelectionChanged);
            if (error == null) Gui(table);
            else ShowError(error);
        }

        private void Gui(BGTableEntities table)
        {
            BGMetaEntity meta;
            if (table.Meta == null || table.Meta.IsDeleted) meta = null;
            else meta = table.Meta;
            if (meta == null)
            {
                sortFields.Clear();
                ShowError("Meta is not selected in BGDatabase window");
            }
            else
            {
                if (sortFields.Count > 0 && (sortFields[0].Meta.IsDeleted || !sortFields[0].Meta.Equals(meta))) sortFields.Clear();
                for (var i = sortFields.Count - 1; i >= 0; i--)
                    if(sortFields[i].IsDeleted) sortFields.RemoveAt(i);

                BGEditorUtility.Label($"Meta: {meta.Name}");
                BGEditorUtility.Horizontal(() =>
                {
                    if (GUILayout.Button("Add field", BGStyle.Button))
                    {
                        var listView = new BGFBFieldsList(
                            meta,
                            null,
                            f => typeof(IComparable).IsAssignableFrom(f.ValueType) && !sortFields.Contains(f));
                        listView.OnSelect = t =>
                        {
                            if (t != null) sortFields.Add(t.TargetField);
                            listView.Close();
                        };
                        BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                    }

                    using (BGUsingEditor.DisableGUI(sortFields.Count == 0))
                    {
                        if (GUILayout.Button("Sort!", BGStyle.Button, GUILayout.Width(70)))
                        {
                            meta.SortEntities((e1, e2) =>
                            {
                                foreach (var sortField in sortFields)
                                {
                                    var v1 = (IComparable)sortField.GetValue(e1.Index);
                                    var v2 = (IComparable)sortField.GetValue(e2.Index);
                                    int result;
                                    if (v1 == null && v2 == null) result = 0;
                                    else if (v1 == null) result = -1;
                                    else if (v2 == null) result = 1;
                                    else result = v1.CompareTo(v2);
                                    if (result != 0) return result;
                                }
                                return 0;
                            });
                            BGRepoWindow.RepaintInstance();
                        }
                    }
                });

                GUILayout.Space(4);
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Fields(click to remove):", 140);
                    if (sortFields.Count == 0) BGEditorUtility.Label("none");
                    else
                    {
                        BGEditorUtility.Vertical(() =>
                        {
                            foreach (var sortField in sortFields)
                            {
                                if (BGEditorUtility.Button(sortField.Name))
                                {
                                    sortFields.Remove(sortField);
                                    GUIUtility.ExitGUI();
                                }
                            }
                        });
                    }
                });
            }
        }


        private void ShowError(string message) => BGEditorUtility.HelpBox(message, MessageType.Error);
    }
}