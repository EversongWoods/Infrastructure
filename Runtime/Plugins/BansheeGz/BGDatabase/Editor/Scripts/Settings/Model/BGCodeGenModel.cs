/*
<copyright file="BGCodeGenModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public partial class BGCodeGenModel
    {
        public string GeneratorClass;
        public string ClassesNamePrefix;
        public string FieldsNamePrefix;
        public string Package;
    }
}