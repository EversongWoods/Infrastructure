/*
<copyright file="BGTableEntitiesBatchToolbar.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableEntitiesBatchToolbar : BGTableEntitiesToolbarA
    {
        private readonly GUIContent onAddContent;
        private readonly BGDataProtectionUI dataProtectionUi;
        private readonly GUIContent toolsContent = new GUIContent("", "Utility tools");

        private static List<BGEntityTool> tools;

        private static List<BGEntityTool> Tools
        {
            get
            {
                if (tools != null) return tools;
                tools = new List<BGEntityTool>();
                var toolTypes = BGUtil.GetAllSubTypes(typeof(BGEntityTool));
                foreach (var toolType in toolTypes)
                    try
                    {
                        var tool = Activator.CreateInstance(toolType) as BGEntityTool;
                        if (tool == null) continue;
                        tools.Add(tool);
                    }
                    catch
                    {
                        //ignore
                    }

                return tools;
            }
        }

        public BGTableEntitiesBatchToolbar(BGTableEntities table) : base(table, BGSettingsEditor.Model.TBBatchFolded)
        {
            onAddContent = new GUIContent("", Meta.IsManagingItsOwnEntities
                ? "This meta does not support manual rows adding"
                : "Press to add a new row");
            dataProtectionUi = table.DataProtectionUi;
        }

        protected override void MyGui()
        {
            using (BGUsingEditor.DisableGUI(Meta.IsManagingItsOwnEntities || dataProtectionUi.IsAddDisabled(Meta.Id) || table.AddingDisabled))
            {
                if (GUILayout.Button(Meta.IsManagingItsOwnEntities ? new GUIContent("", "This meta does not support manual rows adding") : onAddContent, BGStyle.ButtonAdd))
                    BGEditorUtility.CatchException(() =>
                    {
                        table.AddEntity();
                        table.AfterAdding();
                    });
            }


            using (BGUsingEditor.DisableGUI(dataProtectionUi.PaintEnabled))
            {
                // BGEditorUtility.Assign(ref toolsContent, () => new GUIContent("", "Utility tools"));
                if (GUILayout.Button(toolsContent, BGStyle.Tools, BGEditorUtility.OptionsToolBarButton))
                {
                    var mousePos = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
                    var menu = new GenericMenu();

                    //batch insert
                    if (table.BatchNotAllowed || (table.deltaOn && dataProtectionUi.IsAddDisabled(Meta.Id))) menu.AddDisabledItem(new GUIContent("Batch insert"));
                    else
                    {
                        menu.AddItem(new GUIContent("Batch insert"), false, () =>
                        {
                            var rowsNumber = 1;
                            var atRow = Meta.CountEntities;
                            var generateName = false;
                            BGPopup.Popup("Batch insert", 300, 105, popup =>
                            {
                                rowsNumber = EditorGUILayout.IntField("Insert (number of rows)", rowsNumber, BGStyle.Editor_textField);
                                atRow = EditorGUILayout.IntField("At row (0" + (Meta.CountEntities > 0 ? "-" + Meta.CountEntities : "") + ")", atRow, BGStyle.Editor_textField);
                                using (BGUsingEditor.DisableGUI(Meta.EmptyName))
                                {
                                    generateName = EditorGUILayout.Toggle("Generate names", generateName, BGStyle.Editor_toggle);
                                }

                                if (BGEditorUtility.Button("Insert", 100))
                                {
                                    popup.CloseIf(rowsNumber < 1, "Invalid number of rows $. It should be more than 0", rowsNumber);
                                    popup.CloseIf(atRow < 0 || atRow > Meta.CountEntities,
                                        "Invalid 'At row position' parameter $. It should be more or equal to 0 and less or equal than total number of rows", atRow);

                                    //add entities
                                    var count = Meta.CountEntities;
                                    for (var i = 0; i < rowsNumber; i++)
                                    {
                                        var entity = table.NewEntity();
                                        if (generateName) entity.Name = BGEditorUtility.GenerateEntityName(Meta);
                                    }

                                    if (atRow != count)
                                        //change places
                                        Meta.MoveEntities(count, atRow, rowsNumber);

                                    popup.Close();
                                    table.MarkDataDirty();
                                }
                            }, null, () => mousePos);
                        });
                    }

                    //batch delete
                    if (table.BatchNotAllowed) menu.AddDisabledItem(new GUIContent("Batch delete"));
                    else
                    {
                        menu.AddItem(new GUIContent("Batch delete"), false, () =>
                        {
                            var startRow = 0;
                            var endRow = 0;
                            BGPopup.Popup("Batch delete", 300, 105, popup =>
                            {
                                startRow = EditorGUILayout.IntField("Start row (0" + (Meta.CountEntities > 1 ? "-" + (Meta.CountEntities - 1) : "") + ")", startRow,
                                    BGStyle.Editor_textField);
                                endRow = EditorGUILayout.IntField("End row (0" + (Meta.CountEntities > 1 ? "-" + (Meta.CountEntities - 1) : "") + ")", endRow, BGStyle.Editor_textField);
                                if (!BGEditorUtility.Button("Delete", 100)) return;

                                //Delete!
                                popup.CloseIf(startRow < 0, "Invalid startRow $. It should be more than 0", startRow);
                                popup.CloseIf(startRow >= Meta.CountEntities, "Invalid startRow $. It should be less than total number of rows $", startRow, Meta.CountEntities);
                                popup.CloseIf(endRow < 0, "Invalid endRow $. It should be more than 0", endRow);
                                popup.CloseIf(endRow >= Meta.CountEntities, "Invalid endRow $. It should be less than total number of rows $", endRow, Meta.CountEntities);
                                popup.CloseIf(startRow > endRow, "StartRow should be less or equal to endRow");

                                var entities = new HashSet<BGEntity>();
                                table.GetRowsForBatchDelete(startRow, endRow, entities);
                                Meta.DeleteEntities(entities);
                                table.EntitySelection.Update();
                                popup.Close();
                                table.MarkDataDirty();
                                table.MarkFilterDirty();
                            }, null, () => mousePos);
                        });
                    }

                    //batch change
                    if (table.BatchNotAllowed) menu.AddDisabledItem(new GUIContent("Batch update"));
                    else menu.AddItem(new GUIContent("Batch update"), false, BGBatchUpdateWindow.OpenBatchUpdateWindow);

                    //batch copy
                    if (table.BatchNotAllowed) menu.AddDisabledItem(new GUIContent("Batch copy"));
                    else menu.AddItem(new GUIContent("Batch copy"), false, BGBatchCopyWindow.OpenBatchCopyWindow);

                    //sort rows
                    menu.AddItem(new GUIContent("Sort rows"), false, BGSortRowsWindow.OpenSortRowsWindow);

                    //add user extensions
                    BGEditorUtility.AddMenuItems<BGMenuItemMeta, BGMetaEntity>(menu, true, Meta);


                    menu.AddSeparator("");
                    foreach (var tool in Tools)
                    {
                        var tool1 = tool;
                        if (tool1.IsEnabled(Meta)) menu.AddItem(new GUIContent(tool1.Title, tool1.Description), false, data => tool1.Open(table.EntitySelection, Meta, table.Owner, mousePos), null);
                        else menu.AddDisabledItem(new GUIContent(tool1.Title));
                    }

                    menu.ShowAsContext();
                }
            }

            using (BGUsingEditor.DisableGUI(table.SettingsNotAllowed)) table.SettingsGui.Gui();


            if (!BGValidation.On && table.OnlyNotValid)
            {
                table.OnlyNotValid = false;
                table.MarkDataDirty();
            }

            using (BGUsingEditor.DisableGUI(!BGValidation.On))
            {
                if (GUILayout.Button(new GUIContent("", BGValidation.On ? "Only not valid entities are shown" : "Turn on validation to enable this filter"),
                        table.OnlyNotValid ? BGStyle.NotValidOnlyOn : BGStyle.NotValidOnly, BGEditorUtility.OptionsToolBarButton))
                {
                    table.OnlyNotValid = !table.OnlyNotValid;
                    table.MarkDataDirty();
                }
            }


            if (GUILayout.Button(new GUIContent("", "Enable/disable filter"), table.FilterEnabled ? BGStyle.FilterOn : BGStyle.Filter, BGEditorUtility.OptionsToolBarButton))
            {
                table.FilterEnabled = !table.FilterEnabled;
                BGSettingsEditor.Model.SetFilterEnabled(Meta.Id, table.FilterEnabled);
                table.EntityFilter.MarkDataDirty();
                table.MarkDataDirty();
            }

            using (BGUsingEditor.DisableGUI(dataProtectionUi.PaintEnabled)) table.ShortCutsController?.Gui();
        }

        protected override void SetFolded(bool value)
        {
            BGSettingsEditor.Model.TBBatchFolded = value;
            BGSettingsEditor.FireChange();
        }
    }
}