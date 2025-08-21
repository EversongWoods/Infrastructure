/*
<copyright file="BGKeyboardNavigation.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGKeyboardNavigation
    {
        public enum Direction
        {
            Up,
            Down,
            Right,
            Left
        }

        private enum State
        {
            Init,
            GatheringInfo,
            TransferFocus
        }

        private readonly Direction direction;
        private readonly EditorWindow window;
        private readonly List<BGField> fields = new List<BGField>();
        private readonly List<BGEntity> entities = new List<BGEntity>();
        private readonly BGKeyboardNavigationData<Tuple<int, int>> data = new BGKeyboardNavigationData<Tuple<int, int>>();
        private State state;
        private readonly int keyboardControl;

        public BGKeyboardNavigation(EditorWindow window, Direction direction, int keyboardControl)
        {
            this.direction = direction;
            this.window = window;
            this.keyboardControl = keyboardControl;
            state = State.Init;
        }

        public void Before(BGField field, BGFieldManagerA editor, BGEntity entity)
        {
            if (!editor.CanReceiveKeyboardFocus) return;
            switch (state)
            {
                case State.GatheringInfo:
                {
                    if (BGEditorUtility.EventIsLayout)
                    {
                        var fieldIndex = EnsureField(field);
                        var entityIndex = EnsureEntity(entity);
                        data[entityIndex, fieldIndex] = Tuple.Create(BGLastControlIdProvider.LastControlId + 1, 1);
                    }

                    break;
                }
                case State.TransferFocus:
                {
                    var fieldIndex = FindField(field);
                    var entityIndex = FindEntity(entity);
                    GUI.SetNextControlName(GetName(entityIndex, fieldIndex));
                    break;
                }
            }
        }

        public void After(BGField field, BGFieldManagerA editor, BGEntity entity)
        {
            if (!editor.CanReceiveKeyboardFocus) return;
            if (state == State.GatheringInfo)
            {
                if (BGEditorUtility.EventIsLayout)
                {
                    var fieldIndex = FindField(field);
                    var entityIndex = FindEntity(entity);
                    var start = data[entityIndex, fieldIndex].Item1;
                    data[entityIndex, fieldIndex] = Tuple.Create(start, BGLastControlIdProvider.LastControlId + 1);
                }
            }
        }

        public bool After()
        {
            window.Repaint();
            switch (state)
            {
                case State.Init:
                {
                    if (BGEditorUtility.EventIsRepaint)
                    {
                        state = State.GatheringInfo;
                        //at this point it's not clear if it's possible to transfer focus to new control
                        // GUIUtility.keyboardControl = 0;
                    }

                    return false;
                }
                case State.GatheringInfo:
                    state = State.TransferFocus;
                    return false;
                case State.TransferFocus:
                    if (BGEditorUtility.EventIsLayout)
                    {
                        if (FindCurrent(out var row, out var column)) TransferFocus(row, column);
                        return true;
                    }

                    return false;
            }

            return true;
        }

        public void TransferFocus(int row, int column)
        {
            var newRow = -1;
            var newColumn = -1;
            switch (direction)
            {
                case Direction.Up:
                    newColumn = column;
                    if (row > 0) newRow = row - 1;
                    else newRow = data.Rows - 1;
                    break;
                case Direction.Down:
                    newColumn = column;
                    if (row < data.Rows - 1) newRow = row + 1;
                    else newRow = 0;
                    break;
                case Direction.Right:
                    newRow = row;
                    if (column < data.Columns - 1) newColumn = column + 1;
                    else newColumn = 0;

                    break;
                case Direction.Left:
                    newRow = row;
                    if (column > 0) newColumn = column - 1;
                    else newColumn = data.Columns - 1;

                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (newRow >= 0 && newColumn >= 0)
            {
                var controlInFocus = data[newRow, newColumn].Item1;
                GUIUtility.keyboardControl = controlInFocus;
                EditorGUI.FocusTextInControl(GetName(newRow, newColumn));
            }
        }

        private static string GetName(int row, int column) => "f_" + row + "_" + column;

        private bool FindCurrent(out int row, out int column)
        {
            row = column = 0;
            for (var i = 0; i < data.Rows; i++)
            {
                for (var j = 0; j < data.Columns; j++)
                {
                    var tuple = data[i, j];

                    if (tuple.Item1 > keyboardControl || tuple.Item2 <= keyboardControl) continue;
                    // if (tuple.Item1 < keyboardControl || tuple.Item2 >= keyboardControl) continue;

                    row = i;
                    column = j;
                    return true;
                }
            }

            return false;
        }

        private int FindField(BGField field) => FindIndex(fields, field);
        private int FindEntity(BGEntity entity) => FindIndex(entities, entity);
        private int EnsureField(BGField field) => Ensure(fields, field);
        private int EnsureEntity(BGEntity entity) => Ensure(entities, entity);

        private static int Ensure<T>(List<T> list, T obj)
        {
            var index = FindIndex(list, obj);
            if (index != -1) return index;
            list.Add(obj);
            return list.Count - 1;
        }

        private static int FindIndex<T>(List<T> list, T obj)
        {
            for (var i = 0; i < list.Count; i++)
            {
                if (ReferenceEquals(list[i], obj)) return i;
            }

            return -1;
        }
    }
}