/*
<copyright file="BGFBCloseableList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    internal abstract class BGFBCloseableList<T> : BGListView<T>
    {
        private bool closeRequested;

        protected BGFBCloseableList(string name, Func<List<T>> provider, T selected) : base(name, provider, selected)
        {
        }

        public void Close() => closeRequested = true;

        public void Gui(EditorWindow window)
        {
            if (closeRequested)
            {
                window.Close();
                return;
            }

            Gui();
        }
    }
}