/*
<copyright file="BGTableMetaKeys.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableMetaKeys : BGTableView<BGKey>
    {
        private readonly BGMetaEntity meta;

        public BGTableMetaKeys(BGMetaEntity meta) : base(null, () => meta.FindKeys())
        {
            this.meta = meta;

            Add(new ColumnId("Id", o => o.Id)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthKeyId,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthKeyId = width;
                    BGSettingsEditor.FireChange();
                }
            });
            Add(new ColumnString("Name", o => o.Name)
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthKeyName,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthKeyName = width;
                    BGSettingsEditor.FireChange();
                }
            });
            Add(new ColumnString("Fields", o =>
            {
                var fields = o.FindFields();
                var result = new StringBuilder();
                foreach (var field in fields)
                {
                    if (result.Length != 0) result.Append(", ");
                    result.Append(field.Name);
                }

                return result.ToString();
            })
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthKeyFields,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthKeyFields = width;
                    BGSettingsEditor.FireChange();
                }
            });
            Add(new ColumnString("Config", o => o.ConfigToString())
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthKeyConfig,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthKeyConfig = width;
                    BGSettingsEditor.FireChange();
                }
            });

            Add(new ColumnWithButton("Edit", () => BGStyle.CellButtonLB, k => "edit",
                key => BGKeyWindow.Open(meta, key))
            {
                IsServiceColumn = true,
                GetWidth = () => 60,
                Tooltip = () => "Edit key"
            });            
            Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, k => "",
                key =>
                {
                    BGEditorUtility.Confirm(BGUtil.Format("Are you sure you want to delete ($) key?", key.Name), key.Delete);
                })
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight,
                Tooltip = () => "Delete"
            });

            OnAdd = () =>
            {
                BGKeyWindow.Open(meta, null);
                /*var name = "";
                var fields = new List<BGField>();
                var fieldIndex = 0;
                var transferFocus = new BGTableFocusController.TransferFocus();
                var unique = false;
                BGPopup.Popup("Add a key", 400, 340, popup =>
                {
                    transferFocus.Start();
                    name = EditorGUILayout.TextField("Name", name, BGStyle.Editor_textField);
                    transferFocus.End();

                    unique = EditorGUILayout.Toggle("Unique", unique, BGStyle.Editor_Toggle);

                    BGEditorUtility.Horizontal(() =>
                    {
                        var availableFields = new List<string> { "[None]" };
                        meta.ForEachField(field => availableFields.Add(field.Name),
                            field => field.CanBeUsedAsKey && !fields.Contains(field));
                        fieldIndex = EditorGUILayout.Popup("Field", fieldIndex, availableFields.ToArray(), BGStyle.Editor_MiniPopup);

                        var button = false;
                        using (BGUsingEditor.DisableGUI(fieldIndex == 0 || fields.Count >= BGKey.MaxFieldsCount))
                        {
                            button = BGEditorUtility.Button("Add");
                        }

                        if (button)
                        {
                            var newField = meta.GetField(availableFields[fieldIndex]);
                            fields.Add(newField);
                            fieldIndex = 0;
                        }
                    });

                    BGEditorUtility.Label("Key fields: " + (
                            fields.Count == 0
                                ? "[None]"
                                : fields.Count == BGKey.MaxFieldsCount
                                    ? BGKey.MaxFieldsCount + " (max)"
                                    : "" + fields.Count)
                    );
                    using (BGUsingEditor.DisableGUI(true))
                    {
                        for (var i = 0; i < fields.Count; i++)
                        {
                            var field = fields[i];
                            EditorGUILayout.TextField("Field #" + i, field.Name, BGStyle.Editor_textField);
                        }
                    }

                    GUILayout.FlexibleSpace();

                    string error = null;
                    if (string.IsNullOrEmpty(name)) error = "Enter the name";
                    else if (fields.Count == 0) error = "Add at least one field";
                    else
                        try
                        {
                            meta.CheckFieldName(name);
                            BGUtil.CheckNameForNewMetaObjectWithException(name);
                        }
                        catch (Exception e)
                        {
                            error = e.Message;
                        }

                    if (!string.IsNullOrEmpty(error)) GUILayout.Label(error, BGStyle.Attention);
                    else
                    {
                        if (!BGEditorUtility.Button("Create")) return;

                        BGEditorUtility.CatchException(() =>
                        {
                            new BGKey(name, fields.ToArray()) { IsUnique = unique };
                            popup.Close();
                        });
                    }
                });*/
            };
        }
    }
}