/*
<copyright file="BGTableSelectionA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGTableSelectionA<T>
    {
        protected enum StateEnum
        {
            None,
            Adding,
            Removing
        }
        protected StateEnum state;
        public event Action SelectionChanged;

        public abstract int Count { get; }
        
        public void ColumnGui(T entity, BGFieldViewContext context, bool last)
        {
            GUILayout.Label("", last ? BGStyle.Cell : BGStyle.CellLB, context.Options);

            var lastRect = GUILayoutUtility.GetLastRect();
            if (IsSelected(entity)) GUI.DrawTexture(new Rect(lastRect) { height = BGEditorUtility.MinRowHeight, width = BGEditorUtility.MinRowHeight }, BGBinaryResources.BGSelected.Texture);


            var current = Event.current;
            if (!current.isMouse || !lastRect.Contains(current.mousePosition)) return;

            switch (current.type)
            {
                case EventType.MouseDown:
                {
                    state = IsSelected(entity) ? StateEnum.Removing : StateEnum.Adding;
                    CheckState(entity);
                    break;
                }

                case EventType.MouseUp:
                {
                    state = StateEnum.None;
                    break;
                }

                case EventType.MouseDrag:
                {
                    CheckState(entity);
                    break;
                }
            }
        }

        private void CheckState(T entity)
        {
            switch (state)
            {
                case StateEnum.Adding:
                    if (Add(entity))
                    {
                        FireSelectionChangedEvent();
                        GUIUtility.ExitGUI();
                    }

                    break;
                case StateEnum.Removing:
                    if (Remove(entity))
                    {
                        FireSelectionChangedEvent();
                        GUIUtility.ExitGUI();
                    }

                    break;
            }
        }
        public abstract  bool Add(T obj);

        public abstract  bool Remove(T obj);

        public abstract  bool IsSelected(T obj);
        protected void FireSelectionChangedEvent() => SelectionChanged?.Invoke();
        public abstract void Clear();
    }
}