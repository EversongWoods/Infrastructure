/*
<copyright file="BGFilterOperatorIsNull.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGFilterOperatorIsNull : BGFilterOperatorA
    {
        public override string Name => "isNull";

        public override bool Support(BGField field)
        {
            var fieldValueType = field.ValueType;
            return fieldValueType.IsClass || fieldValueType.IsGenericType && fieldValueType.GetGenericTypeDefinition() == typeof(Nullable<>);
        }

        public override List<BGEntity> Filter(List<BGEntity> entities, BGFilterFunction function)
        {
            return entities.FindAll(entity => function.Field.GetValue(entity.Index) == null);
        }
    }
}