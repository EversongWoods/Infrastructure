/*
<copyright file="BGCodeGenMethodModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCodeGenMethodModel : BGObjectI
    {
        public BGId Id { get; private set; }
        public string name;
        public string tooltip;
        public Func<bool> IsEnabled;
        public Action<bool> SetEnabled;

        public BGCodeGenMethodModel(string name, Func<bool> isEnabled, Action<bool> enabled)
        {
            Id = BGId.NewId;
            this.name = name;
            IsEnabled = isEnabled;
            SetEnabled = enabled;
        }
    }
}