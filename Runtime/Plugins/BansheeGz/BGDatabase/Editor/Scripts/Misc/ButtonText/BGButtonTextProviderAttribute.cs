/*
<copyright file="BGButtonTextProviderAttribute.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGButtonTextProviderAttribute : Attribute
    {
        public string Name;
        public string Description;
        public bool BuiltIn;

    }
}