/*
<copyright file="BGFieldManagerListDouble.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListDouble : BGFieldManagerListA<double>
    {
        protected override double Show(double value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerDouble.Show(value, fieldContext);
        }
    }
}