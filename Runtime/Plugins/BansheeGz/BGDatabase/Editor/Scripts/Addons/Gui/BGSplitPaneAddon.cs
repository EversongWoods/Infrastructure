/*
<copyright file="BGSplitPaneAddon.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPaneAddon : BGSplitPaneWithDelegates, BGRepoGuiState.Statable
    {
        private readonly GUIStyle errorStyle;
        private string newName;
        private int newIndex;
        private BGListViewAddons listView;


        private void Init()
        {
            if (listView != null) return;

            //-------------------- add views
            listView = new BGListViewAddons
            {
                OnSelect = model =>
                {
                    RightView.Delegate = null;
                    if (model == null) return;
                    RightView.Delegate = model.View;
                }
            };

            LeftView.Delegate = listView;
        }

        public override float GetLeftWidth()
        {
            return BGSettingsEditor.Model.AddonLeftWidth;
        }

        public override void SetLeftWidth(float width)
        {
            BGSettingsEditor.Model.AddonLeftWidth = width;
            BGSettingsEditor.FireChange();
        }

        public override void Gui()
        {
            Init();
            base.Gui();
        }

        //================================================================================================
        //                                              State
        //================================================================================================
        public void To(BGRepoGuiState state)
        {
            if (listView == null) return;
            var selected = listView.Selected;
            state.AddonCurrent = selected?.Name;
        }

        public void From(BGRepoGuiState state)
        {
            Init();
            if (string.IsNullOrEmpty(state.AddonCurrent)) return;
            try
            {
                var views = listView.Provider();
                if (views != null) listView.Selected = views.Find(view => view.Name.Equals(state.AddonCurrent));
            }
            catch (ExitGUIException)
            {
                // ignored
            }
        }

        //================================================================================================
        //                                              Reset
        //================================================================================================
        public override void Reset()
        {
            Init();
            base.Reset();
            var selected = listView.Selected;
            listView.Rebuild();
            listView.Selected = selected == null ? null : listView.Provider().Find(view => view.Name.Equals(selected.Name));
        }
    }
}