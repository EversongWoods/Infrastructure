/*
<copyright file="BGSplitPaneFilter.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPaneFilter : BGSplitPane<BGTreeViewFilter, BGPaneFilterFunctionA>
    {
        public BGSplitPaneFilter(BGFilterFunctionRoot root, Func<float> heightGetter) : base(null, null)
        {
            HeightGetter = heightGetter;
            LeftView = new BGTreeViewFilter(root, "Filter") { OnSelect = SelectedChanged };
        }

        public override float GetLeftWidth()
        {
            return BGSettingsEditor.Model.FilterLeftWidth;
        }

        public override void SetLeftWidth(float width)
        {
            BGSettingsEditor.Model.FilterLeftWidth = width;
            BGSettingsEditor.FireChange();
        }

        private void SelectedChanged(BGFilterFunctionA functionA)
        {
            switch (functionA)
            {
                case null:
                    AssignRight(null);
                    break;
                case BGFilterFunctionGroup @group:

                    void ONStructureChanged(BGFilterFunctionA f)
                    {
                        LeftView.ReConstruct();
                        LeftView.Selected = f;
                        SelectedChanged(f);

                        // Repaint();
                        GUIUtility.ExitGUI();
                    }

                    BGPaneFilterFunctionGroup pane;
                    if (@group is BGFilterFunctionRoot root) pane = new BGPaneFilterFunctionRoot(root, ONStructureChanged);
                    else pane = new BGPaneFilterFunctionGroup(@group, ONStructureChanged);
                    AssignRight(pane);
                    break;
                default:
                    AssignRight(new BGPaneFilterFunction((BGFilterFunction)functionA));
                    break;
            }

            // Repaint();
            GUIUtility.ExitGUI();
        }

        public void AssignRight(BGPaneFilterFunctionA pane)
        {
            if (RightView != null) RightView.OnDelete = null;

            RightView = pane;
            if (pane != null) pane.OnDelete = DeleteFunction;
        }

        private void DeleteFunction(BGFilterFunctionA obj)
        {
            LeftView.ReConstruct();
            LeftView.Selected = obj.Parent;
            RightView = null;
            GUIUtility.ExitGUI();
        }
    }
}