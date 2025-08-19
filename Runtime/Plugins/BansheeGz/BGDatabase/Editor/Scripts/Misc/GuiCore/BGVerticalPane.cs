/*
<copyright file="BGVerticalPane.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGVerticalPane : BGLayoutPane
    {
        private readonly GUILayoutOption[] options;
        public bool UseScrollView;
        private readonly BGScrollView scrollView = new BGScrollView();

        public BGVerticalPane()
        {
        }
        public BGVerticalPane(BGView view)
        {
            Add(view);
        }

        public BGVerticalPane(params GUILayoutOption[] options)
        {
            this.options = options;
        }

        public override void Gui()
        {
            BGEditorUtility.Vertical(() =>
            {
                if (UseScrollView) scrollView.Gui(ShowData, false, false);
                else ShowData();
            }, options);
        }

        private void ShowData()
        {
            Children.ForEach(view => view.Gui());
        }
    }
}