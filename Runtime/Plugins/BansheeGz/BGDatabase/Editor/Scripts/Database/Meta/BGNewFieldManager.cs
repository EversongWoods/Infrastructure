/*
<copyright file="BGNewFieldManager.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;

using UnityEditor;

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGNewFieldManager
    {
        private const int Width = 800;
        private const int Height = 560;

        private static string newFieldName;
        private static FieldDescription currentField;
        private static string fieldTypeFilter;

        private static Texture2D separatorTexture;
        private static BGFieldManagerA manager;
        private static BGFieldManagerA.AddHandler addHandler;

        private static string executionError;
        // private static BGTableMetaFields table;

        public static BGFieldManagerA Manager => manager;

        public static BGFieldManagerA.AddHandler AddHandler => addHandler;

        public static FieldDescription CurrentField
        {
            get => currentField;
            set => currentField = value;
        }

        private static Texture2D SeparatorTexture => BGEditorUtility.Texture1X1(ref separatorTexture, () => BGStyle.GuiSkin == BGGuiSkin.Light ? Color.blue : Color.white);

        public static void Open(BGTableMetaFields table, BGMetaEntity meta, Func<Type, bool> filter = null)
        {
            // BGNewFieldManager.table = table;
            executionError = null;

            var folders = GetFieldDescriptors(filter);
            var maxWidth = 10f;
            foreach (var folder in folders)
            {
                var folderWidth = BGStyle.TableBack.CalcSize(new GUIContent(folder.Name)).x;
                if (folderWidth > maxWidth) maxWidth = folderWidth;
            }

            var transferFocus = new BGTableFocusController.TransferFocus();

            var closeRequest = false;
            var scrollView = new BGScrollView.DefaultScrollView(() =>
            {
                BGEditorUtility.Vertical(() =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        var panelSeparator = 2;
                        BGEditorUtility.Vertical(() =>
                        {
                            BGEditorUtility.Horizontal(() =>
                            {
                                GUILayout.Label("Main parameters", BGStyle.TableName);
                                GUILayout.FlexibleSpace();
                            });
                            BGEditorUtility.Vertical(BGStyle.TableBack, () =>
                            {
                                using (BGUsingEditor.LabelWidth(50))
                                {
                                    transferFocus.Start();
                                    var newFieldNameUpdated = EditorGUILayout.TextField("Name", newFieldName, BGStyle.Editor_textField);
                                    if (!string.Equals(newFieldNameUpdated, newFieldName))
                                    {
                                        newFieldName = newFieldNameUpdated;
                                        executionError = null;
                                    }

                                    transferFocus.End();

                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        GUILayout.Label("Type", BGStyle.Editor_label, GUILayout.Width(50));
                                        var typeStyle = currentField == null ? new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } } : BGStyle.Editor_label;
                                        var typeLabel = currentField == null ? "None [Select field type below ↓]" : currentField.Name;
                                        GUILayout.Label(typeLabel, typeStyle);
                                    });
                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        var filterStyle = string.IsNullOrEmpty(fieldTypeFilter) ? BGStyle.Editor_label : new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } };
                                        GUILayout.Label(new GUIContent("Field type filter", "This filter allows to filter out field types below by their names"),
                                            filterStyle, GUILayout.Width(100));
                                        var newFilter = EditorGUILayout.TextField(fieldTypeFilter, BGStyle.Editor_textField, GUILayout.ExpandWidth(true));
                                        if (!string.Equals(newFilter, fieldTypeFilter))
                                        {
                                            fieldTypeFilter = newFilter;
                                            GUIUtility.ExitGUI();
                                        }

                                        using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(fieldTypeFilter)))
                                        {
                                            if (BGEditorUtility.Button("Clear", 60))
                                            {
                                                fieldTypeFilter = "";
                                                BGEditorUtility.ExitGui();
                                            }
                                        }

                                        GUILayout.FlexibleSpace();
                                    });
                                }
                            });
                        }, GUILayout.Width(Width * 2 / 5 - panelSeparator / 2));
                        GUILayout.Space(panelSeparator);
                        BGEditorUtility.Vertical(() =>
                        {
                            BGEditorUtility.Horizontal(() =>
                            {
                                GUILayout.FlexibleSpace();
                                GUILayout.Label("Additional parameters", BGStyle.TableName);
                            });
                            BGEditorUtility.Vertical(BGStyle.TableBack, () =>
                            {
                                if (manager != null
                                    && currentField != null
                                    && addHandler != null
                                    && addHandler.HasGUI)
                                {
                                    EditorGUI.BeginChangeCheck();
                                    addHandler.OnGui(meta, currentField.FieldType);
                                    if (EditorGUI.EndChangeCheck()) executionError = null;
                                }
                                else GUILayout.Label("", BGStyle.Editor_label);
                            });
                        }, GUILayout.Width(Width * 3 / 5 - panelSeparator / 2));
                    });
                    BGEditorUtility.Horizontal(() =>
                    {
                        string error = null;
                        if (executionError != null) error = executionError;
                        else
                        {
                            error = BGMetaObject.CheckName(newFieldName);
                            if (error == null)
                            {
                                if (meta.HasField(newFieldName)) error = "Field with such name already exist";
                                else if (currentField == null) error = "Field type is not selected";
                            }
                        }

                        if (error != null) GUILayout.Label(error, BGStyle.Attention);
                        else GUILayout.FlexibleSpace();
                        using (BGUsingEditor.DisableGUI(error != null || manager == null))
                        {
                            if (GUILayout.Button("Add field", BGStyle.Button, GUILayout.Width(80)))
                                try
                                {
                                    if (addHandler != null) addHandler.AddField(meta, newFieldName, currentField.FieldType);
                                    else BGUtil.Create<BGField>(currentField.FieldType, false, meta, newFieldName);
                                    table.FieldWasAdded = true;
                                    closeRequest = true;
                                }
                                catch (Exception e)
                                {
                                    if (e is ExitGUIException) throw;
                                    executionError = BGEditorUtility.GetMessage(e);
                                    Debug.LogException(e);
                                }
                        }
                    });
                    GUILayout.Space(1);


                    for (var i = 0; i < folders.Count; i += 1)
                        ShowFolder(folders[i], maxWidth, currentField, field =>
                        {
                            executionError = null;
                            manager = BGFieldManagerA.GetManager(field.FieldType);
                            addHandler = manager.GetAddHandler();
                            currentField = field;
                            Event.current.Use();
                            BGEditorUtility.ExitGui();
                        });

                    GUILayout.FlexibleSpace();
                });
            }, false, false);

            BGPopup.Popup("Add field to [" + meta.Name + "]", Width, Height, popup =>
            {
                if (closeRequest) popup.Close();
                else scrollView.Gui();
            });
        }

        public static List<FolderWithFieldsDescription> GetFieldDescriptors(Func<Type, bool> filter = null)
        {
            //get addable field types
            var name2Folder = new Dictionary<string, FolderWithFieldsDescription>();
            var checkUniqueNameset = new HashSet<string>();
            BGField.FieldTypes.ForEach(type =>
            {
                if (!BGUtil.HasAttribute<BGField.FieldDescriptor>(type, false)) return;
                var fieldDescriptor = BGEditorUtility.GetAttribute<BGField.FieldDescriptor>(type);
                if (string.IsNullOrEmpty(fieldDescriptor.Name)) return;
                if (!string.IsNullOrEmpty(fieldDescriptor.DeprecatedNote)) return;
                if (filter != null && !filter(type)) return;

                var displayName = fieldDescriptor.Name; //BGAttribute.GetName(type);
                if (!checkUniqueNameset.Add(displayName)) throw new BGException("Display name ($) for field ($) is not unique", displayName, type.FullName);

                var folderName = fieldDescriptor.Folder ?? "";
                if (!name2Folder.TryGetValue(folderName, out var folder))
                {
                    folder = new FolderWithFieldsDescription(folderName);
                    name2Folder.Add(folderName, folder);
                }

                folder.Fields.Add(new FieldDescription(displayName, type, fieldDescriptor.ManagerType));
            });
            var folders = name2Folder.Values.ToList();
            folders.Sort((f1, f2) => string.CompareOrdinal(f1.Name, f2.Name));
            return folders;
        }

        // private static void ShowSpacer() => GUILayout.Space(Width / 3);

        public static void ShowFolder(FolderWithFieldsDescription folder, float folderWidth, FieldDescription cField, Action<FieldDescription> onSelect)
        {
            var filterOn = !string.IsNullOrEmpty(fieldTypeFilter);
            if (filterOn)
                //no field, complying to filter
                if (folder.Fields.All(description => !ComplyToFilter(description)))
                    return;

            BGEditorUtility.Horizontal(() =>
            {
                var height = GUILayout.Height(BGEditorUtility.MinRowHeight);
                var folderNameStyle = BGStyle.TableBack;

                GUILayout.Label("", folderNameStyle, GUILayout.Width(folderWidth), height);
                var folderRect = GUILayoutUtility.GetLastRect();
                var widthCursor = folderWidth;
                var rows = 1;
                foreach (var field in folder.Fields)
                {
                    if (filterOn && !ComplyToFilter(field)) continue;

                    var width = BGStyle.CellButtonNoValueLB.CalcSize(new GUIContent(field.Name)).x;
                    var newCursor = widthCursor + width;
                    if (newCursor > Width)
                    {
                        rows++;
                        GUILayout.Label("", BGStyle.CellNoValue, GUILayout.Width(Width - widthCursor), height);
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.BeginHorizontal();
                        // GUILayout.Label("", BGStyle.TableBack, GUILayout.Width(folderWidth));
                        GUILayout.Label("", folderNameStyle, GUILayout.Width(folderWidth), height);
                        widthCursor = folderWidth + width;
                    }
                    else widthCursor = newCursor;

                    var current = cField != null && string.Equals(field.Name, cField.Name);
                    var fieldStyle = BGStyle.CellLB;
                    if (current) fieldStyle = BGStyle.CellSelected;
                    GUILayout.Label(field.Name, fieldStyle, GUILayout.Width(width), height);

                    var lastRect = GUILayoutUtility.GetLastRect();
                    EditorGUIUtility.AddCursorRect(lastRect, MouseCursor.Link);
                    if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition) && currentField != field)
                    {
                        onSelect(field);
                    }
                }

                if (widthCursor < Width) GUILayout.Label("", BGStyle.CellNoValue, GUILayout.Width(Width - widthCursor), height);

                folderRect.height = BGEditorUtility.MinRowHeight * rows;
                GUI.Label(folderRect, folder.Name, folderNameStyle);
            });
        }

        private static bool ComplyToFilter(FieldDescription description) => description.Name.IndexOf(fieldTypeFilter, StringComparison.OrdinalIgnoreCase) != -1;


        public class FolderWithFieldsDescription
        {
            public readonly string Name;
            public readonly List<FieldDescription> Fields = new List<FieldDescription>();

            public FolderWithFieldsDescription(string name)
            {
                Name = name;
            }
        }

        public class FieldDescription
        {
            public readonly string Name;
            public readonly Type FieldType;

            public readonly string ManagerType;
            // public string DeprecationNote;

            public FieldDescription(string name, Type fieldType, string managerType)
            {
                Name = name;
                FieldType = fieldType;
                ManagerType = managerType;
            }
        }
    }
}