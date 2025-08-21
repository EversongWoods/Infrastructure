/*
<copyright file="BGFieldManagerVector3Nullable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerVector3Nullable : BGFieldManagerNullableA<Vector3>
    {
        protected override Vector3 Edit(Vector3 value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerVector3.Show(value, fieldContext);
        }
    }
}