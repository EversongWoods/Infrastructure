/*
<copyright file="BGFieldManagerListVector4.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListVector4 : BGFieldManagerListA<Vector4>
    {
        protected override Vector4 Show(Vector4 value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerVector4.Show(value, fieldContext);
        }
    }
}