/*
<copyright file="BGFieldManagerListDouble.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListDouble : BGFieldManagerListA<double>
    {
        protected override double Show(double value, BGFieldViewContext fieldContext) => BGFieldManagerDouble.Show(value, fieldContext);
    }
}