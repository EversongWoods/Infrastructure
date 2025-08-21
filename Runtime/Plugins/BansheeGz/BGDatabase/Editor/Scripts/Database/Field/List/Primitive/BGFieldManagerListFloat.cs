/*
<copyright file="BGFieldManagerListFloat.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListFloat : BGFieldManagerListA<float>
    {
        protected override float Show(float value, BGFieldViewContext fieldContext) => BGFieldManagerFloat.Show(value, fieldContext);
    }
}