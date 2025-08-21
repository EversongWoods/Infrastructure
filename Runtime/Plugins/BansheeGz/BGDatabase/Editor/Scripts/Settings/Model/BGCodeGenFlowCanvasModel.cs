/*
<copyright file="BGCodeGenFlowCanvasModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public class BGCodeGenFlowCanvasModel : BGCodeGenModel
    {
        public string SourceFile;
        public string UnitCategory = "Origine";
        public bool UseAddonClasses;
    }
}