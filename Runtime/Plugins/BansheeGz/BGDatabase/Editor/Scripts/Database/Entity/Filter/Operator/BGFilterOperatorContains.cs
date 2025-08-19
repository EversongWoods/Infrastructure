/*
<copyright file="BGFilterOperatorContains.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGFilterOperatorContains : BGFilterOperatorWithSingleValueA
    {
        public override string Name => "contains";

        public override string Description => "'Contains' operator uses string representation of field's value (the value, which is used to edit field in Excel/GoogleSheets)";

        public override bool Support(BGField field)
        {
            return true;
        }

        public override List<BGEntity> Filter(List<BGEntity> entities, BGFilterFunction function)
        {
            if (string.IsNullOrEmpty(value)) return entities;
            return entities.FindAll(entity =>
            {
                var entityValue = GetEntityValue(function.Field, entity);
                if (string.IsNullOrEmpty(entityValue)) return false;
                return entityValue.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
            });
        }
    }
}