/*
<copyright file="BGRuntimePopup.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public static class BGRuntimePopup
    {
        private static bool active;
        private static Func<bool> action;
        private static Action OnClose;
        private static Rect area;
        private static string title;

        public static bool Active => active;

        public static void Popup(Rect area, string title, Func<bool> action, Action OnClose = null)
        {
            active = true;
            BGRuntimePopup.area = area;
            BGRuntimePopup.action = action;
            BGRuntimePopup.OnClose = OnClose;
            BGRuntimePopup.title = title;
        }

        public static void Gui()
        {
            if (!active) return;
            if (Event.current.type == EventType.MouseDown && !area.Contains(Event.current.mousePosition))
            {
                active = false;
                OnClose?.Invoke();
                return;
            }

            GUILayout.Window(0, area, Gui, title);
        }

        private static void Gui(int id)
        {
            using (BGUsingRuntime.CursorColor(Color.black))
            {
                if(action()) active = false;
            }
        }

        public static void Reset()
        {
            active = false;
            OnClose = null;
            action = null;
            title = null;
        }
    }
}