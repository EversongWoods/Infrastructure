/*
<copyright file="BGFieldManagerCalcA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFieldManagerCalcA<T> : BGFieldManagerA
    {
        // public abstract BGCalcTypeCode TypeCode { get; }

        protected virtual BGCalcGraphTypeEnum ContextType => BGCalcGraphTypeEnum.CalculatedField;
        public override bool CanReceiveKeyboardFocus => false;


        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var calcField = (BGFieldCalcA<T>)field;

            var calcValue = calcField.GetStoredValue(entity.Index);

            var text = "";
            var tooltip = "";
            GUIStyle buttonStyle;
            T calculatedValue = default;
            try
            {
                calculatedValue = calcField[entity.Id];
                text = tooltip = GetValueText(calcField, calculatedValue);
                buttonStyle = BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, calcValue != null);
            }
            catch (Exception e)
            {
                var unitData = e.Data[BGCalcFlow.UnitExceptionKey] as string;
                text = e.Message;
                tooltip = "ERROR " + (unitData == null ? ":" : " at [" + unitData + "] unit: ") + e.Message;
                buttonStyle = fieldContext.Last ? BGStyle.CellButtonInvalid : BGStyle.CellButtonInvalidLB;
            }


            if (!GUILayout.Button(new GUIContent(text, tooltip), buttonStyle, fieldContext.Options)) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            BGEditorUtility.ResetKeyboardControl();

            var table = GetTable(entity, calcField);

            BGPopup.Popup("Edit", 340, 240, popup =>
            {
                BGEditorUtility.TabPanel("Value", () => { ShowValue(calculatedValue); });
                GUILayout.Space(4);
                BGEditorUtility.TabPanel("Graph", () =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        if (calcValue?.Graph != null)
                            if (BGEditorUtility.Button("Edit [" + calcValue.Graph.UnitsCount + " nodes]"))
                            {
                                //there was a issue in Unity 2022.2.5-2022.2.14, we need to close popup before opening another window
                                //https://issuetracker.unity3d.com/issues/editor-crash-on-guiview-oninputevent-when-calling-editorwindow-dot-createwindow-from-inside-ongui
                                popup.Close();
                                BGCalcWindow.OpenWindow(new BGCalcGraphViewContext(
                                    () => calcField.IsDeleted ? null : calcField.GetStoredValue(entity.Index).Graph,
                                    calcField.ResultCode, ContextType)
                                );
                                // BGEditorUtility.ExitGui();
                            }

                        // BGEditorUtility.Label("Graph");
                        if (calcValue?.Graph != null)
                        {
                            if (BGEditorUtility.Button("Delete", 50))
                            {
                                calcField.ClearValue(entity.Index);
                                calcValue = null;
                                table = GetTable(entity, calcField);
                                GUIUtility.ExitGUI();
                            }
                        }
                        else if (calcField.Graph != null)
                        {
                            BGEditorUtility.Label("[Inherited from field]");
                            if (BGEditorUtility.Button("Create", 50))
                            {
                                calcValue = new BGFieldCalcValue(field, entity)
                                {
                                    Graph = BGCalcGraph.NewGraph(calcField.ResultCode)
                                };
                                calcField.SetStoredValue(entity.Index, calcValue);
                                table = GetTable(entity, calcField);
                                GUIUtility.ExitGUI();
                            }
                        }
                        else
                        {
                            BGEditorUtility.Label("[None]");
                            if (BGEditorUtility.Button("Create", 50))
                            {
                                calcValue = new BGFieldCalcValue(field, entity)
                                {
                                    Graph = BGCalcGraph.NewGraph(calcField.ResultCode)
                                };
                                calcField.SetStoredValue(entity.Index, calcValue);
                                table = GetTable(entity, calcField);
                                GUIUtility.ExitGUI();
                            }
                        }
                        GUILayout.FlexibleSpace();
                    });
                });

                try
                {
                    table?.Gui();
                }
                catch (TableRebuildException e)
                {
                    table = GetTable(entity, calcField);
                    GUIUtility.ExitGUI();
                }
            });
        }

        protected virtual void ShowValue(T value)
        {
        }

        protected virtual string GetValueText(BGFieldCalcA<T> field, T calculatedValue) => calculatedValue == null ? "N/A" : calculatedValue.ToString();

        public override string SettingsToString(BGField field)
        {
            var fieldTyped = (BGFieldCalcA<T>)field;
            return fieldTyped.Graph == null ? "No graph" : "Graph";
        }

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var calcField = (BGFieldCalcA<T>)field;
                var table = GetTable(calcField);

                BGPopup2.Popup("Edit graph field settings", 300, 200, popup =>
                {
                    BeforeSettings(calcField);
                    BGEditorUtility.Horizontal(() =>
                    {
                        if (calcField.Graph != null)
                            if (BGEditorUtility.Button("Delete", 50))
                                BGEditorUtility.Confirm("Are you sure you want to delete a graph?", () => calcField.Graph = null);

                        BGEditorUtility.Label("Graph");
                        if (BGEditorUtility.Button(calcField.Graph == null ? "Create" : "Edit [" + calcField.Graph.UnitsCount + " nodes]"))
                        {
                            if (calcField.Graph == null)
                            {
                                calcField.Graph = BGCalcGraph.NewGraph(calcField.ResultCode);
                                table = GetTable(calcField);
                            }

                            //https://issuetracker.unity3d.com/issues/editor-crash-on-guiview-oninputevent-when-calling-editorwindow-dot-createwindow-from-inside-ongui
                            popup.Close();
                            BGCalcWindow.OpenWindow(new BGCalcGraphViewContext(() => calcField.IsDeleted ? null : calcField.Graph, calcField.ResultCode,
                                ContextType));
                            // BGEditorUtility.ExitGui();
                        }

                        if (calcField.Graph != null)
                            if (BGEditorUtility.Button(new GUIContent("Reload", "Close the graph window and press on this button to reload the graph." +
                                                                                "Reloading the graph can be required after database structure changes"), 60))
                            {
                                var data = calcField.Graph.ToBytes();
                                calcField.Graph.Clear();
                                calcField.Graph.FromBytes(new ArraySegment<byte>(data));
                            }
                    });

                    table?.Gui();
                });
            };
        }

        protected virtual void BeforeSettings(BGFieldCalcA<T> field){}

        private static bool throwException;

        private static BGCalcVariablesTable GetTable(BGFieldCalcA<T> calcField)
        {
            var graph = calcField.Graph;
            if (graph == null) return null;
            var table = new BGCalcVariablesTable(graph);
            return table;
        }

        private static BGCalcVariablesTable GetTable(BGEntity entity, BGFieldCalcA<T> calcField)
        {
            var usingOverrides = false;
            BGCalcGraph graph;
            var storedValue = calcField.GetStoredValue(entity.Index);
            if (storedValue != null)
            {
                if (storedValue.Graph == null)
                {
                    usingOverrides = true;
                    graph = calcField.Graph;
                }
                else return null;
            }
            else graph = calcField.Graph;


            if (graph == null) return null;
            var table = new BGCalcVariablesTable(graph);

            if (calcField.Graph != null)
            {
                var varsOwner = new BGVarsOwner();
                calcField.Graph.GetVars(true).CloneTo(varsOwner);
                table.Provider = () => varsOwner.GetVars().Variables.Where(v => v.IsPublic).ToList();

                var vars = table.Provider();
                var overridenValue = calcField.GetStoredValue(entity.Index);
                foreach (var calcVar in vars)
                {
                    if (overridenValue != null)
                    {
                        var overridenVar = overridenValue.GetVar(calcVar.Id);
                        if (overridenVar != null) calcVar.Value = overridenVar.Value;
                    }

                    calcVar.OnValueChange += () =>
                    {
                        var parentVar = calcField.Graph.GetVars().GetVar(calcVar.Id);
                        var calcValue = calcField.GetStoredValue(entity.Index);
                        if (Equals(parentVar.Value, calcVar.Value))
                        {
                            //no need for override
                            if (calcValue != null)
                            {
                                calcValue.RemoveVar(parentVar.Id);
                                if (calcValue.IsEmpty)
                                {
                                    calcField.ClearValue(entity.Index);
                                    throwException = true;
                                }
                            }
                        }
                        else
                        {
                            if (calcValue == null)
                            {
                                calcValue = new BGFieldCalcValue(calcField, entity);
                                calcField.SetStoredValue(entity.Index, calcValue);
                                throwException = true;
                            }

                            var overriden = calcValue.GetVar(parentVar.Id) ?? calcValue.AddVar(parentVar.Id);
                            overriden.Value = calcVar.Value;
                        }
                    };
                }

                table.Add(new BGTableView<BGCalcVar>.Column("R")
                {
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    Gui = (var, context) =>
                    {
                        GUILayout.Label("", BGStyle.Cell, context.Options);
                        var parentVar = calcField.Graph.GetVars(true).GetVar(var.Id);
                        var calcValue = calcField.GetStoredValue(entity.Index);
                        var disableGui = true;
                        if (calcValue != null)
                        {
                            var overridenVar = calcValue.GetVar(parentVar.Id);
                            if (overridenVar != null && !Equals(overridenVar.Value, parentVar.Value)) disableGui = false;
                        }

                        using (BGUsingEditor.DisableGUI(disableGui))
                        {
                            if (!GUI.Button(GUILayoutUtility.GetLastRect(), "", BGStyle.ButtonRevert)) return;
                        }

                        var.Value = parentVar.Value;
                        if (calcValue != null)
                        {
                            calcValue.RemoveVar(var.Id);
                            if (calcValue.IsEmpty) calcField.ClearValue(entity.Index);
                        }

                        BGEditorUtility.ExitGui();
                    }
                });
            }

            var valueColumn = table.FindColumn(column => string.Equals(column.Name, BGCalcVariablesTable.ValueColumnName));
            valueColumn.Gui = (v, viewContext) =>
            {
                if (throwException && BGEditorUtility.EventIsRepaint)
                {
                    throwException = false;
                    throw new TableRebuildException();
                }

                var calcValue = calcField.GetStoredValue(entity.Index);
                if (calcValue == null)
                {
                    if (usingOverrides) throw new TableRebuildException();
                    BGCalcVarEditorA.Get(v.TypeCode.TypeCode).Edit(v, viewContext);
                }
                else
                {
                    if (!usingOverrides) throw new TableRebuildException();
                    if (calcValue.Graph != null) throw new TableRebuildException();
                    BGCalcVarEditorA.Get(v.TypeCode.TypeCode).Edit(v, viewContext);
                }
            };

            return table;
        }

        private class TableRebuildException : Exception
        {
        }

        private class BGVarsOwner : BGCalcVarsOwnerI
        {
            private readonly BGCalcVarContainer container;

            public BGVarsOwner()
            {
                container = new BGCalcVarContainer(this);
            }

            public BGCalcVarContainer GetVars(bool createIfMissing = false)
            {
                return container;
            }

            public void OnVarsChange()
            {
            }
        }
    }
}