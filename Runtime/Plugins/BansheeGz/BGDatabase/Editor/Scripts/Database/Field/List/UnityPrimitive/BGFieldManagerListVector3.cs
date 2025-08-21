/*
<copyright file="BGFieldManagerListVector3.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListVector3 : BGFieldManagerListA<Vector3>
    {
        protected override Vector3 Show(Vector3 value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerVector3.Show(value, fieldContext);
        }
    }
}