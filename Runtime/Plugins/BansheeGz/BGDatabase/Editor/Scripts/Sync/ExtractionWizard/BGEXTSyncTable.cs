/*
<copyright file="BGEXTSyncTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEXTSyncTable : BGTableView<BGSyncDataStructure.BGSyncFieldData>
    {
        public static Color BlueHighlightColor => BGStyle.GuiSkin == BGGuiSkin.Dark ? new Color(0.74f, 0.73f, 1f) : Color.blue;
        public static Color RedHighlightColor => BGStyle.GuiSkin == BGGuiSkin.Dark ? new Color(1f, 0.84f, 0.87f) : Color.red;
        public static Color GreenHighlightColor => BGStyle.GuiSkin == BGGuiSkin.Dark ? new Color(0.9f, 1f, 0.91f) : new Color(0f, 0.59f, 0f);

        public static GUIStyle GetCellErrorStyle(bool last) => new GUIStyle(last ? BGStyle.Cell : BGStyle.CellLB)
        {
            normal =
            {
                textColor = BGStyle.GuiSkin == BGGuiSkin.Dark ? Color.white : Color.red
            }
        };

        public static GUIStyle BlueStyle => new GUIStyle(BGStyle.Editor_label)
        {
            normal =
            {
                textColor = BlueHighlightColor
            }
        };

        public static GUIStyle GreenStyle => new GUIStyle(BGStyle.Editor_label)
        {
            normal =
            {
                textColor = GreenHighlightColor
            }
        };

        public static GUIStyle RedStyle => new GUIStyle(BGStyle.Editor_label)
        {
            normal =
            {
                textColor = RedHighlightColor
            }
        };

        private static Texture2D customNameHighlight;

        public static Texture2D CustomNameHighlight
        {
            get
            {
                if (customNameHighlight != null) return customNameHighlight;
                BGEditorUtility.Texture1X1(ref customNameHighlight, () => BGStyle.GuiSkin == BGGuiSkin.Dark ? new Color(0, 1, 0, 0.1f) : new Color(0, 1, 0, 0.2f));
                return customNameHighlight;
            }
        }

        private readonly BGSyncDataStructure.BGSyncMetaData meta;
        private BGMetaEntity tempMeta;
        private readonly int index;

        public BGSyncDataStructure.BGSyncMetaData Meta => meta;

        public BGEXTSyncTable(int index, BGSyncDataStructure.BGSyncMetaData meta) : base("Table", () => meta.fields)
        {
            this.index = index;
            this.meta = meta;
            var headerNameWidth = 100f;
            Add(new ColumnString("Header Name", data => data.headerName)
            {
                GetWidth = () => headerNameWidth,
                SetWidth = f =>
                {
                    headerNameWidth = f;
                    BGImportStructureWizard.I.Repaint();
                },
                Tooltip = () => "The value of header row (1st row), which is mapped to field name"
            });
            var fieldNameWidth = 100f;
            Add(new Column("Field Name")
            {
                Gui = (data, context) =>
                {
                    data.fieldName = EditorGUILayout.TextField(data.fieldName, BGStyle.CellLB, context.Options);
                    if (!data.Meta.disabled && !data.disabled && !string.Equals(data.headerName, data.fieldName) && BGEditorUtility.EventIsRepaint)
                    {
                        GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), CustomNameHighlight, new Rect(0, 0, 1, 1));
                    }
                },
                GetWidth = () => fieldNameWidth,
                SetWidth = f =>
                {
                    fieldNameWidth = f;
                    BGImportStructureWizard.I.Repaint();
                },
                IsDisabled = data => data.disabled || data.fieldType == typeof(BGFieldEntityName) || meta.disabled,
                Tooltip = () => "Database field name"
            });
            Add(new ColumnWithButton("R", () => BGStyle.ButtonRevert, data => "", data =>
            {
                data.fieldName = data.headerName;
                BGEditorUtility.ResetHotControl();
            })
            {
                GetWidth = () => BGEditorUtility.MinRowHeight,
                Tooltip = () => "Revert meta name to default value (sheet name)",
                IsDisabled = data => data.fieldName == data.headerName
            });

            Add(new ColumnBool("Ignored", data => data.disabled, (data, b) =>
            {
                data.SetDisabled(b);
                if (data.DisabledConfig != null) BGSettingsEditor.FireChange();
            })
            {
                GetWidth = () => 80,
                Tooltip = () => "If ignored, field will be excluded from import",
                IsDisabled = data => data.fieldType == typeof(BGFieldEntityName) || meta.disabled
            });

            var errorWidth = 200f;
            Add(new Column("Status")
            {
                Gui = (data, context) =>
                {
                    if (data.disabled) GUILayout.Label("Disabled", BGStyle.CellLB, context.Options);
                    else
                    {
                        var error = data.Error;
                        if (error != null)
                        {
                            var fixedError = error.StartsWith("Error", StringComparison.OrdinalIgnoreCase) ? error : "Error " + error;
                            GUILayout.Label(new GUIContent(fixedError, fixedError), new GUIStyle(BGStyle.CellLB) { normal = { textColor = BGEXTSyncTable.RedHighlightColor } },
                                context.Options);
                        }
                        else
                        {
                            var existing = GetField(meta.metaName, data.fieldName) != null;
                            GUILayout.Label("Ok (" + (existing ? "Existing" : "New") + ")",
                                new GUIStyle(BGStyle.CellLB) { normal = { textColor = existing ? GreenHighlightColor : BlueHighlightColor } }, context.Options);
                        }
                    }
                },
                GetWidth = () => errorWidth,
                SetWidth = f => errorWidth = f,
                IsDisabled = data => data.disabled
            });

            var typeWidth = 120f;
            Add(new ColumnWithButton("Type", () => BGStyle.CellButton, field =>
            {
                var repoField = GetField(meta.metaName, field.fieldName);
                var fieldType = repoField == null ? field.fieldType : repoField.GetType();
                if (fieldType == null) return "[Not set]";
                var attr = BGUtil.GetAttribute<BGField.FieldDescriptor>(fieldType);
                if (attr == null) return fieldType.Name;
                return attr.Name ?? fieldType.Name;
            }, field =>
            {
                var pos = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
                //show menu
                var menu = new GenericMenu();
                menu.AddItem(new GUIContent("Show all fields >>>"), false, () => ShowAllFields(field, () => pos));


                menu.AddItem(new GUIContent("bool"), field.fieldType == typeof(BGFieldBool), () => Set(field, typeof(BGFieldBool)));
                menu.AddItem(new GUIContent("int"), field.fieldType == typeof(BGFieldInt), () => Set(field, typeof(BGFieldInt)));
                menu.AddItem(new GUIContent("float"), field.fieldType == typeof(BGFieldFloat), () => Set(field, typeof(BGFieldFloat)));
                menu.AddItem(new GUIContent("string"), field.fieldType == typeof(BGFieldString), () => Set(field, typeof(BGFieldString)));
                menu.AddSeparator("");

                var types = BGField.FieldTypes.Where(type =>
                {
                    if (!BGUtil.HasAttribute<BGField.FieldDescriptor>(type, false)) return false;
                    if (typeof(BGFieldEnumI).IsAssignableFrom(type)) return false;
                    if (typeof(BGFieldEnumList).IsAssignableFrom(type)) return false;
                    if (typeof(BGAbstractRelationI).IsAssignableFrom(type)) return false;
                    if (typeof(BGFieldHashtable).IsAssignableFrom(type)) return false;
                    if (typeof(BGFieldUnityAssetI).IsAssignableFrom(type)) return false;
                    return true;
                }).ToList();

                for (var j = 0; j < types.Count; j++)
                {
                    var type = types[j];
                    menu.AddItem(new GUIContent(GetFieldPath(type)), field.fieldType == type, dataItem =>
                    {
                        field.fieldType = (Type)dataItem;
                        field.addHandler = null;
                        field.addHandlerTest = null;
                    }, type);
                }

                menu.ShowAsContext();
            })
            {
                GetWidth = () => typeWidth,
                SetWidth = f => typeWidth = f,
                Tooltip = () => "Field's type (required)",
                IsDisabled = data => data.disabled || data.fieldType == typeof(BGFieldEntityName) || GetField(meta.metaName, data.fieldName) != null || meta.disabled
            });
        }

        public override void Gui()
        {
            name = "#" + index + " " + (string.Equals(meta.sheetName, meta.metaName) ? meta.sheetName : meta.sheetName + " (" + meta.metaName + ")");
            base.Gui();
        }

        private static void Set(BGSyncDataStructure.BGSyncFieldData field, Type type)
        {
            field.fieldType = type;
            field.addHandlerTest = null;
            field.addHandler = null;
        }

        private void ShowAllFields(BGSyncDataStructure.BGSyncFieldData field, Func<Vector2> positionProvider)
        {
            var folders = BGNewFieldManager.GetFieldDescriptors(type => !BGLocalizationUglyHacks.IsLocaleField(type));
            var currentField = GetCurrentField(field.fieldType, folders);

            BGNewFieldManager.CurrentField = null;
            BGPopup.Popup("Select type", 800, 600, popup =>
            {
                BGEditorUtility.Vertical(() =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.FlexibleSpace();
                        GUILayout.Label("Additional parameters", BGStyle.TableName);
                    });
                    BGEditorUtility.Vertical(BGStyle.TableBack, () =>
                    {
                        if (field.addHandler is BGFieldManagerA.AddHandler handler && handler.HasGUI)
                        {
                            handler.OnGui(BGRepo.I.GetMeta(field.Meta.metaName) ?? TempMeta, currentField.FieldType);
                        }
                        else GUILayout.Label("", BGStyle.Editor_label);
                    });
                }, GUILayout.Height(100));
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.FlexibleSpace();
                    if (BGEditorUtility.Button("Close", 80))
                    {
                        popup.Close();
                        BGImportStructureWizard.I.Repaint();
                    }
                });

                GUILayout.Label("Available field types", BGStyle.TableBack);
                for (var i = 0; i < folders.Count; i += 1)
                    BGNewFieldManager.ShowFolder(folders[i], 200, currentField, description =>
                    {
                        currentField = description;
                        field.fieldType = description.FieldType;
                        var manager = BGFieldManagerA.GetManager(description.FieldType, true);
                        var addHandler = manager.GetAddHandler();
                        if (addHandler != null)
                        {
                            field.addHandlerTest = () =>
                            {
                                var repo = new BGRepo(BGRepo.I);
                                var m = repo.GetMeta(field.Meta.metaName) ?? new BGMetaRow(repo, field.Meta.metaName);
                                addHandler.AddField(m, field.fieldName, field.fieldType);
                            };
                            field.addHandler = addHandler;
                        }
                        else
                        {
                            field.addHandler = null;
                            field.addHandlerTest = null;
                        }

                        popup.Repaint();
                    });
            }, null, positionProvider);
        }

        public BGMetaEntity TempMeta
        {
            get
            {
                if (tempMeta != null) return tempMeta;
                var repo = new BGRepo();
                tempMeta = new BGMetaRow(repo, "temp");
                return tempMeta;
            }
        }

        public int ContentHeight
        {
            get
            {
                return
                    BGEditorUtility.TableHeaderHeight +
                    //fields + header + additional header
                    BGEditorUtility.MinRowHeight * (meta.fields.Count + 2);
            }
        }

        private BGNewFieldManager.FieldDescription GetCurrentField(Type fieldType, List<BGNewFieldManager.FolderWithFieldsDescription> folders)
        {
            return folders.SelectMany(folder => folder.Fields.Where(fieldDescription => fieldType == fieldDescription.FieldType)).FirstOrDefault();
        }

        protected override void AdditionalHeader()
        {
            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                GUILayout.Label("Sheet", BGStyle.Editor_label);
                GUILayout.Label(meta.sheetName, BlueStyle);
                GUILayout.Label("Meta", BGStyle.Editor_label);
                meta.metaName = GUILayout.TextField(meta.metaName ?? "", BGStyle.Editor_textField, GUILayout.Width(140));
                BGEditorUtility.Toggle(new GUIContent("Ignored", "If ignored, the table is excluded from import"), meta.disabled, b =>
                {
                    meta.SetDisabled(b);
                    if (meta.DisabledConfig != null) BGSettingsEditor.FireChange();
                });
                GUILayout.Label("Status ", BGStyle.Editor_label);
                if (meta.disabled) GUILayout.Label("Disabled", BGStyle.Editor_label);
                else
                {
                    var error = meta.ErrorIncludingFields;
                    if (error == null)
                    {
                        GUILayout.Label("Ok (" + (BGRepo.I.HasMeta(meta.metaName) ? "Existing" : "New") + ")", GreenStyle);
                    }
                    else GUILayout.Label("Error: " + error, RedStyle);
                }

                if (BGEditorUtility.Button("Set type for all fields")) ShowAllFieldsTypeMenu();

                GUILayout.FlexibleSpace();
            }, GUILayout.Height(BGEditorUtility.MinRowHeight));
        }

        private void ShowAllFieldsTypeMenu()
        {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("string"), false, () => ShowAllFieldsType(typeof(BGFieldString)));
            menu.AddItem(new GUIContent("int"), false, () => ShowAllFieldsType(typeof(BGFieldInt)));
            menu.AddItem(new GUIContent("float"), false, () => ShowAllFieldsType(typeof(BGFieldFloat)));
            menu.AddItem(new GUIContent("bool"), false, () => ShowAllFieldsType(typeof(BGFieldBool)));
            
            menu.ShowAsContext();
        }

        private void ShowAllFieldsType(Type type)
        {
            foreach (var field in meta.fields) field.fieldType = type;
        }

        private BGField GetField(string metaName, string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName)) return null;
            var repoMeta = BGRepo.I.GetMeta(metaName);
            return repoMeta?.GetField(fieldName, false);
        }

        private static string GetFieldName(Type type)
        {
            var attr = BGUtil.GetAttribute<BGField.FieldDescriptor>(type);
            return attr == null ? type.Name : attr.Name;
        }

        private static string GetFieldPath(Type type)
        {
            var folder = BGEditorUtility.GetAttribute<BGField.FieldDescriptor>(type).Folder;
            return (string.IsNullOrEmpty(folder) ? "" : folder + "/") + BGAttribute.GetName(type);
        }
    }
}