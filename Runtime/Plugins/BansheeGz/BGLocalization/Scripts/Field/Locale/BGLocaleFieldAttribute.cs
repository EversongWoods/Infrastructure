/*
<copyright file="BGLocaleFieldAttribute.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    public partial class BGLocaleFieldAttribute : Attribute
    {
        public Type DelegateFieldType;
        public string Name;

        public static BGLocaleFieldAttribute Get(Type type) => BGUtil.GetAttribute<BGLocaleFieldAttribute>(type);
    }
}