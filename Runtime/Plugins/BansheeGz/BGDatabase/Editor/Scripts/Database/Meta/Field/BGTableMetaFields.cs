/*
<copyright file="BGTableMetaFields.cs" company="Origine">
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
    public partial class BGTableMetaFields : BGTableView<BGField>
    {
        private static readonly Type StringType = typeof(string);

        private string newFieldName;

        private bool fieldWasAdded;
        private readonly List<BGField> fieldsList = new List<BGField>();

        private readonly BGFieldChooser fieldChooser;
        private readonly BGPager<BGField> pager;
        private readonly BGFieldTableSelection selection;

        private string filterValue;

        // private static bool GuiEnabled;

        public bool FieldWasAdded
        {
            set => fieldWasAdded = value;
        }

        public bool FilterEnabled => !string.IsNullOrEmpty(filterValue);

        public BGTableMetaFields(BGMetaEntity meta, bool isView) : base(null, null)
        {
            UseScrollView = true;
            fieldChooser = new BGFieldChooser(meta);
            selection = new BGFieldTableSelection(meta, this);
            pager = new BGPager<BGField>(() => meta.CountFields)
            {
                SizeGetter = () => BGSettingsEditor.Model.FieldsCount,
                SizeSetter = val =>
                {
                    if (BGSettingsEditor.Model.FieldsCount == val) return;
                    if (val <= 0) val = 30;
                    BGSettingsEditor.Model.FieldsCount = val;
                    BGSettingsEditor.FireChange();
                }
            };
            Provider = () =>
            {
                var fields = meta.FindFields(fieldsList);
                fields = Filter(fields);
                return pager.Filter(fields);
            };

            //to avoid pager jerking
            Provider();

            //Id
            Add(new ColumnFieldIdWithMenu(meta, isView)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldId,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldId = width;
                    BGSettingsEditor.FireChange();
                }
            });

            //Selection
            Add(new Column("S")
            {
                Gui = (field, context) => selection.ColumnGui(field, context, false),
                GetWidth = () => BGEditorUtility.MinRowHeight
            });

            // index service column
            Add(new ColumnInt("#", field => field.Meta.GetFieldIndex(field.Id))
            {
                IsServiceColumn = true,
                Tooltip = () => "Physical row index",
                GetWidth = () => Mathf.Max(BGEditorUtility.MinRowHeight, ("" + (meta.CountFields - 1)).Length * 10)
            });

            //name
            Add(new FieldNameColumn());

            //is system
            Add(new ColumnBool("System", field => field.System)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldIsSystem,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldIsSystem = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Is this field system",
            });

            //did user marked as readonly
            Add(new ColumnBool("Readonly", field => field.ReadonlyFinal, (field, b) => field.UserDefinedReadonly = b)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldReadonly,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldReadonly = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Is this field readonly. Currently, this setting affects code generator only (you still can change the value using basic API). " +
                                "Code generator generates classes for CodeGen addon, MonoBehaviour classes and actions/units for Playmaker, Bolt, FlowCanvas",
                IsDisabled = field => field.ReadOnly || field.Meta.UserDefinedReadonly
            });


            //is required
            Add(new ColumnBool("Required", field => field.Required, (field, b) => field.Required = b)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldRequired,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldRequired = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Is this field required",
                IsDisabled = field => field.System || !field.ValueType.IsClass
            });

            // is name?
            Add(new Column("Is name?")
            {
                Gui = (field, context) =>
                {
                    var fieldNameId = BGSettingsEditor.Model.GetNameFieldId(meta.Id);
                    var result1 = fieldNameId.IsEmpty || !meta.HasField(fieldNameId) || meta.GetField(fieldNameId).ValueType != StringType ? BGFieldEntityName.IsName(field) : field.Id == fieldNameId;

                    var style1 = context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.CellToggle : BGStyle.CellToggleLB;
                    var newResult = EditorGUI.Toggle(GUILayoutUtility.GetRect(context.Width, BGEditorUtility.MinRowHeight, style1, GUILayout.Width(context.Width)), result1, style1);
                    if (result1 != newResult) BGSettingsEditor.Model.SetNameFieldId(meta.Id, !newResult || BGFieldEntityName.IsName(field) ? BGId.Empty : field.Id);
                },
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldIsName,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldIsName = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Is this field used as entity name. This setting affects Unity Editor only.",
                IsDisabled = field => field.ValueType != StringType
            });


            //Type
            Add(new Column("Type & class")
            {
                Gui = (field, context) =>
                {
                    using (BGUsingEditor.DisableGUI(true))
                    {
                        string fieldDisplayName;
                        if (field is BGFieldReplacementI _) fieldDisplayName = field.DisplayName + " *";
                        else fieldDisplayName = field is BGFieldEntityName ? "entityName(string)" : field.DisplayName;
                        GUILayout.Label(new GUIContent(fieldDisplayName, $"C# class is {field.GetType().FullName}"), BGStyle.CellLB, context.Options);
                    }
                },
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldType,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldType = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Field's type"
            });

            //Comment
            Add(new ColumnWithButton("Comment", () => BGStyle.CellButtonLB, field => field.Comment,
                field =>
                {
                    BGPopup.Popup("Edit comment", 500, 300,
                        popup => { field.Comment = EditorGUILayout.TextArea(field.Comment, new GUIStyle(BGStyle.Editor_textArea) { stretchHeight = true, stretchWidth = true }); });
                })
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldComment,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldComment = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Comment for a field",
            });


            //DefaultValue
            Add(new ColumnString("Default value", field => field.DefaultValue, (field, value) => field.DefaultValue = value)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldDefault,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldDefault = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Default field value as string (should be a valid value, convertible from string)",
            });

            //addon
            Add(new ColumnString("Addon", field => field.Addon)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldAddon,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldAddon = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Is this field is used by addon"
            });

            //settings
            Add(new Column("Settings")
            {
                Gui = (field, context) =>
                {
                    fieldChooser.WithManager(field.GetType(), manager =>
                    {
                        var result = manager.SettingsToString(field);
                        if (field.CustomStringFormatSupported)
                        {
                            result = result ?? "";
                            result += " CustomStringFormatter=" + field.CustomStringFormatterTypeAsString;
                        }

                        if (field.CustomEditorTypeAsString != null)
                        {
                            result = result ?? "";
                            result += " CustomEditor=" + field.CustomEditorTypeAsString;
                        }

                        var editSettings = manager.GetEditSettings();

                        var oldWidth = context.Width;
                        try
                        {
                            if (editSettings != null)
                            {
                                var enabled = GUI.enabled;
                                GUI.enabled = !field.System || BGLocalizationUglyHacks.IsLocaleField(field);
                                context.Set(context.Height, context.Height);
                                var buttonPressed = GUILayout.Button("", BGStyle.Settings, context.Options);
                                GUI.enabled = enabled;
                                context.Set(oldWidth - context.Height, context.Height);

                                if (buttonPressed) editSettings(field);
                            }


                            var style = context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.Cell : BGStyle.CellLB;
                            using (BGUsingEditor.DisableGUI(true))
                            {
                                GUILayout.Label(new GUIContent(result, result), style, context.Options);
                            }
                        }
                        finally
                        {
                            context.Set(oldWidth, context.Height);
                        }
                    });
                },
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldSettings,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldSettings = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Field's settings"
            });


            Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, field => "",
                field =>
                {
                    BGEditorUtility.Confirm(BGUtil.Format("Are you sure you want to delete ($) field? All values for this field will be lost", field.Name), () =>
                    {
                        field.Delete();
                        BGEditorUtility.ResetHotControl();
                        throw new BGMetaManagerA.MetaStructureChanged();
                    });
                })
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight,
                IsDisabled = field => field.System || !string.IsNullOrEmpty(field.Addon),
                Tooltip = () => "Delete"
            });

            //on add action
            OnAdd = () => BGNewFieldManager.Open(meta);
        }

        internal List<BGField> Filter(List<BGField> fields)
        {
            if (!string.IsNullOrEmpty(filterValue)) fields = fields.Where(field => field.Name.IndexOf(filterValue, StringComparison.OrdinalIgnoreCase) != -1).ToList();
            return fields;
        }

        public override void Gui()
        {
            if (fieldWasAdded && BGEditorUtility.EventIsRepaint)
            {
                fieldWasAdded = false;
                throw new BGMetaManagerA.MetaStructureChanged();
            }

            base.Gui();
        }

        protected override void PostProcess(Column column, BGField field) => selection.PostProcessColumn(field);

        protected override void AdditionalHeader()
        {
            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                BGEditorUtility.SimpleFilter(ref filterValue, 60);
                GUILayout.Space(4);
                selection.Gui();
                GUILayout.Space(4);
                pager.Gui();
                GUILayout.FlexibleSpace();
            });
        }

        protected class ColumnFieldIdWithMenu : ColumnIdWithMenu
        {
            private readonly bool isView;
            public ColumnFieldIdWithMenu(BGMetaEntity meta, bool isView) : base(meta) => this.isView = isView;

            protected override void AddMenuItems(BGId val, Vector2 mousePos, GenericMenu menu)
            {
                var field = Meta.GetField(val);
                var fieldIndex = Meta.GetFieldIndex(val);
                var fieldManager = BGFieldManagerA.GetManager(field.GetType(), true);

                AddChangeFieldType(menu, field);

                menu.AddSeparator(null);
                /*
                menu.AddItem(new GUIContent("Reorder fields"), false, () =>
                {
                    var table = new BGReorderFieldsTable(Meta)
                    {
                        HeightProvider = () => 400
                    };
                    BGPopup.Popup("Reorder fields", 300, 400, popup => table.Gui(), null, () => mousePos);
                });
                */
                menu.AddDisabledItem(new GUIContent("'Reorder fields' moved to the table (under Selected)"), false);

                if (fieldIndex > 0)
                    menu.AddItem(new GUIContent("Move 1 row up"), false, data =>
                    {
                        Meta.SwapFields(fieldIndex, fieldIndex - 1);
                        RemoveHotControlRequest = true;
                    }, null);
                else menu.AddDisabledItem(new GUIContent("Move 1 row up"));

                if (fieldIndex < Meta.CountFields - 1)
                    menu.AddItem(new GUIContent("Move 1 row down"), false, data =>
                    {
                        Meta.SwapFields(fieldIndex, fieldIndex + 1);
                        RemoveHotControlRequest = true;
                    }, null);
                else menu.AddDisabledItem(new GUIContent("Move 1 row down"));


                menu.AddItem(new GUIContent("Move to row # ‎"), false, data =>
                {
                    var newRow = 0;
                    var transferFocus = new BGTableFocusController.TransferFocus();
                    BGPopup.Popup("Move to row", 300, 100, popup =>
                    {
                        transferFocus.Start();
                        newRow = EditorGUILayout.IntField("Move to row #(0-" + (Meta.CountFields - 1) + ")", newRow, BGStyle.Editor_textField);
                        transferFocus.End();
                        if (!BGEditorUtility.Button("Move", 100)) return;

                        popup.CloseIf(newRow == fieldIndex, "Field is already at position # $", newRow);
                        popup.CloseIf(newRow < 0 || newRow >= Meta.CountFields, "Invalid row number- it should be in range (0,$)", Meta.CountFields - 1);

                        if (newRow < fieldIndex)
                            for (var i = fieldIndex; i > newRow; i--)
                                Meta.SwapFields(i, i - 1);
                        else
                            for (var i = fieldIndex; i < newRow; i++)
                                Meta.SwapFields(i, i + 1);

                        popup.Close();
                    }, null, () => mousePos);
                }, null);

                menu.AddItem(new GUIContent("Swap with row # ‎"), false, data =>
                {
                    var newRow = 0;
                    var transferFocus = new BGTableFocusController.TransferFocus();
                    BGPopup.Popup("Swap fields", 300, 100, popup =>
                    {
                        transferFocus.Start();
                        newRow = EditorGUILayout.IntField("Swap with row #(0-" + (Meta.CountFields - 1) + ")", newRow, BGStyle.Editor_textField);
                        transferFocus.End();
                        if (!BGEditorUtility.Button("Swap", 100)) return;

                        popup.CloseIf(newRow == fieldIndex, "Field is already at position # $", newRow);
                        popup.CloseIf(newRow < 0 || newRow >= Meta.CountFields, "Invalid row number- it should be in range (0,$)", Meta.CountFields - 1);

                        Meta.SwapFields(fieldIndex, newRow);
                        popup.Close();
                    }, null, () => mousePos);
                }, null);

                //custom button text
                if (fieldManager is BGFieldManagerWithButtonI)
                {
                    menu.AddSeparator("");
                    menu.AddItem(new GUIContent("Custom button text provider " + (BGSettingsEditor.Model.Id2FieldConfig.ContainsKey(field.Id) ? "[created]" : "[not set]")), false, data =>
                    {
                        var options = BGUtil.GetAllImplementations(typeof(BGButtonTextProviderI),
                            type => type != typeof(BGButtonTextProviderGraph) && type != typeof(BGButtonTextProviderNestedWithMetaReference)
                        );
                        options.Insert(0, null);
                        var currentOption = 0;
                        var fieldConfig = BGSettingsEditor.Model.Id2FieldConfig.TryGetValue(field.Id, out var c) ? c : null;
                        if (fieldConfig != null && !string.IsNullOrEmpty(fieldConfig.BTProviderClass))
                        {
                            var current = options.FindIndex(type => type != null && type.FullName == fieldConfig.BTProviderClass);
                            if (current > 0) currentOption = current;
                        }


                        BGPopup.Popup("Custom button text provider", 500, 300, popup =>
                        {
                            fieldConfig = BGSettingsEditor.Model.Id2FieldConfig.TryGetValue(field.Id, out var rr) ? rr : null;
                            BGEditorUtility.Toggle("Enabled", fieldConfig != null, b =>
                            {
                                if (b) BGSettingsEditor.Model.Id2FieldConfig.Add(field.Id, new BGFieldConfigModel());
                                else BGSettingsEditor.Model.Id2FieldConfig.Remove(field.Id);
                                BGSettingsEditor.FireChange();
                            });
                            if (fieldConfig != null)
                            {
                                var newValue = (BGFieldConfigModel.BTModeEnum)EditorGUILayout.EnumPopup("Provider type", fieldConfig.BTMode, BGStyle.Editor_MiniPopup);
                                if (newValue != fieldConfig.BTMode)
                                {
                                    fieldConfig.BTMode = newValue;
                                    BGSettingsEditor.FireChange();
                                }

                                switch (fieldConfig.BTMode)
                                {
                                    case BGFieldConfigModel.BTModeEnum.Class:
                                        var newOption = EditorGUILayout.Popup("Class", currentOption, options.ConvertAll<string>(type =>
                                            {
                                                if (type == null) return "[none]";
                                                var descriptor = BGUtil.GetAttribute<BGButtonTextProviderAttribute>(type, true);
                                                if (descriptor == null) return type.FullName;
                                                return (descriptor.BuiltIn ? "[BuiltIn] " : "") + descriptor.Name;
                                            }).ToArray(),
                                            BGStyle.Editor_MiniPopup);
                                        if (newOption != currentOption)
                                        {
                                            currentOption = newOption;
                                            fieldConfig.BTProviderClass = currentOption == 0 ? null : options[currentOption].FullName;
                                            fieldConfig.BTParameters.Clear();
                                            BGSettingsEditor.FireChange();
                                        }

                                        string status;
                                        string description = null;
                                        BGButtonTextProviderI instance = null;
                                        if (string.IsNullOrEmpty(fieldConfig.BTProviderClass)) status = "ERROR: Class is not set";
                                        else
                                        {
                                            var type = BGUtil.GetType(fieldConfig.BTProviderClass);
                                            if (type == null) status = "ERROR: Class is not found";
                                            else if (!typeof(BGButtonTextProviderI).IsAssignableFrom(type)) status = "ERROR: Class does not implement BGButtonTextProviderI interface";
                                            else
                                            {
                                                var descriptor = BGUtil.GetAttribute<BGButtonTextProviderAttribute>(type, true);
                                                if (descriptor != null) description = descriptor.Description;
                                                try
                                                {
                                                    instance = (BGButtonTextProviderI)Activator.CreateInstance(type);
                                                }
                                                catch (Exception e)
                                                {
                                                    Debug.LogException(e);
                                                }

                                                status = "OK!";
                                            }
                                        }

                                        EditorGUILayout.LabelField("Status", status);
                                        if (description != null) BGEditorUtility.HelpBox(description, MessageType.Info);
                                        if (instance is BGButtonTextProviderWithParameters withParams)
                                        {
                                            var parameters = withParams.Parameters;
                                            if (parameters != null && parameters.Length > 0)
                                            {
                                                foreach (var parameter in parameters)
                                                {
                                                    fieldConfig.BTParameters.TryGetValue(parameter, out var value);
                                                    BGEditorUtility.TextField($"Parameter[{parameter}]", value, s =>
                                                    {
                                                        if (string.IsNullOrEmpty(s)) fieldConfig.BTParameters.Remove(parameter);
                                                        else fieldConfig.BTParameters[parameter] = s;
                                                        BGSettingsEditor.FireChange();
                                                    });
                                                }
                                            }
                                        }

                                        break;
                                    case BGFieldConfigModel.BTModeEnum.Graph:
                                        if (BGEditorUtility.Button("Edit graph"))
                                        {
                                            BGCalcGraph graph = null;
                                            if (string.IsNullOrEmpty(fieldConfig.BTGraph)) graph = BGCalcGraph.NewGraph(BGCalcTypeCodeRegistry.String);
                                            else
                                            {
                                                graph = BGCalcGraph.ExistingGraph();
                                                graph.FromJsonString(fieldConfig.BTGraph);
                                            }

                                            //https://issuetracker.unity3d.com/issues/editor-crash-on-guiview-oninputevent-when-calling-editorwindow-dot-createwindow-from-inside-ongui
                                            popup.Close();
                                            var context = new BGCalcGraphViewContext(graph, BGCalcTypeCodeRegistry.String, BGCalcGraphTypeEnum.CalculatedField);
                                            BGCalcWindow.OpenWindow(context, () =>
                                            {
                                                fieldConfig.BTGraph = graph.ToJsonString();
                                                BGSettingsEditor.FireChange();
                                            });
                                        }

                                        break;
                                    default:
                                        throw new ArgumentOutOfRangeException();
                                }
                            }
                        }, null, () => mousePos);
                    }, null);
                }

                //custom formatter & editor
                menu.AddSeparator("");
                if (field.StoredValueIsTheSameAsValueType)
                {
                    var formatter = field.CustomStringFormatterTypeAsString;
                    menu.AddItem(new GUIContent("Custom string formatter [" + (string.IsNullOrEmpty(formatter) ? "None" : formatter) + "]"), false, data =>
                    {
                        var genericType = typeof(BGStringFormatter<>);
                        var allImplementations = BGUtil.GetTypes(t =>
                            t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == genericType && i.GetGenericArguments()[0] == field.ValueType));
                        allImplementations.Insert(0, null);

                        int index;
                        if (string.IsNullOrEmpty(formatter)) index = 0;
                        else
                        {
                            index = allImplementations.FindIndex(type => type != null && string.Equals(type.FullName, formatter));
                            if (index < 0) index = 0;
                        }

                        BGPopup.Popup("Custom string formatter", 500, 200, popup =>
                        {
                            formatter = field.CustomStringFormatterTypeAsString;

                            BGEditorUtility.HelpBox(
                                "Custom string formatter is C# class, implementing BGStringFormatter<T> interface, which can be used to provide custom string representation of field's value." +
                                "It will be used for Excel/GoogleSheets cells values.", MessageType.Info);

                            EditorGUILayout.LabelField("Type", string.IsNullOrEmpty(formatter) ? "None" : formatter);
                            EditorGUILayout.LabelField("Status", string.IsNullOrEmpty(formatter) ? "None" : field.CustomStringFormatSupported ? "Ok (loaded)." : "Error (can not be loaded)");

                            if (allImplementations.Count == 1)
                                BGEditorUtility.HelpBox("There is no classes in your project, which implements BGStringFormatter<" + field.ValueType.FullName + "> interface", MessageType.Warning);
                            else
                            {
                                var newIndex = EditorGUILayout.Popup("String Formatter", index, allImplementations.ConvertAll(type => type == null ? "None" : type.FullName).ToArray(),
                                    BGStyle.Editor_MiniPopup);
                                if (index != newIndex)
                                {
                                    field.CustomStringFormatterTypeAsString = newIndex == 0 ? null : allImplementations[newIndex].FullName;
                                    index = newIndex;
                                    // Meta.Repo.Events.FireAnyChange();
                                }
                            }
                        }, null, () => mousePos);
                    }, null);
                }
                else menu.AddDisabledItem(new GUIContent("Custom string formatter [not supported]"));

                //add user extensions
                BGEditorUtility.AddMenuItems<BGMenuItemField, BGField>(menu, true, field);
            }

            private void AddChangeFieldType(GenericMenu menu, BGField field)
            {
                if (isView) return;
                if (!BGChangeFieldTypeWindow.IsFieldSupported(field)) menu.AddDisabledItem(new GUIContent("Change field type", "This field does not support type changing"));
                else
                {
                    menu.AddItem(new GUIContent("Change field type"), false, () => BGChangeFieldTypeWindow.OpenChangeFieldTypeWindow(new List<BGField> { field }));
                }
            }
        }

        private static bool IsSystemOrAddon(BGField field) => field.System || !string.IsNullOrEmpty(field.Addon);

        private static bool IsNestedRelation(BGField field) => field.System && string.IsNullOrEmpty(field.Addon) && field is BGFieldRelationSingleContract && field.Meta is BGMetaNestedContract nested &&
                                                               nested.OwnerRelationId == field.Id;

        private class FieldNameColumn : Column
        {
            public FieldNameColumn() : base("Name")
            {
                UseGuiMethod = true;
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldName;
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldName = width;
                    BGSettingsEditor.FireChange();
                };
                Tooltip = () => "Unique field name";
                //system fields are disabled in EntityStarted method!
                IsDisabled = f => (f is BGFieldEntityName || IsSystemOrAddon(f)) && !IsNestedRelation(f);
            }

            public override void OnGui(BGField field, BGFieldViewContext context)
            {
                var val = field.Name;
                var newVal = EditorGUILayout.DelayedTextField(val, context.Last ? BGStyle.Cell : BGStyle.CellLB, context.Options);
                if (!string.Equals(val, newVal))
                    BGEditorUtility.CatchException(() =>
                    {
                        var error = BGUtil.CheckNameForNewMetaObject(newVal);
                        if (error != null) throw new Exception(error);
                        field.Name = newVal;
                    }, GUIUtility.ExitGUI);
            }
        }

        internal void Restore(BGTableMetaFields table)
        {
            if (table == null) return;
            filterValue = table.filterValue;
            pager.Page = table.pager.Page;
        }
    }
}