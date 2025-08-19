/*
<copyright file="BGTableFocusController.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableFocusController
    {
        private const string FocusWidgetName = "giveMeFocus";
        public BGId RowId;

        public interface FocusOwner
        {
            BGTableFocusController FocusController { get; }
        }

        public static void FocusControlStart(bool condition = true)
        {
            if (!condition) return;
            GUI.SetNextControlName(FocusWidgetName);
        }

        public static void FocusControlEnd(bool condition = true)
        {
            if (!condition) return;
            EditorGUI.FocusTextInControl(FocusWidgetName);
        }

        public class TransferFocus
        {
            private bool transferred;

            public TransferFocus(bool condition = true)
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
        }
    }
}