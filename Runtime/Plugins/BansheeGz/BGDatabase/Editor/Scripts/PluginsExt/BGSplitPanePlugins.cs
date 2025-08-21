/*
<copyright file="BGSplitPanePlugins.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSplitPanePlugins : BGSplitPaneWithDelegates, BGRepoGuiState.Statable
    {
        private BGListViewPlugins list;

        public BGSplitPanePlugins()
        {
            list = new BGListViewPlugins();

            list.OnSelect += model =>
            {
                RightView.Delegate = model == null ? null : new BGPanePlugin(model);
            };

            LeftView.Delegate = list;

            HeightGetter = () => BGRepoWindow.Instance.position.height - GUILayoutUtility.GetLastRect().yMax - 75;
        }

        public override void Gui()
        {
            BGEditorUtility.Horizontal(BGStyle.Editor_HelpBox, () =>
            {
                GUILayout.FlexibleSpace();
                if (BGPluginsManager.Updating)
                {
                    GUILayout.Label("updating..", BGStyle.Editor_label);
                    using (BGUsingEditor.DisableGUI(true))
                    {
                        if (BGEditorUtility.Button("Update now")) ;
                    }
                }
                else
                {
                    GUILayout.Label("", BGStyle.Editor_label);
                    if (BGEditorUtility.Button("Update now")) BGPluginsManager.RemoteUpdate(true);
                }

                var list = BGPluginsManager.List;
                var label = "";
                if (list != null) label += "Plugins list is updated at " + new DateTime(list.readTime).ToString("g") + ". ";
                BGEditorUtility.Label(label);
                if (BGEditorUtility.Button(new GUIContent("View in browser", "Open plugins list page in your browser"))) Application.OpenURL(BGPluginsManager.BrowUrl);

                GUILayout.FlexibleSpace();
            });
            base.Gui();
        }

        public override float GetLeftWidth() => BGSettingsEditor.Model.PluginsLeftWidth;

        public override void SetLeftWidth(float width)
        {
            BGSettingsEditor.Model.PluginsLeftWidth = width;
            BGSettingsEditor.FireChange();
        }

        public void To(BGRepoGuiState state)
        {
        }

        public void From(BGRepoGuiState state)
        {
        }
    }
}