/*
<copyright file="BGTabbedView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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

        private GUIContent[] options;
        private GUIContent[] originalOptions;
        private BGView[] views;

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
                try
                {
                    views[selectedTab].Reset();
                }
                finally
                {
                    FireSelectedChanged();
                }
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

        public void Add(string option, BGView view)
        {
            var newOptions = new GUIContent[options.Length + 1];
            var newOriginalOptions = new GUIContent[originalOptions.Length + 1];
            var newViews = new BGView[views.Length + 1];

            Array.Copy(options, newOptions, options.Length);
            Array.Copy(originalOptions, newOriginalOptions, originalOptions.Length);
            Array.Copy(views, newViews, views.Length);

            var newOption = new GUIContent(option);
            newOptions[newOptions.Length - 1] = newOption;
            newOriginalOptions[newOriginalOptions.Length - 1] = newOption;
            newViews[newViews.Length - 1] = view;

            options = newOptions;
            originalOptions = newOriginalOptions;
            views = newViews;
        }

        public void Remove(int index)
        {
            if (index < 0 || index >= options.Length) throw new Exception($"invalid index {index}, valid range is 0-{options.Length - 1}");
            var newOptions = new GUIContent[options.Length - 1];
            var newOriginalOptions = new GUIContent[originalOptions.Length - 1];
            var newViews = new BGView[views.Length - 1];

            if (index != 0)
            {
                Array.Copy(options, newOptions, index);
                Array.Copy(originalOptions, newOriginalOptions, index);
                Array.Copy(views, newViews, index);
            }

            if (index < options.Length - 1)
            {
                var length = options.Length - 1 - index;
                Array.Copy(options, index + 1, newOptions, index, length);
                Array.Copy(originalOptions, index + 1, newOriginalOptions, index, length);
                Array.Copy(views, index + 1, newViews, index, length);
            }

            options = newOptions;
            originalOptions = newOriginalOptions;
            views = newViews;
        }
    }
}