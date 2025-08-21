/*
<copyright file="BGEntityDragNDrop.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGEntityDragNDrop
    {
        private const string Key = "entity";

        private static bool active;

        public static void StartDrag(BGEntity entity)
        {
            if (entity == null) return;
            active = true;
            DragAndDrop.PrepareStartDrag();
            DragAndDrop.visualMode = DragAndDropVisualMode.Link;
            DragAndDrop.SetGenericData(Key, entity);
            DragAndDrop.StartDrag("Assign entity");
            Event.current.Use();
        }

        public static void DragArea(Rect rect, Action<BGEntity> dragPerformed)
        {
            if (!active) return;

            var currentEvent = Event.current;
            switch (currentEvent.type)
            {
                case EventType.DragExited:
                {
                    active = false;
                    break;
                }
                case EventType.DragUpdated:
                case EventType.DragPerform:
                {
                    if (!rect.Contains(currentEvent.mousePosition)) return;

                    var entity = DragAndDrop.GetGenericData(Key) as BGEntity;

                    if (entity == null) return;

                    DragAndDrop.visualMode = DragAndDropVisualMode.Link;

                    if (currentEvent.type == EventType.DragPerform)
                    {
                        active = false;
                        DragAndDrop.AcceptDrag();

                        dragPerformed(entity);
                    }

                    break;
                }
            }
        }

        public static bool Button(BGButtonContext context)
        {
            var content = new GUIContent(context.label, context.label + Environment.NewLine +"Click or drag ID column from main database window here to assign entity");
            var style = context.style ?? (context.hasValue ? BGStyle.Button : BGStyle.ButtonNoValue);
            var buttonPressed = context.rect == null ? GUILayout.Button(content, style, context.options) : GUI.Button(context.rect.Value, content, style);
            DragArea(context.rect ?? GUILayoutUtility.GetLastRect(), context.onDrag);

            return buttonPressed;
        }

        public class BGButtonContext
        {
            public string label;
            public bool hasValue;
            public GUILayoutOption[] options;
            public Rect? rect;
            public GUIStyle style;
            public Action<BGEntity> onDrag;

            public BGButtonContext(string label, bool hasValue, Action<BGEntity> onDrag)
            {
                this.label = label;
                this.hasValue = hasValue;
                this.onDrag = onDrag;
            }
        }
    }
}