/*
<copyright file="BGFieldManagerVector4Nullable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerVector4Nullable : BGFieldManagerNullableA<Vector4>
    {
        protected override Vector4 Edit(Vector4 value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerVector4.Show(value, fieldContext);
        }
    }
}