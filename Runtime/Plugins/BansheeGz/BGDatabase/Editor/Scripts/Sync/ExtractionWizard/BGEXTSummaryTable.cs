/*
<copyright file="BGEXTSummaryTable.cs" company="Origine">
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
    public class BGEXTSummaryTable : BGTableView<BGEXTSyncTable>
    {
        private readonly BGSyncDataStructure structure;
        private readonly List<BGEXTSyncTable> list;
        private readonly BGEXTFlattenSummaryView flattenView;
        private BGEXTSyncTable currentTable;

        private float numberWidth = 30;
        private float sheetNameWidth = 130;
        private float metaNameWidth = 130;
        private float statusWidth = 260;
        private float disabledWidth = 60;
        private float fieldDetailsWidth = 120;

        private bool invalidOnly;

        private bool isFlattenView;
        private string filter;

        public BGEXTSummaryTable(BGSyncDataStructure structure, List<BGEXTSyncTable> list) : base($"Summary [{list.Count}]", null)
        {
            this.structure = structure;
            this.list = list;
            this.flattenView = new BGEXTFlattenSummaryView(this);
            HeightProvider = () => (int)(BGImportStructureWizard.I.position.height - BGImportStructureWizard.ButtonHeight * 2 - BGEditorUtility.MinRowHeight * 2);
            SwitchTo(false);

            Provider = ProviderFunc;

            Add(new ColumnString("#", table => "" + CurrentRow)
            {
                GetWidth = () => numberWidth,
                SetWidth = f => numberWidth = f
            });
            Add(new ColumnString("Sheet name", table => table.Meta.sheetName)
            {
                GetWidth = () => sheetNameWidth,
                SetWidth = f => sheetNameWidth = f
            });
            Add(new Column("Meta name")
            {
                Gui = (table, context) =>
                {
                    table.Meta.metaName = EditorGUILayout.TextField(table.Meta.metaName, BGStyle.CellLB, context.Options);
                    if (!table.Meta.disabled && !string.Equals(table.Meta.sheetName, table.Meta.metaName) && BGEditorUtility.EventIsRepaint)
                    {
                        GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), BGEXTSyncTable.CustomNameHighlight, new Rect(0, 0, 1, 1));
                    }
                },
                GetWidth = () => metaNameWidth,
                SetWidth = f => metaNameWidth = f,
                IsDisabled = table => table.Meta.disabled
            });
            Add(new ColumnWithButton("R", () => BGStyle.ButtonRevert, table => "", table =>
            {
                table.Meta.metaName = table.Meta.sheetName;
                BGEditorUtility.ResetHotControl();
            })
            {
                GetWidth = () => BGEditorUtility.MinRowHeight,
                Tooltip = () => "Revert meta name to default value (sheet name)",
                IsDisabled = table => table.Meta.metaName == table.Meta.sheetName
            });

            Add(new ColumnBool("Ignored", table => table.Meta.disabled, (table, b) =>
            {
                table.Meta.SetDisabled(b);
                if (table.Meta.DisabledConfig != null) BGSettingsEditor.FireChange();
            })
            {
                GetWidth = () => disabledWidth,
                SetWidth = f => disabledWidth = f
            });
            Add(new Column("Status")
            {
                Gui = (table, context) =>
                {
                    if (table.Meta.disabled) GUILayout.Label("Disabled", BGStyle.CellLB, context.Options);
                    else
                    {
                        var error = table.Meta.ErrorIncludingFields;
                        if (error != null)
                        {
                            var fixedError = error.StartsWith("Error", StringComparison.OrdinalIgnoreCase) ? error : "Error " + error;
                            GUILayout.Label(new GUIContent(fixedError, fixedError), new GUIStyle(BGStyle.CellLB) { normal = { textColor = BGEXTSyncTable.RedHighlightColor } }, context.Options);
                        }
                        else
                        {
                            var existing = BGRepo.I.HasMeta(table.Meta.metaName);
                            GUILayout.Label("Ok (" + (existing ? "Existing" : "New") + ")",
                                new GUIStyle(BGStyle.CellLB) { normal = { textColor = existing ? BGEXTSyncTable.GreenHighlightColor : BGEXTSyncTable.BlueHighlightColor } }, context.Options);
                        }
                    }
                },
                GetWidth = () => statusWidth,
                SetWidth = f => statusWidth = f,
                IsDisabled = table => table.Meta.disabled
            });
            Add(new Column("I")
            {
                Gui = (table, context) =>
                {
                    var numberOfIgnoredFields = table.Meta.fields.Count(data => data.disabled);
                    GUILayout.Label(numberOfIgnoredFields > 0 ? "" + numberOfIgnoredFields : "", BGStyle.CellLB, context.Options);
                    if (!table.Meta.disabled && numberOfIgnoredFields > 0 && BGEditorUtility.EventIsRepaint)
                    {
                        GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), BGEXTSyncTable.CustomNameHighlight, new Rect(0, 0, 1, 1));
                    }
                },
                GetWidth = () => 30,
                Tooltip = () => "Number of ignored fields",
                IsDisabled = table => table.Meta.disabled
            });
            Add(new Column("O")
            {
                Gui = (table, context) =>
                {
                    var overrideFields = table.Meta.fields.Count(data => data.headerName != data.fieldName);
                    GUILayout.Label((overrideFields > 0) ? "" + overrideFields : "", BGStyle.CellLB, context.Options);
                    if (!table.Meta.disabled && overrideFields > 0 && BGEditorUtility.EventIsRepaint)
                    {
                        GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), BGEXTSyncTable.CustomNameHighlight, new Rect(0, 0, 1, 1));
                    }
                },
                GetWidth = () => 30,
                Tooltip = () => "Number of fields with name being overridden",
                IsDisabled = table => table.Meta.disabled
            });

            Add(new ColumnWithButton("Fields details", () => BGStyle.CellButton, table => $"View fields [{table.Meta.fields.Count}]", table =>
            {
                currentTable = table;
                BGEditorUtility.ResetHotControl();
                GUIUtility.ExitGUI();
            })
            {
                GetWidth = () => fieldDetailsWidth,
                SetWidth = f => fieldDetailsWidth = f
            });
        }

        private List<BGEXTSyncTable> ProviderFunc()
        {
            var result = list;
            if (!string.IsNullOrEmpty(filter))
                result = result.Where(table =>
                {
                    var metaData = table.Meta;
                    if (CheckFilter(metaData.metaName) || CheckFilter(metaData.sheetName)) return true;
                    foreach (var fieldData in metaData.fields)
                    {
                        if (CheckFilter(fieldData.fieldName) || CheckFilter(fieldData.headerName)) return true;
                    }

                    return false;
                }).ToList();
            if (!invalidOnly) return result;
            return result.Where(table => table.Meta.ErrorIncludingFields != null).ToList();
        }

        private bool CheckFilter(string toCheck) => toCheck?.IndexOf(filter, StringComparison.Ordinal) != -1;

        private void TopHeader()
        {
            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                if (!isFlattenView && currentTable != null && BGEditorUtility.Button("<< Back to summary"))
                {
                    currentTable = null;
                    GUIUtility.ExitGUI();
                }

                var errors = structure.ErrorsCount;
                GUILayout.Label("Status:", BGStyle.Editor_label);
                if (errors == 0) GUILayout.Label("Ok", BGEXTSyncTable.GreenStyle);
                else GUILayout.Label("" + errors + " error(s)", BGEXTSyncTable.RedStyle);

                if (isFlattenView || currentTable == null)
                {
                    BGEditorUtility.Toggle(new GUIContent("Flattened view", "In flattened view, all tables with their fields are shown on the same page"), isFlattenView, SwitchTo);

                    using (BGUsingEditor.DisableGUI(errors == 0))
                    {
                        if (errors == 0 && invalidOnly) invalidOnly = false;
                        BGEditorUtility.Toggle("Invalid only", invalidOnly, b =>
                        {
                            invalidOnly = b;
                            BGEditorUtility.ExitGui();
                        });
                    }

                    BGEditorUtility.Label("Filter");
                    filter = GUILayout.TextField(filter, BGStyle.Editor_textField, GUILayout.Width(80));

                    var filterHasValue = !string.IsNullOrEmpty(filter);
                    using (BGUsingEditor.DisableGUI(!filterHasValue))
                    {
                        if (GUILayout.Button("", filterHasValue ? BGStyle.ButtonClearFilterActive : BGStyle.ButtonClearFilter, GUILayout.Width(21))) filter = "";
                    }

                    if (errors > 0)
                    {
                        GUILayout.Label("Fix all errors to proceed ", BGStyle.Attention, GUILayout.Width(155));
                        if (BGEditorUtility.Button("Run auto correction") && BGEditorUtility.Confirm("Auto correction tool will try to fix the errors automatically. Are you sure you want to run it?"))
                        {
                            // BGEditorUtility.ShowInfo("This is WIP");
                            // return;
                            new BGEXTAutoCorrectionTool(BGRepo.I, structure).Fix();
                        }
                    }
                }

                GUILayout.FlexibleSpace();
            });
        }

        private void SwitchTo(bool value)
        {
            isFlattenView = value;
            if (isFlattenView)
            {
                foreach (var table in list) table.HeightProvider = null;
            }
            else
            {
                foreach (var table in list) table.HeightProvider = HeightProvider;
            }

            BGImportStructureWizard.I.Repaint();
        }

        public override void Gui()
        {
            TopHeader();
            if (isFlattenView) flattenView.Gui();
            else
            {
                if (currentTable == null) base.Gui();
                else currentTable.Gui();
            }
        }
    }
}