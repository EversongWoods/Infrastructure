/*
<copyright file="BGTransferFocus.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGTransferFocus
    {
        private const string FocusWidgetName = "giveMeFocus";

        private bool transferred;

        public BGTransferFocus(bool condition = true)
        {
            transferred = !condition;
        }

        public void Start()
        {
            if (transferred) return;
            FocusControlStart();
        }
        public void End()
        {
            if (transferred) return;
            transferred = true;
            FocusControlEnd();
        }
        
        private static void FocusControlStart(bool condition = true)
        {
            if (!condition) return;
            GUI.SetNextControlName(FocusWidgetName);
        }

        private  static void FocusControlEnd(bool condition = true)
        {
            if (!condition) return;
            GUI.FocusControl(FocusWidgetName);
        }
    }
}