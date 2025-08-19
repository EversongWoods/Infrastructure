/*
<copyright file="BGAssetMouseClickDetector.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGAssetMouseClickDetector
    {
        private const double MaxPeriod = 3;
        private static BGId entityId;
        private static BGId fieldId;
        private static double mouseDownTime = -1;

        public static void Process(Rect rect, BGEntity entity, BGField field, Action onMouseClick)
        {
            var e = Event.current;
            var mouseDown = e.type == EventType.MouseDown;
            var mouseUp = e.type == EventType.MouseUp;
            if (!mouseDown && !mouseUp) return;
            if (!rect.Contains(e.mousePosition)) return;

            if (mouseDown)
            {
                //mouse down
                if (e.button == 1) onMouseClick();
                else
                {
                    entityId = entity.Id;
                    fieldId = field.Id;
                    mouseDownTime = EditorApplication.timeSinceStartup;
                }
            }
            else
            {
                //mouse up
                if (EditorApplication.timeSinceStartup - mouseDownTime > MaxPeriod) return;
                if (entityId != entity.Id || fieldId != field.Id) return;
                onMouseClick();
            }
        }
    }
}