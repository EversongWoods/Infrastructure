/*
<copyright file="BGColoringFieldView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGColoringFieldView : BGView
    {
        private readonly BGSplitPane<BGView, BGView> splitPane;
        private readonly BGColoringFieldTree tree;
        private readonly BGColoringFieldPane pane;

        public BGColoringFieldView(BGColoringWindow window)
        {
            tree = new BGColoringFieldTree(){HeightProvider = () => (int)window.position.height-BGEditorUtility.MinRowHeight*3};
            pane = new BGColoringFieldPane(window, tree);

            splitPane = new BGSplitPane<BGView, BGView>(tree, pane)
            {
                Window = window,
                HeightGetter = () => (int)window.position.height - BGEditorUtility.MinRowHeight * 1.5f
            };
            splitPane.SetLeftWidth(320);
        }

        public override void Gui() => splitPane.Gui();
    }
}