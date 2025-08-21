/*
<copyright file="BGColumnsProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;


namespace Origine.BGDatabase.Editor
{
    public class BGColumnsProvider
    {
        private readonly BGTableEntities table;
        private readonly BGMetaEntity Meta;
        private readonly BGDataProtectionUI dataProtectionUi;
        private readonly Func<BGField, BGFieldManagerA, BGTableView<BGEntity>.Column> GetColumnProvider;

        public BGColumnsProvider(BGTableEntities table, Func<BGField, BGFieldManagerA, BGTableView<BGEntity>.Column> GetColumnProvider = null)
        {
            this.table = table;
            this.GetColumnProvider = GetColumnProvider;
            Meta = table.Meta;
            dataProtectionUi = table.DataProtectionUi;
        }

        public List<BGTableEntitiesColumn> GetColumns()
        {
            var columns = new List<BGTableEntitiesColumn>();

            // Id
            var idColumnWidth = BGSettingsEditor.Model.GetColumnWidthId(Meta.Id);
            var columnEntityIdWithMenu = new BGColumnEntityIdWithMenuServiceColumn(table, Meta, table.GetIdMenuOptions(), !Meta.IsManagingItsOwnEntities)
            {
                Tooltip = () => "Unique row's id",
                GetWidth = () => idColumnWidth,
                SetWidth = i =>
                {
                    idColumnWidth = i;
                    BGSettingsEditor.Model.SetColumnWidthId(Meta.Id, i);
                },
                IsGuiEnabled = () => !dataProtectionUi.PaintEnabled
            };
            columnEntityIdWithMenu.DataChanged += table.MarkDataDirty;
            columns.Add(new BGTableEntitiesColumn(Meta, columnEntityIdWithMenu));

            //selection
            columns.Add(new BGTableEntitiesColumn(Meta, new BGEntitiesServiceColumn(BGEntitiesServiceColumn.SelectedId, BGTableEntities.SelectedColumnName)
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight,
                Tooltip = () => "Click or Click-And-Drag over this column to select/deselect rows ",
                Gui = (entity, context) => table.EntitySelection.ColumnGui(entity, context, context.ColumnIndex == context.ColumnsCount - 1)
            }));


            // Validation column
            columns.Add(new BGTableEntitiesColumn(Meta, new BGEntitiesServiceColumn(BGEntitiesServiceColumn.ValidId,BGTableEntities.ValidColumnName)
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight,
                IsHidden = () => !BGValidation.On,
                Tooltip = () => "This column shows if the row is valid or not",
                Gui = (entity, context) =>
                {
                    GUILayout.Label("", BGStyle.Cell, context.Options);
                    BGValidation.ShowEntityValid(entity.Id);
                }
            }));

            if (BGEditorPrefs.ShowPopupEditorColumn)
            {
                //popup editor
                columns.Add(new BGTableEntitiesColumn(Meta, new BGEntitiesServiceColumn(BGEntitiesServiceColumn.PopupEditorId,BGTableEntities.PopupEditorColumnName)
                {
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    Tooltip = () => "Click on button to open popup row editor",
                    Gui = (entity, context) =>
                    {
                        if (GUILayout.Button("f", context.Last ? BGStyle.CellButton : BGStyle.CellButtonLB, context.Options)) BGEntityEditWindow.OpenWindow(entity);
                    }
                }));
            }

            // index service column
            columns.Add(new BGTableEntitiesColumn(Meta, new BGEntitiesServiceColumn(BGEntitiesServiceColumn.IndexId, BGTableEntities.IndexColumnName)
            {
                IsServiceColumn = true,
                Tooltip = () => "Physical row index",
                GetWidth = () => Mathf.Max(BGEditorUtility.MinRowHeight, ("" + (Meta.CountEntities - 1)).Length * 10),
                Gui = (entity, context) => GUILayout.Label("" + entity.Index, context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.Cell : BGStyle.CellLB, context.Options)
            }));

            AddFieldsColumns(columns);

            if (!BGEditorPrefs.NoBackwardRelationNavigation) AddReverseRelationColumns(columns);

            if (dataProtectionUi.PaintEnabled)
            {
                // Paint row Delete rules
                columns.Add(new BGTableEntitiesColumn(Meta, new BGEntitiesServiceColumn(BGEntitiesServiceColumn.DeleteId,"D")
                {
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    Tooltip = () => "Paint row delete rules",
                    Gui = (entity, context) => dataProtectionUi.ProcessRowDelete(entity, context)
                }));
                // Paint row edit rules
                columns.Add(new BGTableEntitiesColumn(Meta, new BGEntitiesServiceColumn(BGEntitiesServiceColumn.DataProtectionEditId,"E")
                {
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    Tooltip = () => "Paint row edit rules",
                    Gui = (entity, context) => dataProtectionUi.ProcessRowEdit(entity, context)
                }));
            }
            else
            {
                // Del service column
                var deleteColumn = new BGEntitiesServiceColumn(BGEntitiesServiceColumn.DeleteId, BGTableEntities.DeleteColumnName)
                {
                    Tooltip = () => "Delete",
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    IsDisabled = e => table.deltaOn && dataProtectionUi.IsDeleteDisabled(e.MetaId, e.Id),
                    Gui = (entity, context) => 
                    {
                        if (table.deltaFilterOnWithRemoveState) GUI.enabled = true;
                        if (!GUILayout.Button("", table.deltaFilterOnWithRemoveState ? BGStyle.ButtonRevert : BGStyle.ButtonDelete, context.Options)) return;
                        
                        if (BGEditorPrefs.DisableDeleteWarning) table.Delete(entity);
                        else
                        {
                            var entityName = BGEditorUtility.GetEntityName(entity);
                            BGEditorUtility.Confirm("Are you sure you want to delete entity " +
                                                    (string.IsNullOrEmpty(entityName) ? "" : "[" + entityName + "]") +
                                                    "? (You can disable this popup under Settings->Preferences->Disable warning popup on entity deleting)", () => table.Delete(entity));
                        }
                        if (table.deltaFilterOnWithRemoveState) GUI.enabled = false;

                    }
                };
                columns.Add(new BGTableEntitiesColumn(Meta, deleteColumn));
            }

            return columns;
        }

        public void AddFieldsColumns(List<BGTableEntitiesColumn> columns)
        {
            var meta = Meta;
            var hidden = BGSettingsEditor.Model.GetHiddenFieldsList(meta.Id);

            //Fields
            meta.ForEachField(field =>
            {
                if (hidden != null && hidden.Contains(field.Id.ToString())) return;

                if (Meta.EmptyName && field is BGFieldEntityName) return;

                var editor = BGFieldManagerA.GetManager(field.GetType(), true);
                if (editor == null)
                {
                    Debug.Log(BGUtil.Format("Unable to find field editor for $ field type: field name is $", field.GetType(), field.Name));
                    return;
                }

                if (editor is BGFieldManagerWithButtonI editorWithButton) editorWithButton.ButtonTextProvider = BGButtonTextProviderFactory.GetButtonTextProvider(field);

                var fieldColumn = GetColumn(field, editor);
                AssignColumnWidthHandlers(fieldColumn, meta, field.Id);

                columns.Add(new BGTableEntitiesColumn(Meta, fieldColumn));
            });
        }

        private void AddReverseRelationColumns(List<BGTableEntitiesColumn> columns)
        {
            var meta = Meta;
            var hidden = BGSettingsEditor.Model.GetHiddenFieldsList(meta.Id);
            var relations = BGReverseRelationColumn.GetReverseRelations(meta, 
                f => hidden == null || !hidden.Contains(BGReverseRelationColumn.GetColumnId(f)));
            foreach (var relation in relations) 
                columns.Add(new BGTableEntitiesColumn(Meta, new BGReverseRelationColumn(meta, relation, table.Context, table.rowHighLighter)));
        }

        private BGTableView<BGEntity>.Column GetColumn(BGField field, BGFieldManagerA editor)
        {
            var res = GetColumnProvider?.Invoke(field, editor);
            if (res != null) return res;

            BGColumnField result;
            if (table.deltaOn)
                result = new BGColumnDelta(table.Context, field, editor, table.EntitySelection, dataProtectionUi, table.ShortCutsController,table.KeyboardNavigationProvider,
                    () => table.deltaFilterOnWithRemoveState,
                    () => table.deltaCurrentEntityIsAdded,
                    table.deltaMeta?.GetField(field.Id, false),
                    () => table.deltaCurrentEntity
                );
            else result = new BGColumnField(table.Context, field, editor, table.EntitySelection, dataProtectionUi, table.ShortCutsController, table.KeyboardNavigationProvider);

            result.rowHighLighter = table.rowHighLighter;
            return result;
        }

        public static void AssignColumnWidthHandlers(BGTableView<BGEntity>.Column fieldColumn, BGMetaEntity meta, BGId fieldId)
        {
            var columnWidth = BGSettingsEditor.Model.GetColumnWidth(meta.Id, fieldId);
            fieldColumn.GetWidth = () => columnWidth;
            fieldColumn.SetWidth = i =>
            {
                columnWidth = i;
                BGSettingsEditor.Model.SetColumnWidth(meta.Id, fieldId, i);
            };
        }

        private class BGColumnEntityIdWithMenuServiceColumn : BGColumnEntityIdWithMenu, BGEntitiesColumnI
        {
            public BGColumnEntityIdWithMenuServiceColumn(BGTableEntities table, BGMetaEntity meta, MenuOption[] menuOptions, bool supportDuplication) : base(table, meta, menuOptions, supportDuplication)
            {
                ColumnId = BGEntitiesServiceColumn.IdId.ToString();
            }
            public string ColumnId { get; }
        }
    }
}