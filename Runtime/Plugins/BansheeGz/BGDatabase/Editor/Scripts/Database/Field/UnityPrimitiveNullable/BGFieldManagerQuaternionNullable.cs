/*
<copyright file="BGFieldManagerQuaternionNullable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerQuaternionNullable : BGFieldManagerNullableA<Quaternion>
    {
        protected override Quaternion Edit(Quaternion value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerQuaternion.Show(value, fieldContext);
        }
    }
}