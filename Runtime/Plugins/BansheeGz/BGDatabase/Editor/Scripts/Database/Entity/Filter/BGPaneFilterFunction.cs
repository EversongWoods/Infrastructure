/*
<copyright file="BGPaneFilterFunction.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneFilterFunction : BGPaneFilterFunctionA
    {
        private List<BGField> fields = new List<BGField>();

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
                using (BGUsingEditor.LabelWidth(80))
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        meta.FindFields(fields);

                        var fieldIndex = fields.FindIndex(f => f.Id == function.FieldId) + 1;
                        var fieldNames = fields.ConvertAll(f => f.Name);
                        fieldNames.Insert(0, "None");
                        var newIndex = EditorGUILayout.Popup("Field", fieldIndex, fieldNames.ToArray(), BGStyle.Editor_MiniPopup);

                        if (newIndex != fieldIndex)
                        {
                            if (newIndex == 0) function.FieldId = BGId.Empty;
                            else
                            {
                                var newField = fields[newIndex - 1];
                                function.FieldId = newField.Id;
                                if (function.Operator != null && !function.Operator.Support(newField)) function.Operator = null;
                            }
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