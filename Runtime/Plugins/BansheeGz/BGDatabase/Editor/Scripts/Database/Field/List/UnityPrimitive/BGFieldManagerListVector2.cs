/*
<copyright file="BGFieldManagerListVector2.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListVector2 : BGFieldManagerListA<Vector2>
    {
        protected override Vector2 Show(Vector2 value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerVector2.Show(value, fieldContext);
        }
    }
}