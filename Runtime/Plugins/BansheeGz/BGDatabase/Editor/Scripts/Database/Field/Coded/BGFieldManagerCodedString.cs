/*
<copyright file="BGFieldManagerCodedString.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCodedString : BGFieldManagerCodedA<string>
    {
        protected override void NewField(BGMetaEntity meta, string name, Type delegateType)
        {
            new BGFieldCodedString(meta, name, delegateType);
        }

    }
}