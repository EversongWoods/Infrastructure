/*
<copyright file="BGLocalizedFieldAttribute.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    public partial class BGLocalizedFieldAttribute : Attribute
    {
        public string Name;
        public Type TargetFieldType;

        public static BGLocalizedFieldAttribute Get(Type type)
        {
            return BGUtil.GetAttribute<BGLocalizedFieldAttribute>(type);
        }
    }
}