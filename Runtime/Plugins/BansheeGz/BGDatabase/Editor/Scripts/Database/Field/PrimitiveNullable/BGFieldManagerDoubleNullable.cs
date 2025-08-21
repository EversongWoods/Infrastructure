/*
<copyright file="BGFieldManagerDoubleNullable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerDoubleNullable : BGFieldManagerNullableA<double>
    {
        protected override double Edit(double value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerDouble.Show(value, fieldContext);
        }
    }
}