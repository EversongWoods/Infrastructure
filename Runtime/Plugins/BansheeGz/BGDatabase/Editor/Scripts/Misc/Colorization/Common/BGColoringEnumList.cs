/*
<copyright file="BGColoringEnumList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringEnumList : BGListView<Enum>
    {
        public BGColoringEnumList(Type enumType) : base("Enum values", null)
        {
            var constants = Enum.GetValues(enumType);
            var  result = new List<Enum>(constants.Length);
            for (var i = 0; i < constants.Length; i++) result.Add((Enum) constants.GetValue(i));
            Provider = () => result;

            customNameProvider = @enum => Enum.GetName(enumType, @enum);
        }
    }
}