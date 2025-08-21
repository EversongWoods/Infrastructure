/*
<copyright file="BGPaneFilterFunctionA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGPaneFilterFunctionA : BGVerticalPane
    {
        public Action<BGFilterFunctionA> OnDelete { get; set; }
    }
}