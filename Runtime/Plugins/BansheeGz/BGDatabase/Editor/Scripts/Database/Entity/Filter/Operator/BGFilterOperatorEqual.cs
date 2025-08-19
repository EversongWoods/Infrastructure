/*
<copyright file="BGFilterOperatorEqual.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGFilterOperatorEqual : BGFilterOperatorWithSingleValueA
    {
        public override string Name => "equal";

        public override bool Support(BGField field)
        {
            return true;
        }

        public override List<BGEntity> Filter(List<BGEntity> entities, BGFilterFunction function)
        {
            return entities.FindAll(entity => string.Equals(value, GetEntityValue(function.Field, entity), StringComparison.OrdinalIgnoreCase));
        }
    }
}