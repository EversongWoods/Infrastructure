/*
<copyright file="BGCodeGenMonoBehaviourModel.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.EF
{
    [Serializable]
    public partial class BGCodeGenMonoBehaviourModel : BGCodeGenModel
    {
        public const string OdinClass = "BGEntityOdinGo";
        
        public bool UseAddonClasses;
        public bool OnlyChanged;
        public string SourceFolder;
        public bool EnableOdin;
    }
}