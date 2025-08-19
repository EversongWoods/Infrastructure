/*
<copyright file="BGTabbedView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// Tabbed view like the main toolbar
    /// </summary>
    public partial class BGTabbedView : BGView
    {
        public event Action OnChange;

        private readonly GUIContent[] options;
        private readonly GUIContent[] originalOptions;
        private readonly BGView[] views;

        private int selectedTab;

        public GUIContent[] Options => options;

        private GUIContent[] OriginalOptions => originalOptions;

        public int SelectedTab
        {
            get => selectedTab;
            set => selectedTab = value;
        }

        public BGView[] Views => views;

        public BGTabbedView(string[] options, BGView[] views)
        {
            if (views.Length != options.Length) throw new BGException("View-option count mismatch");
            this.options = new GUIContent[options.Length];
            originalOptions = new GUIContent[options.Length];
            for (var i = 0; i < options.Length; i++)
            {
                var guiContent = new GUIContent(options[i]);
                this.options[i] = guiContent;
                originalOptions[i] = guiContent;
            }

            this.views = views;
        }

        public int Count => options?.Length ?? 0;

        public override void Gui()
        {
            Toolbar();
            View();
        }

        public virtual void Toolbar()
        {
            var oldValue = selectedTab;
            selectedTab = GUILayout.Toolbar(selectedTab, options, BGStyle.Tab);
            if (oldValue != selectedTab)
            {
                GUIUtility.hotControl = 0;
                GUIUtility.keyboardControl = 0;
                views[selectedTab].Reset();
                FireSelectedChanged();
            }
        }

        protected void FireSelectedChanged() => OnChange?.Invoke();

        public virtual void View() => views[selectedTab].Gui();

        public override void Dispose()
        {
            base.Dispose();
            if (views != null)
                foreach (var view in views)
                    view.Dispose();
        }

        private void ResetToOriginal(int index)
        {
            if (options[index] == originalOptions[index]) return;
            options[index] = originalOptions[index];
        }

        public void DecorateTab(bool condition, int index, ref GUIContent decorationContent, Texture image)
        {
            if (!condition) ResetToOriginal(index);
            else
            {
                if (decorationContent == null || decorationContent.image == null)
                {
                    decorationContent = new GUIContent(originalOptions[index].text, image);
                    options[index] = decorationContent;
                }
                else if (options[index] != decorationContent) options[index] = decorationContent;
            }
        }


        public void ClearDecorations()
        {
            for (var i = 0; i < options.Length; i++) ResetToOriginal(i);
        }
    }
}