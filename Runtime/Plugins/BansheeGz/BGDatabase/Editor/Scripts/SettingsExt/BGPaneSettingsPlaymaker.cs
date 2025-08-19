/*
<copyright file="BGPaneSettingsPlaymaker.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneSettingsPlaymaker : BGVerticalPane, BGSettingsViewI
    {
        public int Order => 11;

        public string Name => "Playmaker";


        private BGScrollView.DefaultScrollView scrollView;

        public BGPaneSettingsPlaymaker()
        {
            var table = GetMethodsTable();
            scrollView = new BGScrollView.DefaultScrollView(() =>
            {
                //================================================================================================
                //                                              Go classes
                //================================================================================================
                GUILayout.Space(8);
                var model = BGSettingsEditor.Model.CodeGenPlaymaker;
                BGPaneSettingsCodeGen.EditSettings(
                    "Playmaker Actions",
                    model, () =>
                    {
                        BGPaneSettingsCodeGen.EditSourceFile(model.SourceFile, s => model.SourceFile = s);
                        BGSettingsEditor.TextField(new GUIContent("Action Category", "Action category for Playmaker's Actions Browser"), model.ActionCategory, s => model.ActionCategory = s);
                    },
                    () =>
                    {
                        if (string.Equals(model.GeneratorClass, BGSettingsEditorModel.DefaultPlaymakerActionsGenerator)) return;
                        model.GeneratorClass = BGSettingsEditorModel.DefaultPlaymakerActionsGenerator;
                        BGSettingsEditor.FireChange();
                    });

                BGEditorUtility.TabPanel("Settings", () =>
                {
                    table.Gui();
                });
            });

            Add(new DefaultView(() => scrollView.Gui()));
        }

        private BGCodeGenMethodsTable<CodeGenMethodPlaymaker> GetMethodsTable()
        {
            var methods = new List<CodeGenMethodPlaymaker>
            {
                NewMethod(
                    "GetById", "Generate actions, which allow to get entity fields by it's id", () => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateGetById,
                    v => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateGetById = v,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIdOnEnterStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIdOnEnterEnd,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIdResetStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIdResetEnd,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIdOnEnterStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIdOnEnterEnd = s,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIdResetStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIdResetEnd = s
                ),
                NewMethod(
                    "GetByIndex", "Generate actions, which allow to get entity fields by it's index", () => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateGetByIndex,
                    v => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateGetByIndex = v,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIndexOnEnterStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIndexOnEnterEnd,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIndexResetStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIndexResetEnd,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIndexOnEnterStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIndexOnEnterEnd = s,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIndexResetStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByIndexResetEnd = s
                ),
                NewMethod(
                    "GetByName", "Generate actions, which allow to get entity fields by it's name", () => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateGetByName,
                    v => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateGetByName = v,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByNameOnEnterStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByNameOnEnterEnd,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByNameResetStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByNameResetEnd,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByNameOnEnterStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByNameOnEnterEnd = s,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByNameResetStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCGetByNameResetEnd = s
                ),
                NewMethod(
                    "SetById", "Generate actions, which allow to Set entity fields by it's id", () => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateSetById,
                    v => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateSetById = v,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIdOnEnterStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIdOnEnterEnd,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIdResetStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIdResetEnd,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIdOnEnterStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIdOnEnterEnd = s,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIdResetStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIdResetEnd = s
                ),
                NewMethod(
                    "SetByIndex", "Generate actions, which allow to Set entity fields by it's index", () => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateSetByIndex,
                    v => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateSetByIndex = v,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIndexOnEnterStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIndexOnEnterEnd,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIndexResetStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIndexResetEnd,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIndexOnEnterStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIndexOnEnterEnd = s,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIndexResetStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByIndexResetEnd = s
                ),
                NewMethod(
                    "SetByName", "Generate actions, which allow to Set entity fields by it's name", () => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateSetByName,
                    v => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateSetByName = v,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByNameOnEnterStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByNameOnEnterEnd,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByNameResetStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByNameResetEnd,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByNameOnEnterStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByNameOnEnterEnd = s,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByNameResetStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCSetByNameResetEnd = s
                ),
                NewMethod(
                    "Count", "Generate actions, which allow to count the number of rows", () => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateCount,
                    v => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateCount = v,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCCountOnEnterStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCCountOnEnterEnd,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCCountResetStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCCountResetEnd,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCCountOnEnterStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCCountOnEnterEnd = s,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCCountResetStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCCountResetEnd = s
                ),
                NewMethod(
                    "Create", "Generate actions, which allow to Create new rows", () => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateCreate,
                    v => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateCreate = v,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCCreateOnEnterStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCCreateOnEnterEnd,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCCreateResetStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCCreateResetEnd,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCCreateOnEnterStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCCreateOnEnterEnd = s,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCCreateResetStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCCreateResetEnd = s
                ),
                NewMethod(
                    "Delete", "Generate actions, which allow to delete rows by index", () => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateDelete,
                    v => BGSettingsEditor.Model.CodeGenPlaymaker.GenerateDelete = v,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCDeleteOnEnterStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCDeleteOnEnterEnd,
                    () => BGSettingsEditor.Model.CodeGenPlaymaker.CCDeleteResetStart, () => BGSettingsEditor.Model.CodeGenPlaymaker.CCDeleteResetEnd,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCDeleteOnEnterStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCDeleteOnEnterEnd = s,
                    s => BGSettingsEditor.Model.CodeGenPlaymaker.CCDeleteResetStart = s, s => BGSettingsEditor.Model.CodeGenPlaymaker.CCDeleteResetEnd = s
                )
            };
            var table = new BGCodeGenMethodsTable<CodeGenMethodPlaymaker>(() => methods);


            table.Add(new CustomCodeColumn("Before Enter", m => m.customEnterBeforeGet(), (m, s) => m.customEnterBeforeSet(s)));
            table.Add(new CustomCodeColumn("After Enter", m => m.customEnterAfterGet(), (m, s) => m.customEnterAfterSet(s)));
            table.Add(new CustomCodeColumn("Before Reset", m => m.customResetBeforeGet(), (m, s) => m.customResetBeforeSet(s)));
            table.Add(new CustomCodeColumn("After Reset", m => m.customResetAfterGet(), (m, s) => m.customResetAfterSet(s)));

            return table;
        }

        private CodeGenMethodPlaymaker NewMethod(string name, string tooltip, Func<bool> isEnabled, Action<bool> setEnabled,
            Func<string> customEnterBeforeGet, Func<string> customEnterAfterGet,
            Func<string> customResetBeforeGet, Func<string> customResetAfterGet,
            Action<string> customEnterBeforeSet, Action<string> customEnterAfterSet,
            Action<string> customResetBeforeSet, Action<string> customResetAfterSet
        )
        {
            return new CodeGenMethodPlaymaker(name, isEnabled, b =>
                {
                    setEnabled(b);
                    BGSettingsEditor.FireChange();
                },
                customEnterBeforeGet, customEnterAfterGet, customResetBeforeGet, customResetAfterGet,
                customEnterBeforeSet, customEnterAfterSet, customResetBeforeSet, customResetAfterSet
            )
            {
                tooltip = tooltip
            };
        }

        private class CustomCodeColumn : BGTableView<CodeGenMethodPlaymaker>.Column
        {
            public CustomCodeColumn(string name, Func<CodeGenMethodPlaymaker, string> valGetter, Action<CodeGenMethodPlaymaker, string> valSetter) : base(name)
            {
                GetWidth = () => 160;
                Gui = (model, context) =>
                {
                    var message = valGetter(model);
                    var style = context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.CellButton : BGStyle.CellButtonLB;
                    if (!GUILayout.Button(message, style, context.Options)) return;

                    BGPopup.Popup("", 600, 300, popup =>
                    {
                        var newMessage = EditorGUILayout.TextArea(message, new GUIStyle(BGStyle.Editor_textArea) { stretchHeight = true, stretchWidth = true });
                        if (string.Equals(newMessage, message)) return;

                        valSetter(model, newMessage);
                        BGSettingsEditor.FireChange();
                    });
                };
            }
        }

        private class CodeGenMethodPlaymaker : BGCodeGenMethodModel
        {
            public readonly Func<string> customEnterBeforeGet;
            public readonly Func<string> customEnterAfterGet;
            public readonly Func<string> customResetBeforeGet;
            public readonly Func<string> customResetAfterGet;

            public readonly Action<string> customEnterBeforeSet;
            public readonly Action<string> customEnterAfterSet;
            public readonly Action<string> customResetBeforeSet;
            public readonly Action<string> customResetAfterSet;

            public CodeGenMethodPlaymaker(string name, Func<bool> isEnabled, Action<bool> enabled,
                Func<string> customEnterBeforeGet, Func<string> customEnterAfterGet, Func<string> customResetBeforeGet, Func<string> customResetAfterGet,
                Action<string> customEnterBeforeSet, Action<string> customEnterAfterSet, Action<string> customResetBeforeSet, Action<string> customResetAfterSet
            ) : base(name, isEnabled, enabled)
            {
                this.customEnterBeforeGet = customEnterBeforeGet;
                this.customEnterAfterGet = customEnterAfterGet;
                this.customResetBeforeGet = customResetBeforeGet;
                this.customResetAfterGet = customResetAfterGet;

                this.customEnterBeforeSet = customEnterBeforeSet;
                this.customEnterAfterSet = customEnterAfterSet;
                this.customResetBeforeSet = customResetBeforeSet;
                this.customResetAfterSet = customResetAfterSet;
            }
        }
    }
}