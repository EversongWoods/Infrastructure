/*
<copyright file="BGSplitPaneSceneExplorer.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPaneSceneExplorer : BGSplitPaneWithDelegates
    {
        private readonly BGSceneExplorerPane pane;
        private BGTreeViewSceneExplorer tree;

        private BGTreeViewSceneExplorer Tree
        {
            get
            {
                if (tree == null) tree = new BGTreeViewSceneExplorer { OnSelect = model => pane.Model = model };
                return tree;
            }
        }

        public BGSplitPaneSceneExplorer()
        {
            pane = new BGSceneExplorerPane();
            RightView.Delegate = pane;
            LeftView.Delegate = new DefaultView(() =>
            {
                if (BGEditorUtility.Button("Refresh"))
                {
                    Tree.Rebuild();
                    BGValidation.Validate();
                }

                Tree.Gui();
            });
        }

        public override void Reset()
        {
            tree = null;
        }

        public override float GetLeftWidth()
        {
            return BGSettingsEditor.Model.SceneExplorerLeftWidth;
        }

        public override void SetLeftWidth(float width)
        {
            BGSettingsEditor.Model.SceneExplorerLeftWidth = width;
            BGSettingsEditor.FireChange();
        }
    }
}