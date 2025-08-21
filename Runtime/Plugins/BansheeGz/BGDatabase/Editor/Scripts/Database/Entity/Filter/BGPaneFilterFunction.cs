/*
<copyright file="BGPaneFilterFunction.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneFilterFunction : BGPaneFilterFunctionA
    {
        private GUIStyle errorStyle;

        private readonly BGFilterFunction function;

        public BGPaneFilterFunction(BGFilterFunction function)
        {
            this.function = function;
        }

        public override void Gui()
        {
            errorStyle = BGEditorUtility.Assign(ref errorStyle, () => new GUIStyle { normal = { textColor = Color.red } });

            BGEditorUtility.Vertical(BGStyle.Pane, () =>
            {
                BGEditorUtility.Horizontal(() =>
                {
                    var error = function.Error;
                    if (error != null) GUILayout.Label(error, errorStyle);

                    GUILayout.FlexibleSpace();
                    if (GUILayout.Button("Delete Function", BGStyle.Button))
                    {
                        function.Parent.Remove(function);
                        OnDelete(function);
                    }
                });


                var meta = BGRepo.I.GetMeta(function.Root.MetaId);
                var field = meta.GetField(function.FieldId, false);

                using (BGUsingEditor.LabelWidth(80))
                {
                    //field
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Field", 80);
                        if (GUILayout.Button(field == null ? "None" : field.Name, field == null ? BGStyle.ButtonError : BGStyle.Button))
                        {
                            var listView = new BGFBFieldsList(meta, field == null ? null : new BGDBField.FieldPath(field, null));
                            listView.OnSelect = f =>
                            {
                                if (f == null) function.FieldId = BGId.Empty;
                                else
                                {
                                    var newField = f.TargetField;
                                    function.FieldId = newField.Id;
                                    if (function.Operator != null && !function.Operator.Support(newField)) function.Operator = null;
                                }

                                listView.Close();
                            };
                            BGPopup.Popup("Choose a field", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                        }
                    });

                    if (!function.FieldId.IsEmpty && meta.HasField(function.FieldId))
                    {
                        var operators = BGFilterOperatorA.GetOperators(meta.GetField(function.FieldId));
                        var operatorIndex = function.Operator == null ? 0 : operators.FindIndex(o => o.Equals(function.Operator)) + 1;
                        var operatorNames = operators.ConvertAll(o => o.Name);
                        operatorNames.Insert(0, "None");

                        var newIndex = EditorGUILayout.Popup("Operator", operatorIndex, operatorNames.ToArray(), BGStyle.Editor_MiniPopup);
                        if (newIndex != operatorIndex) function.Operator = newIndex == 0 ? null : BGFilterOperatorA.Create(operators[newIndex - 1].GetType());
                    }

                    if (!function.FieldId.IsEmpty && function.Operator != null) function.Operator.Gui(function);

                    if (function.Operator != null && function.Operator.Description != null) BGEditorUtility.HelpBox(function.Operator.Description, MessageType.Info);
                }
            });
        }
    }
}