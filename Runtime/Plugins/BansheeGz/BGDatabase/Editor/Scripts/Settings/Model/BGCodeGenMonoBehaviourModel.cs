/*
<copyright file="BGCodeGenMonoBehaviourModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public partial class BGCodeGenMonoBehaviourModel : BGCodeGenModel
    {
        public const string OdinClass = "BGEntityOdinGo";

        public bool UseAddonClasses;
        public bool OnlyChanged;
        public string SourceFolder;
        public bool EnableOdin;
        public bool Readonly;
    }
}