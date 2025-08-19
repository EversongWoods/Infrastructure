/*
<copyright file="BGHorizontalPane.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGHorizontalPane : BGLayoutPane
    {
        public override void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                Children.ForEach(view => view.Gui());
            });
        }
    }
}