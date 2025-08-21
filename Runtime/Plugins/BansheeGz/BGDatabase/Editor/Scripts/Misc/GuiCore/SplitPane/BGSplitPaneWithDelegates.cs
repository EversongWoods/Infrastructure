/*
<copyright file="BGSplitPaneWithDelegates.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGSplitPaneWithDelegates : BGSplitPane<BGViewWithDelegate, BGViewWithDelegate>
    {
        protected BGSplitPaneWithDelegates() : base(new BGViewWithDelegate(), new BGViewWithDelegate())
        {
        }
    }
}