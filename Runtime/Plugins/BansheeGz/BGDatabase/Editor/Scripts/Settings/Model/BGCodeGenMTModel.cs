/*
<copyright file="BGCodeGenMTModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public class BGCodeGenMTModel : BGCodeGenModel
    {
        public string SourceFile;
    }
}