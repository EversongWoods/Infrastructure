/*
<copyright file="BGViewWithDelegate.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGViewWithDelegate : BGView
    {
        public BGView Delegate;

        public override void Gui()
        {
            Delegate?.Gui();
        }

        public override void Dispose()
        {
            base.Dispose();
            Delegate?.Dispose();
        }
    }
}