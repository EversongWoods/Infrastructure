/*
<copyright file="BGFieldManagerFloatNullable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerFloatNullable : BGFieldManagerNullableA<float>
    {
        protected override float Edit(float value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerFloat.Show(value, fieldContext);
        }
    }
}