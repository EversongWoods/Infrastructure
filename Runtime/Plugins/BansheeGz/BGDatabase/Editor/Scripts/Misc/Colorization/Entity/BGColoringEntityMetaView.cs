/*
<copyright file="BGColoringEntityMetaView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringEntityMetaView : BGView
    {
        private BGListView<BGMetaEntity> metaList;
        private BGSplitPane<BGView, BGView> splitPane;
        private BGColoringEntityMetaPane pane;
        
        public BGColoringEntityMetaView(BGColoringWindow window)
        {
            metaList = new BGColoringEntityMetaList();
            metaList.HeightProvider = () => (int)window.position.height;

            pane = new BGColoringEntityMetaPane(metaList, window);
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