/*
<copyright file="BGFieldManagerVector2Nullable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerVector2Nullable : BGFieldManagerNullableA<Vector2>
    {
        protected override Vector2 Edit(Vector2 value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerVector2.Show(value, fieldContext);
        }
    }
}