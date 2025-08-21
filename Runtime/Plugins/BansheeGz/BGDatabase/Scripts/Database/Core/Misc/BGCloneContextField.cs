/*
<copyright file="BGCloneContextField.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    public class BGCloneContextField
    {
        public readonly BGMetaEntity meta;
        public readonly bool copyValues;
        
        public Action<BGField> OnAfterFieldCreated;

        public BGCloneContextField(BGMetaEntity meta, bool copyValues)
        {
            this.meta = meta;
            this.copyValues = copyValues;
        }
    }
}