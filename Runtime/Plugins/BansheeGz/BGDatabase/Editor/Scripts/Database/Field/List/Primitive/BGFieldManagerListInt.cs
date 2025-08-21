/*
<copyright file="BGFieldManagerListInt.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListInt : BGFieldManagerListA<int>
    {
        protected override int Show(int value, BGFieldViewContext fieldContext) => BGFieldManagerInt.Show(value, fieldContext);
    }
}