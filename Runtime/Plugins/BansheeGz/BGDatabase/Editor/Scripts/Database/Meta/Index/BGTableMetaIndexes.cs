/*
<copyright file="BGTableMetaIndexes.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableMetaIndexes : BGTableView<BGIndex>
    {
        private readonly BGMetaEntity meta;

        public BGTableMetaIndexes(BGMetaEntity meta) : base(null, () => meta.FindIndexes())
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
            Add(new ColumnString("Field", o => o.Field?.Name ?? "[None]")
            {
                GetWidth = () => BGSettingsEditor.Model.ColumnWidthKeyFields,
                SetWidth = width =>
                {
                    BGSettingsEditor.Model.ColumnWidthKeyFields = width;
                    BGSettingsEditor.FireChange();
                }
            });
            Add(new ColumnWithButton("Edit", () => BGStyle.CellButtonLB, k => "edit",
                index => BGIndexWindow.Open(meta, index))
            {
                IsServiceColumn = true,
                GetWidth = () => 70,
                Tooltip = () => "Edit index"
            });   
            Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, field => "",
                index =>
                {
                    BGEditorUtility.Confirm(BGUtil.Format("Are you sure you want to delete ($) index?", index.Name), index.Delete);
                })
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight,
                Tooltip = () => "Delete"
            });

            OnAdd = () =>
            {
                BGIndexWindow.Open(meta, null);
                /*var name = "";
                BGField field = null;
                var fieldIndex = 0;
                var transferFocus = new BGTableFocusController.TransferFocus();
                BGPopup.Popup("Add an index", 400, 80, popup =>
                {
                    transferFocus.Start();
                    name = EditorGUILayout.TextField("Name", name, BGStyle.Editor_textField);
                    transferFocus.End();


                    BGEditorUtility.Horizontal(() =>
                    {
                        var availableFields = new List<string> { "[None]" };
                        meta.ForEachField(f => availableFields.Add(f.Name), BGIndex.IsFieldSupportedAsIndex);
                        fieldIndex = EditorGUILayout.Popup("Field", fieldIndex, availableFields.ToArray(), BGStyle.Editor_MiniPopup);
                        field = fieldIndex == 0 ? null : meta.GetField(availableFields[fieldIndex]);
                    });

                    GUILayout.FlexibleSpace();
                    
                    string error = null;
                    if (string.IsNullOrEmpty(name)) error = "Enter the name";
                    else if (field == null) error = "Set the field";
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
                            new BGIndex(name, field);
                            popup.Close();
                        });
                    }
                });*/
            };
        }
    }
}