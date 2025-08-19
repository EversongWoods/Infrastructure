/*
<copyright file="BGFieldManagerCodedBool.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCodedBool : BGFieldManagerCodedA<bool>
    {
        protected override void NewField(BGMetaEntity meta, string name, Type delegateType)
        {
            new BGFieldCodedBool(meta, name, delegateType);
        }
    }
}