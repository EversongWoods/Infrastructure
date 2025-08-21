/*
<copyright file="BGMergeMasterPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeMasterPane : BGView, BGRepoGuiState.Statable
    {
        private BGTabbedViewCompact tabbedView;
        private BGMergePane way2Pane;
        private BGMerge3Pane way3Pane;
        private BGPlasticSCMPane plasticScmPane;


        private bool Initialized => way2Pane != null && way3Pane != null && tabbedView != null;

        public override void Gui()
        {
            //do not move to constructor- they should be initialized on demand
            Init();

            BGEditorUtility.UniformStyle(() =>
            {
                GUILayout.Space(2);
                tabbedView.Gui();
            });
        }

        private void Init()
        {
            if (Initialized) return;
            way2Pane = new BGMergePane();
            way3Pane = new BGMerge3Pane();
            plasticScmPane = new BGPlasticSCMPane();
            tabbedView = new BGTabbedViewCompact(new[] { "2Way", "3Way", "Plastic SCM" }, new BGView[] { way2Pane, way3Pane, plasticScmPane }) { ExpandHeight = true };
        }

        public override void Reset()
        {
            if (!Initialized) return;
            way2Pane.Reset();
            way3Pane.Reset();
        }

        public void To(BGRepoGuiState state)
        {
            if (!Initialized) return;
            state.MergePage = tabbedView.SelectedTab;
        }

        public void From(BGRepoGuiState state)
        {
            if (!Initialized) return;
            tabbedView.SelectedTab = state.MergePage;
        }

        public void OnReload()
        {
            if (!Initialized) return;
            way2Pane.ResetWizard(tabbedView.SelectedTab == 0);
            way3Pane.ResetWizard(tabbedView.SelectedTab == 1);
            plasticScmPane.ResetWizard(tabbedView.SelectedTab == 2);
        }
    }
}