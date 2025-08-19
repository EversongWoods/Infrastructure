/*
<copyright file="BGCalcVariablesGraphTable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcVariablesGraphTable : BGCalcVariablesTable
    {
        public BGCalcVariablesGraphTable(BGCalcGraph graph) : base(graph)
        {
            name = "Variables";
            Provider = () => graph.GetVars(true).Variables;

            OnAdd = () =>
            {
                var typeCodes = BGCalcTypeCodeRegistry.TypeCodes.Where(c => c.SupportDefaultValue);
                var typeCodesArray = typeCodes.ToArray();
                var namesArray = typeCodes.Select(c => c.Name).ToArray();
                var namesIndex = 0;
                var newName = "";
                var addHandler = BGCalcVarEditorA.Get(typeCodesArray[namesIndex].TypeCode)?.VarAddHandler;

                var enumTypeAsString = "";
                BGPopup.Popup("Add a var", 400, 120, popup =>
                {
                    //base parameters
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.Label("Var type", BGStyle.Editor_label);
                        var newNamesIndex = EditorGUILayout.Popup(namesIndex, namesArray, BGStyle.Editor_MiniPopup);
                        if (newNamesIndex != namesIndex)
                        {
                            namesIndex = newNamesIndex;
                            addHandler = BGCalcVarEditorA.Get(typeCodesArray[namesIndex].TypeCode)?.VarAddHandler;
                        }
                    });
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.Label("Var name", BGStyle.Editor_label);
                        newName = EditorGUILayout.TextField(newName, BGStyle.Editor_textField);
                    });

                    //custom
                    addHandler?.Gui();

                    //action!!!
                    if (!BGEditorUtility.Button("Add a variable")) return;

                    //base checks
                    BGCalcTypeCode typeCode = null;
                    if (BGEditorUtility.ShowInfo(string.IsNullOrEmpty(newName), "Name can not be empty")) return;
                    if (BGEditorUtility.ShowInfo(graph.GetVars(true).GetVar(newName) != null, $"Name should be unique. Var with such name '{newName}' already exists")) return;


                    BGEditorUtility.CatchException(() =>
                    {
                        if (addHandler != null) addHandler.Create(graph, newName);
                        else BGCalcVar.Create(graph, newName, typeCode ?? typeCodesArray[namesIndex]);

                        MarkDirtyRepaint?.Invoke();
                        popup.Close();
                    });
                });
            };
        }

        protected override void AddColumns()
        {
            //allow delete
            Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, v => "", v =>
            {
                BGEditorUtility.Confirm($"Are you sure you want to delete {v.Name} variable?", () =>
                {
                    OnBeforeVarDelete?.Invoke(v);
                    graph.GetVars(true).RemoveVar(v.Id);
                });
            })
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight
            });

            AddColumnName();
            AddColumnType();
            AddColumnPublic();
            AddColumnValue();


            //allow rename
            var nameColumn = (ColumnString)FindColumn(column => column.Name == "Name");
            nameColumn.Setter = (v, s) =>
            {
                try
                {
                    v.Name = s;
                }
                catch (Exception e)
                {
                    BGEditorUtility.ShowInfo(true, e.Message);
                }
            };
        }
    }
}