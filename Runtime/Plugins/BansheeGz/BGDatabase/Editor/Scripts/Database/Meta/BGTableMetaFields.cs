/*
<copyright file="BGTableMetaFields.cs" company="Origine">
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
    public partial class BGTableMetaFields : BGTableView<BGField>
    {
        private static readonly Type StringType = typeof(string);

        private string newFieldName;

        private bool fieldWasAdded;
        private readonly List<BGField> fieldsList = new List<BGField>();

        private readonly BGFieldChooser fieldChooser;

        // private static bool GuiEnabled;

        public bool FieldWasAdded
        {
            set => fieldWasAdded = value;
        }

        public BGTableMetaFields(BGMetaEntity meta) : base(null, null)
        {
            UseScrollView = true;
            fieldChooser = new BGFieldChooser(meta);
            Provider = () => meta.FindFields(fieldsList);

            //Id
            Add(new ColumnFieldIdWithMenu(meta)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldId,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldId = width;
                    BGSettingsEditor.FireChange();
                }
            });

            //name
            Add(new FieldNameColumn());

            // index service column
            Add(new ColumnInt("#", field => field.Meta.GetFieldIndex(field.Id))
            {
                IsServiceColumn = true,
                Tooltip = () => "Physical row index",
                GetWidth = () => Mathf.Max(BGEditorUtility.MinRowHeight, ("" + (meta.CountFields - 1)).Length * 10)
            });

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
                    var result1 = fieldNameId.IsEmpty
                        || !meta.HasField(fieldNameId)
                        || meta.GetField(fieldNameId).ValueType != StringType 
                            ? BGFieldEntityName.IsName(field) 
                            : field.Id == fieldNameId;

                    var style1 = context.ColumnIndex == context.ColumnsCount - 1
                        ? BGStyle.CellToggle 
                        : BGStyle.CellToggleLB;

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
                IsDisabled = field => field.ValueType != StringType /*&& field.ValueType.IsSubclassOf(typeof(BGEntity))*/
            });

            //Type
            Add(new ColumnString("Type", field => field is BGFieldEntityName ? "entityName(string)" : field.DisplayName)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthFieldType,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthFieldType = width;
                    BGSettingsEditor.FireChange();
                },
                Tooltip = () => "Field's type"
            });

            //Comment
            Add(new ColumnWithButton("Comment", () => BGStyle.CellButtonLB, field => field.Comment, field =>
            {
                BGPopup.Popup("Edit comment", 500, 300, popup =>
                {
                    field.Comment = EditorGUILayout.TextArea(field.Comment, new GUIStyle(BGStyle.Editor_textArea) { stretchHeight = true, stretchWidth = true });
                });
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

            /*
            // Validation column
            Add(new Column("Ok")
            {
                IsServiceColumn = true,
                GetWidth = () => BGUtil.MinRowHeight,
                IsHidden = () => !BGValidation.On,
                Gui = (field, context) =>
                {
                    GUILayout.Label("", BGStyle.Cell, context.Options);
                    BGValidation.ShowFieldValid(field.Id);
                },
                Tooltip = "Are this field's values are valid",
            });
            */


            //on add action
            OnAdd = () => BGNewFieldManager.Open(this, meta);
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

        /*
        protected override void EntityStarted(BGField entity)
        {
            if (entity.System) GUI.enabled = false;
        }

        protected override void EntityFinished(BGField entity)
        {
            GUI.enabled = GuiEnabled;
        }
        */

        protected class ColumnFieldIdWithMenu : ColumnIdWithMenu
        {
            public ColumnFieldIdWithMenu(BGMetaEntity meta) : base(meta)
            {
            }

            protected override void AddMenuItems(BGId val, Vector2 mousePos, GenericMenu menu)
            {
                var field = Meta.GetField(val);
                var fieldIndex = Meta.GetFieldIndex(val);

                AddChangeFieldType(menu, field);

                menu.AddSeparator(null);
                menu.AddItem(new GUIContent("Reorder fields"), false, () =>
                {
                    var table = new BGReorderFieldsTable(Meta);
                    BGPopup.Popup("Reorder fields", 300, 400, popup => table.Gui(), null, () => mousePos);
                });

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


                menu.AddItem(new GUIContent("Move to row №"), false, data =>
                {
                    var newRow = 0;
                    BGPopup.Popup("Move to row", 300, 100, popup =>
                    {
                        newRow = EditorGUILayout.IntField("Move to row #(0-" + (Meta.CountFields - 1) + ")", newRow, BGStyle.Editor_textField);
                        if (!BGEditorUtility.Button("Move", 100)) return;

                        BGEditorUtility.ExitIf(newRow == fieldIndex, "Field is already at position # $", newRow);
                        BGEditorUtility.ExitIf(newRow < 0 || newRow >= Meta.CountFields, "Invalid row number- it should be in range (0,$)", Meta.CountFields - 1);

                        if (newRow < fieldIndex)
                            for (var i = fieldIndex; i > newRow; i--)
                                Meta.SwapFields(i, i - 1);
                        else
                            for (var i = fieldIndex; i < newRow; i++)
                                Meta.SwapFields(i, i + 1);

                        popup.Close();
                    }, null, () => mousePos);
                }, null);

                menu.AddItem(new GUIContent("Swap with row №"), false, data =>
                {
                    var newRow = 0;
                    BGPopup.Popup("Swap fields", 300, 100, popup =>
                    {
                        newRow = EditorGUILayout.IntField("Swap with row #(0-" + (Meta.CountFields - 1) + ")", newRow, BGStyle.Editor_textField);
                        if (!BGEditorUtility.Button("Swap", 100)) return;

                        BGEditorUtility.ExitIf(newRow == fieldIndex, "Field is already at position # $", newRow);
                        BGEditorUtility.ExitIf(newRow < 0 || newRow >= Meta.CountFields, "Invalid row number- it should be in range (0,$)", Meta.CountFields - 1);

                        Meta.SwapFields(fieldIndex, newRow);
                        popup.Close();
                    }, null, () => mousePos);
                }, null);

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
            }

            private void AddChangeFieldType(GenericMenu menu, BGField field)
            {
                if (!BGChangeFieldTypeWindow.IsFieldSupported(field)) menu.AddDisabledItem(new GUIContent("Change field type", "This field does not support type changing"));
                else
                {
                    menu.AddItem(new GUIContent("Change field type"), false, () =>
                    {
                        BGChangeFieldTypeWindow.OpenChangeFieldTypeWindow(field);
                    });
                }
            }
        }

        private static bool IsSystemOrAddon(BGField field) => field.System || !string.IsNullOrEmpty(field.Addon);

        private static bool IsNestedRelation(BGField field) => field.System && string.IsNullOrEmpty(field.Addon) && field is BGFieldRelationSingle && field.Meta is BGMetaNested nested &&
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
                if (!string.Equals(val, newVal)) BGEditorUtility.CatchException(() => field.Name = newVal, GUIUtility.ExitGUI);
            }
        }
    }
}