/*
<copyright file="BGFilterOperatorWithSingleValueA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGFilterOperatorWithSingleValueA : BGFilterOperatorA
    {
        protected string value;

        public override void Gui(BGFilterFunction filterFunction)
        {
            value = EditorGUILayout.TextField("Value", value, BGStyle.Editor_textField);
        }

        public override string ConfigToString()
        {
            return value;
        }

        public override void ConfigFromString(string config)
        {
            value = config;
        }

        public override string ToString(BGFilterFunction function)
        {
            return Name + " " + (string.IsNullOrEmpty(value) ? "[no value]" : value);
        }
    }
}