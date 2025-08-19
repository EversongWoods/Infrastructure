/*
<copyright file="BGFieldManagerListQuaternion.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerListQuaternion : BGFieldManagerListA<Quaternion>
    {
        protected override Quaternion Show(Quaternion value, BGFieldViewContext fieldContext)
        {
            return BGFieldManagerQuaternion.Show(value, fieldContext);
        }
    }
}