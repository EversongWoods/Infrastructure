/*
<copyright file="BGSplitPaneSettings.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPaneSettings : BGSplitPaneWithDelegates, BGRepoGuiState.Statable
    {
        private readonly BGListViewSettings listView;

        public BGSplitPaneSettings()
        {
            //add settings panes
            var panes = new List<BGListViewWithView.ListItemWithView>();

            var allPaneTypes = BGUtil.GetAllImplementations(typeof(BGSettingsViewI));
            if (allPaneTypes.Count > 0)
            {
                var allPanes = new List<BGSettingsViewI>(allPaneTypes.Count);
                foreach (var paneType in allPaneTypes)
                {
                    var pane = BGUtil.Create<BGSettingsViewI>(paneType, false);
                    allPanes.Add(pane);
                }

                allPanes.Sort((o1, o2) => o1.Order.CompareTo(o2.Order));
                panes.AddRange(allPanes.Select(allPane => new BGListViewWithView.ListItemWithView(allPane.Name, allPane as BGView)));
            }

            //set views
            listView = new BGListViewSettings(panes)
            {
                OnSelect = item =>
                {
                    RightView.Delegate = null;
                    if (item == null) return;

                    RightView.Delegate = new DefaultView(() =>
                    {
                        if (!string.Equals(item.Name, BGPaneSettingsMain.PaneMain) 
                            && !string.Equals(item.Name, BGPaneSettingsEnums.PaneName)
                            && (!BGRepo.Ok || !BGSettingsEditor.Ok))
                        {
                            EditorGUILayout.LabelField("Please, fix problems with Main settings first.");
                            return;
                        }

                        item.View.Gui();
                    });
                }
            };
            LeftView.Delegate = listView;
        }

        public override float GetLeftWidth()
        {
            return BGSettingsEditor.Ok ? BGSettingsEditor.Model.SettingsLeftWidth : 300;
        }

        public override void SetLeftWidth(float width)
        {
            if (!BGSettingsEditor.Ok) return;

            BGSettingsEditor.Model.SettingsLeftWidth = width;
            BGSettingsEditor.FireChange();
        }

        //================================================================================================
        //                                              State
        //================================================================================================
        public void To(BGRepoGuiState state)
        {
            if (listView != null)
            {
                var selected = listView.Selected;
                state.SettingsCurrent = selected?.Name;
            }
        }

        public void From(BGRepoGuiState state)
        {
            if (string.IsNullOrEmpty(state.SettingsCurrent)) return;

            if (listView == null) return;
            try
            {
                listView.Selected = listView.Provider().Find(view => view.Name.Equals(state.SettingsCurrent));
            }
            catch (ExitGUIException)
            {
                // ignored
            }
        }
    }
}