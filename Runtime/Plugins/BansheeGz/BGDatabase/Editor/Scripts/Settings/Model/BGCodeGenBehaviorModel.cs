/*
<copyright file="BGCodeGenBehaviorModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public class BGCodeGenBehaviorModel : BGCodeGenModel
    {
        public string SourceFile;
        public string ActionsCategory = "Action/BGDatabase";
    }
}