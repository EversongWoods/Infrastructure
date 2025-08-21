/*
<copyright file="BGColoringMetaView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGColoringMetaView : BGView
    {
        private BGListView<BGMetaEntity> metaList;
        private BGSplitPane<BGView, BGView> splitPane;
        private BGColoringMetaPane pane;

        public BGColoringMetaView(BGColoringWindow window)
        {
            metaList = new BGColoringMetaList();
            metaList.HeightProvider = () => (int)window.position.height;

            pane = new BGColoringMetaPane(metaList);
            splitPane = new BGSplitPane<BGView, BGView>(metaList, pane)
            {
                Window = window,
                HeightGetter = () => (int)window.position.height - BGEditorUtility.MinRowHeight * 1.5f
            };
            splitPane.SetLeftWidth(180);
        }

        public override void Gui() => splitPane.Gui();
    }
}