/*
<copyright file="BGFieldConfigModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public class BGFieldConfigModel
    {
        public enum BTModeEnum : byte
        {
            Class,
            Graph
        }
        public BTModeEnum BTMode;
        public string BTProviderClass;
        public string BTGraph;
        public BGSettingsEditor.BGHashtableString2String BTParameters = new BGSettingsEditor.BGHashtableString2String();
    }
}