/*
<copyright file="BGMergeWizard.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeWizard<T> : BGView where T : Enum
    {
        private static BGWizardTransition transition;
        private readonly BGMergeWizardPage[] pages = new BGMergeWizardPage[Enum.GetValues(typeof(T)).Length];
        private readonly EditorWindow window;
        private T currentPage;
        private bool isReloading;

        public bool IsReloading
        {
            get => isReloading;
            set => isReloading = value;
        }

        public EditorWindow Window => window;

        public T CurrentPage => currentPage;

        public BGMergeWizard(EditorWindow window)
        {
            this.window = window;
        }

        public void AddPage(T t, BGMergeWizardPage page)
        {
            var index = (int)(object)t;
            pages[index] = page;
            page.Name = Enum.GetName(typeof(T),t);
        }
        public virtual void ReplacePage(T t, BGMergeWizardPage page)
        {
            var index = (int)(object)t;
            pages[index] = page;
            page.Name = Enum.GetName(typeof(T),t);
        }

        public override void Gui()
        {
            if (transition != null)
            {
                transition.Gui();
                if (transition.Ended && BGEditorUtility.EventIsRepaint)
                {
                    transition.OnFinished?.Invoke();
                    transition = null;
                    BGEditorUtility.ExitGui();
                }
            }
            else ShowPageWithButtons(CurrentPageObject);
        }

        private void ShowPageWithButtons(BGMergeWizardPage page)
        {
            BGEditorUtility.Vertical(BGStyle.SplitterPaneRight, () =>
            {
                page.Gui();
                if (page.Buttons == null || page.Buttons.Length <= 0) return;
                
                GUILayout.FlexibleSpace();
                BGEditorUtility.Horizontal(() =>
                {
                    foreach (var wizardButton in page.Buttons) BGLandingPage.Button(wizardButton.Name, wizardButton.OnClick);
                });
            });
        }

        public void MoveTo(T targetPage, Action onFinish = null, bool skipTransition = false)
        {
            if (skipTransition)
            {
                transition = null;
                currentPage = targetPage;
                onFinish?.Invoke();
            }
            else
            {
                if (!Equals(currentPage, targetPage))
                {
                    var fromPage = CurrentPageObject;
                    var toPage = GetPage(targetPage);
                    var back = GetIndex(currentPage) > GetIndex(targetPage);
                    Action leftPage;
                    Action rightPage;
                    if (back)
                    {
                        leftPage = toPage.Gui;
                        rightPage = fromPage.Gui;
                    }
                    else
                    {
                        leftPage = fromPage.Gui;
                        rightPage = toPage.Gui;
                    }
                    transition = new BGWizardTransition(leftPage, rightPage, back, () => window.position.width, window)
                    {
                        OnFinished = onFinish
                    };
                    currentPage = targetPage;
                }
                else onFinish?.Invoke();
            }
        }

        public bool ShowReloading()
        {
            if (!isReloading) return false;
            BGEditorUtility.Label("Database is reloaded..");
            return true;
        }
        public void ResetWizard()
        {
            foreach (var page in pages) page.ResetPage();
        }

        private BGMergeWizardPage CurrentPageObject => GetPage(currentPage);

        private BGMergeWizardPage GetPage(T pageEnum) => pages[GetIndex(pageEnum)];
        private static int GetIndex(T pageEnum) => (int)(object)pageEnum;
    }
}