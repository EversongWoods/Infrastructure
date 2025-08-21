/*
<copyright file="BGFieldManagerCodedFloat.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCodedFloat : BGFieldManagerCodedA<float>
    {
        protected override void NewField(BGMetaEntity meta, string name, Type delegateType)
        {
            new BGFieldCodedFloat(meta, name, delegateType);
        }

    }
}