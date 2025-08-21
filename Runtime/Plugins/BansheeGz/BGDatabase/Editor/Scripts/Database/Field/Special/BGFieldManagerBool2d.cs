using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerBool2d : BGFieldManagerA
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var fieldTyped = (BGFieldBool2d)field;
            var value = fieldTyped[entity.Index];
            var hasValue = value?.Length > 0;

            var buttonPressed = false;
            if (hasValue)
            {
                //------- with value
                var oldWidth = fieldContext.Width;
                try
                {
                    fieldContext.Set(BGEditorUtility.MinRowHeight, fieldContext.Height);
                    if (BGEditorUtility.RemoveButton(fieldContext))
                    {
                        fieldTyped[entity.Index] = null;
                        BGEditorUtility.ResetHotControl();
                        BGFieldManagerBool2dWindow.Refresh();
                    }
                    else
                    {
                        fieldContext.Set(oldWidth - BGEditorUtility.MinRowHeight, fieldContext.Height);

                        var rows = value.GetLength(0);
                        var columns = value.GetLength(1);
                        var onCount = 0;
                        for (var i = 0; i < rows; i++)
                        {
                            for (var j = 0; j < columns; j++)
                                if (value[i, j])
                                    onCount++;
                        }

                        buttonPressed = GUILayout.Button(
                            $"[{value.GetLength(0)}, {value.GetLength(1)}] on={onCount} off={rows * columns - onCount}",
                            BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, true), fieldContext.Options);
                    }
                }
                finally
                {
                    fieldContext.Set(oldWidth, fieldContext.Height);
                }
            }
            else buttonPressed = GUILayout.Button("Create", BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, false), fieldContext.Options);

            if (!buttonPressed) return;

            //button was clicked
            BGEditorUtility.ResetKeyboardControl();
            context.SetLastEditRequestEntityId(entity.Id, field.Id);

            //create a value
            if (!hasValue && fieldTyped.DefaultRows > 0 && fieldTyped.DefaultColumns > 0)
                fieldTyped[entity.Index] = fieldTyped.SwapAxis
                    ? new bool[fieldTyped.DefaultColumns, fieldTyped.DefaultRows]
                    : new bool[fieldTyped.DefaultRows, fieldTyped.DefaultColumns];

            BGFieldManagerBool2dWindow.Open(fieldTyped, entity);
        }

        public override Action<BGField> GetEditSettings()
        {
            return field =>
            {
                var typed = (BGFieldBool2d)field;
                BGPopup.Popup("Edit settings", 400, 80, popup =>
                {
                    BGEditorUtility.IntField(new GUIContent("Default rows count", "How many rows the value will have when you press on 'Create' button"),
                        typed.DefaultRows, s => typed.DefaultRows = s);
                    BGEditorUtility.IntField(new GUIContent("Default columns count", "How many columns the value will have when you press on 'Create' button"),
                        typed.DefaultColumns, s => typed.DefaultColumns = s);
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.EditorToggle(new GUIContent("Swap the axis", "By default, C# notation is used [row,column] or [Y,X]. This toggle swaps the axis [column, row] or [X,Y]"),
                            typed.SwapAxis, s => typed.SwapAxis = s);
                        if (BGEditorUtility.Button(new GUIContent("Convert", "Convert existing values by swapping their X and Y axis"))) ConvertValues(typed);
                    });
                });
            };
        }

        private void ConvertValues(BGFieldBool2d typed)
        {
            var entities = typed.Meta.FindEntities(entity => typed[entity.Index]?.Length > 0);
            if (entities.Count == 0) BGEditorUtility.ShowInfo("No entities with not null values were found");
            else
            {
                BGEditorUtility.Confirm($"{entities.Count} out of a total of {typed.Meta.CountEntities} entities have values. Do you want to convert the values for these entities?", () =>
                {
                    foreach (var entity in entities)
                    {
                        var value = typed[entity.Index];
                        var newValue = new bool[value.GetLength(1), value.GetLength(0)];
                        for (var i = 0; i < value.GetLength(0); i++)
                        {
                            for (var j = 0; j < value.GetLength(1); j++) newValue[j, i] = value[i, j];
                        }

                        typed[entity.Index] = newValue;
                    }

                    BGEditorUtility.ShowInfo("Done successfully!");
                });
            }
        }

        public override BGFieldManagerA.AddHandler GetAddHandler() => new AddHandler();

        private class AddHandler : BGFieldManagerA.AddHandler
        {
            private int rows = 1;
            private int columns = 1;
            private bool swapAxis;

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                BGEditorUtility.IntField(new GUIContent("Default rows count", "How many rows the value will have when you press on 'Create' button"),
                    rows, s => rows = s);
                BGEditorUtility.IntField(new GUIContent("Default columns count", "How many columns the value will have when you press on 'Create' button"),
                    columns, s => columns = s);
                BGEditorUtility.EditorToggle(new GUIContent("Swap the axis", "By default, C# notation is used [row,column] or [Y,X]. This toggle swaps the axis [column, row] or [X,Y]"),
                    swapAxis, s => swapAxis = s);
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType) => new BGFieldBool2d(meta, name) { DefaultRows = rows, DefaultColumns = columns };
        }
    }
}