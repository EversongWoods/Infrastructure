/*
<copyright file="BGTableSelection.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableSelection
    {
        protected enum StateEnum
        {
            None,
            Adding,
            Removing
        }

        protected StateEnum state;
        protected readonly HashSet<BGId> selected = new HashSet<BGId>();
        public event Action SelectionChanged;

        public HashSet<BGId> Selected => selected;

        public virtual int Count => selected.Count;


        public void ColumnGui(BGObject entity, BGFieldViewContext context, bool last)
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

        private void CheckState(BGObject entity)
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

        protected void FireSelectionChangedEvent() => SelectionChanged?.Invoke();

        public virtual void Clear()
        {
            selected.Clear();
            FireSelectionChangedEvent();
        }

        public virtual  bool Add(BGObject obj) => selected.Add(obj.Id);

        public virtual  bool Remove(BGObject obj) => selected.Remove(obj.Id);

        public virtual bool IsSelected(BGObject obj) => selected.Contains(obj.Id);
    }
}