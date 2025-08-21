/*
<copyright file="BGFBFilter.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    internal class BGFBFilter<T>
    {
        private readonly Func<T, string, bool> filterDelegate;
        private string filter;
        private readonly BGTableFocusController.TransferFocus focusTransfer = new BGTableFocusController.TransferFocus();
        internal BGFBFilter(Func<T, string, bool> filterDelegate) => this.filterDelegate = filterDelegate;

        public void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label("Filter", BGStyle.Editor_label, GUILayout.Width(40));
                focusTransfer.Start();
                filter = GUILayout.TextField(filter, BGStyle.Editor_textField);
                focusTransfer.End();
                if (GUILayout.Button("", string.IsNullOrEmpty(filter) ? BGStyle.ButtonClearFilter : BGStyle.ButtonClearFilterActive, BGEditorUtility.OptionsMinRect)) filter = "";
            });
        }

        public List<T> DoFilter(List<T> list)
        {
            if (string.IsNullOrEmpty(filter)) return list;
            return list.Where(item => filterDelegate(item, filter)).ToList();
        }
    }
}