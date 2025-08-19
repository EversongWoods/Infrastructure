/*
<copyright file="BGFieldManagerCodedInt.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCodedInt : BGFieldManagerCodedA<int>
    {
        protected override void NewField(BGMetaEntity meta, string name, Type delegateType)
        {
            new BGFieldCodedInt(meta, name, delegateType);
        }

    }
}